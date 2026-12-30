using UnityEngine;
using Random=System.Random;

namespace KAD.SpecialRounds
{
    // Local particles stay together across floating-origin shifts.
    public sealed class FireworkBurst : MonoBehaviour
    {
        static readonly Random rng=new Random();
        static int live;
        CelestialBody body;
        double lat,lon,alt;
        ParticleSystem ps;
        ParticleSystem.Particle[] particles;
        Vector3[] rays;
        Vector3 up;
        Color tint;
        Material mat;
        Texture2D sprite;
        Light flash;
        float age,life,radius;
        int trail;
        bool willow;
        static float Rand(){return (float)rng.NextDouble();}
        internal static void Launch(Vector3 pos,CelestialBody planet,Vector3 vertical,Rule r)
        {
            if(live>=12)return;
            var obj=new GameObject("KAD Firework");
            var burst=obj.AddComponent<FireworkBurst>();live++;
            try {burst.Init(pos,planet,vertical,r);}
            catch {Destroy(obj);throw;}
        }
        void Init(Vector3 pos,CelestialBody planet,Vector3 vertical,Rule r)
        {
            transform.position=pos;body=planet;up=vertical;
            lat=body.GetLatitude(pos);lon=body.GetLongitude(pos);alt=body.GetAltitude(pos);
            life=r.duration;radius=r.size;
            string shape=r.shape=="random"?Rule.Shapes[rng.Next(Rule.Shapes.Length)]:r.shape;
            willow=shape=="willow" || shape=="palm";
            tint=r.color==null?Color.HSVToRGB(Rand(),.78f,1):(Color)new Color32(r.color[0],r.color[1],r.color[2],r.color[3]);
            trail=willow?16:8;
            rays=new Vector3[r.count];particles=new ParticleSystem.Particle[r.count*trail];
            Vector3 side=Vector3.Cross(up,Mathf.Abs(up.y)<.9f?Vector3.up:Vector3.right).normalized;
            side=Quaternion.AngleAxis(360*Rand(),up)*side;
            // Tilt planar patterns so that they are visible from near the launch site.
            Vector3 forward=Vector3.Cross(up,side);
            Vector3 top=(.64f*up+.77f*forward).normalized;
            for(int i=0;i<r.count;i++)
            {
                float a=i*2*Mathf.PI/r.count;
                float h=Rand()*2-1,theta=Rand()*2*Mathf.PI,w=Mathf.Sqrt(1-h*h);
                var dir=new Vector3(w*Mathf.Cos(theta),h,w*Mathf.Sin(theta));
                Vector3 circle=top*Mathf.Cos(a)+side*Mathf.Sin(a);
                float jitter=.005f;
                switch(shape)
                {
                    case "heart":
                        float x=Mathf.Sin(a);
                        float y=13*Mathf.Cos(a)-5*Mathf.Cos(2*a)-2*Mathf.Cos(3*a)-Mathf.Cos(4*a);
                        dir=side*(x*x*x)+top*((y+2)/16);
                        break;
                    case "star":
                        float u=10f*i/r.count;
                        int j=(int)u;
                        dir=Vector3.Lerp(Point(j,top,side),Point(j+1,top,side),u-j);
                        break;
                    case "ring":dir=circle;break;
                    case "doublering":dir=circle*(i%2==0?1f:.57f);break;
                    case "spiral":
                        float angle=2*a;
                        dir=(top*Mathf.Cos(angle)+side*Mathf.Sin(angle))*(.11f+.89f*i/r.count);
                        break;
                    case "saturn":
                        dir=i%2==0?dir*.48f:side*Mathf.Sin(a)+(.27f*up+.96f*forward)*Mathf.Cos(a);
                        break;
                    case "palm":
                        float branch=i%8*Mathf.PI/4;
                        float length=.28f+.72f*i/r.count;
                        dir=(side*Mathf.Cos(branch)+forward*Mathf.Sin(branch))*(length*.84f)
                            +up*(1.6f*length-1.05f*length*length);
                        jitter=.035f;break;
                    case "chrysanthemum":if(i%3==0)dir*=.52f;break;
                    default:jitter=.04f;break;
                }
                rays[i]=dir*(1+jitter*(2*Rand()-1));
            }
            ps=gameObject.AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.loop=false;main.playOnAwake=false;main.maxParticles=particles.Length;
            main.simulationSpace=ParticleSystemSimulationSpace.Local;
            var emission=ps.emission;emission.enabled=false;
            Shader shader=Shader.Find("Legacy Shaders/Particles/Additive")??Shader.Find("Particles/Additive")??Shader.Find("Sprites/Default");
            if(!shader)throw new System.InvalidOperationException("No particle shader");
            mat=new Material(shader);
            sprite=new Texture2D(32,32,TextureFormat.RGBA32,false);
            for(int x=0;x<32;x++)for(int y=0;y<32;y++){
                float f=Mathf.Clamp01(1-new Vector2(x-15.5f,y-15.5f).magnitude/16);
                sprite.SetPixel(x,y,new Color(1,1,1,f*f));
            }
            sprite.Apply(false,true);mat.mainTexture=sprite;
            if(mat.HasProperty("_TintColor"))mat.SetColor("_TintColor",Color.white);
            GetComponent<ParticleSystemRenderer>().sharedMaterial=mat;
            ps.Play();ps.Pause();
            flash=gameObject.AddComponent<Light>();flash.range=90;flash.color=tint;flash.intensity=6;
            var sound=GameDatabase.Instance.GetAudioClip("BDArmory/Sounds/subExplode");
            if(sound){
                var src=gameObject.AddComponent<AudioSource>();src.spatialBlend=1;src.minDistance=45;
                src.maxDistance=950;src.dopplerLevel=0;src.pitch=.95f+Rand()*.3f;
                src.PlayOneShot(sound,.55f*GameSettings.SHIP_VOLUME);
            }
            Draw();
        }
        static Vector3 Point(int index,Vector3 top,Vector3 side)
        {
            float angle=index*Mathf.PI/5;
            return (top*Mathf.Cos(angle)+side*Mathf.Sin(angle))*(index%2==0?1f:.4f);
        }
        void FixedUpdate()
        {
            age+=Time.fixedDeltaTime;
            if(!body||age>=life){Destroy(gameObject);return;}
            transform.position=body.GetWorldSurfacePosition(lat,lon,alt);
            flash.intensity=6*Mathf.Clamp01(1-age/.28f);
            Draw();
        }
        void Draw()
        {
            float fade=Mathf.Clamp01((1-age/life)*2);
            for(int j=0;j<trail;j++){
                float t=age-j*(willow?.037f:.019f);
                if(t<0)break;
                float d=radius*(1-Mathf.Exp(-3*t/life));
                Vector3 fall=up*((willow?5:2.2f)*t*t);
                float k=1f-(float)j/trail;
                Color c=Color.Lerp(tint,Color.white,j==0?.42f:0);c.a=tint.a*k*fade;
                for(int i=0;i<rays.Length;i++){
                    int n=j*rays.Length+i;
                    particles[n].position=rays[i]*d-fall;
                    particles[n].startColor=c;particles[n].startSize=(j==0?2.8f:1.65f)*k*fade;
                    particles[n].startLifetime=particles[n].remainingLifetime=10;
                }
            }
            ps.SetParticles(particles,particles.Length);
        }
        void OnDestroy(){live--;if(mat)Destroy(mat);if(sprite)Destroy(sprite);}
    }
}

