using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BDArmory.Radar;
using HarmonyLib;
using KAD.RadarLink;
using BDArmory.WeaponMounts;
using Expansions.Serenity;
using UnityEngine;
[assembly: AssemblyVersion("0.5.1.0")]

public sealed class KADRadarLink : PartModule
{
    [KSPField] public string yawTransformName="";
    [KSPField] public string radarTransformName="";
    [KSPField] public float rotationSpeed=30f;
    [KSPField] public float acquisitionTimeout=10f;
    [KSPField] public bool followLockedTarget=true;
    [KSPField] public bool returnToStandby=false;
    [KSPField] public bool allowLinkedContacts=false;

    internal ModuleRadar radar;
    internal Transform pivot, sensor;
    internal bool acquiring;
    internal bool moved;
    Quaternion home;

    public override void OnStart(StartState state)
    {
        base.OnStart(state);
        if(!HighLogic.LoadedSceneIsFlight)return;
        if(!Valid(rotationSpeed) || !Valid(acquisitionTimeout) || string.IsNullOrWhiteSpace(yawTransformName))
        { Invalid("invalid yawTransformName, rotationSpeed or acquisitionTimeout");return; }
        ModuleRadar match=null;
        foreach(var r in part.FindModulesImplementing<ModuleRadar>())
        {
            if(!r.canLock || r.omnidirectional)continue;
            if(!string.IsNullOrEmpty(radarTransformName) && r.radarTransformName!=radarTransformName)continue;
            if(match){Invalid("ambiguous radarTransformName");return;}
            match=r;
        }
        if(!match || string.IsNullOrWhiteSpace(match.radarTransformName))
        {Invalid("no matching directional ModuleRadar");return;}
        pivot=part.FindModelTransform(yawTransformName);
        sensor=part.FindModelTransform(match.radarTransformName);
        if(!pivot || !sensor || sensor==pivot || !sensor.IsChildOf(pivot))
        {Invalid("radar transform must be below the yaw transform");return;}
        home=pivot.localRotation;
        radar=match;
        Debug.Log("[KADRadarLink] Bound "+radar.radarName+" / "+yawTransformName);
    }
    static bool Valid(float f){return f>0f && !float.IsInfinity(f);}
    void Invalid(string reason){Debug.LogWarning("[KADRadarLink] "+part.name+" / "+reason);}
    public void FixedUpdate()
    {
        if(followLockedTarget && !acquiring && pivot && sensor && radar && radar.locked)
        {
            Vector3 point;
            if(!Plugin.FollowPoint(radar,out point))return;
            float error=Plugin.Bearing(pivot,sensor,point);
            if(float.IsNaN(error) || Mathf.Abs(error)<.05f)return;
            float step=rotationSpeed*Time.fixedDeltaTime;
            pivot.Rotate(Vector3.up,Mathf.Clamp(error,-step,step),Space.Self);
            moved=true;
            return;
        }
        if(!returnToStandby || !moved || acquiring || !radar || !pivot || radar.locked ||
           !radar.vessel || radar.vessel.packed)return;
        pivot.localRotation=Quaternion.RotateTowards(pivot.localRotation,home,rotationSpeed*Time.fixedDeltaTime);
        if(Quaternion.Angle(pivot.localRotation,home)<.01f){pivot.localRotation=home;moved=false;}
    }
}

public sealed class KADRadarServo : PartModule
{
    [KSPField(isPersistant=true,guiActive=true,guiActiveEditor=true,guiName="#KAD_RadarLink_Servo")]
    [UI_Toggle(enabledText="#KAD_RadarLink_On",disabledText="#KAD_RadarLink_Off")]
    public bool radarMode=false;
    [KSPField] public bool allowLinkedContacts=true;
    [KSPField] public float acquisitionTimeout=15f;
    [KSPField] public bool followLockedTarget=true;
    internal bool acquiring;
    ServoDrive follow;
    List<ModuleRadar> sensors;
    Vessel owner;
    float refresh;
    void ReleaseFollow()
    {
        var old=follow;
        follow=null;
        if(old!=null)old.Release();
    }
    void OnDisable(){ReleaseFollow();owner=null;sensors=null;}
    public void FixedUpdate()
    {
        if(!radarMode || !followLockedTarget || acquiring || !part || !part.vessel ||
            part.vessel!=FlightGlobals.ActiveVessel || part.vessel.packed)
        {
            if(follow!=null)ReleaseFollow();
            return;
        }
        try
        {
            var ship=part.vessel;
            if(owner!=ship || sensors==null || Time.time>=refresh)
            {
                owner=ship;
                sensors=ship.FindPartModulesImplementing<ModuleRadar>();
                refresh=Time.time+.25f;
            }
            // A second lock on this mechanical assembly freezes the mount.
            ModuleRadar selected=null;
            foreach(var r in sensors)
            {
                if(!r || !r.locked || !r.part || r.vessel!=ship)continue;
                for(var p=r.part.parent;p;p=p.parent)
                {
                    if(p!=part)continue;
                    if(selected){ReleaseFollow();return;}
                    selected=r;
                    break;
                }
            }
            Vector3 point;
            if(!Plugin.FollowPoint(selected,out point)){ReleaseFollow();return;}
            if(follow!=null && (follow.radar!=selected || !follow.Valid()))ReleaseFollow();
            if(follow==null)
            {
                var candidate=ServoDrive.Find(selected);
                if(candidate==null || candidate.settings!=this)return;
                follow=candidate;
            }
            var delta=point-follow.axis.position;
            if(delta.sqrMagnitude<.0001f || float.IsNaN(Plugin.Bearing(follow.turn.yawTransform,follow.axis,point)))
            {ReleaseFollow();return;}
            follow.Drive(point);
        }
        catch(Exception ex){ReleaseFollow();Debug.LogError("[KADRadarLink] "+ex);}
    }
}

namespace KAD.RadarLink
{
    internal sealed class ServoDrive
    {
        static readonly FieldInfo reference=AccessTools.Field(typeof(ModuleCustomTurret),"referenceTransform");
        internal KADRadarServo settings;
        internal ModuleCustomTurret turn, tilt;
        internal ModuleRadar radar;
        internal Transform axis;
        ModuleRoboticRotationServo motor;
        ModuleRoboticServoHinge hinge;
        Transform proxy;
        bool commanded;
        float sentYaw,sentPitch,lastYaw,lastPitch,stillSince;
        internal bool Settled(float error)
        {
            if(Mathf.Abs(error)<1.5f && (!hinge || Mathf.Abs(hinge.targetAngle-hinge.currentAngle)<1.5f))return true;
            if(stillSince==0 || Mathf.Abs(motor.currentAngle-lastYaw)>.1f ||
                (hinge && Mathf.Abs(hinge.currentAngle-lastPitch)>.1f))
            {
                lastYaw=motor.currentAngle;
                if(hinge)lastPitch=hinge.currentAngle;
                stillSince=Time.time;
            }
            return Time.time-stillSince>.6f;
        }

        static bool Free(ModuleCustomTurret t)
        {
            return t && t.isActiveAndEnabled && t.bottomTransform && t.yawTransform && (t.turretID==0 || !t.isLocked) &&
                !t.manuallyControlled && !t.slaved && !t.slavedGuard;
        }
        internal static ServoDrive Find(ModuleRadar r)
        {
            if(r.omnidirectional || reference==null || r.part.FindModuleImplementing<KADRadarLink>())return null;
            ModuleCustomTurret pitch=null;
            for(Part p=r.part.parent;p && p.vessel==r.vessel;p=p.parent)
            {
                var t=p.FindModuleImplementing<ModuleCustomTurret>();
                if(!t)continue;
                if(!Free(t))return null;
                if(!t.isYawRotor)
                {
                    if(pitch || !t.pitchTransform)return null;
                    pitch=t;
                    continue;
                }
                var cfg=p.FindModuleImplementing<KADRadarServo>();
                if(!cfg || !cfg.radarMode || !cfg.isActiveAndEnabled ||
                   !(cfg.acquisitionTimeout>0) || float.IsInfinity(cfg.acquisitionTimeout))return null;
                var sensor=string.IsNullOrEmpty(r.radarTransformName)?r.part.transform:r.part.FindModelTransform(r.radarTransformName);
                if(!sensor)return null;
                var result=new ServoDrive{settings=cfg,turn=t,tilt=pitch,radar=r,axis=sensor,
                    motor=p.FindModuleImplementing<ModuleRoboticRotationServo>(),
                    hinge=pitch?pitch.part.FindModuleImplementing<ModuleRoboticServoHinge>():null};
                foreach(var other in r.vessel.FindPartModulesImplementing<ModuleRadar>())
                {
                    if(!other || other==r || !other.locked || !other.part)continue;
                    for(var ancestor=other.part.parent;ancestor;ancestor=ancestor.parent)
                        if(ancestor==p)return null;
                }
                return result.Valid()?result:null;
            }
            return null;
        }
        internal bool Valid()
        {
            if(!settings || !settings.radarMode || !settings.isActiveAndEnabled || !Free(turn) ||
                !motor || motor.servoIsLocked || !motor.servoIsMotorized || !radar || !radar.part ||
                turn.part.vessel!=radar.vessel || !axis)return false;
            if(!object.ReferenceEquals(tilt,null) && (!Free(tilt) || !hinge || hinge.servoIsLocked || !hinge.servoIsMotorized))return false;
            bool found=!tilt;
            for(Part p=radar.part.parent;p;p=p.parent)
            {
                if(tilt && p==tilt.part)found=true;
                if(p==turn.part)return found;
            }
            return false;
        }
        void Aim(ModuleCustomTurret t,Vector3 direction)
        {
            var saved=(Transform)reference.GetValue(t);
            try{t.SetReferenceTransform(proxy);t.AimInDirection(direction);}
            finally{t.SetReferenceTransform(saved);}
        }
        internal void Drive(Vector3 point)
        {
            if(!proxy)proxy=new GameObject("KAD radar direction").transform;
            proxy.position=axis.position;
            proxy.forward=axis.up;
            Vector3 direction=(point-axis.position).normalized;
            Aim(turn,direction);
            sentYaw=motor.targetAngle;
            commanded=true;
            if(tilt){Aim(tilt,direction);sentPitch=hinge.targetAngle;}
        }
        internal void Release()
        {
            if(proxy)UnityEngine.Object.Destroy(proxy.gameObject);
            // Stop only commands still owned by this acquisition.
            if(!commanded)return;
            if(motor && !motor.servoIsLocked && motor.servoIsMotorized && Free(turn) && motor.targetAngle==sentYaw)motor.targetAngle=motor.currentAngle;
            if(hinge && !hinge.servoIsLocked && hinge.servoIsMotorized && Free(tilt) && hinge.targetAngle==sentPitch)hinge.targetAngle=hinge.currentAngle;
        }
    }
}

namespace KAD.RadarLink
{
    [KSPAddon(KSPAddon.Startup.Flight, false)]
    public sealed class Plugin : MonoBehaviour
    {
        const string Tag="[KADRadarLink] ";
        KADRadarLink link;
        ServoDrive drive;
        static FieldInfo external;
        static Plugin active;
        static bool installed;
        static MethodInfo original;
        static FieldInfo contacts;
        static Func<VesselRadarData,RadarDisplayData,bool,bool> vanilla;
        ModuleRadar radar;
        VesselRadarData data;
        Transform yaw, axis;
        Vessel target;
        float deadline, nextTry;
        bool pending;

        public void Start()
        {
            active=this; DualSweep.Install();
            if(installed)return;
            try
            {
                Type t=typeof(VesselRadarData);
                original=AccessTools.DeclaredMethod(t,"TryLockTarget",new[]{typeof(RadarDisplayData),typeof(bool)});
                external=AccessTools.Field(t,"externalRadars");
                contacts=AccessTools.Field(t,"displayedTargets");
                if(contacts==null || contacts.FieldType!=typeof(List<RadarDisplayData>))throw new MissingFieldException("displayedTargets");
                vanilla=(Func<VesselRadarData,RadarDisplayData,bool,bool>)Delegate.CreateDelegate(
                    typeof(Func<VesselRadarData,RadarDisplayData,bool,bool>),original);
                new Harmony("KAD.RadarLink").Patch(AccessTools.DeclaredMethod(t,"DrawDisplayedContacts"),
                    transpiler:new HarmonyMethod(typeof(Plugin),"ReplaceClick"));
                installed=true;
                Debug.Log(Tag+"Configurable manual handoff ready");
            }
            catch(Exception e){Debug.LogError(Tag+e);}
        }
        void OnDestroy(){if(active==this){Stop(null);active=null;}}

        // Replace only the radar window click. Guard mode and keyboard calls stay untouched.
        static IEnumerable<CodeInstruction> ReplaceClick(IEnumerable<CodeInstruction> instructions)
        {
            int count=0;
            foreach(var op in instructions)
            {
                if(op.Calls(original))
                {
                    op.opcode=OpCodes.Call;
                    op.operand=AccessTools.Method(typeof(Plugin),"OnClick");
                    count++;
                }
                yield return op;
            }
            if(count!=1)throw new InvalidOperationException("Unexpected radar click site count "+count);
        }
        public static bool OnClick(VesselRadarData owner,RadarDisplayData contact,bool priority)
        {
            if(active && active.pending && active.data==owner && active.target==contact.vessel)
            {
                active.Stop("Cancelled");
                return false;
            }
            if(active && active.pending)active.Stop(null);
            bool ok=vanilla(owner,contact,priority);
            if(!ok && active && !contact.locked && contact.vessel)
            {
                try{active.Begin(owner,contact);}
                catch(Exception e){active.Stop(null);Debug.LogError(Tag+e);}
            }
            return ok;
        }
        static bool Ready(ModuleRadar r,VesselRadarData owner)
        {
            return r && r.vessel==FlightGlobals.ActiveVessel && r.vesselRadarData==owner &&
                r.radarEnabled && r.canLock && !r.locked && r.part && r.isActiveAndEnabled;
        }
        internal static bool FollowPoint(ModuleRadar r,out Vector3 point)
        {
            point=new Vector3();
            if(!r || !r.radarEnabled || !r.isActiveAndEnabled || !r.canLock || !r.locked ||
               r.currentLocks!=1 || !r.vessel || r.vessel!=FlightGlobals.ActiveVessel || r.vessel.packed)return false;
            var target=r.lockedTarget;
            if(!target.exists || !target.vessel || target.vessel.packed || target.vessel==r.vessel)return false;
            point=target.predictedPosition;
            return point.sqrMagnitude<float.PositiveInfinity;
        }
        internal static float Bearing(Transform pivot,Transform sensor,Vector3 point)
        {
            Vector3 up=pivot.up;
            Vector3 a=Vector3.ProjectOnPlane(sensor.up,up);
            Vector3 b=Vector3.ProjectOnPlane(point-pivot.position,up);
            if(a.sqrMagnitude<0.0001f || b.sqrMagnitude<0.0001f)return float.NaN;
            return Mathf.Atan2(Vector3.Dot(up,Vector3.Cross(a,b)),Vector3.Dot(a,b))*Mathf.Rad2Deg;
        }
        static bool SourceAllowed(bool linkedEnabled,ModuleRadar receiver,VesselRadarData owner,ModuleRadar source)
        {
            if(!source || !source.vessel)return false;
            if(source.vessel==receiver.vessel)return true;
            if(!linkedEnabled || external==null || !source.radarEnabled || source.vessel.packed)return false;
            var linked=external.GetValue(owner) as List<ModuleRadar>;
            return linked!=null && linked.Contains(source);
        }
        void Begin(VesselRadarData owner,RadarDisplayData c)
        {
            Vessel ship=FlightGlobals.ActiveVessel;
            if(!ship || ship.packed || !c.detectedByRadar)return;
            float best=181f;
            Vector3 point=c.targetData.predictedPosition;
            foreach(var candidate in ship.FindPartModulesImplementing<KADRadarLink>())
            {
                if(!candidate || !candidate.isActiveAndEnabled)continue;
                var r=candidate.radar;
                if(!Ready(r,owner) || !SourceAllowed(candidate.allowLinkedContacts,r,owner,c.detectedByRadar))continue;
                var pivot=candidate.pivot;
                var sensor=candidate.sensor;
                if(!pivot || !sensor)continue;
                r.UpdateReferenceTransform();
                if(r.CheckFOV(point))continue;
                float angle=Mathf.Abs(Bearing(pivot,sensor,point));
                if(!(angle<best))continue;
                best=angle;link=candidate;radar=r;yaw=pivot;axis=sensor;
            }
            foreach(var r in ship.FindPartModulesImplementing<ModuleRadar>())
            {
                if(!Ready(r,owner))continue;
                var candidate=ServoDrive.Find(r);
                if(candidate==null || !SourceAllowed(candidate.settings.allowLinkedContacts,r,owner,c.detectedByRadar))continue;
                r.UpdateReferenceTransform();
                if(r.CheckFOV(point))continue;
                var pivot=candidate.turn.yawTransform;
                float angle=Mathf.Abs(Bearing(pivot,candidate.axis,point));
                if(!(angle<best))continue;
                best=angle;drive=candidate;link=null;radar=r;yaw=pivot;axis=candidate.axis;
            }
            if(best>180f)return;
            if(link)link.acquiring=true;
            if(drive!=null)drive.settings.acquiring=true;
            pending=true;data=owner;target=c.vessel;
            deadline=Time.time+(drive!=null?drive.settings.acquisitionTimeout:link.acquisitionTimeout);nextTry=0;
            Notify("Slewing");
        }
        void Notify(string text)
        {
            string name=radar ? radar.radarName : "Radar";
            string label;
            if(!KSP.Localization.Localizer.TryGetStringByTag("#KAD_RadarLink_"+text.Replace(" ",""),out label))label=text;
            Debug.Log(Tag+name+" / "+text);
            ScreenMessages.PostScreenMessage(name+" / "+label,2f,ScreenMessageStyle.UPPER_CENTER);
        }
        void Stop(string message)
        {
            if(drive!=null)
            {
                if(drive.settings)drive.settings.acquiring=false;
                drive.Release();drive=null;
            }
            if(link)link.acquiring=false;
            pending=false;
            if(message!=null)Notify(message);
            link=null;data=null;target=null;radar=null;yaw=null;axis=null;
        }
        void FixedUpdate()
        {
            if(!pending)return;
            try{Tick();}
            catch(Exception e){Stop(null);Debug.LogError(Tag+e);}
        }
        void Tick()
        {
            if((drive==null && (!link || !link.isActiveAndEnabled)) || !data || !target || target.packed || !yaw || !axis || !radar || !radar.vessel ||
               radar.vessel.packed || radar.vessel!=FlightGlobals.ActiveVessel){Stop(null);return;}
            if(Time.time>=deadline){Stop("Timeout");return;}
            var list=(List<RadarDisplayData>)contacts.GetValue(data);
            for(int i=0;i<list.Count;i++)
            {
                var c=list[i];
                if(c.vessel!=target)continue;
                if(c.locked){Stop("Locked");return;}
                if(!Ready(radar,data) || (drive!=null && !drive.Valid()) ||
                   !SourceAllowed(drive!=null?drive.settings.allowLinkedContacts:link.allowLinkedContacts,radar,data,c.detectedByRadar))
                {Stop("Cancelled");return;}
                var point=c.targetData.predictedPosition;
                float delta=Bearing(yaw,axis,point);
                if(float.IsNaN(delta)){Stop("Invalid bearing");return;}
                if(drive!=null)
                {
                    drive.Drive(point);
                    // A limited joint can still bring a contact inside the usable scan sector.
                    if(!drive.Settled(delta) || Time.time<nextTry)return;
                }
                else
                {
                    link.moved=true;
                    float step=link.rotationSpeed*Time.fixedDeltaTime;
                    yaw.Rotate(Vector3.up,Mathf.Clamp(delta,-step,step),Space.Self);
                    if(Mathf.Abs(delta)>1f || Time.time<nextTry)return;
                }
                nextTry=Time.time+.25f;
                radar.UpdateReferenceTransform();
                if(radar.CheckFOV(point) && (vanilla(data,c,true) || radar.locked))Stop("Locked");
                return;
            }
            Stop("Contact lost");
        }
    }
}



// Opt in on a part containing one omnidirectional search radar.
public sealed class KADDualRadar : PartModule
{
    [KSPField] public bool dualFace = true;
}

namespace KAD.RadarLink
{
    internal static class DualSweep
    {
        static bool installed;
        static MethodInfo scan;
        static readonly MethodInfo wrapper=AccessTools.Method(typeof(DualSweep),"ScanFaces");

        internal static void Install()
        {
            if(installed)return;
            try
            {
                var args=Array.ConvertAll(wrapper.GetParameters(),p=>p.ParameterType);
                scan=AccessTools.DeclaredMethod(typeof(RadarUtils),"RadarUpdateScanLock",args);
                if(scan==null || !scan.IsStatic || scan.ReturnType!=typeof(bool))
                    throw new MissingMethodException("RadarUpdateScanLock signature changed");
                var method=AccessTools.DeclaredMethod(typeof(ModuleRadar),"Scan",Type.EmptyTypes);
                new Harmony("KAD.RadarLink.DualSweep").Patch(method,
                    transpiler:new HarmonyMethod(typeof(DualSweep),"ReplaceScan"));
                installed=true;
                Debug.Log("[KADRadarLink] Dual-face search ready"); DualSweepDisplay.Install();
            }
            catch(Exception e){Debug.LogError("[KADRadarLink] Dual-face search unavailable: "+e);}
        }

        static IEnumerable<CodeInstruction> ReplaceScan(IEnumerable<CodeInstruction> input)
        {
            int count=0;
            foreach(var op in input)
            {
                if(op.Calls(scan))
                {
                    op.operand=wrapper;
                    count++;
                }
                yield return op;
            }
            if(count!=1)throw new InvalidOperationException("Unexpected search call count "+count);
        }

        // Keep the stock angle integrator, FX, EC cost and lock code untouched.
        internal static bool Enabled(ModuleRadar radar)
        {
            if(!radar || !radar.part || !radar.radarEnabled || !radar.canScan ||
               !radar.omnidirectional || radar.canLock)return false;
            var opt=radar.part.FindModuleImplementing<KADDualRadar>();
            return opt && opt.dualFace && opt.isActiveAndEnabled;
        }
        public static bool ScanFaces(BDArmory.Control.MissileFire manager,float az,float el,
            float width,float height,ModuleRadar radar,bool locking,
            ref BDArmory.Targeting.TargetSignatureData[] data,float persist)
        {
            bool front=RadarUtils.RadarUpdateScanLock(manager,az,el,width,height,radar,locking,ref data,persist);
            if(locking || width<=0 || width>=180f || !Enabled(radar))return front;
            // In search mode BDA reports contacts directly. Do not short-circuit on a front hit.
            float rear=((az+180f)%360f+360f)%360f;
            bool back=RadarUtils.RadarUpdateScanLock(manager,rear,el,width,height,radar,false,ref data,persist);
            return front || back;
        }
    }
}


namespace KAD.RadarLink
{
    internal static class DualSweepDisplay
    {
        static bool installed;
        internal static void Install()
        {
            if(installed)return;
            try
            {
                var window=AccessTools.DeclaredMethod(typeof(VesselRadarData),"WindowRadar",new[]{typeof(int)});
                new Harmony("KAD.RadarLink.DualDisplay").Patch(window,
                    transpiler:new HarmonyMethod(typeof(DualSweepDisplay),"RepeatSweep"));
                installed=true;
                Debug.Log("[KADRadarLink] Dual-face display ready");
            }
            catch(Exception e){Debug.LogError("[KADRadarLink] Dual-face display unavailable: "+e);}
        }

        // Match the compact radar slots in UpdateGUIData. Remote contacts and
        // non-scanning modules do not occupy slots. IRST uses a separate loop.
        public static bool ShowRear(VesselRadarData owner,List<ModuleRadar> radars,int slot)
        {
            if(radars==null || slot<0)return false;
            foreach(var r in radars)
            {
                if(!r || !r.gameObject || !r.canScan || r.vessel!=owner.vessel)continue;
                if(slot--!=0)continue;
                return DualSweep.Enabled(r);
            }
            return false;
        }

        // Repeat just the stock omni sweep body, including its matrix restore.
        // Keep the original angle array, GUI scale, pivot and FOV markers intact.
        static IEnumerable<CodeInstruction> RepeatSweep(IEnumerable<CodeInstruction> input,ILGenerator generator)
        {
            var code=new List<CodeInstruction>(input);
            Type type=typeof(VesselRadarData);
            var fill=AccessTools.Field(type,"guiFillScanR");
            var angles=AccessTools.Field(type,"radarCurrAngleArr");
            var sources=AccessTools.Field(type,"availableRadars");
            int end=-1,read=-1;
            int split=code.FindIndex(c=>c.LoadsField(fill));
            if(split>=0)
            {
                read=code.FindLastIndex(split,c=>c.LoadsField(angles));
                end=code.FindIndex(split,c=>c.Calls(AccessTools.PropertySetter(typeof(GUI),"matrix")));
            }
            if(read<1 || end<=split || end+1>=code.Count ||
               code[read-1].opcode!=OpCodes.Ldarg_0 || !code[read+1].IsLdloc() ||
               code[read+2].opcode!=OpCodes.Ldelem_R4 || sources==null ||
               !code.GetRange(read,split-read).Exists(c=>c.operand is MethodInfo && ((MethodInfo)c.operand).Name=="RotateAroundPivot"))
                throw new InvalidOperationException("Unrecognized BDA radar sweep layout");
            var again=generator.DefineLabel();
            var done=generator.DefineLabel();
            var rear=generator.DeclareLocal(typeof(bool));
            code[read+3].labels.Add(again);
            code[end+1].labels.Add(done);
            for(int i=0;i<code.Count;i++)
            {
                yield return code[i];
                if(i==read+2)
                {
                    yield return new CodeInstruction(OpCodes.Ldc_I4_0);
                    yield return new CodeInstruction(OpCodes.Stloc,rear);
                }
                if(i!=end)continue;
                yield return new CodeInstruction(OpCodes.Ldloc,rear);
                yield return new CodeInstruction(OpCodes.Brtrue,done);
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Ldfld,sources);
                yield return code[read+1].Clone();
                yield return new CodeInstruction(OpCodes.Call,AccessTools.Method(typeof(DualSweepDisplay),"ShowRear"));
                yield return new CodeInstruction(OpCodes.Brfalse,done);
                yield return new CodeInstruction(OpCodes.Ldc_I4_1);
                yield return new CodeInstruction(OpCodes.Stloc,rear);
                for(int k=read-1;k<=read+2;k++)yield return code[k].Clone();
                yield return new CodeInstruction(OpCodes.Ldc_R4,180f);
                yield return new CodeInstruction(OpCodes.Add);
                yield return new CodeInstruction(OpCodes.Br,again);
            }
        }
    }
}
