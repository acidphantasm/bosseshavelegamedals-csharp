using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace BossesHaveLegaMedals;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
public class BossesHaveLegaMedalsOnLoad(
    BotTable botTable,
    BotConfig botConfig,
    LegaMedalsModConfig config,
    ConfigProvider configProvider)
    : IOnLoad
{
    private readonly Dictionary<string, bool> _addedToPool = new();

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        EditBots(config.LegaMedalChance, config.IncludeFollowers);
        configProvider.SettingsSaved = EditBots;

        return Task.CompletedTask;
    }

    private void EditBots(double chance, bool includeFollowers)
    {
        chance = Math.Clamp(chance, 0, 100);

        var guaranteedLoot = new Dictionary<string, Dictionary<MongoId, double>>(botConfig.GuaranteedLoot, botConfig.GuaranteedLoot.Comparer);
        foreach (var (key, botType) in botTable.Types)
        {
            if (botType is null)
            {
                continue;
            }

            var botName = key.ToLowerInvariant();
            var isBoss = botName.Contains("boss");
            if (!isBoss && !botName.Contains("follower"))
            {
                continue;
            }

            var rollChance = isBoss || includeFollowers ? chance : 0;
            EditLoot(guaranteedLoot, botName, botType.BotInventory.Items.Pockets, rollChance);

            if (botType.DifficultyVariants is null)
            {
                continue;
            }

            foreach (var (difficulty, variant) in botType.DifficultyVariants)
            {
                EditLoot(guaranteedLoot, $"{botName}/{difficulty}", variant.BotInventory.Items.Pockets, rollChance);
            }
        }

        botConfig.GuaranteedLoot = guaranteedLoot;
    }

    private void EditLoot(Dictionary<string, Dictionary<MongoId, double>> guaranteedLoot, string lootKey, Dictionary<MongoId, double> pockets, double chance)
    {
        guaranteedLoot.TryGetValue(lootKey, out var currentLoot);
        if (!_addedToPool.TryGetValue(lootKey, out var addedToPool))
        {
            if (currentLoot?.ContainsKey(ItemTpl.BARTER_LEGA_MEDAL) == true)
            {
                return;
            }

            addedToPool = pockets.TryAdd(ItemTpl.BARTER_LEGA_MEDAL, 1);
            _addedToPool.Add(lootKey, addedToPool);
        }

        var updatedLoot = currentLoot is null
            ? new Dictionary<MongoId, double>()
            : new Dictionary<MongoId, double>(currentLoot, currentLoot.Comparer);

        if (chance > 0 || addedToPool)
        {
            updatedLoot[ItemTpl.BARTER_LEGA_MEDAL] = chance;
        }
        else
        {
            updatedLoot.Remove(ItemTpl.BARTER_LEGA_MEDAL);
        }

        if (updatedLoot.Count > 0)
        {
            guaranteedLoot[lootKey] = updatedLoot;
        }
        else
        {
            guaranteedLoot.Remove(lootKey);
        }
    }
}
