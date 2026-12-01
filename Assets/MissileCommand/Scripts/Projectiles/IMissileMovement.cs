using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IMissileMovement
    {
        void FireAt(Vector3 targetPosition, float speed);
    }
}
