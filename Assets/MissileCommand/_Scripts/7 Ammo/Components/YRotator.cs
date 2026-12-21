using UnityEngine;

namespace BP.MissileCommand
{
    public class YRotator : MonoBehaviour
    {
        [SerializeField] private float r = 90f;
        [SerializeField] private Transform toRotate;

        private void Update()
        {
            toRotate.Rotate(0f, r * Time.deltaTime, 0f, Space.Self);
        }
    }
}
