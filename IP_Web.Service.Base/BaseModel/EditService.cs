using AutoMapper;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.BaseInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseModel
{
    //public abstract class EditService<TViewModel, TEntity> : IEditBaseService<TViewModel, TEntity>
    //    where TEntity : class
    //{
    //    private readonly IRepository<TEntity> _Repository;
    //    public IRepository<TEntity> Repository => _Repository;

    //    private IFilterBaseService<TViewModel, TEntity> _filterModel;

    //    public EditService(IRepository<TEntity> Repository)
    //    {
    //        ModelMapper(Repository);
    //    }

    //    public EditService(RepositoryBase<TEntity> obj, FilterService<TViewModel, TEntity> filterModel)
    //    {
    //        _filterModel = filterModel;
    //        ModelMapper(obj);
    //    }

    //    public void ModelMapper(IRepository<TEntity> obj)
    //    {
    //        Mapper.Initialize(cfg =>
    //        {
    //            cfg.CreateMissingTypeMaps = true;
    //            cfg.CreateMap<TEntity, TViewModel>();
    //            cfg.CreateMap<TViewModel, TEntity>();
    //        });
    //    }

    //    public virtual TViewModel GetSingle(Expression<Func<TEntity, bool>> whereCondition)
    //    {
    //        var model = Repository.GetQueryable().Where(whereCondition).FirstOrDefault();
    //        return Mapper.Map<TEntity, TViewModel>(model);
    //    }

    //    public virtual TViewModel GetSingle(string pk)
    //    {
    //        TEntity model = Repository.GetQueryable().Where(Repository..SearchFiltersByPk(pk)).FirstOrDefault();
    //        return Mapper.Map<TEntity, TViewModel>(model);
    //    }

    //    public abstract IResult Validation(TViewModel entity);

    //    public IResult Add(TViewModel entity)
    //    {
    //        IResult result = Validation(entity);
    //        if (result.Success)
    //        {
    //            try
    //            {
    //                var model = Mapper.Map<TViewModel, TEntity>(entity);
    //                Repository.Add(model);
    //            }
    //            catch (Exception ex)
    //            {
    //                result.Exception = ex;
    //                result.Messages = ex.Message;
    //                result.Success = false;
    //            }
    //            finally
    //            {
    //                if (result.Success)
    //                    result.Messages = "新增成功";
    //            }
    //        }
    //        return result;
    //    }

    //    public IResult Delete(TViewModel entity)
    //    {
    //        IResult result = Validation(entity);
    //        if (result.Success)
    //        {
    //            try
    //            {
    //                TEntity model = Mapper.Map<TViewModel, TEntity>(entity);
    //                TEntity deleteobj = Repository.GetSingle(Repository.SearchFilters(model));
    //                Repository.Delete(deleteobj);
    //            }
    //            catch (Exception ex)
    //            {
    //                result.Exception = ex;
    //                result.Messages = ex.Message;
    //                result.Success = false;
    //            }
    //            finally
    //            {
    //                if (result.Success)
    //                    result.Messages = "刪除成功";
    //            }
    //        }
    //        return result;
    //    }

    //    public IResult Update(TViewModel entity)
    //    {
    //        IResult result = Validation(entity);
    //        if (result.Success)
    //        {
    //            try
    //            {
    //                TEntity model = Mapper.Map<TViewModel, TEntity>(entity);
    //                TEntity tEntity = Repository.GetSingle(Repository.SearchFilters(model));
    //                Repository.Update(tEntity, model);
    //            }
    //            catch (Exception ex)
    //            {
    //                result.Exception = ex;
    //                result.Messages = ex.Message;
    //                result.Success = false;
    //            }
    //            finally
    //            {
    //                if (result.Success)
    //                    result.Messages = "修改成功";
    //            }
    //        }
    //        return result;
    //    }

    //    public TEntity Find(Expression<Func<TEntity, bool>> whereCondition)
    //    {
    //        return Repository.GetSingle(whereCondition);
    //    }

    //    public TEntity Load(object Pk)
    //    {
    //        return Repository.Load(Pk);
    //    }

    //    public virtual List<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition)
    //    {
    //        return _filterModel.GetAll(whereCondition);
    //    }

    //    public virtual List<TViewModel> GetAll()
    //    {
    //        return _filterModel.GetAll();
    //    }

    //    public IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition)
    //    {
    //        return _filterModel.Query(whereCondition);
    //    }

    //    public long Count(Expression<Func<TEntity, bool>> whereCondition)
    //    {
    //        return _filterModel.Count(whereCondition);
    //    }

    //    public long Count()
    //    {
    //        return _filterModel.Count();
    //    }

    //    public List<TViewModel> GetAllbyMemory(string itemName, Expression<Func<TEntity, bool>> whereCondition)
    //    {
    //        return _filterModel.GetAllbyMemory(itemName, whereCondition);
    //    }
    //}
}