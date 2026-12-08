using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cases.Web.Controllers;

public class CasesController(ICaseService cases, IDetectiveService detectives) : CrudController<Case>(cases)
{
    public async Task<IActionResult> Index(string? text, CaseStatus? status)
    {
        ViewData["Text"] = text;
        ViewData["Status"] = status;
        return View(await cases.Search(text, status));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await cases.Get(id);
        if (item is null)
        {
            return NotFound();
        }
        return View(new CaseDetails(item, await detectives.All()));
    }

    [HttpPost]
    public Task<IActionResult> Assign(int id, int detectiveId) => Act(id, () => cases.Assign(id, detectiveId));

    [HttpPost]
    public Task<IActionResult> Close(int id) => Act(id, () => cases.Close(id));

    protected override IActionResult Done(Case item) => RedirectToAction(nameof(Index));

    private async Task<IActionResult> Act(int id, Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (RuleException error)
        {
            TempData["Error"] = error.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }
}

public record CaseDetails(Case Item, List<Detective> Detectives);

public record ItemList(string Title, string Controller, int CaseId, bool IsClosed, IEnumerable<CaseItem> Items);
