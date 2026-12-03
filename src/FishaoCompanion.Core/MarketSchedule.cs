namespace FishaoCompanion.Core;

public static class MarketSchedule
{
    public static TimeZoneInfo Paris=>TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris");
    public static DateOnly Cycle(DateTimeOffset utc)=>DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc,Paris).DateTime.AddHours(-1));
    public static DateTimeOffset NextReset(DateTimeOffset utc)
    {
        var local=TimeZoneInfo.ConvertTime(utc,Paris).DateTime;var next=local.Date.AddHours(1);if(next<=local)next=next.AddDays(1);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(next,DateTimeKind.Unspecified),Paris));
    }
    public static bool Due(DateTimeOffset? success,DateTimeOffset utc)=>success is null||Cycle(success.Value)!=Cycle(utc)||utc-success.Value>=TimeSpan.FromHours(6);
    public static bool ShouldAttempt(DateTimeOffset? success,DateTimeOffset? attempted,DateTimeOffset utc)=>Due(success,utc)&&
        (attempted is null||Cycle(attempted.Value)!=Cycle(utc)||utc-attempted.Value>=TimeSpan.FromMinutes(15));
}
