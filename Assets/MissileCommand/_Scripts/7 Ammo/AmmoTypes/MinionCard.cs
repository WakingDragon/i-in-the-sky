using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public class MinionCard : ISalvoAmmo
    {
        public Trajectory Route;
        public Vector3 Launchpos => Route.Start;
        public Vector3 Destination => Route.Target;
        public float Speed;
        public int PayloadCount; //always standard missiles
        public int SalvoCount;
        public List<MissileCard> Payload;
        public List<SalvoPlan> Salvos;

        //ISalvoAmmo
        public AmmoType Type { get; } = AmmoType.Minion;
        public ProjectileData Data { get; private set; }
        public void SetData(ProjectileData data) { Data = data; }
        public void SetLaunchpos(Vector3 pos) => Route.Start = pos;
        public ITarget Target { get; private set; }
        public bool RequiresITarget => false;
        public void SetITarget(ITarget target)
        {
            Target = target;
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
