using UnityEngine;

namespace BP.MissileCommand
{
    

    [CreateAssetMenu(
        fileName = "New EcoData", 
        menuName = "BP/MissileCommand/Eco Item Data")]
    public class EcodData : UpgradeData
    {
        [field: Header("eco item fields")]
        [field: SerializeField]
        public GameObject EcoPrefab { get; private set; }

        [field:Header("Bonus regen")]
        [field: SerializeField]
        public float BonusRegenPerSec { get; private set; } = 0.2f;

        [field: SerializeField]
        public EcoItemBonusCondition BonusCondition { get; private set; }


    }
}
