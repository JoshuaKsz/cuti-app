using CutiApp2.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CutiApp2.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly CutiApp2DbContext _context;
        private readonly DbSet<T> _dbSet;
        private IDbContextTransaction? _transaction;

        public Repository(CutiApp2DbContext context)
        {
            this._context = context;
            this._dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(long id)
        {
            return await this._dbSet.FindAsync(id);
        }

        public async Task<T?> GetByIdAsync(long id, params string[] includeProperties)
        {
            IQueryable<T> query = this._dbSet;
            foreach (string includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return await query.FirstOrDefaultAsync(e => EF.Property<long>(e, "Id") == id);
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await this._dbSet.ToListAsync();
        }

        public async Task<List<T>> GetAllAsync(params string[] includeProperties)
        {
            IQueryable<T> query = this._dbSet;
            foreach (string includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return await query.ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await this._dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            this._dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            this._dbSet.Remove(entity);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await this._context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            this._transaction = await this._context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (this._transaction != null)
            {
                await this._transaction.CommitAsync();
                await this._transaction.DisposeAsync();
                this._transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (this._transaction != null)
            {
                await this._transaction.RollbackAsync();
                await this._transaction.DisposeAsync();
                this._transaction = null;
            }
        }
    }
}
