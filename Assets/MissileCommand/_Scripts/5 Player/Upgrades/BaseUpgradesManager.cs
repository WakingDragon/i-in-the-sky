using BP.Core.Foundation.Pooling;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseUpgradesManager : MonoBehaviour
    {
        private BaseBuilder builder;
        private Upgrader upgrader;

        [SerializeField] private VFXData upgradeVFX;
        private Dictionary<Vector3, IPlaceableBaseStuff> dict = new();
        private Queue<Vector3> sites = new();

        #region lifecycle
        public void Initialise(Upgrader upgrader)
        {
            builder = GetComponent<BaseBuilder>();
            this.upgrader = upgrader;
            BuildSpawnPosRegister();
        }

        private void BuildSpawnPosRegister()
        {
            Add(-37, 0, -12);
            Add(23, 0, -9);
            Add(- 20, 0, -8);
            Add(14, 7, 13);
            Add(- 13, 0, 0.5f);
            Add(19, 8, 11.5f);
            Add(- 8, 0, 9);
            Add(9, 0, 7);
            Add(-35, 7, 18);
            Add(3.6f, 0, -5f);
            Add(13f, 0, -10f);
            Add(-44.3f, 0f, -2.7f);
            Add(-37f, 0f, 6.4f);
            Add(-54f, 0f, 10.4f);
            Add(-28.4f, 5.9f, 19f);
            Add(-41.1f, 10f, 11f);
            Add(41.2f, 0f, 2.4f);
            Add(-6.5f, 0f, 11f);
            Add(17.6f, 0f, 3f);
            Add(35f, 0f, -11f);
            Add(30f, 6.7f, 21.7f);
            Add(-17.8f, 4.7f, 19.4f);
            Add(-19.5f, 0f, 6.8f);
            Add(-30f, 0f, 6f);
            Add(3.4f, 0f, 16.3f);
            Add(-8f, 3.24f, 21.7f);
            Add(36f, 6.3f, 17.8f);
            Add(39.4f, 4.82f, 9.4f);
            Add(44.8f, 6.4f, 14f);
            Add(27.4f, 0f, 8.5f);
        }

        private void Add(float x, float y, float z)
        {
            var pos = new Vector3(x, y, z);
            sites.Enqueue(pos);
        }
        #endregion

        public void NewGame()
        {
            //clear and reset the locs queue
            sites.Clear();
            BuildSpawnPosRegister();

            //repack all the upgrades (and dereg from regen mgr)
            foreach(var thing in dict)
            {
                var item = thing.Value;
                item.RemoveAndRepool();
            }

            dict.Clear();
        }

        public Coroutine ApplyUpgrade(UpgradeData upgrade)
        {
            if(upgrade is BaseUpgradeData)
            {
                return StartCoroutine(BaseRepair(upgrade));
            }

            if (upgrade is EcoData)
            {
                return StartCoroutine(PlantStuff(upgrade));
            }

            return StartCoroutine(Empty());
        }

        private IEnumerator BaseRepair(UpgradeData upgrade)
        {
            if(builder.DoAnyPodsNeedRepair(out BaseUnitSnapshot toRepair))
            {
                builder.RepairPod(toRepair);
            }

            yield return null;
        }

        private IEnumerator PlantStuff(UpgradeData upgrade)
        {
            if (sites.Count > 0)
            {
                var pos = sites.Dequeue();
                upgradeVFX.Play(pos);
                yield return new WaitForSecondsRealtime(0.5f);

                var data = (EcoData)upgrade;                
                var flora = Pooler.Acquire<FloraInstance>(data.EcoPrefab,
                    pos, Quaternion.identity, transform);
                flora.Initialise(data); 
                //dict[pos] = flora;
                dict.Add(pos, flora);

                //anim
                yield return flora.GrowIn();
            }
            else
            {
                Debug.LogWarning($"Ran out of upgrade sites!");
            }
            yield return null;

        }

        //private bool HasEmptySlot(out Vector3 pos)
        //{
        //    foreach (KeyValuePair<Vector3, IPlaceableBaseStuff> pair in dict)
        //    {
        //        if (pair.Value == null)
        //        {
        //            pos = pair.Key;
        //            return true;
        //        }
        //    }
        //    pos = Vector3.zero;
        //    return false;
        //}
        private IEnumerator Empty() { yield return null; }
    }
}
