using Cases.Web.Data;
using Cases.Web.Models;
using Cases.Web.Services;
using Moq;
using static Cases.Tests.Builders;

namespace Cases.Tests.Services;

public class DetectiveServiceTests
{
    private readonly Mock<IRepo<Detective>> detectives = new();
    private readonly DetectiveService service;

    public DetectiveServiceTests()
    {
        service = new DetectiveService(detectives.Object);
    }

    [Fact]
    public async Task Remove_WithoutCases_RemovesIt()
    {
        var existing = NewDetective();
        detectives.Setup(r => r.Find(7)).ReturnsAsync(existing);

        await service.Remove(7);

        detectives.Verify(r => r.Remove(existing), Times.Once);
    }

    [Fact]
    public async Task Remove_WithCases_Throws()
    {
        var existing = NewDetective();
        existing.Cases.Add(NewCase());
        detectives.Setup(r => r.Find(7)).ReturnsAsync(existing);

        await Assert.ThrowsAsync<RuleException>(() => service.Remove(7));

        detectives.Verify(r => r.Remove(It.IsAny<Detective>()), Times.Never);
    }

    [Fact]
    public async Task Update_MissingDetective_Throws()
    {
        await Assert.ThrowsAsync<RuleException>(() => service.Update(NewDetective(99)));
    }

    [Fact]
    public async Task Update_ExistingDetective_SavesChanges()
    {
        var incoming = NewDetective();
        detectives.Setup(r => r.Find(7)).ReturnsAsync(NewDetective());

        await service.Update(incoming);

        detectives.Verify(r => r.Update(incoming), Times.Once);
    }

    [Fact]
    public async Task All_ReturnsRepoList()
    {
        detectives.Setup(r => r.List(null)).ReturnsAsync([NewDetective(1), NewDetective(2)]);

        var result = await service.All();

        Assert.Equal(2, result.Count);
    }
}
