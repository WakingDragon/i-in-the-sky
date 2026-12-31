using UnityEngine;

namespace BP.MissileCommand
{
    public interface IPlaceableBaseStuff 
    {
        UpgradeData Data { get; set; }
        void RemoveAndRepool();
    }
}
