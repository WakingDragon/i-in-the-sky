using UnityEngine;

namespace BP.MissileCommand
{
    

    [CreateAssetMenu(
        fileName = "BaseUpgradeData", 
        menuName = "BP/MissileCommand/Base Upgrade Data")]
    public class BaseUpgradeData : UpgradeData
    {
        [field: Header("base upgrade fields")]
        [field: SerializeField]
        public BaseUpgradeType UpgradeType { get; private set; }

    }
}
