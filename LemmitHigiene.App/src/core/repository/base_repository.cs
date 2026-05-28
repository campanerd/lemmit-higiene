using Microsoft.EntityFrameworkCore;
using LemmitHigiene.App.infra.db;

namespace LemmitHigiene.App.core.repository;

public class base_repository<T> where T : class
{
    protected readonly AppDbContext _ctx;
    protected readonly DbSet<T> _set;

    public base_repository(AppDbContext ctx)
    {
        _ctx = ctx;
        _set = ctx.Set<T>();
    }

    public List<T> get_all() => _set.ToList();

    public T? get_by_id(params object[] ids) => _set.Find(ids);

    public void inserir(T entity)
    {
        _set.Add(entity);
        _ctx.SaveChanges();
    }

    public void inserir_lote(List<T> entities)
    {
        _set.AddRange(entities);
        _ctx.SaveChanges();
    }

    public void atualizar(T entity)
    {
        _set.Update(entity);
        _ctx.SaveChanges();
    }

    public void deletar(T entity)
    {
        _set.Remove(entity);
        _ctx.SaveChanges();
    }

    public IQueryable<T> query() => _set.AsQueryable();
}
