using UnityEngine;

namespace BP.MissileCommand
{
    public class PauseController
    {
        public bool IsPaused { get; private set; } = true;

        public void TrySetPause(bool isPaused)
        {
            if (isPaused == IsPaused) return;
            if(isPaused)
            {
                Unpause();
            }
            else
            {
                Pause();
            }
        }

        public void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
        }

        public void Unpause()
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }
}
