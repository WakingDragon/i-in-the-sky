using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    public class TallyDisplay
    {
        private VisualElement box;
        private Label text1Label, text2Label, text3Label;

        public void BindElements(
            VisualElement root,
            string boxId,
            string text1Id,
            string text2Id,
            string text3Id)
        {
            box = root.Q<VisualElement>(boxId);
            text1Label = root.Q<Label>(text1Id);
            text2Label = root.Q<Label>(text2Id);
            text3Label = root.Q<Label>(text3Id);
        }

        public void SetTally(Tally tally)
        {
            ToggleVisibility(tally.Launched > 0);

            text1Label.text = $"{tally.Intercepted} / {tally.Launched}";
            text2Label.text = $"{tally.Score} PTS";
            text3Label.text = $"{tally.Purge} PURGE";
        }

        public void SetTally(
            string label,
            int remaining,
            int score)
        {
            ToggleVisibility(true);

            text1Label.text = $"{label}";
            text2Label.text = $"X {remaining}";
            text3Label.text = $"+ {score} PTS";
        }

        private void ToggleVisibility(bool isVisible)
        {
            if(isVisible)
            {
                box.style.display = DisplayStyle.Flex;
            }
            else
            {
                box.style.display = DisplayStyle.None;
            }
            
        }
    }
}
