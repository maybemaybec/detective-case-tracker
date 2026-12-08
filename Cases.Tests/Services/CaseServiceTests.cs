using System.Linq.Expressions;
using Cases.Web.Data;
using Cases.Web.Models;
using Cases.Web.Services;
using Moq;
using static Cases.Tests.Builders;

namespace Cases.Tests.Services;

public class CaseServiceTests
{
    private readonly Mock<IRepo<Case>> cases = new();
    private readonly Mock<IRepo<Detective>> detectives = new();
    private readonly CaseService service;

    public CaseServiceTests()
    {
        service = new CaseService(cases.Object, detectives.Object, new FixedTime(Now));
    }

    private void Has(Case item) => cases.Setup(r => r.Find(item.Id)).ReturnsAsync(item);

    private void ActiveCases(int count) =>
        cases.Setup(r => r.Count(It.IsAny<Expression<Func<Case, bool>>>())).ReturnsAsync(count);

    [Fact]
    public async Task Add_SetsOpenStatusAndDate()
    {
        var item = new Case { Title = "Нова справа", Status = CaseStatus.Closed, DetectiveId = 3 };

        await service.Add(item);

        Assert.Equal(CaseStatus.Open, item.Status);
        Assert.Equal(Now, item.OpenedAt);
        Assert.Null(item.DetectiveId);
        cases.Verify(r => r.Add(item), Times.Once);
    }

    [Fact]
    public async Task Update_CopiesOnlyTitleAndDescription()
    {
        var existing = NewCase(CaseStatus.InProgress, detectiveId: 7);
        Has(existing);
        var incoming = new Case { Id = 1, Title = "Нова назва", Description = "Опис", Status = CaseStatus.Open };

        await service.Update(incoming);

        Assert.Equal("Нова назва", existing.Title);
        Assert.Equal("Опис", existing.Description);
        Assert.Equal(CaseStatus.InProgress, existing.Status);
        Assert.Equal(7, existing.DetectiveId);
        cases.Verify(r => r.Update(existing), Times.Once);
    }

    [Fact]
    public async Task Update_ClosedCase_Throws()
    {
        Has(NewCase(CaseStatus.Closed));

        var error = await Assert.ThrowsAsync<RuleException>(() => service.Update(new Case { Id = 1, Title = "Х" }));

        Assert.Equal("Закриту справу не можна змінювати", error.Message);
        cases.Verify(r => r.Update(It.IsAny<Case>()), Times.Never);
    }

    [Fact]
    public async Task Update_MissingCase_Throws()
    {
        await Assert.ThrowsAsync<RuleException>(() => service.Update(new Case { Id = 99, Title = "Х" }));
    }

    [Fact]
    public async Task Remove_CaseWithEvidence_Throws()
    {
        Has(NewCase(evidence: 1));

        await Assert.ThrowsAsync<RuleException>(() => service.Remove(1));

        cases.Verify(r => r.Remove(It.IsAny<Case>()), Times.Never);
    }

    [Fact]
    public async Task Remove_CaseWithoutEvidence_RemovesIt()
    {
        var existing = NewCase();
        Has(existing);

        await service.Remove(1);

        cases.Verify(r => r.Remove(existing), Times.Once);
    }

    [Fact]
    public async Task Assign_FreeDetective_SetsDetectiveAndStatus()
    {
        var existing = NewCase();
        Has(existing);
        detectives.Setup(r => r.Find(7)).ReturnsAsync(NewDetective());
        ActiveCases(2);

        await service.Assign(1, 7);

        Assert.Equal(7, existing.DetectiveId);
        Assert.Equal(CaseStatus.InProgress, existing.Status);
        cases.Verify(r => r.Update(existing), Times.Once);
    }

    [Fact]
    public async Task Assign_DetectiveAtLimit_Throws()
    {
        Has(NewCase());
        detectives.Setup(r => r.Find(7)).ReturnsAsync(NewDetective());
        ActiveCases(Rules.MaxActiveCases);

        await Assert.ThrowsAsync<RuleException>(() => service.Assign(1, 7));

        cases.Verify(r => r.Update(It.IsAny<Case>()), Times.Never);
    }

    [Fact]
    public async Task Assign_LastFreeSlot_Succeeds()
    {
        Has(NewCase());
        detectives.Setup(r => r.Find(7)).ReturnsAsync(NewDetective());
        ActiveCases(Rules.MaxActiveCases - 1);

        await service.Assign(1, 7);

        cases.Verify(r => r.Update(It.IsAny<Case>()), Times.Once);
    }

    [Fact]
    public async Task Assign_ClosedCase_Throws()
    {
        Has(NewCase(CaseStatus.Closed));
        detectives.Setup(r => r.Find(7)).ReturnsAsync(NewDetective());

        await Assert.ThrowsAsync<RuleException>(() => service.Assign(1, 7));
    }

    [Fact]
    public async Task Assign_MissingDetective_Throws()
    {
        Has(NewCase());

        var error = await Assert.ThrowsAsync<RuleException>(() => service.Assign(1, 99));

        Assert.Equal("Детектива не знайдено", error.Message);
    }

    [Fact]
    public async Task Assign_SameDetectiveAgain_Throws()
    {
        Has(NewCase(CaseStatus.InProgress, detectiveId: 7));
        detectives.Setup(r => r.Find(7)).ReturnsAsync(NewDetective());

        await Assert.ThrowsAsync<RuleException>(() => service.Assign(1, 7));
    }

    [Fact]
    public async Task Close_WithDetectiveAndEvidence_ClosesAndStampsDate()
    {
        var existing = NewCase(CaseStatus.InProgress, detectiveId: 7, evidence: 2);
        Has(existing);

        await service.Close(1);

        Assert.Equal(CaseStatus.Closed, existing.Status);
        Assert.Equal(Now, existing.ClosedAt);
    }

    [Fact]
    public async Task Close_WithoutDetective_Throws()
    {
        Has(NewCase(evidence: 1));

        var error = await Assert.ThrowsAsync<RuleException>(() => service.Close(1));

        Assert.Equal("Не можна закрити справу без призначеного детектива", error.Message);
    }

    [Fact]
    public async Task Close_WithoutEvidence_Throws()
    {
        Has(NewCase(CaseStatus.InProgress, detectiveId: 7));

        var error = await Assert.ThrowsAsync<RuleException>(() => service.Close(1));

        Assert.Equal("Не можна закрити справу без доказів", error.Message);
    }

    [Fact]
    public async Task Close_AlreadyClosed_Throws()
    {
        Has(NewCase(CaseStatus.Closed, detectiveId: 7, evidence: 1));

        await Assert.ThrowsAsync<RuleException>(() => service.Close(1));
    }
}
