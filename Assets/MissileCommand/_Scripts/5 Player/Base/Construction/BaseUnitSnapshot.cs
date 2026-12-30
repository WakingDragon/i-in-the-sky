using System;
using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class BaseUnitSnapshot
    {
        public BaseType Type = BaseType.LifePod;
        public Vector3 Position;
        
        public float Health;
        public float Shield { get; private set; }
        public float RegenPerSec;
        public bool IsRegenerating => Health > 0f;
        public bool NeedsRepair => RepairRequired();

        public event Action<float> OnShieldChanged;

        public void SetShield(float val)
        {
            Shield = val;
            OnShieldChanged?.Invoke(Shield);
        }

        public BaseHealthState CurrentState()
        {
            if(Shield > 0f)
            {
                return BaseHealthState.Shielded;
            }
            else if(Health > 0f)
            {
                return BaseHealthState.Unshielded;
            }
            return BaseHealthState.Ruined;
        }

        private bool RepairRequired()
        {
            if (Type != BaseType.LifePod) return false;
            if (Shield < 200f) return true;
            return false;
        }

    }
}
