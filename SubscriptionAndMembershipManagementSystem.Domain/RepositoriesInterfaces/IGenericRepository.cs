using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id, bool AsTracked = false);
        Task<ICollection<T>?> GetAllAsync(bool AsTracked = false);
        Task<T> AddAsync(T entity);
        Task<T> Add(T entity);
        Task AddRangeAsync(ICollection<T> entities);
        Task<T> UpdateAsync(T entity);
        Task UpdateRangeAsync(ICollection<T> entities);
        Task DeleteAsync(T entity);
        Task DeleteRangeAsync(ICollection<T> entities);
        Task<IQueryable<T>> FilterListAsync<TKey>(Expression<Func<T, TKey>> orderBy, Expression<Func<T, bool>> searchPredicate = null, bool ascendenig = true);
        Task<IDbContextTransaction> BeginTransactionAsync();
        IDbContextTransaction BeginTransaction();
        Task SaveChangesAsync();
        Task CommitAsync();
        Task RollBackAsync();
        void Commit();
        void RollBack();
    }
}
