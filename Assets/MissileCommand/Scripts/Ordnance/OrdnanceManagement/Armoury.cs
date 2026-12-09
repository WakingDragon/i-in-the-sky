using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Set up per wave
    /// Holds tally of all types of weapons available in wave
    /// Selects random weapon to deploy on request.
    /// </summary>
    public class Armoury
    {
        private AttackWaves wave;
        private int missileCount;
        private int bombCount;
        public int RemainingAmmo => missileCount + bombCount;

        public void PrepareWave(AttackWaves wave)
        {
            this.wave = wave;
            missileCount = wave.MissileCount;
            bombCount = wave.BombCount;
        }

        //available is the 
        public SalvoContext SelectAmmo(int headroom)
        {
            AmmoType selected = ChooseAmmo();
            int stockOfAmmoType = GetStockByAmmoType(selected);
            int maxSalvo = GetMaxSalvoSizeByAmmoType(selected);
            maxSalvo = Mathf.Min(maxSalvo, stockOfAmmoType);

            int salvoSize = 0;
            if(maxSalvo > 0)
            {
                salvoSize = Random.Range(1, maxSalvo);
            }
            salvoSize = Mathf.Min(salvoSize, headroom);

            return new SalvoContext()
            {
                Type = selected,
                SalvoSize = salvoSize
            };
        }

        private AmmoType ChooseAmmo()
        {
            int total = missileCount + bombCount;

            if (total == 0)
                return AmmoType.None;

            int roll = Random.Range(0, total);

            return roll < missileCount
                ? AmmoType.Missile
                : AmmoType.Bomb;
        }

        private int GetStockByAmmoType(AmmoType ammoType)
        {
            if(ammoType == AmmoType.Missile)
            {
                return missileCount;
            }
            return bombCount;
        }

        private int GetMaxSalvoSizeByAmmoType(AmmoType ammo)
        {
            if (ammo == AmmoType.Missile) return wave.MaxMissilesPerSalvo;
            if (ammo == AmmoType.Bomb) return wave.MaxBombsPerSalvo;
            return 0;
        }

        public void AmmoUsed(AmmoType ammo, int numberUsed)
        {
            if(ammo == AmmoType.Bomb)
            {
                bombCount -= numberUsed;
            }
            else
            {
                missileCount -= numberUsed;
            }
        }
    }
}
