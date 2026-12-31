using System;
using System.Collections.Generic;
using System.Linq;
using GamesByMalcs.Melvor2;
using GamesByMalcs.Melvor2.Core.InventoryWalletTransactions;
using GamesByMalcs.Melvor2.Entities;
using GamesByMalcs.Melvor2.Entities.Bank;
using GamesByMalcs.Melvor2.Entities.Farming;
using GamesByMalcs.Melvor2.Entities.Ranching;

namespace Aurora.Features;

internal sealed record Repair(ActiveRanchingEnclosure Pen, string Name, Charge[] Charges, string Price);

// Read fresh instances at the point of use. The view retains no plots, animals or bank entries.
internal sealed class Farm
{
    internal readonly ActiveFarmingPlot[] Plots;
    internal readonly ActiveRanchingLand[] Lands;
    internal readonly ActiveRanchingAnimal[] Animals;
    internal readonly Repair[] Repairs;
    internal readonly int Damage;
    internal readonly FarmingGrainMillComponent? Mill;
    private readonly BankEntity? bank;
    private readonly Game game;

    internal Farm(Game game, Words text)
    {
        this.game = game;
        var entities = game.Entities.GetAllObjects();
        bank = entities.OfType<BankEntity>().FirstOrDefault();
        var farm = entities.OfType<FarmingEntity>().FirstOrDefault();
        var ranch = entities.OfType<RanchingEntity>().FirstOrDefault();
        Plots = farm?.Passive.ActivePlots.Values.Where(p => p.IsPurchased).ToArray() ?? [];
        Mill = farm?.GrainMill;
        Lands = ranch?.Passive.ActiveLand.Values.Where(l => l.IsPurchased && l.ActiveEnclosure?.CurrentEnclosure != null)
            .OrderBy(l => l.Land.Id, StringComparer.Ordinal).ToArray() ?? [];
        Animals = Lands.SelectMany(l => l.ActiveEnclosure!.ActiveAnimals).ToArray();
        var available = new Dictionary<string, long>(StringComparer.Ordinal);
        var repairs = new List<Repair>();
        foreach (var land in Lands)
        {
            var pen = land.ActiveEnclosure!;
            if (pen.Maintenance >= 1 || !double.IsFinite(pen.Maintenance)) continue;
            Damage++;
            if (bank == null || ranch == null) continue;
            var built = pen.CurrentEnclosure!;
            var transaction = ranch.Passive.GetRepairCostsTransaction(built.Costs, pen.Maintenance);
            if (transaction.Validate() != InventoryWalletTransactionResult.Success) continue;
            var cost = transaction.GetSummary();
            var charges = new List<Charge>();
            var rows = new List<string>();
            string id = land.Land.Id + "/" + built.Id;
            void Add(string resource, string caption, long quantity, long balance)
            {
                if (quantity == 0) return;
                available.TryAdd(resource, balance);
                charges.Add(new Charge(id, resource, quantity, pen));
                rows.Add(caption + " × " + text.Amount(quantity));
            }
            foreach (var c in cost.Items.Removals)
                Add("i:" + c.Item.Id, c.Item.DisplayName.GetPluralText(c.Quantity), c.Quantity, bank.Inventory.GetQuantity(c.Item));
            foreach (var c in cost.Currencies.Removals)
                Add("c:" + c.Currency.Id, c.Currency.DisplayName.Text, c.Quantity, bank.Wallet.GetQuantity(c.Currency));
            // Several pens can compete for the last log. Preview only the subset payable together.
            var running = new Dictionary<string, long>(available, StringComparer.Ordinal);
            if (!charges.All(c => c.Quantity >= 0 && (running[c.Resource] -= c.Quantity) >= 0)) continue;
            available = running;
            if (charges.Count == 0) charges.Add(new Charge(id, "", 0, pen));
            repairs.Add(new Repair(pen, land.Land.DisplayName.Text, charges.ToArray(),
                rows.Count == 0 ? text.Amount(0) : string.Join("  ·  ", rows)));
        }
        Repairs = repairs.ToArray();
    }

    internal int Waterable => Plots.Count(p => p.CanWater);
    internal int Ripe => Plots.Count(p => p.CanHarvest);
    internal int Waiting => Animals.Count(a => a.WantsPets);

    private bool Ready => game.IsSaveLoaded && !game.Flags.IsOffline;

    internal int Water()
    {
        int done = 0;
        foreach (var plot in Plots)
        {
            if (!Ready) break;
            if (!plot.CanWater) continue;
            plot.Water();
            if (plot.IsWatered) done++;
        }
        return done;
    }

    internal int Harvest()
    {
        int done = 0;
        foreach (var plot in Plots)
        {
            if (!Ready) break;
            if (!plot.CanHarvest) continue;
            plot.Harvest();
            if (!plot.CanHarvest) done++;
        }
        return done;
    }

    internal int Pet()
    {
        int done = 0;
        foreach (var animal in Animals)
        {
            if (!Ready) break;
            if (!animal.WantsPets) continue;
            animal.Pet();
            if (!animal.WantsPets) done++;
        }
        return done;
    }

    internal int RepairConfirmed()
    {
        int done = 0;
        foreach (var item in Repairs)
        {
            if (!Ready) break;
            double before = item.Pen.Maintenance;
            item.Pen.Repair();
            if (item.Pen.Maintenance > before && item.Pen.Maintenance >= 1) done++;
        }
        return done;
    }

    internal IEnumerable<(string Label, int Count)> Supplies(int threshold)
    {
        if (bank == null) yield break;
        var visited = new HashSet<string>(StringComparer.Ordinal);
        foreach (var plot in Plots)
        {
            var active = plot.PlantedRecipe ?? plot.SelectedRecipe;
            if (active == null) continue;
            foreach (var input in active.Recipe.Ingredients.Items)
            {
                if (!visited.Add(input.Item.Id)) continue;
                int quantity = bank.Inventory.GetQuantity(input.Item);
                if (quantity < threshold) yield return (input.Item.DisplayName.GetPluralText(quantity), quantity);
            }
        }
    }
}
