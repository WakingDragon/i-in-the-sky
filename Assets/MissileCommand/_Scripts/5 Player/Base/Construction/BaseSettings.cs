using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class BaseSettings
    {
        [field: SerializeField] public BaseBuilder BaseManagerPrefab;
        [field: SerializeField] public BaseUnit PodPrefab;
        [field: SerializeField] public BaseUnit TowerPrefab;

        [field: SerializeField] 
        public float StartHealth { get; private set; } = 100f;

        [field: SerializeField] 
        public float StartShield { get; private set; } = 200f;
        [field: SerializeField] private float StartRegenPerSec = 5f;


        [field: SerializeField]
        public Vector3[] PodLocations = new Vector3[]
        {
            new Vector3(-26.7f, 0f, 0.1f),
            new Vector3(27.7f, 0f, 0.9f),
            new Vector3(-7.1f, 0f, -5.1f)
        };

        [field: SerializeField]
        public Vector3[] TowerLocations = new Vector3[]
        {
            new Vector3(0.2f, 0f, 4.5f)
        };

        public List<BaseUnitSnapshot> CreateStartBaseSnapshot()
        {
            var list = new List<BaseUnitSnapshot>();
            
            //towers
            foreach(var t in TowerLocations)
            {
                var tower = new BaseUnitSnapshot()
                {
                    Type = BaseType.Tower,
                    Position = t,
                    Health = StartHealth,
                    RegenPerSec = StartRegenPerSec
                };
                tower.SetShield(StartShield);
                list.Add(tower);
            }

            //lifepods
            foreach (var p in PodLocations)
            {
                var pod = new BaseUnitSnapshot()
                {
                    Type = BaseType.LifePod,
                    Position = p,
                    Health = StartHealth,
                    RegenPerSec = StartRegenPerSec
                };
                pod.SetShield(StartShield);
                list.Add(pod);
            }

            return list;
        }

        public BaseUnitSnapshot GetTowerParams()
        {
            var bus = new BaseUnitSnapshot()
            {
                Type = BaseType.Tower,
                Health = StartHealth
            };
            bus.SetShield(StartShield);
            return bus;
        }
    }
}
