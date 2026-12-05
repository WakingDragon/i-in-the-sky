using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public struct Dmg
    {
        public DmgType Type;
        public float Amount;

        public override string ToString()
        {
            return "Dmg: " + Type + "=" + Amount;
        }
    }
}
