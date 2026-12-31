using UnityEngine;

namespace BP.MissileCommand
{
    public class FloraInstance : MonoBehaviour, IRegenerator, IPlaceableBaseStuff
    {
        public UpgradeData Data { get; set; }
        public Vector3 Position => transform.position;
        public bool IsRegenerating => true;

        public float RegenPerSec => CalculateRegen();

        private float CalculateRegen()
        {
            MSDebug.LogConsole($"TODO calculate flora regen with bonuses");
            return (Data != null) ? Data.BaseRegenPerSec : 0f;
        }

    }
}
