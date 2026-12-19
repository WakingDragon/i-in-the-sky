using UnityEngine;

namespace BP.MissileCommand
{
    public interface IBaseSnapshotConsumer
    {
        void SetBaseUnitSnapshot(BaseUnitSnapshot snapshot);
    }
}
