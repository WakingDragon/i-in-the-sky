using UnityEngine;

namespace BP.MissileCommand
{
    public class SettingsBtn : MonoBehaviour
    {
        public void SettingsClicked()
        {
            PlayerInputRouter.RequestSettings();
        }
    }
}
