using BP.Core.Foundation.Pooling;
using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Base overall states managed by PlayerEntity: (Awake - system driven), Initialise, Construct, Activate (includes restart), Deactivate (pause), Dismantle (basically controlled destroy)
    /// Base provides 
    /// </summary>
    public class BaseBuilder : MonoBehaviour
    {
        [SerializeField] private VFXData repairBaseVFX;

        [SerializeField]
        private ProjectileData playerAmmoData;

        private BaseTargetsRegister register;
        private BaseUnit podPrefab, towerPrefab;
        //private Vector3[] podLayout, towerLayout;
        private List<BaseUnit> pods, towers; //instances

        private BaseSettings profile;
        //private List<BaseUnitSnapshot> startSnapshot;
        private List<BaseUnitSnapshot> liveSnapshots;

        #region lifecycle
        public void Initialise(
            BaseSettings newBaseSettings,
            BaseTargetsRegister newBasesRegister)
        {
            podPrefab = newBaseSettings.PodPrefab;
            towerPrefab = newBaseSettings.TowerPrefab;
            //podLayout = newBaseSettings.PodLocations;
            //towerLayout = newBaseSettings.TowerLocations;
            register = newBasesRegister;

            profile = newBaseSettings;
            liveSnapshots = profile.CreateStartBaseSnapshot();
            //startSnapshot = profile.CreateStartBaseSnapshot();

        }
        #endregion

        #region teardown and rebuild
        public List<BaseUnitSnapshot> PrepareNewBase()
        {
            ClearAllBaseUnits();

            liveSnapshots = profile.CreateStartBaseSnapshot();

            pods = BuildUnits(BaseType.LifePod, podPrefab);
            towers = BuildUnits(BaseType.Tower, towerPrefab);

            GameplayConsts.SetMaxPodCount(pods.Count);

            return liveSnapshots;
        }

        private List<BaseUnit> BuildUnits(BaseType type, BaseUnit prefab)
        {
            var units = new List<BaseUnit>();

            foreach (var snapshot in liveSnapshots)
            {
                if (snapshot.Type == type)
                {
                    var baseUnit = Pooler.Acquire<BaseUnit>(
                        prefab.gameObject,
                        snapshot.Position,
                        Quaternion.identity,
                        transform
                        );

                    InitialiseBase(baseUnit, snapshot);
                    units.Add(baseUnit);
                }
            }

            return units;
        }

        private void InitialiseBase(BaseUnit bu, BaseUnitSnapshot snapshot)
        {            
            bu.Initialise(this, register, snapshot);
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

            if (towers != null)
            {
                foreach (var unit in towers)
                {
                    if (unit != null) Pooler.Release(unit.gameObject);
                }
                towers = null;
            }

            register.ClearTargets();
            liveSnapshots = profile.CreateStartBaseSnapshot();
        }
        #endregion

        #region rebuild tower or base
        public void RebuildTowersForNextWave()
        {
            var towerSettings = profile.GetTowerParams();
            foreach (var tower in towers)
            {
                tower.Snapshot.Health = towerSettings.Health;
                tower.Snapshot.SetShield(towerSettings.Shield);
                tower.UpdateSnapshot(tower.Snapshot);
            }
        }

        public void RepairPod(BaseUnitSnapshot toRepair)
        {
            toRepair.Health = profile.StartHealth;
            toRepair.SetShield(profile.StartShield);

            foreach (var pod in pods)
            {
                if(pod.Snapshot == toRepair)
                {
                    repairBaseVFX.Play(pod.transform.position);
                    pod.UpdateSnapshot(pod.Snapshot);
                }
            }
        }
        #endregion

        #region results
        public int CalculateRemainingLifePods()
        {
            //this can just scroll through the snapshots now
            int surviving = 0;
            foreach(var pod in pods)
            {
                if (pod.HealthState != BaseHealthState.Ruined)
                    surviving++;
            }
            return surviving;
        }

        public bool DoAnyPodsNeedRepair(out BaseUnitSnapshot toRepair)
        {
            foreach(var snapshot in liveSnapshots)
            {
                if (snapshot.NeedsRepair)
                {
                    toRepair = snapshot;
                    return true;
                }
            }
            
            toRepair = null;
            return false;
        }
        #endregion
    }
}
