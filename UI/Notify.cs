using System;
using System.Collections.Generic;
using System.Linq;
using Common.UI;
using SgrYuki;

namespace MystiaExpansion;

[AutoLog]
public static partial class Notify
{
    public static ReceivedObjectDisplayerController Instance => DEYU.Singletons.MonoSingleton<ReceivedObjectDisplayerController>.Instance;

    [OnMainThread]
    public static void Show(string text)
    {
        try
        {
            Log.InfoCaller(text);
            ReceivedObjectDisplayerController.Instance?.NotifyTextMessage(text);
        }
        catch
        {
            Log.WarningCaller($"notify {text} failed");
        }
    }

    [OnMainThread]
    public static void ShowExtern(string text)
    {
        Log.InfoCaller(text);
        NotifyOverlay.Show(text);
    }

    public static void ShowOnMainThread(string text)
    {
        PluginManager.Instance.RunOnMainThread(() => Show(text));
    }

    public static void ShowExternOnMainThread(string text)
    {
        PluginManager.Instance.RunOnMainThread(() => ShowExtern(text));
    }
}
