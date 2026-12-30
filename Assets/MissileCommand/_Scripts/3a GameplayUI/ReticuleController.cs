using BP.Core.InputSystem.MouseOnly;
using UnityEngine;

namespace BP.MissileCommand
{
    public class ReticuleController : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)]
        private float blockedBottomFraction = 0.05f;
        private float blockedYLimit;
        private ReticulePanel reticule;

        private Camera mainCamera;
        private bool isActive = true;

        private readonly Plane gameplayPlane =
            new Plane(Vector3.forward, Vector3.zero);

        private void Awake()
        {
            mainCamera = Camera.main;
            reticule = GetComponent<ReticulePanel>();

            MouseInput.PositionChanged += MoveReticule;
            MouseInput.LeftClicked += Fire;
            MouseInput.ModeChanged += ToggleReticuleAndCursor;

            blockedYLimit = Screen.height * blockedBottomFraction;
        }

        private void OnDestroy()
        {
            MouseInput.PositionChanged -= MoveReticule;
            MouseInput.LeftClicked -= Fire;
            MouseInput.ModeChanged -= ToggleReticuleAndCursor;
        }

        private void MoveReticule(Vector2 screenPosition)
        {
            if (!isActive) return;

            reticule.SetScreenPosition(screenPosition);
        }

        private void ToggleReticuleAndCursor(MouseInputMode mode)
        {
            isActive = mode != MouseInputMode.UI;
            Cursor.visible = !isActive;
            reticule.Toggle(isActive);

            if (isActive)
            {
                reticule.SetScreenPosition(MouseInput.Position);
            }
        }

        private void Fire()
        {
            if (!isActive) return;

            Vector2 mousePos = MouseInput.Position;
            if (mousePos.y < blockedYLimit) return;

            Ray ray = mainCamera.ScreenPointToRay(mousePos);

            if (gameplayPlane.Raycast(ray, out float distance))
            {
                Vector3 target = ray.GetPoint(distance);
                target.z = 0f;

                GameControl.Instance.Input.RequestFireCommand(target);
            }
        }
    }
}