using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Keeping it pretty simple here. this will be attached to teh GC to start with but eventually should move into an asset and class somewhere.
    /// Needs: sources to get upgrade data from (i.e. bases, wave level)
    /// Needs: destinations to send upgrade information to i.e. base manager/scenery, etc.
    /// </summary>
    public class Upgrader : MonoBehaviour
    {
        [SerializeField]
        private UpgradeData baseRepairUpgrade;

        [SerializeField] private List<UpgradeData> allUpgrades = new();

        private List<UpgradeData> usedUnstackables = new();

        #region lifecycle
        public void NewGame()
        {
            usedUnstackables.Clear();
        }
        #endregion

        #region prepare offer
        public UpgradeOffer PrepareOffer(int waveIndex, bool inclBaseRepair = false)
        {
            var count = 2;

            //check if a base needs to be one of the offers
            if (inclBaseRepair) count = 1;

            var offers = RollOffers(waveIndex, count);

            //construct offer
            var offer = new UpgradeOffer();
            offer.First = offers[0];
            if(!inclBaseRepair)
            {
                offer.Second = offers[1];
            }
            else
            {
                offer.Second = baseRepairUpgrade;
            }

            return offer;
        }

        private List<UpgradeData> RollOffers(int waveIndex, int count = 2)
        {
            var available = GetAvailableUpgrades(waveIndex);
            var list = new List<UpgradeData>();

            if(available.Count < count) //bit of a crappy cop out!
            {
                list.Add(baseRepairUpgrade);
                list.Add(baseRepairUpgrade);
                return list;
            }

            if (count == 1)
            {
                var u = available[Random.Range(0, available.Count)];
                list.Add(u);
                return list;
            }
            
            for(int i = 0; i < count; i++)
            {
                var x = available[Random.Range(0, available.Count)];
                list.Add(x);
                available.Remove(x);
            }
            return list;
        }

        private List<UpgradeData> GetAvailableUpgrades(int waveIndex)
        {
            List<UpgradeData> list = new();

            foreach (var upgrade in allUpgrades)
            {
                if(upgrade != null && 
                    upgrade.MinimumWave <= waveIndex &&
                    !usedUnstackables.Contains(upgrade))
                {
                    list.Add(upgrade);
                }
            }
            return list;
        }
        #endregion

        public void LogSelectedOffer(UpgradeData upgrade)
        {
            if(!upgrade.IsStackable)
            {
                usedUnstackables.Add(upgrade);
            }
        }
    }
}
