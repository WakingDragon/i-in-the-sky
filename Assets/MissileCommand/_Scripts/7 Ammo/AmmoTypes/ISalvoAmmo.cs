using System.Security.Cryptography;
using UnityEngine;

namespace BP.MissileCommand
{
    public interface ISalvoAmmo : IProjectileCard //can be put in a salvo
    {
        AmmoType Type { get; }
        bool RequiresITarget { get; }
        void SetLaunchSphere(HitSphere sphere);
        void SetITarget(ITarget target);
        void SetData(ProjectileData data);
    }
}
