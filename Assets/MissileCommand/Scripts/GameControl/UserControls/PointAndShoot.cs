using BP.Core.InputSystem.MouseOnly;
using UnityEngine;
//using UnityEngine.EventSystems;

namespace BP.MissileCommand
{
    public class PointAndShoot : MonoBehaviour
    {
        private Camera mainCamera;
        private RectTransform reticule;
        private bool IsActive = true;

        private readonly Plane gameplayPlane =
            new Plane(Vector3.forward, Vector3.zero);

        private void Awake()
        {
            mainCamera = Camera.main;
            reticule = GetComponent<RectTransform>();
        }

        private void OnEnable()
        {
            MouseInput.PositionChanged += MoveReticule;
            MouseInput.LeftClicked += Fire;
            MouseInput.ModeChanged += ToggleReticuleAndCursor;
            
        }

        private void OnDisable()
        {
            MouseInput.PositionChanged -= MoveReticule;
            MouseInput.LeftClicked -= Fire;
            MouseInput.ModeChanged -= ToggleReticuleAndCursor;
        }

        private void MoveReticule(Vector2 screenPosition)
        {
            if (!IsActive) return;
            reticule.position = screenPosition;
        }

        private void ToggleReticuleAndCursor(MouseInputMode mode)
        {
            if(mode == MouseInputMode.UI)
            {
                Cursor.visible = true;
                reticule.gameObject.SetActive(false);
                IsActive = false;
            }
            else
            {
                Cursor.visible = false;
                reticule.gameObject.SetActive(true);
                IsActive = true;
            }
        }

        private void Fire()
        {
            //if (EventSystem.current != null &&
            //    EventSystem.current.IsPointerOverGameObject())
            //{
            //    return;
            //}

            Ray ray = mainCamera.ScreenPointToRay(
                MouseInput.Position);

            if (gameplayPlane.Raycast(ray, out float distance))
            {
                Vector3 target = ray.GetPoint(distance);
                target.z = 0f;

                
                MissileCommandPlayer.RequestFireCommand(target);
            }
        }
    }
}
