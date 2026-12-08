namespace Cases.Ui;

[Collection(UiCollection.Name)]
public class WorkflowTests(Site site)
{
    private const string Veteran = "Олександр Коваль";

    [Fact]
    public void Assign_Detective_SetsInvestigationStatusAndName()
    {
        var title = site.CreateCase(Site.Unique("Призначення"));

        site.Assign(title, "Ірина Мельник");

        Assert.Equal("У розслідуванні", site.Text("#status"));
        Assert.Equal("Ірина Мельник", site.Text("#detective"));
    }

    [Fact]
    public void Close_WithoutDetective_ShowsError()
    {
        var title = site.CreateCase(Site.Unique("Без детектива"));
        site.OpenCase(title);

        site.Click("#close-case");

        Assert.Equal("Не можна закрити справу без призначеного детектива", site.Text("#error"));
        Assert.Equal("Відкрита", site.Text("#status"));
    }

    [Fact]
    public void Close_WithoutEvidence_ShowsError()
    {
        var title = site.CreateCase(Site.Unique("Без доказів"));
        site.Assign(title, "Андрій Бондар");

        site.Click("#close-case");

        Assert.Equal("Не можна закрити справу без доказів", site.Text("#error"));
    }

    [Fact]
    public void FullCycle_CreateAssignAddEvidenceClose_ClosesCase()
    {
        var title = site.CreateCase(Site.Unique("Повний цикл"));
        site.Assign(title, "Андрій Бондар");
        site.AddEvidence(title, "Відбитки пальців");

        site.OpenCase(title);
        site.Click("#close-case");

        Assert.Equal("Закрита", site.Text("#status"));
        Assert.False(site.Exists("#add-Evidence"));
        Assert.False(site.Exists("#assign"));
    }

    [Fact]
    public void Assign_SixthActiveCase_IsRejected()
    {
        var detective = site.CreateDetective(Site.Unique("Перевантажений"));
        var titles = Enumerable.Range(0, 6).Select(i => site.CreateCase(Site.Unique($"Навантаження{i}"))).ToList();

        titles.Take(5).ToList().ForEach(title => site.Assign(title, detective));
        site.Assign(titles[5], detective);

        Assert.Contains("вже веде 5 справ", site.Text("#error"));
        Assert.Equal("Не призначено", site.Text("#detective"));
    }

    [Fact]
    public void Assign_SameDetectiveTwice_ShowsError()
    {
        var title = site.CreateCase(Site.Unique("Дубль"));
        site.Assign(title, Veteran);

        site.Assign(title, Veteran);

        Assert.Equal("Справу вже призначено цьому детективу", site.Text("#error"));
    }
}
