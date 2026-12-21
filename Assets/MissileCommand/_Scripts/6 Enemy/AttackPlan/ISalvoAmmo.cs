using System.Security.Cryptography;
using UnityEngine;

namespace BP.MissileCommand
{
    public interface ISalvoAmmo //can be put in a salvo
    {
        AmmoType Type { get; }
        Vector3 Launchpos { get; }
        bool RequiresITarget { get; }
        ProjectileData Data { get; }
        void SetLaunchpos(Vector3 pos);
        void SetITarget(ITarget target);
        void SetData(ProjectileData data);
    }
}
