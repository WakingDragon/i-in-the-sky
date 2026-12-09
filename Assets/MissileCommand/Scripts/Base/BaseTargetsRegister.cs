using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "BaseTargetsRegister", menuName = "BP/MissileCommand/BaseTargetsRegister")]
    public class BaseTargetsRegister : ScriptableObject
    {
        [field:SerializeField]
        public int TargetCount { get; private set; } = 0;
        private List<ITarget> targets = new List<ITarget>();

        public void AddTarget(ITarget target)
        {
            if (!targets.Contains(target))
            {
                targets.Add(target);
                TargetCount = targets.Count;
            }
        }

        public void RemoveTarget(ITarget target)
        {
            if (targets.Contains(target))
            {
                targets.Remove(target);
                TargetCount = targets.Count;
            }
        }

        public ITarget GetRandomTarget()
        {
            if (targets.Count == 0)
                return null;

            int randomIndex = Random.Range(0, TargetCount);
            return targets[randomIndex];
        }

        public void ClearTargets()
        {
            targets.Clear();
        }
    }
}

