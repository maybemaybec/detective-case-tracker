using Cases.Web.Data;
using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using static Cases.Tests.Builders;

namespace Cases.Tests.Data;

public class UniqueTitleTests : IDisposable
{
    private const string Title = "Крадіжка в галереї";

    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private readonly AppDb db;

    public UniqueTitleTests()
    {
        connection.Open();
        db = new AppDb(new DbContextOptionsBuilder<AppDb>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
    }

    private CaseService Service() =>
        new(new Repo<Case>(db), new Repo<Detective>(db), new FixedTime(Now));

    private async Task Seed(string title, CaseStatus status)
    {
        db.Cases.Add(new Case { Title = title, Status = status });
        await db.SaveChangesAsync();
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    [Fact]
    public async Task Add_TitleOfOpenCase_Throws()
    {
        await Seed(Title, CaseStatus.InProgress);

        var error = await Assert.ThrowsAsync<RuleException>(() => Service().Add(new Case { Title = Title }));

        Assert.Equal("Справа з такою назвою вже існує", error.Message);
    }

    [Fact]
    public async Task Add_TitleWithSpaces_IsComparedTrimmed()
    {
        await Seed(Title, CaseStatus.Open);

        await Assert.ThrowsAsync<RuleException>(() => Service().Add(new Case { Title = $"  {Title}  " }));
    }

    [Fact]
    public async Task Add_TitleOfClosedCase_Succeeds()
    {
        await Seed(Title, CaseStatus.Closed);

        await Service().Add(new Case { Title = Title });

        Assert.Equal(2, await db.Cases.CountAsync());
    }

    [Fact]
    public async Task Update_KeepingOwnTitle_Succeeds()
    {
        await Seed(Title, CaseStatus.Open);
        var id = db.Cases.Single().Id;

        await Service().Update(new Case { Id = id, Title = Title, Description = "Новий опис" });

        Assert.Equal("Новий опис", db.Cases.Single().Description);
    }

    [Fact]
    public async Task Update_TitleOfAnotherOpenCase_Throws()
    {
        await Seed(Title, CaseStatus.Open);
        await Seed("Підпал складу", CaseStatus.Open);
        var other = db.Cases.Single(c => c.Title == "Підпал складу").Id;

        await Assert.ThrowsAsync<RuleException>(() => Service().Update(new Case { Id = other, Title = Title }));
    }
}
