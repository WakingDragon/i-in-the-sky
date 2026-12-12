using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class UICanvas : MonoBehaviour
    {
        [field:SerializeField]
        public AppState ActiveState { get; private set; }
        public event Action<bool> OnChangeVisibility;
        public bool IsVisible { get; private set; }

        public void Initialise()
        {
            var components = GetComponentsInChildren<IUIComponent>();

            foreach (var c in components)
            {
                c.Initialise(this);
            }
        }

        public void ToggleVisibility(bool isActive)
        {
            //Debug.Log($"{gameObject.name} setting to active={isActive}");
            gameObject.SetActive(isActive);
            OnChangeVisibility?.Invoke(isActive);
        }
    }
}


