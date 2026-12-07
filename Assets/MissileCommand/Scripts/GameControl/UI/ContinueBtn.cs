using UnityEngine;
using TMPro;

namespace BP.MissileCommand
{
    public class ContinueBtn : MonoBehaviour, IUIComponent
    {
        public void Initialise(UICanvas canvas)
        {
            canvas.OnChangeVisibility += OnChangeVisibility;
        }

        public void ContinueBtnClicked()
        {
            MissileCommandPlayer.RequestContinue();
        }

        private void OnChangeVisibility(bool isVisible)
        {
            gameObject.SetActive(GM.GameInProgress);
        }
    }
}
