using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public enum VFXPhase { Initialise, Play, Repack }

    public class VFXInstance : MonoBehaviour
    {
        private bool autoRepool = true;
        private float repoolTime = 1f;
        public bool IsInitialised { get; private set; } = false;
        private bool isActive = false;
        private float elapsedTime = 0f;

        private IVFXStateListener[] listeners;

        public void Initialise(bool autoRepool, float repoolTime) //happens every
        {
            this.autoRepool = autoRepool;
            this.repoolTime = repoolTime;
            listeners = GetComponents<IVFXStateListener>();
            NotifyListeners(VFXPhase.Initialise);
        }

        public void Play()
        {
            elapsedTime = 0f;
            isActive = true;
            gameObject.SetActive(true);
            NotifyListeners(VFXPhase.Play);
        }

        public void Repack()
        {
            NotifyListeners(VFXPhase.Repack);
            Pooler.Release(gameObject);
        }

        private void NotifyListeners(VFXPhase phase)
        {
            foreach(var listener in listeners)
            {
                switch (phase)
                {
                    case VFXPhase.Initialise:
                        listener.Initialise();
                        break;
                    case VFXPhase.Play:
                        listener.Play();
                        break;
                    //case VFXPhase.Repack:
                    //    break;
                    default:
                        listener.Repack();
                        break;
                }
            }
        }

        private void Update()
        {
            if (!autoRepool || !isActive) return;
            
            if(elapsedTime < repoolTime)
            {
                elapsedTime += Time.deltaTime;
                return;
            }

            Repack();
        }
    }
}
