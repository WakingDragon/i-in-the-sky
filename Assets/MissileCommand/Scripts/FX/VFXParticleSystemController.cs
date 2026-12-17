using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// You can attach multiple particle systems in the same gameobject
    /// </summary>
    [RequireComponent(typeof(VFXInstance))]
    public class VFXParticleSystemController : MonoBehaviour, IVFXStateListener
    {
        [SerializeField] private ParticleSystem[] ps;

        public void Initialise()
        {
            //ToggleAllParticles(false);
        }

        public void Play()
        {
            ToggleAllParticles(true);
        }

        public void Repack()
        {
            ToggleAllParticles(false);
        }

        private void ToggleAllParticles(bool isActive)
        {
            foreach(var p in ps)
            {
                if (p == null) continue;

                if(isActive)
                {
                    if (!p.isPlaying) p.Play();
                }
                else
                {
                    if(!p.isStopped) p.Stop();
                }
            }
        }
    }
}
