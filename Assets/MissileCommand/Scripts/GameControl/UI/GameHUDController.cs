using UnityEngine;

namespace BP.MissileCommand
{

    public class GameHUDController : MonoBehaviour, IUIComponent
    {
        [SerializeField]
        private PointAndShoot reticule;

        public void Initialise(UICanvas canvas)
        {
            App.Game.OnLevelStateChanged += OnLevelStateChanged;
        }

        private void OnLevelStateChanged(LevelState levelState)
        {
            //Debug.Log($"received level state change:{levelState}");
            if(levelState == LevelState.Playing)
            {
                reticule.gameObject.SetActive(true);
            }
            else
            {
                reticule.gameObject.SetActive(false);
            }
            
        }
    }
}
