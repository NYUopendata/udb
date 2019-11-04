using Infrastructure.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data.Repository.Interface
{
    public interface IRepository<T> where T : BaseEntity
    {
        T GetById(string PrimaryKey);

        //T GetSingleBySpec(ISpecification<T> spec);
        IEnumerable<T> ListAll();

        //IEnumerable<T> List(ISpecification<T> spec);
        T Add(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}