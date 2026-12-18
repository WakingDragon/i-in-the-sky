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
}
