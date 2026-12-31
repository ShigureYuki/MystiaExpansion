using MystiaExpansion.AssetManagement;
using System.IO.Compression;
using SgrMystia;
using SgrMystia.Network;
using System.Net;

if (args.Length == 0) throw new ArgumentException("Pass one or more ResourceExample zip paths, each in its own directory.");
foreach (var path in args) {
    using var z = ZipFile.OpenRead(path);
    var loaded = ResourcePackageLoader.LoadAllPackages(Path.GetDirectoryName(Path.GetFullPath(path)));
    if (loaded.Count != 1) {Environment.ExitCode=1; continue;}
    var pack = loaded.Single();
    using var asset = pack.AssetPackage;
    if (Path.GetFullPath(asset.ZipPath) != Path.GetFullPath(path)) throw new Exception("Unexpected selected version");
    var cfg = pack.Config;
    var meta = cfg.packInfo;
    if (meta.label != "ResourceExample" || !IdRangeValidator.VerifySignature(meta.label, 9000, 12999, meta.idSignature))
        throw new Exception("Example allocation not verified");
    if (IdRangeValidator.VerifySignature("other", 9000, 12999, meta.idSignature))
        throw new Exception("Unexpected issuer scope");
    if (meta.version == "0.14.4")
    {
        var debt = cfg.missionNodes.Single(m => m.isTimedMission);
        if (debt.missionFailedAction.ToString() != "Rewind" ||
            debt.missionTimeLimit?.triggerType.ToString() != "OnWorkEnd" ||
            debt.missionTimeLimit.time?.dayType.ToString() != "Relative" ||
            debt.missionTimeLimit.time.dayCalcType.ToString() != "Constant" ||
            debt.missionTimeLimit.time.day != 2 || debt.finishConditions.Single().amount != 10000)
            throw new Exception("Scarlet Contract repayment deadline");
        var rewards = cfg.missionNodes.SelectMany(m => m.rewards.Concat(m.postRewards))
            .Where(r => r.rewardType.ToString() == "GetFund").Select(r => r.id);
        if (!rewards.SequenceEqual(new[] {2500, 2500, 2500, 2500}))
            throw new Exception("Contract income");
        var tags = cfg.missionNodes.SelectMany(m => m.finishConditions)
            .Where(c => c.conditionType.ToString() == "SubmitByTags").OrderBy(c => c.amount)
            .Select(c => $"{c.amount}:{string.Join(",", c.tags)}");
        if (!tags.SequenceEqual(new[] {"2:17,20", "5:22,32"}))
            throw new Exception("Multi-tag deliveries");
    }
    await CheckTransport(cfg);
    var card = cfg.characters.Single(c => c.id == 9002).spellCard;
    if (!card.positiveSpell.OverrideIds().SequenceEqual(new[] {9000}) ||
        !card.negativeSpell.OverrideIds().SequenceEqual(new[] {2})) throw new Exception("overrideSpell");
    var mixed = new MystiaExpansion.Models.SpellConfig {overrideSpell=2,overrideSpells=[4,5]};
    if (!mixed.OverrideIds().SequenceEqual(new[] {4,5})) throw new Exception("overrideSpells");
    int files = 0;
    foreach (var entry in z.Entries.Where(e=>e.Length>0)) {
        if (asset.GetBytes(entry.FullName)?.Length != entry.Length) throw new Exception(entry.FullName);
        files++;
    }
    Console.WriteLine($"OK {cfg.packInfo.version}, {files} assets, guests {cfg.characters.Count}, foods {cfg.foods.Count}, recipes {cfg.recipes.Count}, clothes {cfg.clothes?.Count}, missions {cfg.missionNodes.Count}");
}
static async Task CheckTransport(MystiaExpansion.Models.ResourceConfig cfg)
{
    var db = new ResourceDataBase { DlcFlags = DlcPack.Core }.Expand();
    db.PackIds = [$"{cfg.packInfo.label}@{cfg.packInfo.version}"];
    db.Items.AddRange((cfg.items ?? []).Select(x => x.id));
    db.Ingredients.AddRange(cfg.ingredients.Select(x => x.id));
    db.Foods.AddRange(cfg.foods.Select(x => x.id));
    db.Recipes.AddRange(cfg.recipes.Select(x => x.id));
    db.Beverages.AddRange(cfg.beverages.Select(x => x.id));
    db.SpecialGuests.AddRange(cfg.characters.Where(x => x.type == "Special").Select(x => x.id));
    await using var server = new Server(new() { Address = IPAddress.Loopback, Port = 0 });
    await server.StartAsync();
    using var host = new Client();
    using var guest = new Client();
    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
    foreach (var client in new[] {host, guest})
    {
        var connect = client.ConnectAsync(server.Endpoint, new Player
        {
            Name = client == host ? "host" : "guest", Scene = Common.UI.Scene.MainScene, Stage = GameStage.MainMenu,
            Resources = client == host ? db.ToIncremental() : new() { DlcFlags = DlcPack.Core }
        }, deadline.Token);
        while (!connect.IsCompleted)
        {
            host.DispatchPending();
            guest.DispatchPending();
            await Task.Delay(10, deadline.Token);
        }
        await connect;
    }
    var copy = guest.State.Players.Single(p => p.Uid == host.Uid).Resources.Expand();
    if (!(cfg.items ?? []).All(x => copy.ItemAvailable(x.id)) || !copy.PackIds.SequenceEqual(db.PackIds) || !cfg.ingredients.All(x => copy.IngredientAvailable(x.id)) ||
        !cfg.foods.All(x => copy.FoodAvailable(x.id)) || !cfg.recipes.All(x => copy.RecipeAvailable(x.id)) ||
        !cfg.beverages.All(x => copy.BeverageAvailable(x.id)) ||
        !cfg.characters.Where(x => x.type == "Special").All(x => copy.SpecialGuestAvailable(x.id)))
        throw new Exception("Content lost during handshake");
}

// Stand in for BepInEx configuration, logging and Unity notifications.
class AutoLogAttribute : Attribute {}
static class Plugin { public static bool? ConfigSignatureCheck => true; }
static class Log {
    public static void LogError(string s)=>Console.WriteLine(s);
    public static void LogWarning(string s)=>Console.WriteLine(s);
    public static void LogMessage(string s){}
    public static void LogInfo(string s){}
}
static class Notify { public static void ShowExternOnMainThread(string s){} }
enum TextId { SignatureVerificationDisabled, ResourcePackageValidationFailed, ResourcePackageLoaded }
static class Text { public static string Get(this TextId id, params object[] args)=>id.ToString(); }
public static class SpellEx { public enum Type { Custom, Daiyousei, Koakuma, Custom_Reward } }
