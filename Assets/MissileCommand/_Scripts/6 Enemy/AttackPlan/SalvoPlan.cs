using System.Collections.Generic;

namespace BP.MissileCommand
{
    public class SalvoPlan
    {
        public int SalvoSize => SalvoAmmo?.Count ?? 0;
        public List<ISalvoAmmo> SalvoAmmo { get; private set; }

        public void CreateSalvoPlan(List<ISalvoAmmo> salvoAmmo)
        {
            SalvoAmmo = salvoAmmo;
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
