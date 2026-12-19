using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class AoECard
    {
        public Vector3 Launchpos;
        public Dmg Damage;
                

        public override string ToString()
        {
            return "AOE";
        }
    }
}
