using AutoMapper;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.Service.Base.BaseInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseModel
{
    public class FilterService<M, T, E> : IFilterBaseService<M, T, E>
      where E : RepositoryBase<T>
    where T : class
    {
        public E Entity;
        public FilterService(RepositoryBase<T> obj)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<T, M>();
                cfg.CreateMap<M, T>();
            });
            Entity = (E)obj;
        }

        public virtual List<M> GetAll(Expression<Func<T, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).Select(Mapper.Map<T, M>).ToList();
        }

        public virtual List<M> GetAll()
        {
            return Entity.GetQueryable().Select(Mapper.Map<T, M>).ToList();
        }

        public IQueryable<T> Query(Expression<Func<T, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).AsQueryable();
        }

        public long Count(Expression<Func<T, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).Count();
        }

        public long Count()
        {
            return Entity.GetQueryable().Count();
        }

        public List<M> GetAllbyMemory(string itemName, Expression<Func<T, bool>> whereCondition)
        {
            List<M> obj = new List<M>();
            if (whereCondition!=null)
                obj = MemoryCache.Cache.Get(itemName, () => this.GetAll(whereCondition));
            else
                obj = MemoryCache.Cache.Get(itemName, () => this.GetAll());
            return obj;
        }
    }
}
