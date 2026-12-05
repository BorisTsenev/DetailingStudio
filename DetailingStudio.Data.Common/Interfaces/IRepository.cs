using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Data.Common.Interfaces
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> GetAll();

        IQueryable<T> GetAllAsNoTracking();

        Task<T?> GetByIdAsync(params object[] keyValues);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);


        Task<int> SaveChangesAsync();
    }
}
