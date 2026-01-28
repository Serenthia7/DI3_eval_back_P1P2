using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using QuestService.Domain.Entities;
using QuestService.Infrastructure.Persistence;

namespace QuestService.Infrastructure.Interfaces;

public interface IGenericRepository<TEntity> where TEntity : class
{

    QuestDbContext DbContext { get; }

    #region CREATE

    /// <summary>
    ///     Inserts a new entity.
    /// </summary>
    /// <param name="entity">The entity to insert.</param>
    TEntity Add(TEntity entity);

    /// <summary>
    ///     Inserts a range of entities.
    /// </summary>
    /// <param name="entities">The entities to insert.</param>
    void Add(IEnumerable<TEntity> entities);

    #endregion

    #region READ

    Task<TEntity?> GetByIdAsync(
        CancellationToken cancellationToken = default,
        params object?[]? keyValues
    );

    Task<TEntity?> GetFirstOrDefaultAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    );

    Task<T?> GetFirstOrDefaultAsync<T>(
        Expression<Func<TEntity, T>> projection,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    );

    Task<TProjection?> GetFirstOrDefaultAsync<TProjection>(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    );

    Task<TEntity?> GetFirstOrDefaultAsync(
        IQueryable<TEntity> queryable,
        CancellationToken cancellationToken = default
    );

    IQueryable<TEntity> Queryable { get; }

    Task<List<TEntity>> GetMultipleAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    );

    Task<List<TEntity>> GetMultipleAsync(
        IQueryable<TEntity> queryable,
        CancellationToken cancellationToken = default
    );

    Task<List<T>> GetMultipleAsync<T>(
        IQueryable<TEntity> queryable,
        Expression<Func<TEntity, T>> projection,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default
    );

    Task<List<T>> GetMultipleAsync<T>(
        Expression<Func<TEntity, T>> projection,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default
    );

    Task<List<TProjection>> GetMultipleAsync<TProjection>(IQueryable<Quest> query,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Uses raw SQL queries to fetch the specified entity data.
    ///     Can be used with PostgreSQL-specific clauses like FOR UPDATE.
    /// </summary>
    IQueryable<TEntity> FromSqlRaw(string sql, params object[] parameters);

    #endregion

    #region UPDATE

    TEntity Update(TEntity entity);

    void Update(IEnumerable<TEntity> entities);

    #endregion

    #region DELETE

    Task DeleteAsync(object id, CancellationToken cancellationToken = default);

    void Delete(TEntity entityToDelete);

    void Delete(IEnumerable<TEntity> entities);

    #endregion

    #region OTHER

    Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default
    );

    Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default
    );

    #endregion
}