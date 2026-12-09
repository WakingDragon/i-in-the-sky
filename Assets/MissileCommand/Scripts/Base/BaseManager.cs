using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseManager : MonoBehaviour
    {
        private BaseTargetsRegister register;
        private BaseUnit podPrefab, towerPrefab;
        private Vector3[] podLayout, towerLayout;
        private BaseUnit[] pods, towers; //instances

        public void Initialise(MasterAsset master)
        {
            podPrefab = master.PodPrefab;
            towerPrefab = master.TowerPrefab;
            podLayout = master.PodLocations;
            towerLayout = master.TowerLocations;
            register = master.BasesRegister;
        }

        public void PrepareNewBase()
        {
            ClearAllBaseUnits();
            pods = BuildUnits(podPrefab, podLayout);
            towers = BuildUnits(towerPrefab, towerLayout);
        }

        private BaseUnit[] BuildUnits(BaseUnit prefab, Vector3[] layout)
        {
            var items = new BaseUnit[layout.Length];

            for(int i = 0; i < layout.Length; i++)
            {
                
                items[i] = Pooler.Acquire<BaseUnit>(
                    prefab.gameObject,
                    layout[i],
                    Quaternion.identity,
                    transform
                    );

                InitialiseBase(items[i]);
            }
            return items;
        }

        private void InitialiseBase(BaseUnit b)
        {
            
            b.Initialise(this, register);
            b.gameObject.SetActive(true);
            b.Activate();
        }

        private void ClearAllBaseUnits()
        {
            if (pods != null)
            {
                foreach (var unit in pods)
                {
                    if (unit != null) Pooler.Release(unit.gameObject);
                }
                pods = null;
            }

            if (pods != null)
            {
                foreach (var unit in towers)
                {
                    if (unit != null) Pooler.Release(unit.gameObject);
                }
                towers = null;
            }

            register.ClearTargets();
        }
    }
}
