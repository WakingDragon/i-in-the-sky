using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using UnityEngine;

namespace BP.MissileCommand
{
    public class MissileCommandGM : MonoBehaviour
    {
        private void Start()
        {
            MouseInput.Initialise();
            Pooler.InitialisePool();

            MouseInput.SetInputMode(MouseInputMode.Gameplay);
        }
    }
}
