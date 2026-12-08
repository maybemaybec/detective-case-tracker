using Cases.Web.Data;
using Cases.Web.Models;

namespace Cases.Web.Services;

public class DetectiveService(IRepo<Detective> detectives) : IDetectiveService
{
    public Task<List<Detective>> All() => detectives.List();

    public Task<Detective?> Get(int id) => detectives.Find(id);

    public Task Add(Detective item) => detectives.Add(item);

    public async Task Update(Detective item)
    {
        await Load(item.Id);
        await detectives.Update(item);
    }

    public async Task Remove(int id)
    {
        var existing = await Load(id);
        if (existing.Cases.Count > 0)
        {
            throw new RuleException("Не можна видалити детектива, який має справи");
        }
        await detectives.Remove(existing);
    }

    private async Task<Detective> Load(int id) =>
        await detectives.Find(id) ?? throw new RuleException("Детектива не знайдено");
}
