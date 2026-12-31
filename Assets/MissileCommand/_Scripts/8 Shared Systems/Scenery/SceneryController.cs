using UnityEngine;

namespace BP.MissileCommand
{
    public class SceneryController : MonoBehaviour
    {
        [SerializeField] private FogController fog;
        public void Initialise()
        {
            fog.Initialise();
        }

        public void NewGamePrep()
        {
            fog.UpdateFromProgress01(0f);
        }

        public void EndGameBreakdown()
        {
            fog.UpdateFromProgress01(0f);
        }
    }
}

