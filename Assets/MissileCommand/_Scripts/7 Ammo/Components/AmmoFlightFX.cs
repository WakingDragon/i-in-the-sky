using BP.Core.Foundation.Audio;
using UnityEngine;

namespace BP.MissileCommand
{
    public class AmmoFlightFX : MonoBehaviour
    {
        [SerializeField] private AudioKey movementSFX;
        private IAmmoStateNotifier stateNotifier;
        private IAudioInstance sfxInstance;

        private void Awake()
        {
            stateNotifier = GetComponent<IAmmoStateNotifier>();
            stateNotifier.OnEnterAmmoState += OnChangeState;
        }

        private void OnChangeState(ProjectileState state)
        {
            if(state == ProjectileState.Launched)
            {
                sfxInstance = movementSFX.Play(transform);
                return;
            }

            if (state != ProjectileState.Launched && sfxInstance != null)
            {
                sfxInstance.Repack();
                sfxInstance = null;
                return;
            }
        }
    }
}
