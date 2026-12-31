// Adapted from MetaMystia 37a7d28, Patches/RunTime/TrackedMissionDataPatch.cs
using GameData.Profile.SchedulerNodeCollection;
using GameData.RunTime.Common;
using HarmonyLib;

namespace MystiaExpansion.Patch;

[HarmonyPatch(typeof(RunTimeScheduler.TrackedMissionData))]
internal static class TrackedMissionDataPatch
{
    // 原版把相对天数当作绝对日。使用排程表的实际截止日，兼容读档后顺延的任务。
    [HarmonyPatch(nameof(RunTimeScheduler.TrackedMissionData.UpdateFinishStates))]
    [HarmonyPostfix]
    internal static void AfterUpdate(RunTimeScheduler.TrackedMissionData __instance)
    {
        if (RunTimeScheduler.CurrentGamePhase != RunTimeScheduler.GamePhase.WorkEnd ||
            !ResourceExManager.IsPackMission(__instance.missionLabel)) return;

        var mission = __instance.GetMissionReference();
        if (!mission.isTimedMission) return;
        var conditions = mission.finishCondition;
        for (int i = 0; i < conditions.Length; i++)
        {
            var condition = conditions[i];
            if (condition.conditionType != MissionNode.FinishCondition.ConditionType.BillRepayment) continue;
            __instance.conditionFinishStates[i] =
                RunTimeScheduler.FindMissionTriggerTime(__instance) == RunTimePlayerData.GetDay().CorrectedDay &&
                RunTimePlayerData.GetFund() >= condition.amount;
        }
    }
}
