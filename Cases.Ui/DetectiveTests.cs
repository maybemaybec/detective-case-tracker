namespace Cases.Ui;

[Collection(UiCollection.Name)]
public class DetectiveTests(Site site)
{
    [Fact]
    public void Nav_OpensDetectivesList()
    {
        site.Go("/");

        site.Click("#nav-detectives");

        Assert.Contains("Олександр Коваль", site.Text("#detectives"));
    }

    [Fact]
    public void Create_ValidDetective_AppearsInList()
    {
        var name = Site.Unique("Детектив");

        site.CreateDetective(name, "Інспектор", 12);

        var row = site.Find($"//td[text()='{name}']/..").Text;
        Assert.Contains("Інспектор", row);
        Assert.Contains("12", row);
    }

    [Fact]
    public void Create_ExperienceOutOfRange_ShowsRangeMessage()
    {
        site.Go("/Detectives/Create");
        site.Type("Name", "Іван Петров");
        site.Type("Rank", "Детектив");
        site.Type("Experience", "51");

        site.SubmitInvalid();

        Assert.Equal("Стаж має бути від 0 до 50 років", site.Validation("Experience"));
    }

    [Fact]
    public void Create_EmptyForm_ShowsRequiredMessages()
    {
        site.Go("/Detectives/Create");

        site.SubmitInvalid();

        Assert.Equal("Вкажіть ім'я детектива", site.Validation("Name"));
        Assert.Equal("Вкажіть звання", site.Validation("Rank"));
    }

    [Fact]
    public void Edit_Rank_ShowsNewRank()
    {
        var name = site.CreateDetective(Site.Unique("Редагований"));

        site.Click($"//td[text()='{name}']/..//a[@class='edit']");
        site.Type("Rank", "Комісар");
        site.Submit();

        Assert.Contains("Комісар", site.Find($"//td[text()='{name}']/..").Text);
    }

    [Fact]
    public void Delete_DetectiveWithoutCases_RemovesIt()
    {
        var name = site.CreateDetective(Site.Unique("Зайвий"));

        site.Click($"//td[text()='{name}']/..//a[@class='delete text-danger']");
        site.Click("#confirm");

        Assert.DoesNotContain(name, site.Text("#detectives"));
    }

    [Fact]
    public void Delete_DetectiveWithCases_ShowsRuleError()
    {
        site.Go("/Detectives");

        site.Click("//td[text()='Олександр Коваль']/..//a[@class='delete text-danger']");
        site.Click("#confirm");

        Assert.Equal("Не можна видалити детектива, який має справи", site.Text("#delete-error"));
    }
}
