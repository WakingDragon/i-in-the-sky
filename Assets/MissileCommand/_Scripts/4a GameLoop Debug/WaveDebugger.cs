using BP.MissileCommand;
using BP.MissileCommand.UIToolkit;
using System.Collections;
using UnityEngine;

public class WaveDebugger : MonoBehaviour
{
    [SerializeField] private Levels levelsAsset;
    [SerializeField] private int startIndex = 0;
    [SerializeField] private int testCount = 10;
    [SerializeField] private EnemyLaunchZoneSettings zoneSettings;
    [SerializeField] private DebugPanel panel;
    private EnemyLaunchZone zone;
    private AttackPlanGenerator planner;

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        MSDebug.Init(panel);
        MSDebug.Log("Starting debug..", true);

        int upperWaveIndex = startIndex + testCount;

        zone = new EnemyLaunchZone();
        zone.Initialise(zoneSettings);
        planner = new AttackPlanGenerator();

        for (int i = startIndex; i < upperWaveIndex; i++)
        {
            //MSDebug.Log($"Level {i + 1} (index={i})...");
            var wave = levelsAsset.AutoWaveGenerator.CreateWaveData(i);
            MSDebug.Log(wave.ToString());
            zone.PrepareWave(wave.MaxMinionDepth);
            planner.GenerateAttackPlan(zone, wave);

            yield return new WaitForSeconds(.1f);
        }
    }
}
