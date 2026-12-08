namespace Cases.Ui;

[Collection(UiCollection.Name)]
public class ItemTests(Site site)
{
    [Fact]
    public void AddSuspect_ShowsItInCaseSuspects()
    {
        var title = site.CreateCase(Site.Unique("Підозрюваний"));

        site.AddSuspect(title, "Віктор Шевчук");

        Assert.Contains("Віктор Шевчук", site.Text("#list-Suspects"));
    }

    [Fact]
    public void AddSuspect_EmptyName_ShowsRequiredMessage()
    {
        var title = site.CreateCase(Site.Unique("Порожній"));
        site.OpenCase(title);
        site.Click("#add-Suspects");

        site.SubmitInvalid();

        Assert.Equal("Вкажіть ім'я підозрюваного", site.Validation("Name"));
    }

    [Fact]
    public void AddWitness_InvalidPhone_ShowsFormatMessage()
    {
        var title = site.CreateCase(Site.Unique("Свідок"));
        site.OpenCase(title);
        site.Click("#add-Witnesses");
        site.Type("Name", "Марія Гончар");
        site.Type("Statement", "Бачила чоловіка біля входу");
        site.Type("Phone", "abc");

        site.SubmitInvalid();

        Assert.Equal("Некоректний номер телефону", site.Validation("Phone"));
    }

    [Fact]
    public void AddWitness_ValidData_ShowsNameAndPhone()
    {
        var title = site.CreateCase(Site.Unique("Свідчення"));
        site.OpenCase(title);
        site.Click("#add-Witnesses");
        site.Type("Name", "Марія Гончар");
        site.Type("Statement", "Бачила чоловіка біля входу");
        site.Type("Phone", "+380501234567");

        site.Submit();

        var row = site.Text("#list-Witnesses");
        Assert.Contains("Марія Гончар", row);
        Assert.Contains("+380501234567", row);
    }

    [Fact]
    public void AddEvidence_FutureDate_ShowsRuleError()
    {
        var title = site.CreateCase(Site.Unique("Майбутнє"));
        site.OpenCase(title);
        site.Click("#add-Evidence");
        site.Type("Title", "Лист");
        site.SetValue("CollectedAt", DateTime.Today.AddDays(2).ToString("yyyy-MM-dd"));

        site.Submit();

        Assert.True(site.Until(() => site.Source.Contains("Дата збору доказу не може бути в майбутньому")));
    }

    [Fact]
    public void AddEvidence_DateBeforeCaseOpened_ShowsRuleError()
    {
        var title = site.CreateCase(Site.Unique("Минуле"));
        site.OpenCase(title);
        site.Click("#add-Evidence");
        site.Type("Title", "Лист");
        site.SetValue("CollectedAt", DateTime.Today.AddDays(-3).ToString("yyyy-MM-dd"));

        site.Submit();

        Assert.True(site.Until(() => site.Source.Contains("Доказ не може бути зібраний раніше за відкриття справи")));
    }

    [Fact]
    public void AddEvidence_ValidData_ShowsDateInList()
    {
        var title = site.CreateCase(Site.Unique("Доказ"));

        site.AddEvidence(title, "Відбитки пальців");

        var row = site.Text("#list-Evidence");
        Assert.Contains("Відбитки пальців", row);
        Assert.Contains(DateTime.Today.ToString("dd.MM.yyyy"), row);
    }

    [Fact]
    public void EditSuspect_ChangesName()
    {
        var title = site.CreateCase(Site.Unique("Редагування"));
        site.AddSuspect(title, "Старе Ім'я");

        site.Click("#list-Suspects .edit");
        site.Type("Name", "Нове Ім'я");
        site.Submit();

        Assert.Contains("Нове Ім'я", site.Text("#list-Suspects"));
        Assert.DoesNotContain("Старе Ім'я", site.Text("#list-Suspects"));
    }

    [Fact]
    public void DeleteSuspect_RemovesItFromList()
    {
        var title = site.CreateCase(Site.Unique("Видалення"));
        site.AddSuspect(title, "Віктор Шевчук");

        site.Click("#list-Suspects .delete");
        site.Click("#confirm");

        Assert.False(site.Exists("#list-Suspects tbody tr"));
    }

    [Fact]
    public void AddSuspect_DuplicateName_ShowsRuleError()
    {
        var title = site.CreateCase(Site.Unique("Дубль імені"));
        site.AddSuspect(title, "Віктор Шевчук");

        site.AddSuspect(title, "віктор шевчук");

        Assert.Equal("Підозрюваний з таким іменем вже є в цій справі", site.Text("form .text-danger"));
    }
}
