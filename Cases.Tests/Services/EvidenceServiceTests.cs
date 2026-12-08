using Cases.Web.Data;
using Cases.Web.Models;
using Cases.Web.Services;
using Moq;
using static Cases.Tests.Builders;

namespace Cases.Tests.Services;

public class EvidenceServiceTests
{
    private readonly Mock<IRepo<Evidence>> items = new();
    private readonly Mock<IRepo<Case>> cases = new();
    private readonly EvidenceService service;

    public EvidenceServiceTests()
    {
        cases.Setup(r => r.Find(1)).ReturnsAsync(NewCase());
        service = new EvidenceService(items.Object, cases.Object, new FixedTime(Now));
    }

    private Evidence At(int daysFromNow) =>
        new() { CaseId = 1, Title = "Відбитки", CollectedAt = Now.AddDays(daysFromNow) };

    [Theory]
    [InlineData(-5)]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task Add_DateInsideCaseLifetime_Succeeds(int daysFromNow)
    {
        var item = At(daysFromNow);

        await service.Add(item);

        items.Verify(r => r.Add(item), Times.Once);
    }

    [Fact]
    public async Task Add_DateBeforeCaseOpened_Throws()
    {
        var error = await Assert.ThrowsAsync<RuleException>(() => service.Add(At(-6)));

        Assert.Equal("Доказ не може бути зібраний раніше за відкриття справи", error.Message);
    }

    [Fact]
    public async Task Add_FutureDate_Throws()
    {
        var error = await Assert.ThrowsAsync<RuleException>(() => service.Add(At(1)));

        Assert.Equal("Дата збору доказу не може бути в майбутньому", error.Message);
        items.Verify(r => r.Add(It.IsAny<Evidence>()), Times.Never);
    }
}
