using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Takes tick from the AoeImpact to manage timing
    /// Checks the list of targets supplied each tick
    /// Checks if they are in range (supplied, not squared) and adds them to contacts
    /// </summary>
    public class AoeSensor : MonoBehaviour, IRepackable
    {
        [SerializeField, Min(0f)] private float hitBuffer = 0f;
        private List<IEnemyOrdnance> targets;
        private List<IEnemyOrdnance> contacts;
        private bool isActive = false;

        public void Initialise()
        {
            targets = LiveEnemyOrdnanceRegister.currentOrdnance;
            contacts = new(); //new List<IEnemyOrdnance>();
        }

        public void Activate()
        {
            if (targets != null) isActive = true;
        }

        public List<IEnemyOrdnance> CheckTargets(
            float dt, 
            HitSphere hitSphere)
        {
            contacts.Clear();
            if (!isActive) return contacts;
            CheckTargets(hitSphere);
            return contacts;
        }

        private void CheckTargets(HitSphere hitSphere)
        {
            foreach (var target in targets)
            {
                var sphere = target.Sphere;
                Vector3 offset = sphere.Position - hitSphere.Position;
                offset.z = 0f;
                float reach = hitSphere.HitRadius + sphere.HitRadius + hitBuffer;
                if (!contacts.Contains(target) && 
                    offset.sqrMagnitude <= reach * reach)
                {
                    contacts.Add(target);
                }
            }
        }

        //private void CheckTargets(HitSphere hitSphere)
        //{
        //    foreach (var target in targets)
        //    {
        //        if (!contacts.Contains(target) &&
        //            DistanceCheck.HasHitTarget(hitSphere, target.Sphere))
        //        {
        //            contacts.Add(target);
        //        }
        //    }
        //}

        public void Repack()
        {
            contacts.Clear();
            isActive = false;
        }
    }
}
