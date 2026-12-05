using UnityEngine;

namespace BP.MissileCommand
{
    public interface IDetonator
    {
        void Detonate(Vector3 pos, ITarget victim = null);
    }
}
