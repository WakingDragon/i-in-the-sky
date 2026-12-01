using UnityEngine;

namespace BP.Core.Modules.FXPlayer
{
    /// <summary>
    /// Master player of fx of all types
    /// This does the work whilst FX does the routing
    /// FX throws a warning if this does not exist in the scene
    /// </summary>
    public class FXPlayer : MonoBehaviour
    {
        private void Awake()
        {
            FX.RegisterFXPlayer(this);
        }
    }
}
