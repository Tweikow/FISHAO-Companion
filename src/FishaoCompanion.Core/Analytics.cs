using System.Globalization;
using System.Text;

namespace FishaoCompanion.Core;

public static class MarketMath
{
    public static MarketSummary? Summarize(IEnumerable<Price> history, long current, bool closed = false)
    {
        var rows = history.OrderBy(p => p.Day).ToArray();
        if (rows.Length == 0) return null;
        var x = rows.Select(p => (double)p.Value).Order().ToArray();
        int n = x.Length; double mean = x.Average(), median = n % 2 == 1 ? x[n / 2] : (x[n / 2 - 1] + x[n / 2]) / 2;
        // Mid-rank ECDF avoids labelling a constant price as an exceptional opportunity.
        double percentile = 100d * (x.Count(v => v < current) + .5 * x.Count(v => v == current)) / n;
        string recommendation = closed ? "Marché fermé" : n < 7 ? "Données insuffisantes" : percentile >= 85 ? "Opportunité de vente élevée" : percentile <= 25 ? "Prix historiquement faible" : "Prix normal";
        double Rolling(int days) => rows.Where(r => r.Day >= rows[^1].Day.AddDays(1 - days)).Average(p => p.Value);
        return new(n, (long)x[0], (long)x[^1], mean, median, Math.Sqrt(x.Sum(v => Math.Pow(v - mean, 2)) / n), percentile,
            x[^1] == x[0] ? null : Math.Clamp(100d * (current - x[0]) / (x[^1] - x[0]), 0, 100), Rolling(7), Rolling(30),
            n < 7 ? "Insuffisante" : n < 30 ? "Limitée" : "Historique plus exploitable",
            recommendation, $"Prix supérieur à {percentile:F0} % des observations (rang médian des égalités), sur {n} journées enregistrées. Aucune prévision de hausse.");
    }
    public static double? DailyChange(Price latest, IEnumerable<Price> history)
    {
        var previous = history.FirstOrDefault(p => p.FishId == latest.FishId && p.Variant == latest.Variant && p.Day == latest.Day.AddDays(-1));
        return previous is null || previous.Value == 0 ? null : 100d * (latest.Value - previous.Value) / previous.Value;
    }
}

public static class Search
{
    public static string Normalize(string value) => string.Concat(value.Normalize(NormalizationForm.FormD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))).ToLowerInvariant();
    public static int Distance(string a, string b)
    {
        a = Normalize(a); b = Normalize(b); int[] prev = Enumerable.Range(0, b.Length + 1).ToArray();
        for (int i = 1; i <= a.Length; i++) { int[] row = new int[b.Length + 1]; row[0] = i; for (int j = 1; j <= b.Length; j++) row[j] = Math.Min(Math.Min(prev[j] + 1, row[j - 1] + 1), prev[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1)); prev = row; }
        return prev[^1];
    }
    public static IEnumerable<Fish> Find(IEnumerable<Fish> fish, string text) => string.IsNullOrWhiteSpace(text) ? fish : fish
        .Select(f => (Fish: f, Distance: Distance(f.Name, text)))
        .Where(x => Normalize(x.Fish.Name).Contains(Normalize(text)) || x.Distance <= Math.Max(1, Normalize(text).Length / 5))
        .OrderBy(x => x.Distance).Select(x => x.Fish);
    public static Fish? UnambiguousMatch(IEnumerable<Fish> fish, string text)
    {
        var ranked = fish.Select(f => (Fish: f, D: Distance(f.Name, text))).OrderBy(x => x.D).Take(2).ToArray();
        return ranked.Length > 0 && ranked[0].D <= 1 && (ranked.Length < 2 || ranked[1].D > ranked[0].D + 1) ? ranked[0].Fish : null;
    }
}

public static class AvailabilityRules
{
    public static Availability Evaluate(Fish fish, Area area, Profile player, DateTimeOffset? serverTime)
    {
        if (!fish.Areas.Any(a => a.Equals(area.Name, StringComparison.OrdinalIgnoreCase) || a.StartsWith(area.Name + " (", StringComparison.OrdinalIgnoreCase))) return Availability.Unavailable;
        if (area.Level is int level && player.Level < level) return Availability.Unavailable;
        if (area.RequiresConfirmation && !(player.UnlockedAreas ?? []).Contains(area.Id)) return Availability.Unavailable;
        if (fish.Months is { Length: > 0 } months) { if (serverTime is null) return Availability.Unknown; if (!months.Contains(serverTime.Value.Month)) return Availability.Unavailable; }
        if (fish.StartHour is int start && fish.EndHour is int end) {
            if (serverTime is null) return Availability.Unknown;
            int hour = serverTime.Value.Hour;
            bool inside = start == end || (start < end ? hour >= start && hour < end : hour >= start || hour < end);
            if (!inside) return Availability.Unavailable;
        }
        return fish.ConditionsVerified ? Availability.Available : Availability.Unknown;
    }
}

public record SimulationInput(int Casts, double SuccessRate, double AverageValue, double XpPerCatch,
    double Bait, double Rod, double Energy, double Booster, double Radar, double Fixed, double Minutes, double Fishcoins = 0);
public record SimulationResult(double Captures, double Gross, double Costs, double Net, double PerHour, double PerEnergy, double Xp, double? BreakEvenRate, double Fishcoins);
public static class Simulator
{
    public static SimulationResult Calculate(SimulationInput p)
    {
        if (p.Casts <= 0 || p.SuccessRate is < 0 or > 1 || p.Minutes <= 0 || new[]{p.AverageValue,p.XpPerCatch,p.Bait,p.Rod,p.Energy,p.Booster,p.Radar,p.Fixed,p.Fishcoins}.Any(x=> !double.IsFinite(x) || x < 0)) throw new ArgumentException("Paramètres de simulation invalides.");
        var count = p.Casts * p.SuccessRate; var gross = count * p.AverageValue;
        var costs = p.Casts * (p.Bait + p.Rod + p.Energy + p.Booster + p.Radar) + p.Fixed;
        return new(count, gross, costs, gross - costs, (gross - costs) * 60 / p.Minutes, (gross - costs) / p.Casts, count * p.XpPerCatch, p.AverageValue == 0 ? null : costs / (p.Casts * p.AverageValue), p.Fishcoins);
    }
}

public record Strategy(string Area, string Bait, int Attempts, int Captures, double NetPerCast, double? NetPerHour, double? XpPerCast, double Success, string Confidence);
public static class Optimizer
{
    public static IEnumerable<Strategy> Rank(IEnumerable<Attempt> attempts, IEnumerable<Catch> catches, IEnumerable<Area> areas, Profile profile)
    {
        var knownAreas = areas.ToArray(); var catchMap = catches.ToDictionary(c => c.Id);
        foreach (var group in attempts.GroupBy(a => (a.Area, a.Bait))) {
            var area = knownAreas.FirstOrDefault(a => a.Name == group.Key.Area);
            if (area is null || area.Level > profile.Level || (area.RequiresConfirmation && !(profile.UnlockedAreas ?? []).Contains(area.Id))) continue;
            var rows = group.ToArray();if(rows.Any(a=>!a.CostKnown))continue; var matched = rows.Where(a => a.CatchId != null && catchMap.ContainsKey(a.CatchId)).Select(a => catchMap[a.CatchId!]).ToArray();
            // Unknown capture prices cannot be treated as zero-valued observations.
            if (rows.Count(a=>a.Success) != matched.Length || matched.Any(c=>c.ValueAtCatch is null)) continue;
            double net = matched.Sum(c=>c.ValueAtCatch!.Value) - rows.Sum(a=>a.Cost);
            double seconds = rows.Sum(a=>a.Seconds);
            yield return new(area.Name, group.Key.Bait, rows.Length, matched.Length, net / rows.Length,
                rows.All(a=>a.Seconds>0) && seconds>0 ? net*3600/seconds : null, matched.All(c=>c.Xp!=null)?matched.Sum(c=>c.Xp!.Value)/(double)rows.Length:null,
                matched.Length/(double)rows.Length, rows.Length<30 ? "Échantillon limité, descriptif uniquement" : "Observations personnelles, conditions déclarées");
        }
    }
}

public sealed class PanelState
{
    private bool recorded;
    public bool Observe(bool present, bool stable, bool validated) {
        if (!present) { recorded = false; return false; }
        if (!stable || !validated || recorded) return false;
        recorded = true; return true;
    }
}
