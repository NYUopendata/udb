using AutoMapper;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseModel
{
    public abstract class FilterService<TViewModel, TEntity, TRepository> : IFilterBaseService<TViewModel, TEntity, TRepository>
      where TRepository : RepositoryBase<TEntity>
    where TEntity : class
    {


        public abstract string[] ExportStatisticalDefinition(bool IsAuthenticated);

        public abstract string[] ExportSheetHeader(bool IsAuthenticated);

        public abstract string[] ExportSheetColumn(bool IsAuthenticated);

        public abstract string ExportSheetFormName(bool IsAuthenticated);

        public TRepository Entity;

        public int CurrentPageNumber { get ; set ; }
        public int CurrentPageSize { get ; set ; }

        private  IEnumerable<TViewModel> _FilterResult { get; set; }

        public IEnumerable<TViewModel> FilterResult => _FilterResult;

        public void AddCondition(Expression<Func<TViewModel, bool>> Column)
        {
            if (_FilterResult is null)
                _FilterResult = GetAllbyMemory(ExportSheetFormName(true), null);
            _FilterResult = _FilterResult.AsQueryable().Where(Column).ToList();
        }

        public FilterService(RepositoryBase<TEntity> obj)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TViewModel>();
                cfg.CreateMap<TViewModel, TEntity>();
            });
            Entity = (TRepository)obj;
        }

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter);

        public virtual List<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).Select(Mapper.Map<TEntity, TViewModel>).ToList();
        }

        public virtual List<TViewModel> GetAll()
        {
            return Entity.GetQueryable().Select(Mapper.Map<TEntity, TViewModel>).ToList();
        }

        public IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).AsQueryable();
        }

        public long Count(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).Count();
        }

        public long Count()
        {
            return Entity.GetQueryable().Count();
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

        public abstract CardModel GetTourCard(string Card, string Parameter);
    }
}