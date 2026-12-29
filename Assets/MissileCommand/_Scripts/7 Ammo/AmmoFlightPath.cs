using UnityEngine;

namespace BP.MissileCommand
{
    public struct AmmoFlightPath
    {
        public HitSphere Start;
        public HitSphere Target;
        public float Distance;

        public override string ToString()
        {
            return "[AmmoFlightPath/start:" + Start.Position +
                ",target:" + Target.Position +
                ",dist:" + Distance +
                "]";
        }

    }
}
