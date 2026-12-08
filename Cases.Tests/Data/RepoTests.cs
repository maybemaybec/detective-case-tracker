using Cases.Web.Data;
using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using static Cases.Tests.Builders;

namespace Cases.Tests.Data;

public class RepoTests : IDisposable
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private readonly AppDb db;

    public RepoTests()
    {
        connection.Open();
        db = Open();
        db.Database.EnsureCreated();
    }

    private AppDb Open() => new(new DbContextOptionsBuilder<AppDb>().UseSqlite(connection).Options);

    private CaseService Cases() =>
        new(new Repo<Case>(db), new Repo<Detective>(db), new FixedTime(Now));

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    [Fact]
    public async Task Search_FiltersByTextAndStatus()
    {
        db.Cases.AddRange(
            new Case { Title = "Крадіжка в галереї", Status = CaseStatus.Open },
            new Case { Title = "Підпал складу", Status = CaseStatus.Closed },
            new Case { Title = "Крадіжка авто", Status = CaseStatus.Closed });
        await db.SaveChangesAsync();

        var byText = await Cases().Search("Крадіжка", null);
        var byStatus = await Cases().Search(null, CaseStatus.Closed);
        var both = await Cases().Search("Крадіжка", CaseStatus.Closed);
        var all = await Cases().Search("  ", null);

        Assert.Equal(2, byText.Count);
        Assert.Equal(2, byStatus.Count);
        Assert.Equal("Крадіжка авто", Assert.Single(both).Title);
        Assert.Equal(3, all.Count);
    }

    [Fact]
    public async Task Find_LoadsRelatedData()
    {
        db.Cases.Add(new Case
        {
            Title = "Справа",
            Detective = NewDetective(0),
            Suspects = [new Suspect { Name = "Віктор" }],
            Evidence = [new Evidence { Title = "Відбитки" }]
        });
        await db.SaveChangesAsync();
        var id = db.Cases.Single().Id;

        var found = await new Repo<Case>(Open()).Find(id);

        Assert.NotNull(found!.Detective);
        Assert.Single(found.Suspects);
        Assert.Single(found.Evidence);
    }

    [Fact]
    public async Task Find_MissingId_ReturnsNull()
    {
        Assert.Null(await new Repo<Case>(db).Find(404));
    }

    [Fact]
    public async Task Count_CountsMatchingRows()
    {
        db.Cases.AddRange(
            new Case { Title = "Перша", Status = CaseStatus.Open },
            new Case { Title = "Друга", Status = CaseStatus.Closed });
        await db.SaveChangesAsync();

        var open = await new Repo<Case>(db).Count(c => c.Status != CaseStatus.Closed);

        Assert.Equal(1, open);
    }

    [Fact]
    public async Task Update_DetachedItem_PersistsScalarChanges()
    {
        db.Detectives.Add(new Detective { Name = "Іван Петров", Rank = "Детектив", Experience = 3 });
        await db.SaveChangesAsync();
        var id = db.Detectives.Single().Id;
        var service = new DetectiveService(new Repo<Detective>(db));

        await service.Update(new Detective { Id = id, Name = "Іван Петренко", Rank = "Старший детектив", Experience = 4 });

        var saved = await new Repo<Detective>(Open()).Find(id);
        Assert.Equal("Іван Петренко", saved!.Name);
        Assert.Equal(4, saved.Experience);
    }

    [Fact]
    public async Task Remove_CaseWithoutEvidence_DeletesSuspectsAndWitnesses()
    {
        db.Cases.Add(new Case
        {
            Title = "Справа",
            Suspects = [new Suspect { Name = "Віктор" }],
            Witnesses = [new Witness { Name = "Марія", Statement = "Бачила" }]
        });
        await db.SaveChangesAsync();

        await Cases().Remove(db.Cases.Single().Id);

        Assert.Empty(await Open().Cases.ToListAsync());
        Assert.Empty(await Open().Suspects.ToListAsync());
        Assert.Empty(await Open().Witnesses.ToListAsync());
    }

    [Fact]
    public async Task Assign_PersistsDetectiveAndStatus()
    {
        db.Detectives.Add(NewDetective(0));
        db.Cases.Add(new Case { Title = "Справа" });
        await db.SaveChangesAsync();
        var detectiveId = db.Detectives.Single().Id;
        var caseId = db.Cases.Single().Id;

        await Cases().Assign(caseId, detectiveId);

        var saved = await new Repo<Case>(Open()).Find(caseId);
        Assert.Equal(detectiveId, saved!.DetectiveId);
        Assert.Equal(CaseStatus.InProgress, saved.Status);
    }

    [Fact]
    public async Task Assign_SixthActiveCase_IsRejected()
    {
        var detective = NewDetective(0);
        db.Detectives.Add(detective);
        for (var i = 0; i < Rules.MaxActiveCases; i++)
        {
            db.Cases.Add(new Case { Title = $"Справа {i}", Detective = detective, Status = CaseStatus.InProgress });
        }
        var extra = new Case { Title = "Зайва справа" };
        db.Cases.Add(extra);
        await db.SaveChangesAsync();

        await Assert.ThrowsAsync<RuleException>(() => Cases().Assign(extra.Id, detective.Id));
    }
}
