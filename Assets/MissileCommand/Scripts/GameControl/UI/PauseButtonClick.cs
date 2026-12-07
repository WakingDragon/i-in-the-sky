using UnityEngine;

namespace BP.MissileCommand
{
    public class PauseButtonClick : MonoBehaviour
    {
        public void OnPauseClicked()
        {
            MissileCommandPlayer.RequestPause();
        }
    }
}
