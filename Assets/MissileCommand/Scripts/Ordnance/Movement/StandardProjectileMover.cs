using BP.Core.Foundation.Pooling;
using System;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;
using static UnityEditor.PlayerSettings;

namespace BP.MissileCommand
{
    public class StandardProjectileMover : MonoBehaviour, IProjectileMover, IRepackable
    {
        private Rigidbody rb;
        private Vector3 launchPoint;
        private HitSphere hitSphere;
        private HitSphere target;
        private float speed;
        private bool moving = false;

        private ITargetReachedNotifier distanceChecker;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            distanceChecker = GetComponent<ITargetReachedNotifier>();

            if (distanceChecker == null) Debug.LogError($"No {nameof(ITargetReachedNotifier)} on {nameof(StandardProjectileMover)}");
        }

        #region IProjectileMover
        public void SetTargetAndSpeed(
            HitSphere launchpointSphere, 
            HitSphere target, 
            float speed)
        {
            launchPoint = launchpointSphere.Position;
            hitSphere = launchpointSphere;
            this.speed = speed;
            this.target = target;

            rb.position = launchPoint;
        }

        public void StartMoving()
        {
            moving = true;
        }
        #endregion

        #region IRepackable
        public void Repack()
        {
            moving = false;
            launchPoint = Vector3.zero;
            target = new HitSphere();
            rb.position = launchPoint;
        }
        #endregion

        private void FixedUpdate()
        {
            if (!moving) return;

            Vector3 nextPosition = Vector3.MoveTowards(
                rb.position,
                target.Position,
                speed * Time.fixedDeltaTime
            );

            rb.MovePosition(nextPosition);
            CheckDistance(nextPosition);
        }

        private void CheckDistance(Vector3 pos)
        {
            distanceChecker.CheckDistance(
                target, 
                new HitSphere(pos,hitSphere.HitRadius)
                );
        }
    }
}
