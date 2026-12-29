using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public class MinionCard : ISalvoAmmo
    {
        
        public HitSphere LaunchSphere { get; private set; }
        public HitSphere TargetSphere { get; private set; }
        public float Speed { get; set; }
        public int PayloadCount; //always standard missiles
        public int SalvoCount;
        public List<MissileCard> Payload;
        public List<SalvoPlan> Salvos;
        public void SetFlightPath(AmmoFlightPath path)
        {
            LaunchSphere = path.Start;
            TargetSphere = path.Target;
        }

        //ISalvoAmmo
        public AmmoType Type { get; } = AmmoType.Minion;
        public ProjectileData Data { get; private set; }
        public void SetData(ProjectileData data) { Data = data; }
        //public void SetLaunchpos(Vector3 pos) => Route.Start = pos;
        

        public ITarget Target { get; private set; }
        public bool RequiresITarget => false;

        public void SetITarget(ITarget target)
        {
            Target = target;
        }

        public void SetLaunchSphere(HitSphere sphere)
        {
            LaunchSphere = sphere;
        }


        public override string ToString()
        {
            //return "MINION ///speed:" + Speed +
            //    ", SalvoCount:" + SalvoCount +
            //    ",list.count:" + Payload.Count +
            //    ",route:" + Route.ToString();
            return $"MINION";
        }

        
    }
}
