using Company.DataAccess.Data.Contexts;
using Company.DataAccess.Data.Repositories.Interfaces;
using Company.DataAccess.Models.DepartmentModule;
using Company.DataAccess.Models.Shared;
namespace Company.DataAccess.Data.Repositories.Classes
{
    public class GenericRepository<TEntity> (CompanySystemDbContext _dbContext) : IGenericRepository<TEntity> where TEntity : BaseEntity
    {

        public IEnumerable<TEntity> GetAll(bool withTraching = false)
        {
            if (withTraching)
            {
                return _dbContext.Set<TEntity>().Where(entity => entity.IsDeleted==false).ToList(); // there is the importance of Set<TEntity> , Bcause i don'e know the type of it
            }
            else
            {
                return _dbContext.Set<TEntity>().Where(entity => entity.IsDeleted == false).AsNoTracking().ToList();
            }
        }
        public TEntity? GetById(int id) => _dbContext.Set<TEntity>().Find(id);

        public int Add(TEntity Entity)
        {
            _dbContext.Set<TEntity>().Add(Entity);
            return _dbContext.SaveChanges(); // Returns the number of state entries written to the database
        }

        public int Update(TEntity Entity)
        {
            _dbContext.Set<TEntity>().Update(Entity);
            return _dbContext.SaveChanges();
        }
        public int Remove(TEntity Entity)
        {
            var existingEntity = _dbContext.Set<TEntity>().Find(Entity.Id);
            if (existingEntity != null)
            {
                _dbContext.Set<TEntity>().Remove(existingEntity);
                return _dbContext.SaveChanges();
            }
            return 0;
        }
    }
}
