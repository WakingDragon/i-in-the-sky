using BP.MissileCommand;
using UnityEngine;

public class AutoDebugger : MonoBehaviour
{
    [SerializeField] private Levels levelsAsset;
    [SerializeField] private int startIndex = 0;
    [SerializeField] private int testCount = 10;

    void Start()
    {
        levelsAsset.AutoWaveGenerator.DebugAutoWaveGeneration(startIndex, testCount);
    }
}
