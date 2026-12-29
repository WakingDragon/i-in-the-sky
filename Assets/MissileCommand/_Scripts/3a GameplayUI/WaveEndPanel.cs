using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    public class WaveEndPanel : UIToolkitPanel
    {
        public VisualElement Wrapper { get; private set; }
        private Button nextWaveBtn;
        private Label title, score, purge;
        private TallyDisplay missileTally, bombTally, minionTally;
        private TallyDisplay ammoTally, baseTally;
        private UIAudioStuff audioStuff;

        protected override void BindElements() 
        {
            Wrapper = Root.Q<VisualElement>("wrapper");
            nextWaveBtn = Root.Q<Button>("nextWaveBtn");

            nextWaveBtn.clicked += () => PlayerInputRouter.RequestNextWave();

            title = Root.Q<Label>("waveEndTitle");
            score = Root.Q<Label>("scoreTotal");
            purge = Root.Q<Label>("purgePercent");

            //enemy tallies
            missileTally = new TallyDisplay();
            missileTally.BindElements(
                Root,
                "missileTallyBox",
                "missilesIntercepted",
                "missileScore",
                "missilePurge");

            bombTally = new TallyDisplay();
            bombTally.BindElements(
                Root,
                "bombTallyBox",
                "bombsIntercepted",
                "bombScore",
                "bombPurge");

            minionTally = new TallyDisplay();
            minionTally.BindElements(
                Root,
                "minionTallyBox",
                "minionsIntercepted",
                "minionScore",
                "minionPurge");

            //player tallies
            ammoTally = new TallyDisplay();
            ammoTally.BindElements(
                Root,
                "ammoBonusBox",
                "ammoTitle",
                "ammoAmt",
                "ammoBonus");

            baseTally = new TallyDisplay();
            baseTally.BindElements(
                Root,
                "baseBonusBox",
                "baseTitle",
                "basesAmt",
                "basesBonus");
        }

        public void InjectUIAudioStuff(UIAudioStuff stuff)
        {
            audioStuff = stuff;
            audioStuff.RegisterBtn(nextWaveBtn);
        }

        //OnShow and OnHide suppressed in favour of using animated sequence providers below.

        public void SetWaveResult(WaveResult result)
        {
            title.text = $"wave {result.WaveNumber} completed!";

            //tallies
            missileTally.SetTally(result.MissileTally);
            bombTally.SetTally(result.BombTally);
            minionTally.SetTally(result.MinionTally);

            //player tallies
            ammoTally.SetTally(
                "AMMO REMAINING",
                result.RemainingAmmo,
                result.AmmoBonus
                );

            baseTally.SetTally(
                "LIFEPODS REMAINING",
                result.RemainingLifePods,
                result.PodsBonus
                );

            //scores
            purge.text = $"{FormatPurgeText(result.RareErfs)}%";
            score.text = $"{result.FinalScore.ToString("N0")}";
        }

        private string FormatPurgeText(float purge)
        {
            purge = purge * 100f;
            if (purge > 95f) return purge.ToString("F2");
            return purge.ToString("F0");
        }

        public Sequence ShowSequence()
        {
            var s = DOTween.Sequence();
            s.AppendCallback(() => Debug.Log("ShowSequence requested"));
            s.AppendInterval(3f);
            return s;
        }

        public Sequence HideSequence()
        {
            Debug.Log("HideSequence requested");
            var s = DOTween.Sequence();
            s.AppendInterval(1f);
            return s;
        }
    }
}
