using UnityEngine;
using System.Collections.Generic;

namespace BP.MissileCommand
{
    /// <summary>
    /// Plans the wave's attacks
    /// generates a Queue of Salvos where each Salvo has a list of Ammo and each Ammo has key data included.
    /// Should be run once per wave
    /// </summary>
    public class AttackPlanGenerator
    {
        private EnemyLaunchZone zone;
        private WaveData wave;

        private int totalMissilesToCreate, remainingMissiles;

        private List<MissileCard> missiles;
        private List<MissileCard> subMissiles;
        private List<SplitCard> splits;
        private List<BombCard> bombs;
        private List<MinionCard> minions;

        private List<SalvoPlan> salvos;

        public List<SalvoPlan> GenerateAttackPlan(
            EnemyLaunchZone zone,
            WaveData wave
            )
        {
            this.wave = wave;
            this.zone = zone;

            ProcessRunner();

            //MSDebug.Log($"salvosCount:{salvos.Count}");

            return salvos;
        }

        private void ProcessRunner()
        {
            //set the starting point and subtract 'used' missiles from there
            totalMissilesToCreate = wave.MissileCount;
            remainingMissiles = totalMissilesToCreate;

            missiles = new List<MissileCard>();
            subMissiles = new List<MissileCard>();

            CreateArsenal(); //fills all the buckets

            //MSDebug.LogConsole($"Arsenal:totalmissiles:{totalMissilesToCreate}, normalMissileList:{missiles.Count}, splitters={splits.Count},submissiles={subMissiles.Count}, minions={minions.Count}, bombs={bombs.Count}");

            GenerateSalvos();
        }

        private void CreateArsenal() //populates the lists
        {
            //minions first
            minions = CreateMinions();

            //splitters 2nd
            splits = CreateSplits();

            //MSDebug.Log($"remainingMissiles after minions+splits:{remainingMissiles}");

            //bombs - just to get them done
            bombs = CreateBombs();

            //missiles
            missiles.AddRange(CreateMissiles(remainingMissiles, false));
        }

        #region create bombs
        private List<BombCard> CreateBombs()
        {
            bombs = new List<BombCard>();

            if (wave.BombCount > 0)
            {
                for (int i = 0; i < wave.BombCount; i++)
                {
                    var card = CreateBombCard();
                    bombs.Add(card);
                    //MSDebug.Log(card.ToString());
                }
            }

            return bombs;
        }

        private BombCard CreateBombCard()
        {
            var card = new BombCard();

            //speed
            var s = wave.BaseBombSpeed;
            var v = wave.BombSpeedVariance;
            card.Speed = s + Random.Range(s-v,s+v);

            //height to drop from
            card.SpawnY = zone.SpawnY;

            return card;
        }
        #endregion

        #region create minions
        private List<MinionCard> CreateMinions()
        {
            minions = new List<MinionCard>();

            if (wave.MinionCount > 0)
            {
                for (int m = 0; m < wave.MinionCount; m++)
                {
                    var card = CreateMinionCard();
                    minions.Add(card);
                    //MSDebug.Log(card.ToString());
                }
            }

            return minions;
        }

        private MinionCard CreateMinionCard()
        {
            var card = new MinionCard();

            card.Speed = wave.MinionSpeed;            
            card.Route = zone.GetMinionTrajectory();

            card.Salvos = CalculateMinionSalvos();

            //MissileCards remove themselves from remaining count

            return card;
        }

        private List<SalvoPlan> CalculateMinionSalvos()
        {
            List<SalvoPlan> salvos = new();
            int maxSalvos = Random.Range(0, wave.MaxMinionSalvos + 1);
            int missileCount = 0;

            if (maxSalvos > 0)
            {
                for (int i = 1; i < maxSalvos + 1; i++)
                {
                    var mCount = GetRndPayload(1, wave.MaxMissilesPerSubSalvo + 1, remainingMissiles - missileCount);

                    if (mCount > 0)
                    {
                        var missiles = CreateMissiles(mCount, true);
                        if(missiles.Count > 0)
                        {
                            var s = new SalvoPlan();
                            foreach(var m in missiles)
                            {
                                s.SalvoAmmo.Add(m);
                            }
                            subMissiles.AddRange(missiles);
                            missileCount += mCount;
                            salvos.Add(s);
                        }
                        
                    }
                }
            }

            return salvos;
        }

        private int CalculateMinionSalvos(out int missileCount)
        {
            int maxSalvos = Random.Range(0, wave.MaxMinionSalvos + 1);
            int salvoCount = 0;
            missileCount = 0;

            if(maxSalvos > 0)
            {
                for(int i = 1; i < maxSalvos+1; i++)
                {
                    var mCount = GetRndPayload(1,wave.MaxMissilesPerSubSalvo+1,remainingMissiles-missileCount);
                    
                    if(mCount > 0)
                    {
                        salvoCount++;
                        missileCount+= mCount;
                    }
                }
            }

            return salvoCount;
        }
        #endregion

        #region create splits
        private List<SplitCard> CreateSplits()
        {
            splits = new List<SplitCard>();
            int splitsCount = Mathf.RoundToInt(wave.MissileSplitProbability * remainingMissiles);

            for (int i = 0; i < splitsCount; i++)
            {
                if (remainingMissiles < 1) continue;
                var card = CreateSplitCard();
                splits.Add(card);
                //MSDebug.Log(card.ToString());
            }

            return splits;
        }

        private SplitCard CreateSplitCard()
        {
            var card = new SplitCard();

            card.Speed = wave.MissileSpeed;
            card.SetLaunchpos(zone.GetRandomMissileSpawnLocation());

            //payload
            int count = Mathf.Clamp(
                GetRndPayload(0, wave.MaxMissilesPerSubSalvo + 1, remainingMissiles),
                0, remainingMissiles);
            card.PayloadCount = count;
            card.Payload = CreateMissiles(count, true);
            subMissiles.AddRange(card.Payload);
            if (count > 0) card.DeployAltitude = zone.GetRandomMissileSplitAltitude();

            remainingMissiles --; // split counts towards total
            return card;
        }


        #endregion

        #region create missiles
        private List<MissileCard> CreateMissiles(int num, bool areSubMissiles)
        {
            var list = new List<MissileCard>();

            for (int i = 0; i < num; i++)
            {
                var card = CreateMissileCard(!areSubMissiles);
                list.Add(card);
                //if(inclLaunchPos) MSDebug.Log(card.ToString());
            }

            return list;
        }

        private MissileCard CreateMissileCard(bool inclLaunchPos)
        {
            var card = new MissileCard();

            card.Speed = wave.MissileSpeed;
            if(inclLaunchPos) 
                card.SetLaunchpos(zone.GetRandomMissileSpawnLocation());

            remainingMissiles --;
            return card;
        }
        #endregion

        #region create salvos
        private void GenerateSalvos()
        {
            salvos = new List<SalvoPlan>();
            bool hasAmmo = UnallocatedAmmo() > 0;

            var fuse = 50;

            while (hasAmmo && fuse > 0)
            {
                var unallocated = UnallocatedAmmo();
                var maxSalvo = wave.MaxSalvoSize;

                //create valid salvo size
                var salvoSize = Random.Range(1, maxSalvo + 1);
                if (salvoSize > maxSalvo) salvoSize = maxSalvo;
                if (salvoSize > unallocated) salvoSize = unallocated;

                if(salvoSize > 0) //else hasAmmo should be false!
                {
                    var plan = CreateSalvo(salvoSize, unallocated);
                    salvos.Add(plan);
                    //MSDebug.Log(plan.ToString());
                }

                hasAmmo = UnallocatedAmmo() > 0;
                fuse--;
            }

            //MSDebug.Log("fuse:" + fuse.ToString() +
                //" / unallocated=" + UnallocatedAmmo());
            
        }

        private int UnallocatedAmmo()
        {
            return missiles.Count + bombs.Count + splits.Count + minions.Count;
        }

        private SalvoPlan CreateSalvo(int size, int unallocatedAmmo)
        {
            var plan = new SalvoPlan();
            var list = new List<ISalvoAmmo>();

            for(int i = 1; i < size+1; i++)
            {
                var roll = Random.Range(1, unallocatedAmmo);
                ISalvoAmmo ammo = ChooseAndReturnISalvoAmmo(roll);
                if (ammo != null && !list.Contains(ammo)) list.Add(ammo);
            }

            //check for nulls
            //foreach(var item in list)
            //{
            //    if (item == null) MSDebug.Log($"null item!");
            //}

            plan.CreateSalvoPlan(list);
            return plan;
        }

        private ISalvoAmmo ChooseAndReturnISalvoAmmo(int roll)
        {
            ISalvoAmmo ammo;
            
            //pick missiles first
            if (roll <= missiles.Count)
            {
                ammo = missiles[0];
                if (ammo != null)
                {
                    missiles.RemoveAt(0);
                    return ammo;
                }
            }

            //then try splits
            if (roll <= (missiles.Count + splits.Count))
            {
                ammo = splits[0];
                if (ammo != null)
                {
                    splits.RemoveAt(0);
                    return ammo;
                }
            }

            //then try bombs
            if (roll <= missiles.Count + splits.Count + bombs.Count)
            {
                ammo = bombs[0];
                if (ammo != null)
                {
                    bombs.RemoveAt(0);
                    return ammo;
                }
            }

            //wrap up with minions
            if(minions.Count > 0)
            {
                ammo = minions[0];
                if (ammo != null)
                {
                    minions.RemoveAt(0);
                    return ammo;
                }
            }

            //MSDebug.Log($"roll={roll}");
            return null;
        }
        #endregion

        #region calcs
        private int GetRndPayload(int min, int max, int headroom)
        {
            var m = Random.Range(min, max);
            if (m > headroom) m = headroom;
            return m;
        }
        #endregion

    }

     
}
