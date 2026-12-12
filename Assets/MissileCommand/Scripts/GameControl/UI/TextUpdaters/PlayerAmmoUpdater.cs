using UnityEngine;
using TMPro;

namespace BP.MissileCommand
{
    public class PlayerAmmoUpdater : MonoBehaviour, IUIComponent
    {
        [field: SerializeField]
        private TMP_Text ammotext;

        public void Initialise(UICanvas canvas)
        {
            GameStats.PlayerAmmo.OnRemainingAmmoUpdated += UpdateText;
        }

        private void UpdateText(int newAmmo)
        {
            ammotext.text = newAmmo.ToString();
        }
    }
}
