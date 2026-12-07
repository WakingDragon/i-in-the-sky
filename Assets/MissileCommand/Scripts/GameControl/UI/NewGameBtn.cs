using UnityEngine;
using TMPro;

namespace BP.MissileCommand
{
    public class NewGameBtn : MonoBehaviour
    {
        public void NewGameClicked()
        {
            MissileCommandPlayer.RequestNewGame();
        }
    }
}
