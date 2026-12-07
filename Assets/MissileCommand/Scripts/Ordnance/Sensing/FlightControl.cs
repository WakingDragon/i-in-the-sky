using UnityEngine;

namespace BP.MissileCommand
{
    //moves flight path and target management out of the projectile
    public class FlightControl : MonoBehaviour, ITargetDataProvider, IRepackable
    {
        public FlightContext Ctx { get; private set; }
        public HitSphere TargetSphere { get; private set; }
        public ITarget TargetInstance { get; private set; } //optional reference to target

        #region preflight: prepare ctxs
        public FlightContext FlightPlan(
            HitSphere launchSphere,
            HitSphere targetSphere,
            float speed,
            float buffer,
            ITarget targetInstance = null
            )
        {
            SetNewTarget(targetSphere, targetInstance);

            Ctx = new FlightContext(
                TargetSphere,
                launchSphere,
                speed,
                buffer
                );
            return Ctx;
        }
        #endregion

        #region adding targets
        public void SetNewTarget(HitSphere targetSphere, ITarget instance = null)
        {
            TargetInstance = instance;
            TargetSphere = TargetInstance?.TargetSphere ?? targetSphere;

            if (TargetInstance != null)
            {
                TargetInstance.TargetDestroyed += ClearTarget;
            }
        }

        public void ClearTarget()
        {
            TargetInstance.TargetDestroyed -= ClearTarget;
            TargetInstance = null;
        }
        #endregion


        public void Repack()
        {
            if (TargetInstance != null) ClearTarget();            
        }
    }
}
