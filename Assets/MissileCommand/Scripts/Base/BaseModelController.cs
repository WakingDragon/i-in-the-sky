using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseModelController : MonoBehaviour
    {
        [SerializeField]
        private GameObject Shielded;

        [SerializeField]
        private GameObject Unshielded;

        [SerializeField]
        private GameObject Ruined;

        private IBaseHealthNotifier healthNotifier;

        private void Awake()
        {
            healthNotifier = GetComponent<IBaseHealthNotifier>();
            if (healthNotifier != null)
                healthNotifier.HealthChanged += SwapModel;
        }

        public void SwapModel(BaseHealthState state)
        {
            switch (state)
            {
                case BaseHealthState.Shielded:
                    ToggleModel(Shielded, true);
                    ToggleModel(Unshielded, false);
                    ToggleModel(Ruined, false);
                    break;

                case BaseHealthState.Unshielded:
                    ToggleModel(Shielded, false);
                    ToggleModel(Unshielded, true);
                    ToggleModel(Ruined, false);
                    break;

                case BaseHealthState.Ruined:
                    ToggleModel(Shielded, false);
                    ToggleModel(Unshielded, false);
                    ToggleModel(Ruined, true);
                    break;
            }
        }

        private void ToggleModel(GameObject model, bool setActive)
        {
            model.SetActive(setActive);
        }
    }
}
