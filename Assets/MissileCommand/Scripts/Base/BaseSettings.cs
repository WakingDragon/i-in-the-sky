using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class BaseSettings
    {
        [field: SerializeField]
        public BaseManager BaseManagerPrefab;

        [field: SerializeField]
        public BaseUnit PodPrefab;

        [field: SerializeField]
        public Vector3[] PodLocations = new Vector3[]
        {
            new Vector3(-26.7f, 0f, 0.1f),
            new Vector3(27.7f, 0f, 0.9f),
            new Vector3(-7.1f, 0f, -5.1f)
        };

        [field: SerializeField]
        public BaseUnit TowerPrefab;

        [field: SerializeField]
        public Vector3[] TowerLocations = new Vector3[]
        {
            new Vector3(0.2f, 0f, 4.5f)
        };
    }
}
