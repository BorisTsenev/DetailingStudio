using DetailingStudio.Data.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DetailingStudio.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly DetailingStudioDbContext context;
        private readonly DbSet<T> dbSet;
        

        public Repository(DetailingStudioDbContext context)
        {
            this.context = context;
            this.dbSet = context.Set<T>();
        }


        public IQueryable<T> GetAll()
        {
            return this.dbSet;
        }

        public IQueryable<T> GetAllAsNoTracking()
        {
            return this.dbSet.AsNoTracking();
        }

        public async Task<T?> GetByIdAsync(params object[] keyValues)
        {
            return await this.dbSet.FindAsync(keyValues);
        }

        public async Task AddAsync(T entity)
        {
            await this.dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            this.dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            this.dbSet.Remove(entity);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await this.context.SaveChangesAsync();
        }
    }
}
