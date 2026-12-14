using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    public interface IPanelRootObserver
    {
        void InjectRoot(VisualElement root);
    }
}
