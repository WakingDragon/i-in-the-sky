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

        #region lifecycle
        public void Initialise(Upgrader upgrader)
        {
            builder = GetComponent<BaseBuilder>();
            this.upgrader = upgrader;
            BuildSpawnPosRegister();
        }

        private void BuildSpawnPosRegister()
        {
            ///scenery bounds:
            ///x: -43 to 47
            ///z: -10 to 18

            dict.Add(new Vector3(-35, 0, 18), null);
            dict.Add(new Vector3(- 37, 0, -12), null);
            dict.Add(new Vector3(- 20, 0, -8), null);
            dict.Add(new Vector3(- 13, 0, 0.5f), null);
            dict.Add(new Vector3(- 8, 0, 9), null);
            dict.Add(new Vector3(9, 0, 7), null);
            dict.Add(new Vector3(14, 7, 13), null);
            dict.Add(new Vector3(19, 8, 11.5f), null);
            dict.Add(new Vector3(23, 0, -9), null);
        }
        #endregion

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
            yield return null;
            MSDebug.LogConsole($"TODO - repair base");
        }

        private IEnumerator PlantStuff(UpgradeData upgrade)
        {
            if (HasEmptySlot(out Vector3 pos))
            {
                upgradeVFX.Play(pos);
                yield return new WaitForSecondsRealtime(0.5f);

                var data = (EcoData)upgrade;                
                var flora = Pooler.Acquire<FloraInstance>(data.EcoPrefab,
                    pos, Quaternion.identity, transform);
                dict[pos] = flora;
            }
            yield return null;

        }

        private bool HasEmptySlot(out Vector3 pos)
        {
            foreach (KeyValuePair<Vector3, IPlaceableBaseStuff> pair in dict)
            {
                if (pair.Value == null)
                {
                    pos = pair.Key;
                    return true;
                }
            }
            pos = Vector3.zero;
            return false;
        }
        private IEnumerator Empty() { yield return null; }
    }
}
