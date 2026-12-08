using Cases.Web.Data;
using Cases.Web.Models;

namespace Cases.Web.Services;

public class CaseService(IRepo<Case> cases, IRepo<Detective> detectives, TimeProvider time) : ICaseService
{
    public Task<List<Case>> Search(string? text, CaseStatus? status)
    {
        var word = text?.Trim() ?? "";
        return cases.List(c => (word == "" || c.Title.Contains(word)) && (status == null || c.Status == status));
    }

    public Task<Case?> Get(int id) => cases.Find(id);

    public async Task Add(Case item)
    {
        await EnsureUniqueTitle(item);
        item.OpenedAt = time.GetLocalNow().DateTime;
        item.Status = CaseStatus.Open;
        item.DetectiveId = null;
        await cases.Add(item);
    }

    public async Task Update(Case item)
    {
        var existing = await Load(item.Id);
        EnsureOpen(existing);
        await EnsureUniqueTitle(item);
        existing.Title = item.Title;
        existing.Description = item.Description;
        await cases.Update(existing);
    }

    public async Task Remove(int id)
    {
        var existing = await Load(id);
        if (existing.Evidence.Count > 0)
        {
            throw new RuleException("Не можна видалити справу, до якої прикріплено докази");
        }
        await cases.Remove(existing);
    }

    public async Task Assign(int caseId, int detectiveId)
    {
        var existing = await Load(caseId);
        EnsureOpen(existing);
        var detective = await detectives.Find(detectiveId) ?? throw new RuleException("Детектива не знайдено");
        if (existing.DetectiveId == detectiveId)
        {
            throw new RuleException("Справу вже призначено цьому детективу");
        }
        var active = await cases.Count(c => c.DetectiveId == detectiveId && c.Status != CaseStatus.Closed);
        if (active >= Rules.MaxActiveCases)
        {
            throw new RuleException($"Детектив {detective.Name} вже веде {Rules.MaxActiveCases} справ");
        }
        existing.DetectiveId = detectiveId;
        existing.Status = CaseStatus.InProgress;
        await cases.Update(existing);
    }

    public async Task Close(int caseId)
    {
        var existing = await Load(caseId);
        EnsureOpen(existing);
        if (existing.DetectiveId is null)
        {
            throw new RuleException("Не можна закрити справу без призначеного детектива");
        }
        if (existing.Evidence.Count == 0)
        {
            throw new RuleException("Не можна закрити справу без доказів");
        }
        existing.Status = CaseStatus.Closed;
        existing.ClosedAt = time.GetLocalNow().DateTime;
        await cases.Update(existing);
    }

    private async Task EnsureUniqueTitle(Case item)
    {
        item.Title = item.Title.Trim();
        var taken = await cases.Count(c => c.Title == item.Title && c.Status != CaseStatus.Closed && c.Id != item.Id);
        if (taken > 0)
        {
            throw new RuleException("Справа з такою назвою вже існує");
        }
    }

    private async Task<Case> Load(int id) => await cases.Find(id) ?? throw new RuleException("Справу не знайдено");

    private static void EnsureOpen(Case item)
    {
        if (item.Status == CaseStatus.Closed)
        {
            throw new RuleException("Закриту справу не можна змінювати");
        }
    }
}
