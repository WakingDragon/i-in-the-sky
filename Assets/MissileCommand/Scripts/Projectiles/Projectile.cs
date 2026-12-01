using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public class Projectile : MonoBehaviour, IMissileState
    {
        private ProjectileData projectileData;
        private IMissileMovement movement;
        public Vector3 TargetPos;

        private void Awake()
        {
            movement = GetComponent<IMissileMovement>();
        }

        public void SetProjectileData(ProjectileData data)
        {
            projectileData = data;
        }

        public void ChangeState(MissileState state)
        {
            switch (state)
            {
                case MissileState.OnPool:
                    ///stop ps/trails
                    ///stop animations
                    ///stop sfx
                    ///switch off collision detection
                    break;

                case MissileState.OnFlight:
                    ///start ps/trails
                    ///start animations
                    ///start sfx
                    ///switch on collision detection
                   
                    OnEnterLaunchState(TargetPos);
                    break;

                case MissileState.OnCollision:
                    OrdnanceInPlay.DecrementOrdnanceInPlay();
                    ///collision animations
                    ///collision sfx
                    ///start repool
                    GameObjectFactory.Release(gameObject);
                    break;
            }
        }

        public void OnEnterLaunchState(Vector3 targetPos)
        {
            ///start ps/trails
            ///start animations
            ///start sfx
            ///switch on collision detection

            ///start movement
            movement.FireAt(targetPos, projectileData.speed);
        }

        public void OnEnterCollisionState()
        {
            ///collision vfx: basically instantiate particles
            ///collision animations
            ///collision sfx
            ///start repool
        }
    }
}
