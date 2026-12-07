using BP.Core.Foundation.Pooling;
using System;
using UnityEngine;

namespace BP.MissileCommand
{
    //receives data from mover
    //send notification when target hit
    public class HitTargetTracker : MonoBehaviour, IRepackable, ITargetReachedNotifier
    {
        public event Action TargetReached;
        private bool isDetecting = false;
        private ILaunchNotifier launchNotifier;

        private void Awake()
        {
            launchNotifier = GetComponent<ILaunchNotifier>();

            launchNotifier.Launched += StartDetecting;
        }

        #region ITargetReachedNotifier
        private void StartDetecting() => isDetecting = true;

        public void CheckDistance(
            HitSphere newTarget, 
            HitSphere me,
            float buffer = 0f)
        {
            if (!isDetecting) return;

            if (DistanceCheck.HasHitTarget(newTarget, me, buffer))
            {
                OnTargetReached();
            }
        }

        private void OnTargetReached()
        {
            isDetecting = false;
            TargetReached?.Invoke();
        }
        #endregion

        #region IRepackable
        public void Repack()
        {
            isDetecting = false;
        }
        #endregion

        
    }
}
