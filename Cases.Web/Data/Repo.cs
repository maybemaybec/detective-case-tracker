using System.Linq.Expressions;
using Cases.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Cases.Web.Data;

public class Repo<T>(AppDb db) : IRepo<T> where T : Entity
{
    private IQueryable<T> Full()
    {
        var query = db.Set<T>().AsQueryable();
        foreach (var nav in db.Model.FindEntityType(typeof(T))!.GetNavigations())
        {
            query = query.Include(nav.Name);
        }
        return query.AsSplitQuery();
    }

    public async Task<List<T>> List(Expression<Func<T, bool>>? filter = null)
    {
        var query = Full();
        if (filter is not null)
        {
            query = query.Where(filter);
        }
        return await query.OrderBy(e => e.Id).ToListAsync();
    }

    public Task<T?> Find(int id) => Full().FirstOrDefaultAsync(e => e.Id == id);

    public Task<int> Count(Expression<Func<T, bool>> filter) => db.Set<T>().CountAsync(filter);

    public async Task Add(T item)
    {
        db.Set<T>().Add(item);
        await db.SaveChangesAsync();
    }

    public async Task Update(T item)
    {
        if (db.Entry(item).State == EntityState.Detached)
        {
            var tracked = await db.Set<T>().FindAsync(item.Id);
            db.Entry(tracked!).CurrentValues.SetValues(item);
        }
        await db.SaveChangesAsync();
    }

    public async Task Remove(T item)
    {
        db.Set<T>().Remove(item);
        await db.SaveChangesAsync();
    }
}
