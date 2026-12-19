using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "VFXData", menuName = "BP/MissileCommand/VFX Data")]
    public class VFXData : ScriptableObject
    {
        [field:SerializeField]
        public GameObject vfxPrefab { get; private set; }

        [SerializeField] private bool autoRepool = true;
        [SerializeField] private float repoolTime = 1f;

        public VFXInstance Play(Vector3 position, Transform parent = null)
        {
            var i = Pooler.Acquire<VFXInstance>(
                        vfxPrefab,
                        position,
                        Quaternion.identity,
                        parent);
            if(!i.IsInitialised) i.Initialise(autoRepool, repoolTime);
            i.Play();
            return i;
        }
    }
}
