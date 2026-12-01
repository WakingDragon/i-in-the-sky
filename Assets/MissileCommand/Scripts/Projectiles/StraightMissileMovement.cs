using UnityEngine;
using UnityEngine.WSA;
using static UnityEngine.GraphicsBuffer;

namespace BP.MissileCommand
{
    public class StraightMissileMovement : MonoBehaviour, IMissileMovement
    {
        private Rigidbody rb;
        private Vector3 target;
        private float speed;
        private bool launched = false;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        public void FireAt(Vector3 targetPosition, float speed)
        {
            target = targetPosition;
            this.speed = speed;
            launched = true;
        }

        private void FixedUpdate()
        {
            if (!launched)
                return;

            Vector3 nextPosition = Vector3.MoveTowards(
                rb.position,
                target,
                speed * Time.fixedDeltaTime
            );

            rb.MovePosition(nextPosition);
        }
    }
}
