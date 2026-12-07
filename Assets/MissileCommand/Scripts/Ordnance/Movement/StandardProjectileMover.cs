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
        private FlightContext ctx;
        private bool moving = false;

        private ITargetReachedNotifier distanceChecker;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            distanceChecker = GetComponent<ITargetReachedNotifier>();

            if (distanceChecker == null) Debug.LogError($"No {nameof(ITargetReachedNotifier)} on {nameof(StandardProjectileMover)}");
        }

        #region IProjectileMover
        public void SetFlightContext(FlightContext ctx)
        {
            this.ctx = ctx;
            rb.position = ctx.OrdnanceSphere.Position;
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
            ctx = new FlightContext();
            rb.position = Vector3.zero;
        }
        #endregion

        private void FixedUpdate()
        {
            if (!moving) return;

            Vector3 nextPosition = Vector3.MoveTowards(
                rb.position,
                ctx.TargetSphere.Position,
                ctx.Speed * Time.fixedDeltaTime
            );

            ctx.OrdnanceSphere = new HitSphere(nextPosition, ctx.OrdnanceSphere.HitRadius);
            rb.MovePosition(nextPosition);
            CheckDistance();
        }

        private void CheckDistance()
        {
            distanceChecker.CheckDistance(
                ctx.TargetSphere, 
                ctx.OrdnanceSphere, 
                ctx.Buffer
                );
        }
    }
}
