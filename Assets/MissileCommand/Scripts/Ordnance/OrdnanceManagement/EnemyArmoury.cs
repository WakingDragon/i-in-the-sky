using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// TODO armoury should supply the weapon with speed, hitspheres, and everything set up already
    /// </summary>
    public class EnemyArmoury
    {
        private AmmoStore ammoStore;
        private WaveData waveData;
        private int missileCount;
        private int bombCount;
        public int RemainingAmmo => missileCount + bombCount;

        public void Initialise(AmmoStore newAmmoStore)
        {
            ammoStore = newAmmoStore;
        }

        public void PrepareWave(WaveData wave)
        {
            waveData = wave;
            missileCount = wave.MissileCount;
            bombCount = wave.BombCount;
        }

        //available is the 
        public Salvo SelectAmmo(int headroom)
        {
            var selectedType = ChooseAmmo();
            int stockOfAmmoType = GetStockByAmmoType(selectedType);
            int maxSalvo = GetMaxSalvoSizeByAmmoType(selectedType);
            maxSalvo = Mathf.Min(maxSalvo, stockOfAmmoType);

            int salvoSize = 0;
            if(maxSalvo > 0)
            {
                salvoSize = Random.Range(1, maxSalvo);
            }
            salvoSize = Mathf.Min(salvoSize, headroom);

            var salvo = DefineSalvo(selectedType, salvoSize);
            return salvo;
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
            if (ammo == AmmoType.Missile) return waveData.MaxSalvoSize;
            if (ammo == AmmoType.Bomb) return 1;
            return 0;
        }

        private Salvo DefineSalvo(AmmoType ammoType, int salvoSize)
        {
            ProjectileData data = ammoStore.GetAmmoPrefab(ammoType, waveData);
            float speed;

            switch (ammoType)
            {
                case AmmoType.Missile:
                    speed = waveData.MissileSpeed;
                    break;

                case AmmoType.Bomb:
                    speed = RndBombSpeed(
                        waveData.BaseBombSpeed,
                        waveData.BombSpeedVariance);
                    break;

                default:
                    ammoType = AmmoType.None;
                    speed = 0f;
                    data = null;
                    break;
            }

            return new Salvo()
            {
                Type = ammoType,
                Data = data,
                Speed = speed,
                SalvoSize = salvoSize
            };
        }

        private float RndBombSpeed(float baseSpeed, float variance)
        {
            if (variance < 0.1f) return baseSpeed;
            return baseSpeed + Random.Range(-variance, variance);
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
