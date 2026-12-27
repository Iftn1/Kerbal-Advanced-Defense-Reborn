using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BDArmory.Radar;
using HarmonyLib;
using UnityEngine;
[assembly: AssemblyVersion("0.2.0.0")]

public sealed class KADRadarLink : PartModule
{
    [KSPField] public string yawTransformName="";
    [KSPField] public string radarTransformName="";
    [KSPField] public float rotationSpeed=30f;
    [KSPField] public float acquisitionTimeout=10f;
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
        if(!returnToStandby || !moved || acquiring || !radar || !pivot || radar.locked ||
           !radar.vessel || radar.vessel.packed)return;
        pivot.localRotation=Quaternion.RotateTowards(pivot.localRotation,home,rotationSpeed*Time.fixedDeltaTime);
        if(Quaternion.Angle(pivot.localRotation,home)<.01f){pivot.localRotation=home;moved=false;}
    }
}

namespace KAD.RadarLink
{
    [KSPAddon(KSPAddon.Startup.Flight, false)]
    public sealed class Plugin : MonoBehaviour
    {
        const string Tag="[KADRadarLink] ";
        KADRadarLink link;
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
            active=this;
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
        static float Bearing(Transform pivot,Transform sensor,Vector3 point)
        {
            Vector3 up=pivot.up;
            Vector3 a=Vector3.ProjectOnPlane(sensor.up,up);
            Vector3 b=Vector3.ProjectOnPlane(point-pivot.position,up);
            if(a.sqrMagnitude<0.0001f || b.sqrMagnitude<0.0001f)return float.NaN;
            return Mathf.Atan2(Vector3.Dot(up,Vector3.Cross(a,b)),Vector3.Dot(a,b))*Mathf.Rad2Deg;
        }
        static bool SourceAllowed(KADRadarLink mount,VesselRadarData owner,ModuleRadar source)
        {
            if(!source || !source.vessel)return false;
            if(source.vessel==mount.radar.vessel)return true;
            if(!mount.allowLinkedContacts || external==null || !source.radarEnabled || source.vessel.packed)return false;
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
                if(!Ready(r,owner) || !SourceAllowed(candidate,owner,c.detectedByRadar))continue;
                var pivot=candidate.pivot;
                var sensor=candidate.sensor;
                if(!pivot || !sensor)continue;
                r.UpdateReferenceTransform();
                if(r.CheckFOV(point))continue;
                float angle=Mathf.Abs(Bearing(pivot,sensor,point));
                if(!(angle<best))continue;
                best=angle;link=candidate;radar=r;yaw=pivot;axis=sensor;
            }
            if(best>180f)return;
            link.acquiring=true;pending=true;data=owner;target=c.vessel;
            deadline=Time.time+link.acquisitionTimeout;nextTry=0;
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
            if(!link || !link.isActiveAndEnabled || !data || !target || target.packed || !yaw || !axis || !radar || !radar.vessel ||
               radar.vessel.packed || radar.vessel!=FlightGlobals.ActiveVessel){Stop(null);return;}
            if(Time.time>=deadline){Stop("Timeout");return;}
            var list=(List<RadarDisplayData>)contacts.GetValue(data);
            for(int i=0;i<list.Count;i++)
            {
                var c=list[i];
                if(c.vessel!=target)continue;
                if(c.locked){Stop("Locked");return;}
                if(!Ready(radar,data) || !SourceAllowed(link,data,c.detectedByRadar))
                {Stop("Cancelled");return;}
                var point=c.targetData.predictedPosition;
                float delta=Bearing(yaw,axis,point);
                if(float.IsNaN(delta)){Stop("Invalid bearing");return;}
                link.moved=true;
                float step=link.rotationSpeed*Time.fixedDeltaTime;
                yaw.Rotate(Vector3.up,Mathf.Clamp(delta,-step,step),Space.Self);
                if(Mathf.Abs(delta)>1f || Time.time<nextTry)return;
                nextTry=Time.time+.25f;
                radar.UpdateReferenceTransform();
                if(radar.CheckFOV(point) && (vanilla(data,c,true) || radar.locked))Stop("Locked");
                return;
            }
            Stop("Contact lost");
        }
    }
}
