using System;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Static system that provides glue for various components e.g. player controls, bases, etc.
    /// Also provides dependency injection as a further glue
    /// </summary>
    public static class MissileCommandPlayer
    {
        public static GameState State { get; private set; }

        public static event Action<Vector3> FireCommand;

        public static void RequestFireCommand(Vector3 target)
        {
            FireCommand?.Invoke(target);
        }
    }
}
