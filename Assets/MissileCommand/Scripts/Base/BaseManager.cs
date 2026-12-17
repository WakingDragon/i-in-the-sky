using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseManager : MonoBehaviour
    {
        [SerializeField]
        private ProjectileData playerAmmoData;

        private BaseTargetsRegister register;
        private BaseUnit podPrefab, towerPrefab;
        private Vector3[] podLayout, towerLayout;
        private BaseUnit[] pods, towers; //instances

        public void Initialise(
            BaseSettings newBaseSettings,
            BaseTargetsRegister newBasesRegister)
        {
            podPrefab = newBaseSettings.PodPrefab;
            towerPrefab = newBaseSettings.TowerPrefab;
            podLayout = newBaseSettings.PodLocations;
            towerLayout = newBaseSettings.TowerLocations;
            register = newBasesRegister;
        }

        public void PrepareNewBase()
        {
            ClearAllBaseUnits();

            pods = BuildUnits(podPrefab, podLayout);
            towers = BuildUnits(towerPrefab, towerLayout);

            GameplayConsts.SetMaxPodCount(pods.Length);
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

        private void InitialiseBase(BaseUnit bu)
        {
            
            bu.Initialise(this, register);
            bu.gameObject.SetActive(true);
            bu.Activate();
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

        #region results
        public void CalculateRemainingLifePods(WaveResult result)
        {
            int surviving = 0;
            for(int i = 0; i < pods.Length; i++)
            {
                if (pods[i].HealthState != BaseHealthState.Ruined)
                    surviving++;
            }
            result.RemainingLifePods = surviving;
        }
        #endregion
    }
}
