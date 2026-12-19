using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public struct HitSphere
    {
        public Vector3 Position;
        public float HitRadius;

        public HitSphere(Vector3 pos, float r)
        {
            Position = pos;
            HitRadius = r;
        }
    }
}
