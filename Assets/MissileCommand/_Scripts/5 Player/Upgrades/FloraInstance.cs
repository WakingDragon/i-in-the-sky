using UnityEngine;
using DG.Tweening;
using System.Collections;
using BP.Core.Foundation.Pooling;

namespace BP.MissileCommand
{
    public class FloraInstance : MonoBehaviour, IRegenerator, IPlaceableBaseStuff, IRegenBonusProvider
    {
        [SerializeField] private Transform model;
        [SerializeField] private float modelScale = 15f;
        [SerializeField] private float growDuration = 1f;
        private Sequence growth;

        public UpgradeData Data { get; set; }
        private EcoData ecoData;
        public Vector3 Position => transform.position;
        public bool IsRegenerating => true;

        public float RegenPerSec => CalculateRegen();

        public float Bonus => ecoData.Bonus;

        public EcoItemBonusCondition BonusCondition => ecoData.BonusCondition;

        public void Initialise(UpgradeData data)
        {
            Data = data;
            if(data is EcoData) ecoData = (EcoData)data;
        }

        private float CalculateRegen()
        {
            if (Data == null) return 0f;
            return Data.BaseRegenPerSec;
        }

        public IEnumerator GrowIn()
        {
            growth?.Kill();
            var restingScale = new Vector3(modelScale, modelScale, modelScale);

            //local function
            Vector3 Scale(float width, float height) =>
                Vector3.Scale(restingScale, new Vector3(width, height, width));

            model.localScale = Scale(0.02f, 0.02f);

            //anim
            growth = DOTween.Sequence();

            // Shoot up tall and narrow.
            growth.Append(model.DOScale(Scale(0.82f, 1.5f), growDuration * 0.35f)
                .SetEase(Ease.OutCubic));

            // Squash down and spread out.
            growth.Append(model.DOScale(Scale(1.5f, 0.84f), growDuration * 0.18f)
                .SetEase(Ease.InOutSine));

            // Spring back with progressively smaller wobbles.
            growth.Append(model.DOScale(restingScale, growDuration * 0.5f)
                .SetEase(Ease.OutElastic, 4f, 0.5f));

            yield return growth.WaitForCompletion();

            GameStats.Regen.RegisterRegenerator(this);
        }

        private void OnDestroy()
        {
            if(GameStats.Regen != null) GameStats.Regen.UnregisterRegenerator(this);
        }

        public void RemoveAndRepool()
        {
            GameStats.Regen.UnregisterRegenerator(this);
            Pooler.Release(gameObject);
        }
    }
}
