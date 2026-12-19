using UnityEngine;

namespace BP.MissileCommand
{
    public class MissileCard : ISalvoAmmo
    {
        public Vector3 Launchpos;
        public float Speed;

        //ISalvoAmmo
        public AmmoType Type { get; } = AmmoType.Missile;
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
            //return "MISSILE ///speed:" + Speed +
            //    ",launchpos:" + Launchpos;
            return $"MISSILE";
        }
    }
}
