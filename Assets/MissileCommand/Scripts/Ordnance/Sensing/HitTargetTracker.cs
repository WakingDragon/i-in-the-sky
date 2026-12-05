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
        private float sensitivity = 1f;
        private float targetRadius = 1f;
        private float sqrProximity = 0f;
        private ILaunchNotifier launchNotifier;

        private void Awake()
        {
            launchNotifier = GetComponent<ILaunchNotifier>();

            launchNotifier.Launched += StartDetecting;
        }

        #region ITargetReachedNotifier
        public void SetProfile(float newSensitivity, float newTargetRadius)
        {
            sensitivity = newSensitivity;
            targetRadius = newTargetRadius;
            sqrProximity = MathF.Pow((sensitivity + targetRadius), 2f);
        }

        private void StartDetecting() => isDetecting = true;

        public void CheckDistance(HitSphere newTarget, HitSphere me)
        {
            if (!isDetecting) return;

            if (DistanceCheck.HasHitTarget(newTarget, me))
            {
                OnTargetReached();
            }
        }

        //public void CheckDistance(Vector3 newTarget, Vector3 newPos)
        //{
        //    if (!isDetecting) return;

        //    Vector3 offset = newTarget - newPos;
        //    if (offset.sqrMagnitude <= sqrProximity)
        //    {
        //        OnTargetReached();
        //    }
        //}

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
