using System.Reflection;
using SgrYuki;

namespace MystiaExpansion;

[AutoLog]
public static partial class Notify
{
    static MethodInfo NotifyOverlayShowMethod;

    public static void InitShowMethod()
    {
        NotifyOverlayShowMethod = Plugin.SgrMystiaInfo?.Instance?.GetType().Assembly?.GetType("SgrYuki.NotifyOverlay")?.GetMethod("Show", BindingFlags.Public | BindingFlags.Static, [typeof(string), typeof(float)]);
        if (NotifyOverlayShowMethod != null)
        {
            Log.Info("Successfully found SgrYuki.NotifyOverlay.Show method, using it for notifications");
        }
        else
        {
            Log.Warning("Failed to find SgrYuki.NotifyOverlay.Show method, falling back to internal NotifyOverlay.Show");
        }
    }

    [OnMainThread]
    public static void Show(string text) => ShowExtern(text);

    [OnMainThread]
    public static void ShowExtern(string text)
    {
        Log.InfoCaller(text);
        if (NotifyOverlayShowMethod != null)
        {
            NotifyOverlayShowMethod.Invoke(null, [text, 8f]);
        }
        else
        {
            NotifyOverlay.Show(text);
        }
    }

    public static void ShowExternOnMainThread(string text)
    {
        CommandScheduler.EnqueueWithNoCondition(() => ShowExtern(text));
    }
}
