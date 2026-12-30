using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using BDArmory.Bullets;
using BDArmory.Utils;
using BDArmory.Weapons;
using KSP.Localization;
using Fuze=BDArmory.Bullets.PooledBullet.BulletFuzeTypes;
[assembly: AssemblyVersion("1.2.1.0")]

namespace KAD.SpecialRounds
{
    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    public sealed class Plugin : MonoBehaviour
    {
        const string Id="KAD.SpecialRounds";
        internal const string Tag="[KADSpecialRounds] ";
        static readonly Dictionary<string,Rule> rules=new Dictionary<string,Rule>(StringComparer.Ordinal);
        struct Shot { internal Rule rule; internal Payload effects; internal float delay; }
        static readonly Dictionary<PooledBullet,Shot> shots=new Dictionary<PooledBullet,Shot>();
        static bool installed;
        static Func<Part,bool> ignored;
        public void Start()
        {
            if(installed) return;
            // Keep the UI patch independent of the special projectile hooks.
            try
            {
                var names=new Harmony(Id+".AmmoNames");
                var parser=AccessTools.DeclaredMethod(typeof(ModuleWeapon),"ParseAmmoStats",Type.EmptyTypes);
                if(parser==null)throw new MissingMethodException("ModuleWeapon.ParseAmmoStats");
                names.Patch(parser,postfix:new HarmonyMethod(typeof(Plugin),"ShowDisplayName"));
                Debug.Log(Tag+"DisplayName enabled");
            }
            catch(Exception ex){Debug.LogError(Tag+"Ammo names unavailable: "+ex);}
            Harmony h=new Harmony(Id);
            try
            {
                rules.Clear();
                var seen=new HashSet<string>();
                foreach(var item in GameDatabase.Instance.GetConfigs("BULLET"))
                {
                    ConfigNode node=item.config;
                    string key=node.GetValue("name");
                    if(string.IsNullOrEmpty(key)||key=="def"||!seen.Add(key))continue;
                    Rule rule=Rule.Read(node.GetValue,delegate(string x){Debug.LogWarning(Tag+key+" invalid "+x);});
                    if(rule==null)continue;
                    rules.Add(key,rule);
                    Debug.Log(Tag+key+" -> "+rule.effects);
                }
                if(rules.Count>0)
                {
                    Type util=typeof(PooledBullet).Assembly.GetType("BDArmory.Utils.ProjectileUtils",true);
                    ignored=(Func<Part,bool>)Delegate.CreateDelegate(typeof(Func<Part,bool>),AccessTools.Method(util,"IsIgnoredPart",new[]{typeof(Part)}));
                    Hook(h,"OnEnable","Enable",false);
                    Hook(h,"OnDisable","Disable",false);
                    Hook(h,"BulletHitAnalysis","Impact",false);
                    Hook(h,"ProximityAirDetonation","Air",true);
                    Hook(h,"PostCollisions","Move",false);
                }
                installed=true;
                Debug.Log(Tag+"Ready. Special BULLET definitions: "+rules.Count);
            }
            catch(Exception ex){h.UnpatchAll(Id);rules.Clear();Debug.LogError(Tag+ex);}
        }
        static void ShowDisplayName(ModuleWeapon __instance,BulletInfo ___bulletInfo)
        {
            if(__instance.eWeaponType!=ModuleWeapon.WeaponTypes.Ballistic || ___bulletInfo==null)return;
            string label=___bulletInfo.DisplayName;
            if(string.IsNullOrWhiteSpace(label))return;
            if(label[0]=='#')
            {
                string translated;
                if(!Localizer.TryGetStringByTag(label,out translated) || string.IsNullOrWhiteSpace(translated))return;
                label=translated;
            }
            __instance.guiAmmoTypeString=label;
        }
        static void Hook(Harmony h,string method,string patch,bool after)
        {
            MethodInfo original=AccessTools.DeclaredMethod(typeof(PooledBullet),method);
            if(original==null)throw new MissingMethodException(method);
            var hook=new HarmonyMethod(typeof(Plugin),patch);
            h.Patch(original,after?null:hook,after?hook:null);
        }
        static void Enable(PooledBullet __instance)
        {
            var b=__instance;
            shots.Remove(b);
            Rule r;
            if(b.bullet==null||b.bullet.name==null||!rules.TryGetValue(b.bullet.name,out r))return;
            var timed=b.fuzeType==Fuze.Timed||b.fuzeType==Fuze.Flak;
            shots[b]=new Shot{rule=r,effects=r.effects,delay=r.Delay(timed,b.timeToDetonation)};
            // Only mutate this pooled shot. FireBullet resets these fields before reuse.
            b.nuclear=b.beehive=b.incendiary=b.EMP=false;
            b.HEType=PooledBullet.PooledBulletTypes.Slug;
            b.tntMass=0;
            b.hasDetonated=false;
            if(r.deployTime>0)b.fuzeType=Fuze.None;
        }
        static void Disable(PooledBullet __instance){shots.Remove(__instance);}
        static void Release(PooledBullet b, Shot shot,Vector3 pos,bool ground)
        {
            if(!shots.Remove(b))return;
            b.hasDetonated=true;
            Effects.Spawn(shot.effects,pos,b.sourceVessel,ground,shot.rule);
        }
        static bool Impact(PooledBullet __instance,BulletHit __0,ref bool __result)
        {
            Shot shot;var b=__instance;
            if(shots.Count==0||!shots.TryGetValue(b,out shot))return true;
            __result=false;
            if(__0==null||!__0.hit.collider)return false;
            Part part=__0.hit.collider.GetComponentInParent<Part>();
            if(part && (part==b.sourceWeapon || (b.sourceVessel && part.vessel==b.sourceVessel) || ignored(part)))return false;
            Release(b,shot,__0.hit.point,true);
            b.KillBullet();__result=true;return false;
        }
        // Native PreCollisions retires the now inert shot when the result is true.
        static void Air(PooledBullet __instance,bool __0,ref bool __result)
        {
            Shot shot;var b=__instance;
            if(!__0||shots.Count==0||!shots.TryGetValue(b,out shot))return;
            if(!__result && !(shot.delay>0 && b.timeAlive>=shot.delay))return;
            __result=true;Release(b,shot,b.currentPosition,false);
        }
        // Use BDA's integrator but replace the explosive water-impact branch.
        static bool Move(PooledBullet __instance)
        {
            Shot shot;var b=__instance;
            if(shots.Count==0||!shots.TryGetValue(b,out shot))return true;
            Vector3 before=b.currentPosition;
            b.MoveBullet(TimeWarp.fixedDeltaTime);
            if(FlightGlobals.currentMainBody.ocean)
            {
                double now=FlightGlobals.getAltitudeAtPos(b.currentPosition);
                if(now<=0)
                {
                    double prev=FlightGlobals.getAltitudeAtPos(before);
                    if(prev>0)
                    {
                        Release(b,shot,Vector3.Lerp(before,b.currentPosition,(float)(prev/(prev-now))),true);
                        b.KillBullet();
                    }
                }
            }
            return false;
        }
    }
}
