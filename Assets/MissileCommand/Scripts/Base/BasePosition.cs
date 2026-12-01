using UnityEngine;

namespace BP.MissileCommand
{
    public class BasePosition : MonoBehaviour, ITargetable
    {
        private Vector3 pos;
        public Vector3 Position => pos;

        [SerializeField]
        private BaseTargetsSet targetsSet;

        private void Awake()
        {
            pos = transform.position;
        }

        private void Start()
        {
            if (targetsSet != null)
            {
                targetsSet.AddTarget(this);
            }
        }
    }
}
