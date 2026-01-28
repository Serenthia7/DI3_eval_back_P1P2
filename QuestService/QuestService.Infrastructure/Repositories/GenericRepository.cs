using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using QuestService.Domain.Entities;
using QuestService.Infrastructure.Interfaces;
using QuestService.Infrastructure.Persistence;

namespace QuestService.Infrastructure.Repositories;

public class GenericRepository<TEntity> : IGenericRepository <TEntity>
    where TEntity : class
{
    public QuestDbContext DbContext { get; }

    protected DbSet<TEntity> DbSet => DbContext.Set<TEntity>();

    public GenericRepository(QuestDbContext dbContext)
    {
        DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    #region CREATE

    public TEntity Add(TEntity entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        DbSet.Add(entity);
        return entity;
    }

    public void Add(IEnumerable<TEntity> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        DbSet.AddRange(entities);
    }

    #endregion

    #region READ

    public IQueryable<TEntity> Queryable => DbSet.AsQueryable();

    public async Task<TEntity?> GetByIdAsync(
        CancellationToken cancellationToken = default,
        params object?[]? keyValues
    )
    {
        if (keyValues is null || keyValues.Length == 0)
            throw new ArgumentException("Key values must be provided.", nameof(keyValues));

        return await DbSet.FindAsync(keyValues, cancellationToken);
    }

    public async Task<TEntity?> GetFirstOrDefaultAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> query = DbSet;

        if (disableTracking)
            query = query.AsNoTracking();

        if (include is not null)
            query = include(query);

        if (predicate is not null)
            query = query.Where(predicate);

        if (orderBy is not null)
            query = orderBy(query);

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetFirstOrDefaultAsync<T>(
        Expression<Func<TEntity, T>> projection,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        if (projection == null) throw new ArgumentNullException(nameof(projection));

        IQueryable<TEntity> query = DbSet;

        if (disableTracking)
            query = query.AsNoTracking();

        if (predicate is not null)
            query = query.Where(predicate);

        if (orderBy is not null)
            query = orderBy(query);

        return await query.Select(projection).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TProjection?> GetFirstOrDefaultAsync<TProjection>(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> query = DbSet;

        if (disableTracking)
            query = query.AsNoTracking();

        if (include is not null)
            query = include(query);

        if (predicate is not null)
            query = query.Where(predicate);

        if (orderBy is not null)
            query = orderBy(query);

        // Ici tu pourras brancher Mapster si tu veux projeter vers un TProjection complexe:
        // return await query.ProjectToType<TProjection>().FirstOrDefaultAsync(cancellationToken);
        // Pour rester générique sans dépendance directe, on utilise simplement Cast/Select si TProjection == TEntity.
        // Si tu comptes toujours projeter via Mapster, tu peux remplacer cette implémentation.
        if (typeof(TProjection) == typeof(TEntity))
        {
            var entity = await query.FirstOrDefaultAsync(cancellationToken);
            return (TProjection?)(object?)entity!;
        }

        throw new NotSupportedException(
            $"Cette surcharge nécessite une projection explicite (Mapster / Select) pour {typeof(TProjection).Name}."
        );
    }

    public async Task<TEntity?> GetFirstOrDefaultAsync(
        IQueryable<TEntity> queryable,
        CancellationToken cancellationToken = default
    )
    {
        if (queryable == null) throw new ArgumentNullException(nameof(queryable));

        return await queryable.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<TEntity>> GetMultipleAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> query = DbSet;

        if (disableTracking)
            query = query.AsNoTracking();

        if (include is not null)
            query = include(query);

        if (predicate is not null)
            query = query.Where(predicate);

        if (orderBy is not null)
            query = orderBy(query);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<List<TEntity>> GetMultipleAsync(
        IQueryable<TEntity> queryable,
        CancellationToken cancellationToken = default
    )
    {
        if (queryable == null) throw new ArgumentNullException(nameof(queryable));

        return await queryable.ToListAsync(cancellationToken);
    }

    public async Task<List<T>> GetMultipleAsync<T>(
        IQueryable<TEntity> queryable,
        Expression<Func<TEntity, T>> projection,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default
    )
    {
        if (queryable == null) throw new ArgumentNullException(nameof(queryable));
        if (projection == null) throw new ArgumentNullException(nameof(projection));

        IQueryable<TEntity> query = queryable;

        if (orderBy is not null)
            query = orderBy(query);

        return await query.Select(projection).ToListAsync(cancellationToken);
    }

    public async Task<List<T>> GetMultipleAsync<T>(
        Expression<Func<TEntity, T>> projection,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        if (projection == null) throw new ArgumentNullException(nameof(projection));

        IQueryable<TEntity> query = DbSet;

        if (disableTracking)
            query = query.AsNoTracking();

        if (predicate is not null)
            query = query.Where(predicate);

        if (orderBy is not null)
            query = orderBy(query);

        return await query.Select(projection).ToListAsync(cancellationToken);
    }

    public async Task<List<TProjection>> GetMultipleAsync<TProjection>(IQueryable<Quest> query1,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = DbSet;

        if (disableTracking)
            query = query.AsNoTracking();

        if (include is not null)
            query = include(query);

        if (predicate is not null)
            query = query.Where(predicate);

        if (orderBy is not null)
            query = orderBy(query);

        // Comme pour FirstOrDefault + TProjection : ici tu pourras utiliser Mapster:
        // return await query.ProjectToType<TProjection>().ToListAsync(cancellationToken);
        if (typeof(TProjection) == typeof(TEntity))
        {
            var list = await query.ToListAsync(cancellationToken);
            return list.Cast<TProjection>().ToList();
        }

        throw new NotSupportedException(
            $"Cette surcharge nécessite une projection explicite (Mapster / Select) pour {typeof(TProjection).Name}."
        );
    }

    public IQueryable<TEntity> FromSqlRaw(string sql, params object[] parameters)
    {
        if (string.IsNullOrWhiteSpace(sql)) throw new ArgumentException("SQL must be provided.", nameof(sql));

        return DbSet.FromSqlRaw(sql, parameters);
    }

    #endregion

    #region UPDATE

    public TEntity Update(TEntity entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        DbSet.Attach(entity);
        DbContext.Entry(entity).State = EntityState.Modified;
        return entity;
    }

    public void Update(IEnumerable<TEntity> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        foreach (var entity in entities)
        {
            DbSet.Attach(entity);
            DbContext.Entry(entity).State = EntityState.Modified;
        }
    }

    #endregion

    #region DELETE

    public async Task DeleteAsync(object id, CancellationToken cancellationToken = default)
    {
        if (id == null) throw new ArgumentNullException(nameof(id));

        var entityToDelete = await DbSet.FindAsync(new[] { id }, cancellationToken);
        if (entityToDelete == null)
            return;

        Delete(entityToDelete);
    }

    public void Delete(TEntity entityToDelete)
    {
        if (entityToDelete == null) throw new ArgumentNullException(nameof(entityToDelete));

        if (DbContext.Entry(entityToDelete).State == EntityState.Detached)
        {
            DbSet.Attach(entityToDelete);
        }

        DbSet.Remove(entityToDelete);
    }

    public void Delete(IEnumerable<TEntity> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        DbSet.RemoveRange(entities);
    }

    #endregion

    #region OTHER

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> query = DbSet;

        if (predicate is not null)
            query = query.Where(predicate);

        return query.CountAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default
    )
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));

        return DbSet.AnyAsync(predicate, cancellationToken);
    }

    #endregion
}
