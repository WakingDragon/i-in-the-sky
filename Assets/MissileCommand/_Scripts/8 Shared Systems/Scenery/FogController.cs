using UnityEngine;

namespace BP.MissileCommand
{
    public class FogController : MonoBehaviour
    {
        [SerializeField] private Color atmosCol;
        [SerializeField] private Material atmosMat;

        public void Initialise()
        {
            atmosMat.color = CompileColour(0f);
            GameStats.Regen.OnRegenProgressChanged += UpdateFromProgress01;
        }

        private void OnDestroy()
        {
            if(GameStats.Regen != null) 
                GameStats.Regen.OnRegenProgressChanged -= UpdateFromProgress01;
        }

        public void UpdateFromProgress01(float progress01)
        {
            //unity col values are 01 too, so...
            atmosMat.color = CompileColour(progress01);
        }

        private Color CompileColour(float alpha)
        {
            return new Color(atmosCol.r, atmosCol.g, atmosCol.b, alpha);
        }
    }
}
