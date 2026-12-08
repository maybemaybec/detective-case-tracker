using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cases.Web.Controllers;

public abstract class CrudController<T>(ICrud<T> service) : Controller where T : Entity, new()
{
    protected abstract IActionResult Done(T item);

    protected virtual T Blank(int? caseId) => new();

    public IActionResult Create(int? caseId) => View("Form", Blank(caseId));

    [HttpPost]
    public async Task<IActionResult> Create(T item)
    {
        return await Save(item, service.Add);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await service.Get(id);
        return item is null ? NotFound() : View("Form", item);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(T item)
    {
        return await Save(item, service.Update);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await service.Get(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> Remove(int id)
    {
        var item = await service.Get(id);
        if (item is null)
        {
            return NotFound();
        }
        try
        {
            await service.Remove(id);
            return Done(item);
        }
        catch (RuleException error)
        {
            ModelState.AddModelError("", error.Message);
            return View("Delete", item);
        }
    }

    private async Task<IActionResult> Save(T item, Func<T, Task> action)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", item);
        }
        try
        {
            await action(item);
            return Done(item);
        }
        catch (RuleException error)
        {
            ModelState.AddModelError("", error.Message);
            return View("Form", item);
        }
    }
}
