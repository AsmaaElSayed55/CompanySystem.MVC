using Company.DataAccess.Models.DepartmentModule;
using Company.DataAccess.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DataAccess.Data.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        int Add(TEntity Entity);
        IEnumerable<TEntity> GetAll(bool withTraching = false);
        TEntity? GetById(int id);
        int Remove(TEntity Entity);
        int Update(TEntity Entity);
    }

}
