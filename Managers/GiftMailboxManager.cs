// Adapted from MetaMystia 37a7d28, Managers/GiftMailboxManager.cs
using System.Linq;

using Il2CppInterop.Runtime;

using Common.UI;
using DayScene.UI;
using GameData.RunTime.Common;

using MystiaExpansion.ResourceEx.Registries;
using MystiaExpansion.UI;

using static MystiaExpansion.UI.DaySceneSelectionMenu;

namespace MystiaExpansion;

public static class GiftMailboxManager
{
    private static readonly DaySceneSelectionItem CollabMenuItem = new();

    internal static DaySceneChatSelectionPannel.GetSelectionConfigurationCallback CollabMenuSelection => CollabMenuItem.Set(
        () => "礼物信箱",
        () => GiftRegistry.Mailboxes.Count > 0,
        OpenMailboxMenu);

    public static void OpenMailboxMenu() => OpenSelectionMenu(
        BuildSelectionItems(
            GiftRegistry.Mailboxes,
            mailbox => string.IsNullOrWhiteSpace(mailbox.Package.Config.packInfo?.name)
                ? mailbox.Package.PackageName
                : mailbox.Package.Config.packInfo.name,
            _ => true,
            OpenGiftMenu),
        CloseEndButton);

    private static void OpenGiftMenu(GiftRegistry.Mailbox mailbox) => OpenSelectionMenu(
        BuildSelectionItems(
            Enumerable.Range(0, mailbox.Gifts.Count),
            index => string.IsNullOrWhiteSpace(mailbox.Gifts[index]?.title)
                ? "无效礼物"
                : mailbox.Gifts[index].title,
            index => mailbox.Available[index] && GiftRegistry.TryResolveGift(mailbox, index, out _),
            index => PlayGiftDialog(mailbox, index)),
        BackTo(OpenMailboxMenu),
        BackButtonKey);

    private static void PlayGiftDialog(GiftRegistry.Mailbox mailbox, int index)
    {
        if (!GiftRegistry.TryResolveGift(mailbox, index, out var dialog)) return;

        var gift = mailbox.Gifts[index];
        var product = GiftRegistry.GetProduct(gift);
        bool finished = false;
        UniversalGameManager.OpenDialogMenu(
            dialog,
            onFinishCallback: DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(() =>
            {
                if (finished) return;
                finished = true;

                if (!gift.allowRepeat && product.GetAmountInStorage() > 0) return;

                product.SendToStorage(suppressCallbacks: false);
                ContentLog.Info($"[{mailbox.Package.PackageName}] Gift claimed: {gift.title}, {product.productType}={product.productId} x{product.productAmount}");
            }),
            overrideReplaceTextCallback: ResourceExManager.GetOverrideReplaceTextCallback(dialog));
    }
}
