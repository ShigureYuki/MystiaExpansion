using GameData.RunTime.Common;


namespace MystiaExpansion;

public static partial class ResourceExManager
{

    public static void LogNotLoadedSchedulerData()
    {
        var notLoadedDLCSchedulerSaveData = RunTimePlayerData.NotLoadedDLCSchedulerSaveData;
        foreach (var kvp in notLoadedDLCSchedulerSaveData)
        {
            var dlcLabel = kvp.Key;
            var dlcData = kvp.Value;
            Log.Warning($"DLC: {dlcLabel}");
            Log.Warning($"finishedEvents count: {dlcData.finishedEvents.Count}");
            foreach (var finishedEvent in dlcData.finishedEvents)
            {
                Log.Warning($"  - {finishedEvent}");
            }
            Log.Warning($"finishedMissions count: {dlcData.finishedMissions.Count}");
            foreach (var finishedMission in dlcData.finishedMissions)
            {
                Log.Warning($"  - {finishedMission}");
            }
            Log.Warning($"scheduledEvents count: {dlcData.scheduledEvents.Count}");
            foreach (var scheduledEvent in dlcData.scheduledEvents)
            {
                Log.Warning($"  - {scheduledEvent}");
            }
            Log.Warning($"allTrackingMissions count: {dlcData.allTrackingMissions.Count}");
            foreach (var allTrackingMission in dlcData.allTrackingMissions)
            {
                Log.Warning($"  - {allTrackingMission}");
            }
        }
    }
    private static void CheckAndReloadSchedulerData() => ResourceEx.Registries.SchedulerDataRecovery.CheckAndReloadSchedulerData();
}
