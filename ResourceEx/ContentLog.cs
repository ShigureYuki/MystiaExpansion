namespace MystiaExpansion;

internal static class ContentLog
{
    internal static void Info(string message) => Plugin.Instance.Log.LogInfo(message);
    internal static void Warning(string message) => Plugin.Instance.Log.LogWarning(message);
    internal static void Error(string message) => Plugin.Instance.Log.LogError(message);
    internal static void Debug(string message) => Plugin.Instance.Log.LogDebug(message);
}
