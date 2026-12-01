using UnityEngine;

namespace BP.MissileCommand
{
    public class CollisionDetector : MonoBehaviour
    {
        private IMissileState missileState;

        private void Awake()
        {
            missileState = GetComponent<IMissileState>();
        }

        private void OnTriggerEnter(Collider other)
        {
            var layer = other.gameObject.layer;
            if (Layers.IsItThisLayer(layer, GameLayers.Bases))
            {
                var damageable = other.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    Debug.Log("hit a base");
                    Collide();
                }
            }
            else
            {
                Debug.Log("hit something else");
                Collide();
            }

        }

        private void Collide()
        {
            if (missileState != null)
            {
                missileState.ChangeState(MissileState.OnCollision);
            }
        }


    }
}
