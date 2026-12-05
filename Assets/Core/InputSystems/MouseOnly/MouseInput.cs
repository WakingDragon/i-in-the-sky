using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BP.Core.InputSystem.MouseOnly
{
    public static class MouseInput
    {
        private static MouseControls controls;

        // Events
        public static event Action<Vector2> PositionChanged;
        public static event Action LeftClicked;
        public static event Action RightClicked;
        public static event Action<MouseInputMode> ModeChanged;

        // State
        public static bool IsInitialised => controls != null;
        public static bool GameplayEnabled =>
            IsInitialised && controls.Gameplay.enabled;
        public static MouseInputMode Mode { get; private set; }
        public static Vector2 Position =>
            Mouse.current != null
                ? Mouse.current.position.ReadValue()
                : Vector2.zero;

        # region Lifecycle
        public static void Initialise()
        {
            if (IsInitialised)
                return;

            controls = new MouseControls();

            controls.Gameplay.Point.performed += OnPoint;
            controls.Gameplay.LeftClick.performed += OnLeftClick;
            controls.Gameplay.RightClick.performed += OnRightClick;

            SetInputMode(MouseInputMode.Gameplay);
        }

        public static void Shutdown()
        {
            if (!IsInitialised)
                return;

            controls.Disable();

            controls.Gameplay.Point.performed -= OnPoint;
            controls.Gameplay.LeftClick.performed -= OnLeftClick;
            controls.Gameplay.RightClick.performed -= OnRightClick;

            controls.Dispose();
            controls = null;
        }
        #endregion

        // Action map management
        public static void SetInputMode(MouseInputMode mode)
        {
            if (!IsInitialised)
            {
                Debug.LogWarning("MouseInput is not initialised.");
                return;
            }

            Mode = mode;

            if (mode == MouseInputMode.Gameplay)
                controls.Gameplay.Enable();
            else
                controls.Gameplay.Disable();

            OnModeChanged(mode);
        }

        #region Input callbacks
        private static void OnModeChanged(
            MouseInputMode mode)
        {
            ModeChanged?.Invoke(mode);
        }

        private static void OnPoint(
            InputAction.CallbackContext context)
        {
            PositionChanged?.Invoke(
                context.ReadValue<Vector2>());
        }

        private static void OnLeftClick(
            InputAction.CallbackContext context)
        {
            LeftClicked?.Invoke();
        }

        private static void OnRightClick(
            InputAction.CallbackContext context)
        {
            RightClicked?.Invoke();
        }
        #endregion

        //connect UI system
        //public static void ConfigureUI(
        //    InputSystemUIInputModule module)
        //{
        //    if (!IsInitialised)
        //    {
        //        Debug.LogWarning("MouseInput is not initialised.");
        //        return;
        //    }

        //    module.actionsAsset = controls.asset;

        //    module.point = InputActionReference.Create(
        //        controls.UI.Point);

        //    module.leftClick = InputActionReference.Create(
        //        controls.UI.Click);

        //    module.rightClick = InputActionReference.Create(
        //        controls.UI.RightClick);

        //    module.scrollWheel = InputActionReference.Create(
        //        controls.UI.ScrollWheel);

        //    module.middleClick = null;
        //    module.move = null;
        //    module.submit = null;
        //    module.cancel = null;
        //}

        // Support Unity's disabled domain reload
        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Shutdown();

            PositionChanged = null;
            LeftClicked = null;
            RightClicked = null;
        }

    }
}