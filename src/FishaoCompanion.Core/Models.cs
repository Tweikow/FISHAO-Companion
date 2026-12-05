namespace FishaoCompanion.Core;

public enum Variant { Normal, Shiny, Unknown }
public enum Availability { Unknown, Available, Unavailable }
public record Fish(string Id, string Name, int Stars, double? MinCm, double? MaxCm,
    string[] Areas, string[] Baits, string Source, string Conditions = "Conditions horaires, saisonnières et spéciales non vérifiées.",
    bool ConditionsVerified = false, int[]? Months = null, int? StartHour = null, int? EndHour = null, int? Xp = null, int? RarityMultiplier = null);
public record Area(string Id, string Name, int? Level, string Requirement, bool RequiresConfirmation, string Source);
public record Gear(string Id, string Name, string Category, string Details, string Price, string Source);
public record Price(string FishId, Variant Variant, DateOnly Day, long Value, double? PublishedChange,
    DateTimeOffset ObservedUtc, string Source, string DateBasis = "observation UTC, date économique non vérifiée");
public record Catch(string Id, string SessionId, string FishId, Variant Variant, double? SizeCm, string Area,
    string Bait, DateTimeOffset Utc, long? ValueAtCatch, long Cost, int? Xp, bool Held = true,string Origin="Manual");
public record Attempt(string Id, string SessionId, string Area, string Bait, bool Success, long Cost, int Energy, double Seconds, DateTimeOffset Utc, string? CatchId = null,bool CostKnown=true,bool EnergyKnown=true);
public record Session(string Id, DateTimeOffset Start, DateTimeOffset? End = null);
public record Sale(string Id, string CatchId, long Revenue, DateTimeOffset Utc, string Kind, string? PriceSource=null, DateTimeOffset? PriceObservedUtc=null,bool RevenueKnown=true,string? ObservationId=null);
public record AlertRule(string Id, string FishId, Variant Variant, long Threshold, bool Above);
public record Notification(string Key, string Message, DateTimeOffset Utc);
public record Profile(int Level = 1, string[]? UnlockedAreas = null, string[]? Favorites = null, string Goal = "Fishbucks", string ServerTimeZone = "", long Fishbucks = 0, long Fishcoins = 0,long CurrentXp=0,long? RequiredXp=null);
public record DataBundle(int Version, Fish[] Fish, Area[] Areas, Gear[] Gear, Price[] Prices);
public record PersonalData(Catch[] Catches, Attempt[] Attempts, Session[] Sessions, Sale[] Sales, Profile Profile, AlertRule[] Alerts, FishDexProof[]? FishDex = null);
public record MarketSummary(int Count, long Min, long Max, double Mean, double Median, double StandardDeviation,
    double Percentile, double? RangePosition, double Moving7, double Moving30, string Confidence, string Recommendation, string Reason);

public static class Compliance
{
    // Overlay authorization was explicitly reported by the user on 2026-11-30.
    // Reported permission is not independently verified. Directional QTE assistance
    // was separately requested on 2026-12-03; other gameplay remains manual.
    public static bool LiveOcrAuthorized => true;
    public static bool GameOverlayAuthorized => true;
    public const string Reason = "Lecture visuelle locale autorisée par l'utilisateur sur la base de l'accord rapporté des responsables. Directions du QTE autorisées séparément, sur option ; aucun lancer, vente ou équipement automatisé, accès mémoire ou trafic du jeu.";
}
