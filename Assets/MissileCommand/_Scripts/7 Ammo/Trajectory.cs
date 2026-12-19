using UnityEngine;

namespace BP.MissileCommand
{
    public struct Trajectory
    {
        public Vector3 Start;
        public Vector3 Target;
        public float Distance;

        public override string ToString()
        {
            return "[trajectory/start:" + Start +
                ",target:" + Target +
                ",dist:" + Distance +
                "]";
        }

    }
}
