using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IMissileState
    {
        void ChangeState(MissileState state);
    }
}
