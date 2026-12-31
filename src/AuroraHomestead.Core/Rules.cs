using System;
using System.Collections.Generic;
using System.Linq;

namespace Aurora.Features;

internal sealed record Charge(string Pen, string Resource, long Quantity, object? Building = null);

// The quote belongs to the current window and is valid for one matching action.
internal sealed class RepairReview
{
    private Charge[]? pending;
    internal bool IsPending => pending != null;
    internal void Cancel() => pending = null;

    private static Charge[] Ordered(IEnumerable<Charge> quote) => quote.OrderBy(x => x.Pen, StringComparer.Ordinal)
        .ThenBy(x => x.Resource, StringComparer.Ordinal).ThenBy(x => x.Quantity).ToArray();

    private bool Matches(Charge[] current) => pending != null && pending.Length == current.Length &&
        pending.Zip(current).All(pair => pair.First == pair.Second &&
            ReferenceEquals(pair.First.Building, pair.Second.Building));

    internal void InvalidateIfChanged(IEnumerable<Charge> quote)
    {
        if (pending != null && !Matches(Ordered(quote))) Cancel();
    }

    internal bool Approve(IEnumerable<Charge> quote)
    {
        var current = Ordered(quote);
        bool matches = Matches(current);
        Cancel();
        if (current.Length == 0 || current.Any(c => c.Quantity < 0)) return false;
        if (matches) return true;
        pending = current;
        return false;
    }
}

internal static class FarmRules
{
    internal static TimeSpan? Remaining(long ticks, double intervalMs)
    {
        if (ticks <= 0) return TimeSpan.Zero;
        double ms = ticks * intervalMs;
        if (!double.IsFinite(ms) || ms <= 0 || Math.Ceiling(ms) > long.MaxValue / TimeSpan.TicksPerMillisecond) return null;
        return TimeSpan.FromTicks(checked((long)Math.Ceiling(ms) * TimeSpan.TicksPerMillisecond));
    }

    internal static string Clock(long? ticks, double intervalMs)
    {
        if (!ticks.HasValue || Remaining(ticks.Value, intervalMs) is not TimeSpan span) return "—";
        long seconds = span.Ticks / TimeSpan.TicksPerSecond;
        if (span.Ticks % TimeSpan.TicksPerSecond != 0) seconds++;
        return $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
    }
}
