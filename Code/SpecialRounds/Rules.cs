using System;
using System.Globalization;

namespace KAD.SpecialRounds
{
    [Flags]
    internal enum Payload { None=0, Smoke=1, Light=2, Flare=4, Chaff=8, Firework=16 }
    internal sealed class Rule
    {
        internal Payload effects;
        internal float deployTime;
        internal float size=40, duration=3;
        internal int count=100;
        internal static readonly string[] Shapes={"sphere","ring","willow","chrysanthemum","heart","star","doublering","spiral","saturn","palm"};
        internal string shape="random";
        internal byte[] color;
        static float Number(Func<string,string> get,Action<string> warn,string key,float min,float max,float fallback)
        {
            var text=get(key);
            if(text==null)return fallback;
            float n;
            if(float.TryParse(text,NumberStyles.Float,CultureInfo.InvariantCulture,out n)&&n>=min&&n<=max)return n;
            warn(key+" = "+text);return fallback;
        }
        internal static Rule Read(Func<string,string> value, Action<string> warn)
        {
            Rule r=new Rule();
            foreach(string key in new[]{"smoke","illumination","flare","chaff","countermeasure","firework"})
            {
                string raw=value(key);
                if(raw==null) continue;
                bool enabled;
                if(!bool.TryParse(raw.Trim(),out enabled)){warn(key+" = "+raw);continue;}
                if(!enabled) continue;
                switch(key)
                {
                    case "firework":r.effects|=Payload.Firework;break;
                    case "smoke":r.effects|=Payload.Smoke;break;
                    case "illumination":r.effects|=Payload.Light;break;
                    case "flare":r.effects|=Payload.Flare;break;
                    case "chaff":r.effects|=Payload.Chaff;break;
                    case "countermeasure":r.effects|=Payload.Chaff|Payload.Flare;break;
                }
            }
            if(r.effects==Payload.None) return null;
            string delay=value("deployTime");
            if(delay!=null && (!float.TryParse(delay,NumberStyles.Float,CultureInfo.InvariantCulture,out r.deployTime)
                || !(r.deployTime>=0 && r.deployTime< float.PositiveInfinity)))
            {warn("deployTime = "+delay);r.deployTime=0;}
            if((r.effects&Payload.Firework)!=0)
            {
                r.size=Number(value,warn,"fireworkSize",2,120,40);
                r.duration=Number(value,warn,"fireworkDuration",.5f,6,3);
                r.count=(int)Number(value,warn,"fireworkCount",8,240,100);
                r.shape=(value("fireworkShape")??"random").Trim().ToLowerInvariant();
                if(r.shape!="random" && Array.IndexOf(Shapes,r.shape)<0)
                {warn("fireworkShape");r.shape="random";}
                var raw=value("fireworkColor");
                if(raw!=null){
                    var fields=raw.Split(',');var c=new byte[]{0,0,0,255};
                    bool valid=fields.Length==3||fields.Length==4;
                    for(int i=0;valid&&i<fields.Length;i++)valid=byte.TryParse(fields[i],out c[i]);
                    if(valid)r.color=c;else warn("fireworkColor");
                }
            }
            return r;
        }
        internal float Delay(bool timed,float time)
        {
            if(deployTime>0) return deployTime;
            if(timed && time>0 && time<float.PositiveInfinity) return time;
            if((effects&Payload.Firework)!=0)return 2f;
            if((effects&Payload.Light)!=0) return 2f;
            if((effects&(Payload.Flare|Payload.Chaff))!=0) return 1f;
            return 0;
        }
    }
}
