using AutoMapper;
using IP_Web.Domain.Helper.MemoryCache;
using IP_Web.Domain.Repository.Interface;
using IP_Web.Domain.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace IP_Web.Domain.Service.Report
{
    public abstract class ReadOnlyReportService<TViewModel> : IReadOnlyReportService<TViewModel>
    {
        public string ServiceName => GetType().Name.Replace("Service", "").Trim();

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter);
    }

    public abstract class ReadOnlyReportService<TViewModel, TEntity> : IReadOnlyService<TViewModel, TEntity>, IReadOnlyReportService<TViewModel>
    where TEntity : class
    {
        public IReadOnlyRepository<TEntity> Repository { get; }

        private IEnumerable<TViewModel> _FilterResult { get; set; }

        public IEnumerable<TViewModel> FilterResult => _FilterResult;

        public string ServiceName => GetType().Name.Replace("Service", "").Trim();

        public ReadOnlyReportService(IReadOnlyRepository<TEntity> repository)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TViewModel>();
                cfg.CreateMap<TViewModel, TEntity>();
            });
            Repository = repository;
        }

        public void AddCondition(Expression<Func<TViewModel, bool>> Column)
        {
            if (_FilterResult is null)
                _FilterResult = GetAllbyMemory(Repository.GetType().ToString(), null);
            _FilterResult = _FilterResult.AsQueryable().Where(Column).ToList();
        }

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter);

        public virtual IEnumerable<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Repository.GetQueryable().Where(whereCondition).Select(Mapper.Map<TEntity, TViewModel>).ToList();
        }

        public virtual IEnumerable<TViewModel> GetAll()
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

        public IEnumerable<TViewModel> GetAllbyMemory(string itemName, Expression<Func<TEntity, bool>> whereCondition)
        {
            List<TViewModel> obj = new List<TViewModel>();
            if (whereCondition != null)
                obj = MemoryCache.Cache.Get(itemName, () => this.GetAll(whereCondition).ToList());
            else
                obj = MemoryCache.Cache.Get(itemName, () => this.GetAll().ToList());
            return obj;
        }
    }
}