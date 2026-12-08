using Cases.Web.Data;
using Cases.Web.Models;
using Cases.Web.Services;
using Moq;
using static Cases.Tests.Builders;

namespace Cases.Tests.Services;

public class CaseItemServiceTests
{
    private readonly Mock<IRepo<Suspect>> suspects = new();
    private readonly Mock<IRepo<Case>> cases = new();
    private readonly CaseItemService<Suspect> service;

    public CaseItemServiceTests()
    {
        service = new CaseItemService<Suspect>(suspects.Object, cases.Object);
    }

    [Fact]
    public async Task Add_ToOpenCase_AddsItem()
    {
        cases.Setup(r => r.Find(1)).ReturnsAsync(NewCase());
        var item = new Suspect { CaseId = 1, Name = "Віктор Шевчук" };

        await service.Add(item);

        suspects.Verify(r => r.Add(item), Times.Once);
    }

    [Fact]
    public async Task Add_ToClosedCase_Throws()
    {
        cases.Setup(r => r.Find(1)).ReturnsAsync(NewCase(CaseStatus.Closed));

        await Assert.ThrowsAsync<RuleException>(() => service.Add(new Suspect { CaseId = 1, Name = "Х" }));

        suspects.Verify(r => r.Add(It.IsAny<Suspect>()), Times.Never);
    }

    [Fact]
    public async Task Add_ToMissingCase_Throws()
    {
        var error = await Assert.ThrowsAsync<RuleException>(() => service.Add(new Suspect { CaseId = 5, Name = "Х" }));

        Assert.Equal("Справу не знайдено", error.Message);
    }

    [Fact]
    public async Task Update_KeepsOriginalCaseId()
    {
        suspects.Setup(r => r.Find(3)).ReturnsAsync(new Suspect { Id = 3, CaseId = 1, Name = "Старе" });
        cases.Setup(r => r.Find(1)).ReturnsAsync(NewCase());
        var incoming = new Suspect { Id = 3, CaseId = 42, Name = "Нове" };

        await service.Update(incoming);

        Assert.Equal(1, incoming.CaseId);
        suspects.Verify(r => r.Update(incoming), Times.Once);
    }

    [Fact]
    public async Task Update_MissingItem_Throws()
    {
        await Assert.ThrowsAsync<RuleException>(() => service.Update(new Suspect { Id = 9, Name = "Х" }));
    }

    [Fact]
    public async Task Remove_FromClosedCase_Throws()
    {
        suspects.Setup(r => r.Find(3)).ReturnsAsync(new Suspect { Id = 3, CaseId = 1 });
        cases.Setup(r => r.Find(1)).ReturnsAsync(NewCase(CaseStatus.Closed));

        await Assert.ThrowsAsync<RuleException>(() => service.Remove(3));
    }

    [Fact]
    public async Task Remove_FromOpenCase_RemovesItem()
    {
        var existing = new Suspect { Id = 3, CaseId = 1 };
        suspects.Setup(r => r.Find(3)).ReturnsAsync(existing);
        cases.Setup(r => r.Find(1)).ReturnsAsync(NewCase());

        await service.Remove(3);

        suspects.Verify(r => r.Remove(existing), Times.Once);
    }
}
