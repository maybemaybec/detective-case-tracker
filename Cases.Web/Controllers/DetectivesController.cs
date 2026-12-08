using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cases.Web.Controllers;

public class DetectivesController(IDetectiveService service) : CrudController<Detective>(service)
{
    public async Task<IActionResult> Index() => View(await service.All());

    protected override IActionResult Done(Detective item) => RedirectToAction(nameof(Index));
}
