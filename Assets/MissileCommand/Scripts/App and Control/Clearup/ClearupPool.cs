using UnityEngine;
using System.Collections.Generic;

namespace BP.MissileCommand
{
    /// <summary>
    /// Basically everything gets added to this pool or the list 
    /// If it is still active at the point that ClearUp gets called, it gets destroyed (or IClear.ClearUp is called)
    /// IClear assumes an object will sort itself out.
    /// </summary>
    public static class ClearupPool
    {
        public static Transform T { get; private set; }
        private static List<IClear> toClear;

        public static void InitialiseClearup(
            GameObject go, 
            Vector3 loc)
        {
            //setup
            T = go.transform;
            T.position = loc;

            //create list
            toClear = new List<IClear>();
        }

        public static void ClearUp()
        {
            //do list first
            foreach(var clearable in toClear)
            {
                if (clearable != null) clearable.ClearUp();
            }
            toClear.Clear();

            //then clear objects from T
            foreach(Transform child in T)
            {
                if (child != null)
                {
                    GameObject.Destroy(child.gameObject);
                }
            }
        }

        public static void AddToList(IClear c)
        {
            if (!toClear.Contains(c)) toClear.Add(c);
        }

        public static void RemoveFromList(IClear c)
        {
            if (toClear.Contains(c)) toClear.Remove(c);
        }
    }
}
