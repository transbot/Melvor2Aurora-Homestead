using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using GamesByMalcs.Melvor2;
using GamesByMalcs.Melvor2.Core;

namespace Aurora.Features;

internal sealed class Feature
{
    private sealed class FarmView { internal int Threshold = 15; }
    private static readonly ConditionalWeakTable<Game, FarmView> Preferences = new();
    private readonly Words text;
    private readonly RepairReview review = new();
    private readonly Label summary = Sheet.Caption("", Sheet.Mint, 20);
    private readonly Label result = Sheet.Caption("", Sheet.Gold);
    private readonly Label quote = Sheet.Caption("", Sheet.Gold);
    private readonly Label field = Sheet.Caption("");
    private readonly Label ranch = Sheet.Caption("");
    private readonly Label mill = Sheet.Caption("", Sheet.Muted);
    private readonly Label supplies = Sheet.Caption("", Sheet.Gold);
    private readonly SpinBox threshold = new() { Name = "SeedThreshold", MinValue = 0, MaxValue = int.MaxValue, Step = 1 };
    private readonly Button water, harvest, pet, repair, cancel;
    private readonly GridContainer grid = new() { Columns = 2 };

    internal Feature(Sheet sheet, Action<Action<Game>> run)
    {
        text = sheet.Text;
        var top = sheet.Card();
        top.AddChild(summary);
        grid.AddThemeConstantOverride("h_separation", 10);
        grid.AddThemeConstantOverride("v_separation", 10);
        grid.Resized += () => grid.Columns = grid.Size.X < 600 ? 1 : 2;
        top.AddChild(grid);
        Button Bind(string name, Action<Farm> action)
        {
            var button = Sheet.ActionButton(name, () => run(game =>
            {
                if (name != "Repair") review.Cancel();
                action(new Farm(game, text));
            }));
            button.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            grid.AddChild(button);
            return button;
        }
        water = Bind("Water", farm => Feedback("feedback.watered", farm.Water()));
        harvest = Bind("Harvest", farm =>
        {
            int harvested = farm.Harvest();
            if (farm.Ripe > 0) Feedback("feedback.harvest_space", harvested, farm.Ripe);
            else Feedback("feedback.harvested", harvested);
        });
        pet = Bind("Pet", farm => Feedback("feedback.petted", farm.Pet()));
        repair = Bind("Repair", Repair);
        quote.Name = "Quote";
        top.AddChild(quote);
        cancel = Sheet.ActionButton("CancelRepair", () => run(_ => review.Cancel()));
        cancel.Text = text["cancel"];
        top.AddChild(cancel);
        top.AddChild(result);
        var crops = sheet.Card();
        crops.AddChild(Sheet.Caption(text["section.farm_list"], Sheet.Gold, 20));
        crops.AddChild(field);
        crops.AddChild(mill);
        var row = new HBoxContainer();
        var label = Sheet.Caption(text["seed.threshold_label"], Sheet.Muted);
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        row.AddChild(label);
        Sheet.InputField(threshold.GetLineEdit());
        threshold.CustomMinimumSize = new Vector2(160, 42);
        threshold.ValueChanged += value => run(game => Preferences.GetOrCreateValue(game).Threshold = (int)value);
        row.AddChild(threshold);
        crops.AddChild(row);
        crops.AddChild(supplies);
        var pens = sheet.Card();
        pens.AddChild(Sheet.Caption(text["section.ranch_list"], Sheet.Gold, 20));
        pens.AddChild(ranch);
    }

    private void Feedback(string key, params object[] values) => result.Text = text.Format(key, values);

    private void Repair(Farm farm)
    {
        result.Text = "";
        if (review.Approve(farm.Repairs.SelectMany(p => p.Charges)))
        {
            int count = farm.RepairConfirmed();
            if (count > 0) Feedback("feedback.repaired", count);
            else Feedback("btn.repair_unaffordable_tip");
        }
        else if (review.IsPending)
        {
            quote.Text = text["repair.cost"] + "\n" + string.Join("\n", farm.Repairs.Select(p => p.Name + "   ·   " + p.Price));
        }
    }

    internal void Refresh(Game game)
    {
        var farm = new Farm(game, text);
        summary.Text = text.Format("summary.cards", farm.Waiting, farm.Animals.Count(a => a.IsSick),
            farm.Ripe, farm.Waterable, farm.Damage);
        Set(water, farm.Waterable, "water");
        Set(harvest, farm.Ripe, "harvest");
        Set(pet, farm.Waiting, "pet");
        Set(repair, farm.Repairs.Length, "repair");
        review.InvalidateIfChanged(farm.Repairs.SelectMany(p => p.Charges));
        if (farm.Repairs.Length == 0)
        {
            review.Cancel();
            if (farm.Damage > 0)
            {
                repair.Text = text.Format("btn.repair_unaffordable", farm.Damage);
                repair.TooltipText = text["btn.repair_unaffordable_tip"];
            }
        }
        if (review.IsPending) repair.Text = repair.TooltipText = text["repair.review"];
        quote.Visible = cancel.Visible = review.IsPending;
        result.Visible = result.Text.Length > 0;
        int warning = Preferences.GetOrCreateValue(game).Threshold;
        threshold.SetValueNoSignal(warning);
        DescribeCrops(farm, warning);
        DescribePens(farm);
    }

    private void Set(Button button, int count, string action)
    {
        button.Disabled = count == 0;
        button.Text = button.TooltipText = count == 0
            ? text["btn." + action + "_none"] : text.Format("btn." + action + "_all", count);
    }

    private static string Clock(long? ticks) => FarmRules.Clock(ticks, Constants.TickInterval);

    private void DescribeCrops(Farm farm, int warning)
    {
        var rows = new List<string>();
        foreach (var plot in farm.Plots)
        {
            if (plot.PlantedRecipe == null) continue;
            string label = plot.Plot.DisplayName.Text;
            string crop = plot.PlantedRecipe.Recipe.DisplayName.Text;
            if (plot.CanHarvest && plot.ReadyToHarvestProduct != null)
                rows.Add(text.Format("farm.row_ready", label, crop, text.Amount(plot.ReadyToHarvestProduct.Quantity)));
            else
                rows.Add(text.Format("farm.row_growing", label, crop, Clock(plot.State.Timer?.TicksLeft),
                    text[plot.IsWatered ? "farm.yes" : "farm.no"]));
        }
        field.Text = rows.Count > 0 ? string.Join("\n", rows) : text["empty"];
        mill.Text = "";
        if (farm.Mill is { } m)
        {
            mill.Text = m.IsActive && m.SelectedRecipe != null ?
                text.Format("mill.active", m.SelectedRecipe.Recipe.DisplayName.Text, Clock(m.GrainTimer.TicksLeft)) : text["mill.idle"];
            if (m.ReadyToCollect is { Quantity: > 0 } output)
                mill.Text += " " + text.Format("mill.ready", output.Item.DisplayName.GetPluralText(output.Quantity), text.Amount(output.Quantity));
        }
        supplies.Text = string.Join("\n", farm.Supplies(warning)
            .Select(item => text.Format("farm.seed_warn", item.Label, text.Amount(item.Count), text.Amount(warning))));
        supplies.Visible = supplies.Text.Length > 0;
    }

    private void DescribePens(Farm farm)
    {
        var rows = new List<string>();
        foreach (var land in farm.Lands)
        {
            var pen = land.ActiveEnclosure!;
            rows.Add(text.Format("ranch.row", land.Land.DisplayName.Text, pen.CurrentEnclosure!.DisplayName.Text,
                pen.ActiveAnimals.Count, text.Percent(pen.AvgHunger), text.Percent(pen.Maintenance),
                text.Percent(pen.AvgHappiness), pen.ActiveAnimals.Count(a => a.WantsPets)));
        }
        ranch.Text = rows.Count == 0 ? text["ranch.empty"] : string.Join("\n", rows);
    }
}
