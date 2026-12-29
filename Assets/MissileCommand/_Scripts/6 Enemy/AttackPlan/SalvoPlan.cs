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
            
            foreach (var card in cards)
            {
                if(card != null)
                {
                    var sphere = new HitSphere(launchpos, card.Data.HitRadius);
                    SalvoAmmo.Add(card);
                    card.SetLaunchSphere(sphere);
                }
            }
        }

        public void PopulateMissileSubSalvoWithPosition(Vector3 launchpos)
        {
            foreach (var item in SalvoAmmo)
            {
                if (item != null)
                {
                    float r = item.Data.HitRadius;
                    item.SetLaunchSphere(new HitSphere(launchpos,r));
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
