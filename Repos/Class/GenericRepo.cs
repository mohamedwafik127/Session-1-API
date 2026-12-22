using ClinicMangement.Data;
using ClinicMangement.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicMangement.Repos.Class
{
    public class GenericRepo<TEntity> : IGenericRepo<TEntity> where TEntity : class
    {
        protected readonly ClinicDbContext context;
        protected readonly DbSet<TEntity> set;

        public GenericRepo(ClinicDbContext context)
        {
            this.context = context;
            set = context.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity entity)
        {
            await set.AddAsync(entity);
            return await context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(TEntity entity)
        {
            set.Remove(entity);
            return await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await set.AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await set.FindAsync(id);
        }

        public async Task<int> UpdateAsync(TEntity entity)
        {
            set.Update(entity);
            return await context.SaveChangesAsync();
        }
    }
}
