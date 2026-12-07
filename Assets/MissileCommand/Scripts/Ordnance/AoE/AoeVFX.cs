using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Takes tick from the AoeImpact to manage timing
    /// Checks the list of targets supplied each tick
    /// Checks if they are in range (supplied, not squared) and adds them to contacts
    /// </summary>
    public class AoeVFX : MonoBehaviour, IRepackable
    {
        [SerializeField]
        private Transform sphere;

        public void Activate(float r)
        {
            var r2 = 2 * r;
            sphere.localScale = new Vector3(r2, r2, r2);
            sphere.gameObject.SetActive(true);
        }

        public void AdjustScale(float r)
        {
            var r2 = 2 * r;
            sphere.localScale = new Vector3(r2, r2, r2);
        }

        public void Repack()
        {
            sphere.gameObject.SetActive(false);
        }
    }
}
