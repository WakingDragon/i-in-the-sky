using UnityEngine;
using System.Collections.Generic;

namespace BP.MissileCommand
{
    /// <summary>
    /// Plans the wave's attacks
    /// generates a Queue of Salvos where each Salvo has a list of Ammo and each Ammo has key data included.
    /// this could be just a static function, or a static class
    /// </summary>
    public class AttackPlanGenerator
    {

        private EnemyLaunchZone zone;
        private WaveData wave;

        private int totalMissiles, remainingMissiles;

        private List<MissileCard> missiles;
        private List<SplitterCard> splits;
        private List<BombCard> bombs;
        private List<MinionCard> minions;

        //#region lifecycle
        //public void Initialise(EnemyLaunchZone launchZone)
        //{
        //    this.launchZone = launchZone;
        //}
        //#endregion

        public void GenerateAttackPlan(
            EnemyLaunchZone zone,
            WaveData wave
            )
        {
            //TODO - if we store the cards as references, we need to destroy them at the start of each wave i.e. for each new plan
            this.wave = wave;
            this.zone = zone;
            missiles = new List<MissileCard>(); //create at start as used by minions/splits
            

            //set the starting point and subtract 'used' missiles from there
            totalMissiles = wave.MissileCount;
            remainingMissiles = totalMissiles;

            //minions first
            minions = CreateMinions();

            //splitters 2nd
            splits = CreateSplits();

            MSDebug.Log($"remainingMissiles after minions+splits:{remainingMissiles}");

            //bombs - just to get them done

            //missiles
            missiles.AddRange(CreateMissiles(remainingMissiles,true));


            MSDebug.Log($"Done:totalmissiles:{totalMissiles}, remainingMissiles:{remainingMissiles}");
        }

        #region minions
        private List<MinionCard> CreateMinions()
        {
            minions = new List<MinionCard>();

            if (wave.MinionCount > 0)
            {
                for (int m = 0; m < wave.MinionCount; m++)
                {
                    var card = CreateMinionCard();
                    minions.Add(card);
                    MSDebug.Log(card.ToString());
                }
            }

            return minions;
        }

        private MinionCard CreateMinionCard()
        {
            var card = new MinionCard();

            card.Speed = wave.MinionSpeed;            
            card.Route = zone.GetMinionTrajectory();

            //payload
            int salvoCount = Random.Range(0, wave.MaxMinionSalvos +1);
            int count = 0;
            for (int s = 0; s < salvoCount; s++)
            {
                count += Mathf.Clamp(
                GetRndPayload(0, wave.MaxMissilesPerSubSalvo + 1, remainingMissiles),
                0, remainingMissiles);
            }
            card.SalvoCount = salvoCount;
            card.PayloadCount = count;
            card.Payload = CreateMissiles(count, false);

            //MissileCards remove themselves from remaining count

            return card;
        }
        #endregion

        #region splits
        private List<SplitterCard> CreateSplits()
        {
            splits = new List<SplitterCard>();
            int splitsCount = Mathf.RoundToInt(wave.MissileSplitProbability * remainingMissiles);

            for (int i = 0; i < splitsCount; i++)
            {
                var card = CreateSplitCard();
                splits.Add(card);
                MSDebug.Log(card.ToString());
            }

            return splits;
        }

        private SplitterCard CreateSplitCard()
        {
            var card = new SplitterCard();

            card.Speed = wave.MissileSpeed;
            card.Launchpos = zone.GetRandomMissileSpawnLocation();

            //payload
            int count = Mathf.Clamp(
                GetRndPayload(0, wave.MaxMissilesPerSubSalvo + 1, remainingMissiles),
                0, remainingMissiles);
            card.PayloadCount = count;
            card.Payload = CreateMissiles(count, false);
            if (count > 0) card.DeployAltitude = zone.GetRandomMissileSplitAltitude();

            remainingMissiles -= card.PayloadCount + 1; // split counts towards total
            return card;
        }


        #endregion

        #region missiles
        private List<MissileCard> CreateMissiles(int num, bool inclLaunchPos)
        {
            var list = new List<MissileCard>();

            for (int i = 0; i < num; i++)
            {
                var card = CreateMissileCard(inclLaunchPos);
                list.Add(card);
            }

            return list;
        }

        private MissileCard CreateMissileCard(bool inclLaunchPos)
        {
            var card = new MissileCard();

            card.Speed = wave.MissileSpeed;
            if(inclLaunchPos) 
                card.Launchpos = zone.GetRandomMissileSpawnLocation();

            remainingMissiles --;
            //Debug.Log(card.ToString());
            return card;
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

    public interface ITakesSubSalvo
    {

    }

    public class SubSalvoCard
    {

    }

    public class MinionCard
    {
        public Trajectory Route;
        public float Speed;
        public int PayloadCount; //always standard missiles
        public int SalvoCount;
        public List<MissileCard> Payload;

        public override string ToString()
        {
            return "minion/speed:" + Speed +
                ", SalvoCount:" + SalvoCount +
                ",list.count:" + Payload.Count +
                ",route:" + Route.ToString();
        }
    }

    public class SplitterCard
    {
        public Vector3 Launchpos;
        public float DeployAltitude = 0f;
        public float Speed;
        public int PayloadCount; //always standard missiles
        public List<MissileCard> Payload;

        public override string ToString()
        {
            return "split/deployAlt:" + DeployAltitude +
                ",speed:" + Speed +
                ",payload.count:" + Payload.Count +
                ",launchpos:" + Launchpos;
        }
    }

    public class MissileCard
    {
        public Vector3 Launchpos;
        public float Speed;
    }

    public class BombCard
    {
        public float Speed;
    }

    public struct Trajectory
    {
        public Vector3 Start;
        public Vector3 Target;
        public float Distance;

        public override string ToString()
        {
            return "[trajectory/start:" + Start +
                ",target:" + Target +
                ",dist:" + Distance +
                "]";
        }

    }
}
