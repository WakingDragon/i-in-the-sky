using UnityEngine;
using BP.Core.Foundation.Pooling;
using BP.Core.Foundation.Audio;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "AoeData", menuName = "BP/MissileCommand/AoeData")]
    public class AoeData : ScriptableObject
    {
        [field: SerializeField]
        public GameObject Prefab { get; private set; }

        [field: SerializeField]
        public AoECard DefaultCard { get; private set; }

        [field: SerializeField]
        public Dmg Damage { get; private set; }

        [field: SerializeField]
        public float Lifespan { get; private set; } = 5f;

        [field: SerializeField]
        public float StartRadius { get; private set; } = 2f;

        [field: SerializeField]
        public float MaxRadius { get; private set; } = 10f;

        [field: SerializeField]
        public AnimationCurve Curve { get; private set; } = new AnimationCurve(
            new Keyframe(0f, 0f, 2f, 2f),
            new Keyframe(0.5f, 1f, 0f, 0f),
            new Keyframe(1f, 0f, -2f, -2f)
            );

        [field: SerializeField]
        public AudioKey explosionSFX { get; private set; }

        [field: SerializeField]
        public VFXData explosionVFX { get; private set; }
    }
}
