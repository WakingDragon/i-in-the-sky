using UnityEngine;

namespace BP.MissileCommand
{
    public abstract class UpgradeData : ScriptableObject
    {
        [field:SerializeField]
        public string Name { get; protected set; }

        [field: SerializeField]
        public string Description { get; protected set; }

        [field: SerializeField]
        public Texture Icon { get; protected set; }

        [field: SerializeField]
        public float BaseRegenPerSec { get; protected set; }

        [field: Header("Bonuses")]
        [field: SerializeField]
        public bool HasBonus { get; protected set; } = false; 

        [field: SerializeField]
        public string BonusDescription { get; protected set; } //optional

        [field: Header("Organisational stuff")]
        [field: SerializeField]
        public bool IsStackable { get; protected set; } = true; //i.e. can be used more than once

        [field: SerializeField]
        public int MinimumWave { get; protected set; } = 0;//i.e. cannot be used before this wave

    }
}
