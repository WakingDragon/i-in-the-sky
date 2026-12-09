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
            PlayerInputRouter.RequestContinue();
        }

        private void OnChangeVisibility(bool isVisible)
        {
            if(isVisible && !App.GameInProgress)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(App.GameInProgress);
            }
            
        }
    }
}
