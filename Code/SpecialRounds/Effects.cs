using System;
using UnityEngine;
using BDArmory.CounterMeasure;
using Pool=BDArmory.Utils.ObjectPool;

namespace KAD.SpecialRounds
{
    internal static class Effects
    {
        static float nextError;
        static Pool Create<T>(string path) where T:Component
        {
            GameObject template=GameDatabase.Instance.GetModel("BDArmory/Models/"+path);
            if(!template)throw new InvalidOperationException("Missing "+path);
            template.SetActive(false);
            if(!template.GetComponent<T>())template.AddComponent<T>();
            return Pool.CreateObjectPool(template,10,true,true,0f,false);
        }
        static void Report(Exception e)
        {
            if(Time.realtimeSinceStartup<nextError)return;
            nextError=Time.realtimeSinceStartup+5;
            Debug.LogError(Plugin.Tag+e);
        }
        internal static void Spawn(Payload mask,Vector3 position,Vessel source,bool ground,Rule rule)
        {
            try
            {
                var body=FlightGlobals.currentMainBody;
                if(!body)return;
                Vector3 up=(position-(Vector3)body.position).normalized;
                if(!ground && (mask&Payload.Firework)!=0)try{FireworkBurst.Launch(position,body,up,rule);}catch(Exception ex){Report(ex);}
                if(ground) position+=up*2.5f;
                if((mask&Payload.Smoke)!=0)try{Smoke(position,body);}catch(Exception ex){Report(ex);}
                if((mask&Payload.Light)!=0)try{Star.Launch(position,body,ground);}catch(Exception ex){Report(ex);}
                if((mask&Payload.Flare)!=0)try{Flare(position,source,up);}catch(Exception ex){Report(ex);}
                if((mask&Payload.Chaff)!=0)try{Chaff(position,up);}catch(Exception ex){Report(ex);}
            }
            catch(Exception ex){Report(ex);}
        }
        static void Smoke(Vector3 pos,CelestialBody body)
        {
            if(!CMDropper.smokePool)CMDropper.smokePool=Create<CMSmoke>("CMSmoke/cmSmokeModel");
            var obj=CMDropper.smokePool.GetPooledObject();
            obj.transform.position=pos;
            var cm=obj.GetComponent<CMSmoke>();
            cm.velocity=Vector3.zero;
            var anchor=obj.GetComponent<SmokeAnchor>();
            if(!anchor)anchor=obj.AddComponent<SmokeAnchor>();
            anchor.Init(cm,body,pos);
            obj.SetActive(true);
            foreach(var pe in obj.GetComponentsInChildren<KSPParticleEmitter>())
            {
                EffectBehaviour.AddParticleEmitter(pe);
                pe.Emit();
            }
        }
        static void Flare(Vector3 pos,Vessel source,Vector3 up)
        {
            if(!CMDropper.flarePool)CMDropper.flarePool=Create<CMFlare>("CMFlare/model");
            var obj=CMDropper.flarePool.GetPooledObject();
            obj.transform.position=pos;
            var cm=obj.GetComponent<CMFlare>();
            cm.velocity=up*6;
            if(source && source.loaded && source.parts.Count>0)cm.SetThermal(source);
            else {cm.thermal=1000;cm.thermalSig=Tuple.Create(1000f,(Part)null);}
            obj.SetActive(true);
        }
        static void Chaff(Vector3 pos,Vector3 up)
        {
            if(!CMDropper.chaffPool)CMDropper.chaffPool=Create<CMChaff>("CMChaff/model");
            CMDropper.chaffPool.GetPooledObject().GetComponent<CMChaff>().Emit(pos,up*5);
            // BDA attaches radar countermeasures to vessels, not to a point in space.
            foreach(var v in FlightGlobals.VesselsLoaded)
            {
                if(!v || !v.loaded || ((Vector3)v.CoM-pos).sqrMagnitude>100f*100f)continue;
                var cm=v.GetComponent<VesselChaffInfo>();
                if(!cm)cm=v.gameObject.AddComponent<VesselChaffInfo>();
                cm.Chaff();
            }
        }
    }
    // Return control to native smoke when a normal dispenser reuses the object.
    public sealed class SmokeAnchor:MonoBehaviour
    {
        CMSmoke cm;CelestialBody body;Vector3d geo;
        internal void Init(CMSmoke c,CelestialBody b,Vector3 p)
        {cm=c;body=b;geo=new Vector3d(b.GetLatitude(p),b.GetLongitude(p),b.GetAltitude(p));enabled=true;}
        void OnDisable(){enabled=false;cm=null;body=null;}
        void FixedUpdate()
        {
            if(!body || !cm)return;
            cm.velocity=Vector3.zero;
            transform.position=body.GetWorldSurfacePosition(geo.x,geo.y,geo.z);
        }
    }
    public sealed class Star:MonoBehaviour
    {
        static int count;
        CelestialBody body;
        double lat,lon,alt,floor;
        float age;bool landed;
        Light lamp; Material glow;
        internal static void Launch(Vector3 p,CelestialBody b,bool ground)
        {
            if(count>=12)return;
            var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.name="KAD illumination";
            obj.GetComponent<Collider>().enabled=false;
            obj.transform.position=p;
            obj.transform.localScale=Vector3.one*.45f;
            var star=obj.AddComponent<Star>();++count;
            star.body=b;star.lat=b.GetLatitude(p);star.lon=b.GetLongitude(p);star.alt=b.GetAltitude(p);
            star.landed=ground;
            // The light descends vertically at fixed surface coordinates.
            star.floor=b.ocean?2:double.NegativeInfinity;
            if(!ground && b.pqsController!=null)
                star.floor=Math.Max(star.floor,b.pqsController.GetSurfaceHeight(b.GetRelSurfaceNVector(star.lat,star.lon))-b.Radius+2);
            var lamp=star.lamp=obj.AddComponent<Light>();
            lamp.type=LightType.Point;lamp.range=350;lamp.intensity=5;
            lamp.color=new Color(1f,.88f,.66f);lamp.shadows=LightShadows.None;
            lamp.renderMode=LightRenderMode.ForcePixel;
            var shader=Shader.Find("Unlit/Color");
            if(shader)
            {
                star.glow=new Material(shader);
                star.glow.color=new Color(4,3.6f,2.5f,1);
                obj.GetComponent<Renderer>().sharedMaterial=star.glow;
            }
        }
        void FixedUpdate()
        {
            age+=Time.fixedDeltaTime;
            if(!body||age>=30){Destroy(gameObject);return;}
            if(!landed)alt-=3*Time.fixedDeltaTime;
            if(!landed && alt<floor){alt=floor;landed=true;}
            transform.position=body.GetWorldSurfacePosition(lat,lon,alt);
            lamp.intensity=5*Mathf.Clamp01((30-age)/3);
        }
        void OnDestroy(){--count;if(glow)Destroy(glow);}
    }
}
