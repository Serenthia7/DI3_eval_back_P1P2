using Microsoft.EntityFrameworkCore;
using QuestService.Infrastructure.Interfaces;
using QuestService.Infrastructure.Persistence;

namespace QuestService.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly QuestDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();
        private bool _disposed = false;

        public UnitOfWork(QuestDbContext context)
        {
            _context = context;
        }

        // Propriété DbContext exposée
        public DbContext DbContext => _context;

        // Retourne le repository générique pour l'entité TEntity
        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            var type = typeof(TEntity);

            if (_repositories.TryGetValue(type, out var repository))
                return (IGenericRepository<TEntity>)repository;

            var repo = new GenericRepository<TEntity>(_context);
            _repositories[type] = repo;
            return repo;
        }

        // Exécution de SQL brut
        public int ExecuteSqlCommand(string sql, params object[] parameters)
        {
            return _context.Database.ExecuteSqlRaw(sql, parameters);
        }

        // Sauvegarde asynchrone
        public async Task<int> SaveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        // Dispose pattern
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                foreach (var repo in _repositories.Values)
                {
                    if (repo is IDisposable disposableRepo)
                        disposableRepo.Dispose();
                }
                _repositories.Clear();

                _context.Dispose();
            }

            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~UnitOfWork()
        {
            Dispose(false);
        }
    }
}
