using UnityEngine;
using BP.MissileCommand;
using BP.MissileCommand.UIToolkit;

public static class MSDebug
{
    private static DebugPanel panel;

    public static void Init(DebugPanel newPanel)
    {
        panel = newPanel;
    }

    public static void Log(string msg, bool overwrite = false)
    {
        if (!panel) return;

        panel.Debug(msg, overwrite);
    }

    //console logs
    public static void LogConsole(string msg)
    {
        Debug.Log(msg);
    }

    public static void LogWarning(string msg)
    {
        Debug.LogWarning(msg);
    }

    public static void LogError(string msg)
    {
        Debug.LogError(msg);
    }
}
