namespace Cases.Ui;

[Collection(UiCollection.Name)]
public class CaseTests(Site site)
{
    [Fact]
    public void Index_ShowsSeededCases()
    {
        site.Go("/");

        Assert.True(site.FindAll("#cases tbody tr").Count >= 3);
        Assert.Contains("Крадіжка в галереї", site.Text("#cases"));
    }

    [Fact]
    public void Create_ValidCase_AppearsInListAsOpenAndUnassigned()
    {
        var title = Site.Unique("Справа");

        site.CreateCase(title, "Опис справи");
        site.Go("/Cases?text=" + Uri.EscapeDataString(title));

        var row = site.Text("#cases tbody tr");
        Assert.Contains(title, row);
        Assert.Contains("Відкрита", row);
        Assert.Contains("Не призначено", row);
    }

    [Fact]
    public void Create_EmptyTitle_ShowsRequiredMessageAndStaysOnForm()
    {
        site.Go("/Cases/Create");

        site.SubmitInvalid();

        Assert.Equal("Вкажіть назву справи", site.Validation("Title"));
        Assert.EndsWith("/Cases/Create", site.Url);
    }

    [Fact]
    public void Create_Form_StartsWithEmptyFields()
    {
        site.Go("/Cases/Create");

        Assert.Equal("", site.Find("#Title").GetAttribute("value"));
        Assert.Equal("", site.Find("#Description").GetAttribute("value"));
    }

    [Fact]
    public void Edit_Form_ShowsCurrentTitle()
    {
        var title = site.CreateCase(Site.Unique("Поточна"));
        site.OpenCase(title);

        site.Click("#edit-case");

        Assert.Equal(title, site.Find("#Title").GetAttribute("value"));
    }

    [Fact]
    public void Create_TooShortTitle_ShowsLengthMessage()
    {
        site.Go("/Cases/Create");
        site.Type("Title", "ab");

        site.SubmitInvalid();

        Assert.Equal("Назва має містити від 3 до 150 символів", site.Validation("Title"));
    }

    [Fact]
    public void Search_ByText_ReturnsOnlyMatchingCases()
    {
        site.Go("/");
        site.Type("text", "галереї");

        site.Click("#search");

        var rows = site.FindAll("#cases tbody tr");
        Assert.Single(rows);
        Assert.Contains("Крадіжка в галереї", rows.First().Text);
    }

    [Fact]
    public void Search_UnknownText_ShowsEmptyMessage()
    {
        site.Go("/Cases?text=неіснуюча");

        Assert.Equal("Справ не знайдено", site.Text("#empty"));
        Assert.False(site.Exists("#cases"));
    }

    [Fact]
    public void Filter_ByClosedStatus_ShowsOnlyClosedCases()
    {
        site.Go("/");
        site.Choose("status", "Закрита");

        site.Click("#search");

        var rows = site.FindAll("#cases tbody tr");
        Assert.NotEmpty(rows);
        Assert.All(rows, row => Assert.Contains("Закрита", row.Text));
    }

    [Fact]
    public void Edit_Title_ShowsNewTitleOnDetails()
    {
        var title = site.CreateCase(Site.Unique("Стара"));
        var newTitle = Site.Unique("Нова");
        site.OpenCase(title);

        site.Click("#edit-case");
        site.Type("Title", newTitle);
        site.Submit();
        site.OpenCase(newTitle);

        Assert.Equal(newTitle, site.Text("#title"));
    }

    [Fact]
    public void Delete_CaseWithoutEvidence_RemovesItFromList()
    {
        var title = site.CreateCase(Site.Unique("Видалити"));
        site.OpenCase(title);

        site.Click("#delete-case");
        site.Click("#confirm");
        site.Go("/Cases?text=" + Uri.EscapeDataString(title));

        Assert.True(site.Exists("#empty"));
    }

    [Fact]
    public void Delete_CaseWithEvidence_ShowsRuleError()
    {
        site.OpenCase("Крадіжка в галереї");

        site.Click("#delete-case");
        site.Click("#confirm");

        Assert.Equal("Не можна видалити справу, до якої прикріплено докази", site.Text("#delete-error"));
    }

    [Fact]
    public void Details_ClosedCase_HidesEditingControls()
    {
        site.OpenCase("Підпал складу");

        Assert.Equal("Закрита", site.Text("#status"));
        Assert.False(site.Exists("#assign"));
        Assert.False(site.Exists("#close-case"));
        Assert.False(site.Exists("#add-Suspects"));
        Assert.False(site.Exists("#add-Evidence"));
    }

    [Fact]
    public void Details_UnknownCase_ReturnsNotFoundPage()
    {
        site.Go("/Cases/Details/99999");

        Assert.DoesNotContain("Детективні справи", site.Text("body"));
    }

    [Fact]
    public void Create_DuplicateTitleOfOpenCase_ShowsRuleError()
    {
        var title = site.CreateCase(Site.Unique("Дубль назви"));

        site.CreateCase(title);

        Assert.Equal("Справа з такою назвою вже існує", site.Text("form .text-danger"));
        Assert.EndsWith("/Cases/Create", site.Url);
    }
}
