using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class CarouselController : MonoBehaviour, IUIComponent
    {
        [SerializeField]
        private GameObject[] subCanvases;

        [SerializeField]
        private int defaultIndex = 0;

        private int currentIndex;

        public void Initialise(UICanvas canvas)
        {
            currentIndex = defaultIndex;
            SwapCanvas(defaultIndex);
        }        

        public void OnClickFwd()
        {
            currentIndex = (currentIndex + 1) % subCanvases.Length;
            SwapCanvas(currentIndex);
        }

        private void SwapCanvas(int newIndex)
        {
            if (subCanvases.Length <= 0) return;

            for (int i = 0; i < subCanvases.Length; i++)
            {
                ToggleCanvasVisibility(
                    subCanvases[i],
                    i == newIndex);
            }
        }

        private void ToggleCanvasVisibility(GameObject go, bool isVisible)
        {
            if (go != null)
            {
                go.SetActive(isVisible);
            }
        }
    }
}

