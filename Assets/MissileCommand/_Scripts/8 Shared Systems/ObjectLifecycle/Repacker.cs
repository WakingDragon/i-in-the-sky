using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{ 
    public class Repacker
    {
        private IRepackable[] repackables;
        private GameObject go;

        public Repacker(Transform owner)
        {
            repackables = owner.GetComponents<IRepackable>();
            go = owner.gameObject;
        }

        public void Repack()
        {
            go.SetActive(false);
            for (int i = 0; i < repackables.Length; i++)
            {
                if(repackables[i] != null) repackables[i].Repack();
            }
            Pooler.Release(go);
        }
    }
}
