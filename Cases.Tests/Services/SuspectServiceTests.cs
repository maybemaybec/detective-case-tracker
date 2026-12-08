using Cases.Web.Data;
using Cases.Web.Models;
using Cases.Web.Services;
using Moq;
using static Cases.Tests.Builders;

namespace Cases.Tests.Services;

public class SuspectServiceTests
{
    private readonly Mock<IRepo<Suspect>> suspects = new();
    private readonly Mock<IRepo<Case>> cases = new();
    private readonly SuspectService service;

    public SuspectServiceTests()
    {
        var parent = NewCase();
        parent.Suspects = [new Suspect { Id = 1, CaseId = 1, Name = "Віктор Шевчук" }];
        cases.Setup(r => r.Find(1)).ReturnsAsync(parent);
        service = new SuspectService(suspects.Object, cases.Object);
    }

    [Theory]
    [InlineData("Віктор Шевчук")]
    [InlineData("віктор шевчук")]
    [InlineData("  Віктор Шевчук  ")]
    public async Task Add_NameAlreadyInCase_Throws(string name)
    {
        var error = await Assert.ThrowsAsync<RuleException>(() => service.Add(new Suspect { CaseId = 1, Name = name }));

        Assert.Equal("Підозрюваний з таким іменем вже є в цій справі", error.Message);
        suspects.Verify(r => r.Add(It.IsAny<Suspect>()), Times.Never);
    }

    [Fact]
    public async Task Add_NewName_Succeeds()
    {
        var item = new Suspect { CaseId = 1, Name = "Іван Бондаренко" };

        await service.Add(item);

        suspects.Verify(r => r.Add(item), Times.Once);
    }

    [Fact]
    public async Task Update_KeepingOwnName_Succeeds()
    {
        suspects.Setup(r => r.Find(1)).ReturnsAsync(new Suspect { Id = 1, CaseId = 1, Name = "Віктор Шевчук" });
        var item = new Suspect { Id = 1, CaseId = 1, Name = "Віктор Шевчук", Alias = "Тінь" };

        await service.Update(item);

        suspects.Verify(r => r.Update(item), Times.Once);
    }

    [Fact]
    public async Task Update_NameOfAnotherSuspect_Throws()
    {
        suspects.Setup(r => r.Find(2)).ReturnsAsync(new Suspect { Id = 2, CaseId = 1, Name = "Інший" });

        await Assert.ThrowsAsync<RuleException>(() => service.Update(new Suspect { Id = 2, CaseId = 1, Name = "Віктор Шевчук" }));
    }
}
