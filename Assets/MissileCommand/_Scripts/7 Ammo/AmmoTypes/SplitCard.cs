using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public class SplitCard : ISalvoAmmo
    {
        public Vector3 Launchpos;
        public float DeployAltitude = 0f;
        public float Speed;
        public int PayloadCount; //always standard missiles
        public List<MissileCard> Payload;

        //ISalvoAmmo
        public AmmoType Type { get; } = AmmoType.SplitMissile;
        public ProjectileData Data { get; private set; }
        public void SetData(ProjectileData data) { Data = data; }
        public ITarget Target { get; private set; }
        public bool RequiresITarget => true;
        public void SetITarget(ITarget target)
        {
            Target = target;
        }

        public override string ToString()
        {
            //return "SPLIT ///deployAlt:" + DeployAltitude +
            //    ",speed:" + Speed +
            //    ",payload.count:" + Payload.Count +
            //    ",launchpos:" + Launchpos;
            return $"SPLIT ({Payload.Count})";
        }
    }
}
