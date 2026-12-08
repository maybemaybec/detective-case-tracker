using System.Linq.Expressions;
using Cases.Web.Models;

namespace Cases.Web.Data;

public interface IRepo<T> where T : Entity
{
    Task<List<T>> List(Expression<Func<T, bool>>? filter = null);

    Task<T?> Find(int id);

    Task<int> Count(Expression<Func<T, bool>> filter);

    Task Add(T item);

    Task Update(T item);

    Task Remove(T item);
}
