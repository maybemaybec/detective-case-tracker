using Cases.Web.Data;
using Cases.Web.Models;

namespace Cases.Web.Services;

public class CaseItemService<T>(IRepo<T> items, IRepo<Case> cases) : ICaseItemService<T> where T : CaseItem
{
    public Task<T?> Get(int id) => items.Find(id);

    public async Task Add(T item)
    {
        var parent = await LoadCase(item.CaseId);
        Check(item, parent);
        await items.Add(item);
    }

    public async Task Update(T item)
    {
        var existing = await Load(item.Id);
        var parent = await LoadCase(existing.CaseId);
        item.CaseId = existing.CaseId;
        Check(item, parent);
        await items.Update(item);
    }

    public async Task Remove(int id)
    {
        var existing = await Load(id);
        await LoadCase(existing.CaseId);
        await items.Remove(existing);
    }

    protected virtual void Check(T item, Case parent)
    {
    }

    private async Task<T> Load(int id) => await items.Find(id) ?? throw new RuleException("Запис не знайдено");

    private async Task<Case> LoadCase(int id)
    {
        var parent = await cases.Find(id) ?? throw new RuleException("Справу не знайдено");
        if (parent.Status == CaseStatus.Closed)
        {
            throw new RuleException("Закриту справу не можна змінювати");
        }
        return parent;
    }
}
