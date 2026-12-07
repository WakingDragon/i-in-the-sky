using UnityEngine;

namespace BP.MissileCommand
{
    public interface IDetonator
    {
        void Detonate(Dmg dmg, Vector3 pos, ITarget victim = null);
    }
}
