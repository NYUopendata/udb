using AutoMapper;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.Service.Base.BaseInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace IP_Web.Service.Base.BaseModel
{
    public abstract class FilterService<TViewModel, TEntity> : IFilterBaseService<TViewModel, TEntity>
    where TEntity : class
    {
        private readonly IRepository<TEntity> _Repository;
        public IRepository<TEntity> Repository => _Repository;

        public int CurrentPageNumber { get; set; }
        public int CurrentPageSize { get; set; }

        private IEnumerable<TViewModel> _FilterResult { get; set; }

        public IEnumerable<TViewModel> FilterResult => _FilterResult;

        public void AddCondition(Expression<Func<TViewModel, bool>> Column)
        {
            if (_FilterResult is null)
                _FilterResult = GetAllbyMemory(Repository.GetType().ToString(), null);
            _FilterResult = _FilterResult.AsQueryable().Where(Column).ToList();
        }

        public FilterService(IRepository<TEntity> repository)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TViewModel>();
                cfg.CreateMap<TViewModel, TEntity>();
            });
            _Repository = repository;
        }

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter);

        public virtual List<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Repository.GetQueryable().Where(whereCondition).Select(Mapper.Map<TEntity, TViewModel>).ToList();
        }

        public virtual List<TViewModel> GetAll()
        {
            return Repository.GetQueryable().Select(Mapper.Map<TEntity, TViewModel>).ToList();
        }

        public IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Repository.GetQueryable().Where(whereCondition).AsQueryable();
        }

        public long Count(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Repository.GetQueryable().Where(whereCondition).Count();
        }

        public long Count()
        {
            return Repository.GetQueryable().Count();
        }

        public List<TViewModel> GetAllbyMemory(string itemName, Expression<Func<TEntity, bool>> whereCondition)
        {
            List<TViewModel> obj = new List<TViewModel>();
            if (whereCondition != null)
                obj = MemoryCache.Cache.Get(itemName, () => this.GetAll(whereCondition));
            else
                obj = MemoryCache.Cache.Get(itemName, () => this.GetAll());
            return obj;
        }
    }
}