using Cases.Web.Controllers;
using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Cases.Tests.Controllers;

public class ItemControllerTests
{
    private readonly Mock<ICaseItemService<Suspect>> service = new();
    private readonly SuspectsController controller;

    public ItemControllerTests()
    {
        controller = new SuspectsController(service.Object);
    }

    [Fact]
    public void Create_Get_PrefillsCaseId()
    {
        var result = controller.Create(5);

        var model = Assert.IsType<Suspect>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(5, model.CaseId);
    }

    [Fact]
    public async Task Create_Post_RedirectsToCaseDetails()
    {
        var result = await controller.Create(new Suspect { CaseId = 5, Name = "Віктор" });

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Cases", redirect.ControllerName);
        Assert.Equal(5, redirect.RouteValues!["id"]);
    }

    [Fact]
    public async Task Create_RuleViolation_ReturnsFormWithError()
    {
        service.Setup(s => s.Add(It.IsAny<Suspect>())).ThrowsAsync(new RuleException("Закриту справу не можна змінювати"));

        var result = await controller.Create(new Suspect { CaseId = 5, Name = "Віктор" });

        Assert.Equal("Form", Assert.IsType<ViewResult>(result).ViewName);
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task Edit_Get_MissingItem_ReturnsNotFound()
    {
        var result = await controller.Edit(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Remove_RedirectsToCaseOfDeletedItem()
    {
        service.Setup(s => s.Get(3)).ReturnsAsync(new Suspect { Id = 3, CaseId = 8 });

        var result = await controller.Remove(3);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(8, redirect.RouteValues!["id"]);
        service.Verify(s => s.Remove(3), Times.Once);
    }

    [Fact]
    public void Evidence_Create_Get_PrefillsToday()
    {
        var evidence = new EvidenceController(Mock.Of<ICaseItemService<Evidence>>());

        var result = evidence.Create(2);

        var model = Assert.IsType<Evidence>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(DateTime.Today, model.CollectedAt);
    }
}
