using AutoMapper;
using Infrastructure.Helper.MemoryCache;
using IP_Web.Domain.Entities.ReportDefinition;
using IP_Web.Domain.Entities.ReportDefinition.Interface;
using IP_Web.Domain.Repository.Interface;
using IP_Web.Domain.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace IP_Web.Domain.Service.Report
{
    public abstract class ReadOnlyReportService<TViewModel> : IReadOnlyReportService<TViewModel>, IReportBaseSetting, IReportExport, IReportAuditInfo
    {
        public string ServiceName => GetType().Name.Replace("Service", "").Trim();

        public abstract string[] ExportSheetHeader(string FormName);

        public abstract string ExportSheetFormName { get; }
        public abstract bool IsReportAuditOperator { get; }

        protected IEnumerable<TViewModel> _FilterResult { get; set; }
        public IEnumerable<TViewModel> FilterResult => _FilterResult;

        public abstract string[] ExportStatisticalDefinition(bool IsAuthenticated);

        public abstract string[] ExportSheetColumn(bool IsAuthenticated);

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter, bool IsAudit);

        public abstract IEnumerable<TViewModel> GetAll();

        public IEnumerable<TViewModel> AddCondition(Expression<Func<TViewModel, bool>> Column)
        {
            if (_FilterResult is null)
                _FilterResult = GetAllbyMemory(ServiceName, null);
            _FilterResult = _FilterResult.AsQueryable().Where(Column).ToList();
            return _FilterResult;
        }

        public IEnumerable<TViewModel> GetAllbyMemory(string itemName, Expression<Func<TViewModel, bool>> Column)
        {
            return MemoryCache.Cache.Get(itemName, () => GetAll());
        }
    }

    public abstract class ReadOnlyReportService<TViewModel, TEntity> : IReadOnlyService<TViewModel, TEntity>, IReadOnlyReportService<TViewModel>, IReportBaseSetting, IReportExport, IReportAuditInfo, IReportDefinitionCollection
    where TEntity : class
    {
        public IReadOnlyRepository<TEntity> Repository { get; }

        protected IEnumerable<TViewModel> _FilterResult { get; set; }
        public IEnumerable<TViewModel> FilterResult => _FilterResult;

        public string ServiceName => GetType().Name.Replace("Service", "").Trim();

        public abstract bool IsReportAuditOperator { get; }

        public abstract string[] ExportSheetHeader(string FormName);

        public abstract string ExportSheetFormName { get; }

        public IDefinitionCollection DefinitionCollection { get; }

        public virtual string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string version = string.Empty;
            List<string> definitions = new List<string>();
            version = "Current";
            if (IsAuthenticated)
                if (DefinitionCollection.VersionList.Keys.Contains("Test"))
                    version = "Test";
            DefinitionCollection.ExportDefinition(DefinitionCollection.GetVersion(version), ref definitions);
            return definitions.ToArray();
        }

        public abstract string[] ExportSheetColumn(bool IsAuthenticated);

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

        public ReadOnlyReportService(IReadOnlyRepository<TEntity> repository, IDefinitionCollection definitionCollection)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TViewModel>();
                cfg.CreateMap<TViewModel, TEntity>();
            });
            Repository = repository;
            DefinitionCollection = definitionCollection;
        }

        public IEnumerable<TViewModel> AddCondition(Expression<Func<TViewModel, bool>> Column)
        {
            if (_FilterResult is null)
                _FilterResult = GetAllbyMemory(Repository.GetType().ToString(), null);
            _FilterResult = _FilterResult.AsQueryable().Where(Column).ToList();
            return _FilterResult;
        }

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter, bool IsAudit);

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