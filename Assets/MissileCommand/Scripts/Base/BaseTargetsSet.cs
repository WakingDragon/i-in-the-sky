using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "BaseTargetsSet", menuName = "BP/MissileCommand/BaseTargetsSet")]
    public class BaseTargetsSet : ScriptableObject
    {
        public int TargetCount { get; private set; } = 0;
        private List<ITargetable> _targets = new List<ITargetable>();

        public void AddTarget(ITargetable target)
        {
            if (!_targets.Contains(target))
            {
                _targets.Add(target);
                TargetCount = _targets.Count;
            }
        }

        public void RemoveTarget(ITargetable target)
        {
            if (_targets.Contains(target))
            {
                _targets.Remove(target);
                TargetCount = _targets.Count;
            }
        }

        public ITargetable GetRandomTarget()
        {
            if (_targets.Count == 0)
                return null;

            int randomIndex = Random.Range(0, TargetCount);
            return _targets[randomIndex];
        }
    }
}

