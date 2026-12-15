using BP.MissileCommand;
using UnityEngine;

public class AutoDebugger : MonoBehaviour
{
    [SerializeField] private AutoWaveDataParams autoTest;
    [SerializeField] private int startIndex = 0;
    [SerializeField] private int testCount = 10;
    void Start()
    {
        autoTest.DebugAutoWave(startIndex, testCount);
    }
}
