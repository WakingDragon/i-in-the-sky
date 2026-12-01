using UnityEngine;

namespace BP.MissileCommand
{
    [RequireComponent(typeof(Rigidbody))]
    public class BaseHealth : MonoBehaviour, IDamageable
    {
        private Rigidbody rb;
        private Collider collider;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            collider = GetComponent<Collider>();
        }
    }
}
