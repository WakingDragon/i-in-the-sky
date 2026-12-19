using UnityEngine;

namespace BP.MissileCommand
{
    public interface ISalvoAmmo //can be put in a salvo
    {
        AmmoType Type { get; }
        bool RequiresITarget { get; }
        ProjectileData Data { get; }
        void SetITarget(ITarget target);
        void SetData(ProjectileData data);
    }
}
