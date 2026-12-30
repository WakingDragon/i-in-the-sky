using UnityEngine;

namespace BP.Juice
{
    public enum FloatDirection { Left, Right, Center }

    /// <summary>
    /// General settings for floating text function
    /// Can be set by any external thing.
    /// </summary>
    [System.Serializable]
    public class FloatingTextSettings
    {
        [field:SerializeField] 
        public float Lifespan { get; private set; } = 0.5f;

        [field:Header("size")]
        [field: SerializeField] 
        public float StartSize { get; private set; } = 1.0f;

        [field: SerializeField] 
        public AnimationCurve SizeOverLifetime { get; private set; }

        [field: Header("colour")]
        [field: SerializeField] 
        public Gradient ColOverLifetime { get; private set; }

        [field: Header("x movement")]
        [field: SerializeField]
        public FloatDirection FloatDir { get; private set; } = FloatDirection.Center;

        [field: SerializeField]
        public float Drift { get; private set; } = 18f;

        [field:SerializeField]
        public AnimationCurve DriftOverLife { get; private set; } =
        AnimationCurve.Linear(0f, 0f, 1f, 1f);

        [field: Header("y movement")]
        [field: SerializeField]
        public float Rise { get; private set; } = 45f;

        [field:SerializeField]
        public AnimationCurve RiseOverLife { get; private set; } =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        public float ScreenWidth { get; private set; }

        public void SetScreenWidth(float width) => ScreenWidth = width;

    }
}

