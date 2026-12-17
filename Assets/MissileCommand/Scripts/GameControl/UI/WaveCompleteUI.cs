using DG.Tweening;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// This is the UI entry-point for the sequencing.
    /// On initialisation it sets all the texts to zeros
    /// </summary>

    public class WaveCompleteUI : MonoBehaviour, IUIComponent
    {
        [SerializeField]
        private UIPopBox PopBox;

        [SerializeField]
        private FlashingTextAnimator titleComp;

        [Header("Tallies")]
        [SerializeField]
        private TallyRowUpdater missilesTally;

        [SerializeField]
        private TallyRowUpdater bombsTally;

        [SerializeField]
        private TallyRowUpdater minionsTally;

        [Header("Bonuses")]
        [SerializeField]
        private BonusRowUpdater ammoBonus;

        [SerializeField]
        private BonusRowUpdater baseBonus;

        #region lifecycle
        public void Initialise(UICanvas canvas)
        {
            PopBox.Initialise();
            titleComp.Initialise();
            missilesTally.Initialise();
            bombsTally.Initialise();
            minionsTally.Initialise();
            ammoBonus.Initialise();
            baseBonus.Initialise();
        }
        #endregion

        #region tallies
        public void SetWaveResult(WaveResult result)
        {
            titleComp.UpdateText($"WAVE {result.WaveNumber} COMPLETED!");
            //missilesTally.UpdateTally(result.MissilesIntercepted);
            //SetTally(missilesTally, result.MissilesIntercepted);
            //SetTally(bombsTally, result.BombsIntercepted);
            //SetTally(minionsTally, result.MinionsIntercepted);
            ammoBonus.SetBonus(result.RemainingAmmo, result.AmmoBonus);
            baseBonus.SetBonus(result.RemainingLifePods, result.PodsBonus);
        }

        private void SetTally(TallyRowUpdater tally, int qty)
        {
            tally.UpdateTally(qty);
            tally.gameObject.SetActive(qty > 0);
        }
        #endregion

        #region sequencing
        public Sequence Show(string title)
        {
            var s = DOTween.Sequence();
            s.Append(PopBox.PopIn());
            s.Append(titleComp.FlashIn());
            AppendTallySequence(s, missilesTally);
            AppendTallySequence(s, bombsTally);
            AppendTallySequence(s, minionsTally);
            s.AppendInterval(0.5f);
            s.Append(ammoBonus.FlashIn());
            s.Join(baseBonus.FlashIn()).SetDelay(0.5f);

            s.AppendInterval(4f);

            return s;
        }

        private void AppendTallySequence(Sequence s, TallyRowUpdater tally)
        {
            if(tally.ShowRow)
            {
                tally.gameObject.SetActive(true);
                s.Join(missilesTally.FlashIn()).SetDelay(0.6f);
            }
        }

        public Sequence Hide()
        {
            var s = DOTween.Sequence();
            s.Append(PopBox.PopOut());
            return s;
        }
        #endregion
    }
}
