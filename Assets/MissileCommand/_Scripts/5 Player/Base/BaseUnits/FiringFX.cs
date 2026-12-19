using BP.Core.Foundation.Audio;
using UnityEngine;

namespace BP.MissileCommand
{
    public class FiringFX : MonoBehaviour
    {
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private AudioKey muzzleBang;
        [SerializeField] private Transform launchpoint;
        [SerializeField] private ScreenShakeSettings screenShake;

        private void Awake()
        {
            IFireNotifier notifier = GetComponent<IFireNotifier>();
            if (notifier != null) notifier.OnFire += PlayFireFX;
        }

        private void PlayFireFX()
        {
            muzzleFlash.Emit(30);
            muzzleBang.Play(launchpoint.position);

            GlobalFX.Shake(screenShake);
        }
    }
}
