using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public interface ISalvoCardConsumer 
    {
        void InjectAmmoCard(ISalvoAmmo card);
    }
}
