using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public class SalvoPlan
    {
        public int SalvoSize => SalvoAmmo?.Count ?? 0;
        public List<ISalvoAmmo> SalvoAmmo { get; private set; } = new();

        public void CreateSalvoPlan(List<ISalvoAmmo> salvoAmmo)
        {
            SalvoAmmo = salvoAmmo;
        }

        public void PopulateMissileSubSalvoWithPosition(List<MissileCard> cards, Vector3 launchpos)
        {
            foreach(var card in cards)
            {
                if(card != null)
                {
                    SalvoAmmo.Add(card);
                    card.SetLaunchpos(launchpos);
                }
            }
        }

        public void PopulateMissileSubSalvoWithPosition(Vector3 launchpos)
        {
            foreach (var item in SalvoAmmo)
            {
                if (item != null)
                {
                    item.SetLaunchpos(launchpos);
                }
            }
        }

        public override string ToString()
        {
            string s = "SALVO /// " +
                "size=" + SalvoSize +
                "items...";

            foreach(var ammo in SalvoAmmo)
            {
                s = s + "/" + ammo.ToString();
            }

            return s;
        }
    }
}
