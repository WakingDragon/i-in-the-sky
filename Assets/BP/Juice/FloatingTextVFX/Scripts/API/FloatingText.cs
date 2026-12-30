using UnityEngine;
using BP.Juice.FloatingTextVFX;
using System.Collections.Generic;

namespace BP.Juice
{
    /// <summary>
    /// caller needs to add BP.FX to usings. This function adds all the internal usings required
    /// requires EventSystem in the scene
    /// </summary>
    public class FloatingText : MonoBehaviour
    {
        public static FloatingText Instance { get; private set; }
        private RectTransform rect;
        private Camera cam;

        [SerializeField] private FloatingTextItem prefab;

        [SerializeField]
        private FloatingTextSettings settings = new();

        private Queue<FloatingTextItem> available = new();
        private List<FloatingTextItem> inUse = new();

        #region lifecycle
        private void Awake()
        {
            if(Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            else
            {
                Instance = this;
            }

            rect = GetComponent<RectTransform>();
            SetGlobalValues();
        }

        public void InjectSettings(FloatingTextSettings settings)
        {
            this.settings = settings;
            SetGlobalValues();
        }

        private void SetGlobalValues()
        {
            settings.SetScreenWidth(Screen.width);
            if (cam == null) cam = Camera.main;
        }
        #endregion

        #region callers
        public void Play(string text, Vector3 worldStartPos)
        {
            Play(text, worldStartPos, settings.ColOverLifetime);
        }

        public void Play(string text, Vector3 worldStartPos, Gradient colOverLife)
        {
            var fti = Acquire();
            fti.Prepare(text, WorldToCameraPos(worldStartPos), colOverLife);
            fti.Play();
        }
        private Vector2 WorldToCameraPos(Vector3 worldStartPos)
        {
            Vector2 screenPoint = cam.WorldToScreenPoint(worldStartPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rect, screenPoint, null, out Vector2 localPoint);
            return localPoint;
        }
        #endregion


        #region instances and pool
        private FloatingTextItem Acquire()
        {
            if (available.Count > 0)
            {
                return available.Dequeue();
            }
            else
            {
                return CreateInstance();
            }
        }

        private FloatingTextItem CreateInstance()
        {
            var fti = Instantiate(prefab, rect);
            fti.Initialise(this,settings);
            return fti;
        }

        //requested by the FTI iteself
        public void ItemRequestsRepool(FloatingTextItem item)
        {
            item.Repack(); //sets active=false
            ReturnToPool(item);
        }

        private void ReturnToPool(FloatingTextItem item)
        {
            if(inUse.Contains(item)) inUse.Remove(item);
            if (!available.Contains(item)) available.Enqueue(item);
        }
        #endregion
    }
}

