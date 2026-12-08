using Cases.Web.Models;

namespace Cases.Web.Services;

public class RuleException(string message) : Exception(message);

public static class Rules
{
    public const int MaxActiveCases = 5;
}

public interface ICrud<T> where T : Entity
{
    Task<T?> Get(int id);

    Task Add(T item);

    Task Update(T item);

    Task Remove(int id);
}

public interface ICaseService : ICrud<Case>
{
    Task<List<Case>> Search(string? text, CaseStatus? status);

    Task Assign(int caseId, int detectiveId);

    Task Close(int caseId);
}

public interface IDetectiveService : ICrud<Detective>
{
    Task<List<Detective>> All();
}

public interface ICaseItemService<T> : ICrud<T> where T : CaseItem;
