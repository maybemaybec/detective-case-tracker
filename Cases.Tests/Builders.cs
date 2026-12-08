using Cases.Web.Models;

namespace Cases.Tests;

public class FixedTime(DateTime now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(now, DateTimeKind.Utc));

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}

public static class Builders
{
    public static readonly DateTime Now = new(2026, 12, 8, 12, 0, 0);

    public static Case NewCase(CaseStatus status = CaseStatus.Open, int? detectiveId = null, int evidence = 0) => new()
    {
        Id = 1,
        Title = "Крадіжка в галереї",
        Status = status,
        DetectiveId = detectiveId,
        OpenedAt = Now.AddDays(-5),
        Evidence = Enumerable.Range(0, evidence).Select(i => new Evidence { Id = i + 1, Title = "Доказ" }).ToList()
    };

    public static Detective NewDetective(int id = 7) => new() { Id = id, Name = "Олександр Коваль", Rank = "Детектив" };
}
