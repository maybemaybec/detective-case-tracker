using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cases.Web.Controllers;

public abstract class ItemController<T>(ICaseItemService<T> service) : CrudController<T>(service)
    where T : CaseItem, new()
{
    protected override T Blank(int? caseId) => new() { CaseId = caseId ?? 0 };

    protected override IActionResult Done(T item) =>
        RedirectToAction("Details", "Cases", new { id = item.CaseId });
}

public class SuspectsController(ICaseItemService<Suspect> service) : ItemController<Suspect>(service);

public class EvidenceController(ICaseItemService<Evidence> service) : ItemController<Evidence>(service)
{
    protected override Evidence Blank(int? caseId) =>
        new() { CaseId = caseId ?? 0, CollectedAt = DateTime.Today };
}

public class WitnessesController(ICaseItemService<Witness> service) : ItemController<Witness>(service);
