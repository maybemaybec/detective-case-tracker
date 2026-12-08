using Cases.Web.Controllers;
using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using static Cases.Tests.Builders;

namespace Cases.Tests.Controllers;

public class CasesControllerTests
{
    private readonly Mock<ICaseService> cases = new();
    private readonly Mock<IDetectiveService> detectives = new();
    private readonly CasesController controller;

    public CasesControllerTests()
    {
        controller = new CasesController(cases.Object, detectives.Object)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    [Fact]
    public async Task Index_PassesFiltersToService()
    {
        cases.Setup(s => s.Search("ключ", CaseStatus.Open)).ReturnsAsync([NewCase()]);

        var result = await controller.Index("ключ", CaseStatus.Open);

        var model = Assert.IsAssignableFrom<List<Case>>(Assert.IsType<ViewResult>(result).Model);
        Assert.Single(model);
    }

    [Fact]
    public async Task Details_MissingCase_ReturnsNotFound()
    {
        var result = await controller.Details(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ExistingCase_ReturnsViewWithDetectives()
    {
        cases.Setup(s => s.Get(1)).ReturnsAsync(NewCase());
        detectives.Setup(s => s.All()).ReturnsAsync([NewDetective()]);

        var result = await controller.Details(1);

        var model = Assert.IsType<CaseDetails>(Assert.IsType<ViewResult>(result).Model);
        Assert.Single(model.Detectives);
    }

    [Fact]
    public async Task Create_InvalidModel_ReturnsFormAndSkipsService()
    {
        controller.ModelState.AddModelError("Title", "Вкажіть назву справи");

        var result = await controller.Create(new Case());

        Assert.Equal("Form", Assert.IsType<ViewResult>(result).ViewName);
        cases.Verify(s => s.Add(It.IsAny<Case>()), Times.Never);
    }

    [Fact]
    public async Task Create_ValidModel_RedirectsToIndex()
    {
        var result = await controller.Create(new Case { Title = "Нова справа" });

        Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(result).ActionName);
    }

    [Fact]
    public async Task Edit_RuleViolation_ShowsErrorOnForm()
    {
        cases.Setup(s => s.Update(It.IsAny<Case>())).ThrowsAsync(new RuleException("Закриту справу не можна змінювати"));

        var result = await controller.Edit(NewCase());

        Assert.Equal("Form", Assert.IsType<ViewResult>(result).ViewName);
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task Assign_RuleViolation_StoresErrorAndRedirectsToDetails()
    {
        cases.Setup(s => s.Assign(1, 7)).ThrowsAsync(new RuleException("Детектив вже веде 5 справ"));

        var result = await controller.Assign(1, 7);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Детектив вже веде 5 справ", controller.TempData["Error"]);
    }

    [Fact]
    public async Task Close_Success_RedirectsWithoutError()
    {
        var result = await controller.Close(1);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.False(controller.TempData.ContainsKey("Error"));
        cases.Verify(s => s.Close(1), Times.Once);
    }

    [Fact]
    public async Task Remove_MissingCase_ReturnsNotFound()
    {
        var result = await controller.Remove(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Remove_RuleViolation_ReturnsDeleteViewWithError()
    {
        cases.Setup(s => s.Get(1)).ReturnsAsync(NewCase());
        cases.Setup(s => s.Remove(1)).ThrowsAsync(new RuleException("Не можна видалити справу, до якої прикріплено докази"));

        var result = await controller.Remove(1);

        Assert.Equal("Delete", Assert.IsType<ViewResult>(result).ViewName);
        Assert.False(controller.ModelState.IsValid);
    }
}
