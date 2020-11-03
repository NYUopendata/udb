using AutoMapper;
using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Infrastructure.Helper.Result.Interface;

namespace IP_Web.Domain.Service.Report
{
    public abstract class BaseService
    {
    }

    public abstract class BaseService<T> : IService<T> where T : class
    {
        public IBaseRepository<T> Repository;

        public BaseService(IBaseRepository<T> respository)
        {
            Repository = respository;
        }

        public virtual T Create(T obj)
        {
            return this.Repository.Create(obj);
        }

        public virtual bool Delete(T obj)
        {
            return this.Repository.Delete(obj);
        }

        public virtual bool Delete(string key)
        {
            return this.Repository.Delete(key);
        }

        public virtual bool Delete(Expression<Func<T, bool>> predicate)
        {
            return this.Repository.Delete(predicate);
        }

        public virtual void Dispose()
        {
            if (this.Repository != null)
                this.Repository.Dispose();
        }

        public virtual T Find(string key)
        {
            return this.Repository.Find(key);
        }

        public virtual T Find(Expression<Func<T, bool>> predicate)
        {
            return this.Repository.Find(predicate);
        }

        public abstract object GenerateDataList();

        public virtual IList<T> Select(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, string>> orderBy = null,
            string includeProperties = "")
        {
            return this.Repository.Select(predicate, orderBy, includeProperties).ToList();
        }

        public virtual IList<T> SelectAsQuery(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, string>> orderBy = null,
            string includeProperties = "")
        {
            return this.Repository.SelectAsQuery(predicate, orderBy, includeProperties).ToList();
        }

        public virtual T Update(T obj)
        {
            return this.Repository.Update(obj);
        }
    }

    public abstract class ServiceBase<TViewModel, TEntity, TRepository> : IService<TViewModel, TEntity, TRepository>
    where TRepository : RepositoryBase<TEntity>
    where TEntity : class
    {
        public TRepository Entity;

        public ServiceBase(RepositoryBase<TEntity> obj)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TViewModel>();
                cfg.CreateMap<TViewModel, TEntity>();
            });
            Entity = (TRepository)obj;
        }

        public ServiceBase(IRepository<TEntity> obj)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TViewModel>();
                cfg.CreateMap<TViewModel, TEntity>();
            });
            Entity = (TRepository)obj;
        }

        public virtual TViewModel GetSingle(Expression<Func<TEntity, bool>> whereCondition)
        {
            var model = Entity.GetQueryable().Where(whereCondition).FirstOrDefault();
            return Mapper.Map<TEntity, TViewModel>(model);
        }

        public virtual TViewModel GetSingle(string pk)
        {
            TEntity model = Entity.GetQueryable().Where(Entity.SearchFiltersByPk(pk)).FirstOrDefault();
            return Mapper.Map<TEntity, TViewModel>(model);
        }

        public abstract IResult Validation(TViewModel entity);

        public IResult Add(TViewModel entity)
        {
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    var model = Mapper.Map<TViewModel, TEntity>(entity);
                    Entity.Add(model);
                }
                catch (Exception ex)
                {
                    result.Exception = ex;
                    result.Messages = ex.Message;
                    result.Success = false;
                }
                finally
                {
                    if (result.Success)
                        result.Messages = "新增成功";
                }
            }
            return result;
        }

        public IResult Delete(TViewModel entity)
        {
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    TEntity model = Mapper.Map<TViewModel, TEntity>(entity);
                    TEntity deleteobj = Entity.GetSingle(Entity.SearchFilters(model));
                    Entity.Delete(deleteobj);
                }
                catch (Exception ex)
                {
                    result.Exception = ex;
                    result.Messages = ex.Message;
                    result.Success = false;
                }
                finally
                {
                    if (result.Success)
                        result.Messages = "刪除成功";
                }
            }
            return result;
        }

        public IResult Update(TViewModel entity)
        {
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    TEntity model = Mapper.Map<TViewModel, TEntity>(entity);
                    TEntity tEntity = Entity.GetSingle(Entity.SearchFilters(model));
                    Entity.Update(tEntity, model);
                }
                catch (Exception ex)
                {
                    result.Exception = ex;
                    result.Messages = ex.Message;
                    result.Success = false;
                }
                finally
                {
                    if (result.Success)
                        result.Messages = "修改成功";
                }
            }
            return result;
        }

        public virtual IEnumerable<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).Select(Mapper.Map<TEntity, TViewModel>).ToList();
        }

        public virtual IEnumerable<TViewModel> GetAll()
        {
            return Entity.GetQueryable().Select(Mapper.Map<TEntity, TViewModel>).ToList();
        }

        public IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).AsQueryable().AsNoTracking();
        }

        public long Count(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).Count();
        }

        public long Count()
        {
            return Entity.GetQueryable().Count();
        }

        public TEntity Find(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetSingle(whereCondition);
        }

        public TEntity Load(object Pk)
        {
            return Entity.Load(Pk);
        }
    }

    public abstract class ServiceBase<TViewModel, TEntity, TRepository, TLog> : IService<TViewModel, TEntity, TRepository>, IServiceLog<TViewModel, TLog>
    where TRepository : RepositoryBase<TEntity>
    where TEntity : class
    where TLog : class
    {
        public TRepository Entity;
        private IRepository<TLog> ILog;

        public ServiceBase(RepositoryBase<TEntity> obj, RepositoryBase<TLog> objlog)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TViewModel>();
                cfg.CreateMap<TViewModel, TEntity>();
                cfg.CreateMap<TViewModel, TLog>();
            });
            Entity = (TRepository)obj;
            ILog = objlog;
        }

        public ServiceBase(IRepository<TEntity> obj, IRepository<TLog> objlog)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TViewModel>();
                cfg.CreateMap<TViewModel, TEntity>();
                cfg.CreateMap<TViewModel, TLog>();
            });
            Entity = (TRepository)obj;
            ILog = objlog;
        }

        public virtual TViewModel GetSingle(System.Linq.Expressions.Expression<Func<TEntity, bool>> whereCondition)
        {
            var model = Entity.GetQueryable().Where(whereCondition).FirstOrDefault();
            return Mapper.Map<TEntity, TViewModel>(model);
        }

        public virtual TViewModel GetSingle(string pk)
        {
            TEntity model = Entity.GetQueryable().Where(Entity.SearchFiltersByPk(pk)).FirstOrDefault();
            return Mapper.Map<TEntity, TViewModel>(model);
        }

        public abstract IResult Validation(TViewModel entity);

        public IResult Add(TViewModel entity)
        {
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    var model = Mapper.Map<TViewModel, TEntity>(entity);
                    Entity.Add(model);
                    AddLog(entity);
                }
                catch (DbEntityValidationException ex)
                {
                    foreach (var validationErrors in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            result.InnerResults.Add(
                                new Infrastructure.Helper.Result.Result(validationErrors.IsValid) 
                                { 
                                    Messages = validationError.ErrorMessage,
                                    Title = validationError.PropertyName,
                                    Level = ResultLevel.Danger }
                                );
                        }
                    }
                    result.Exception = ex;
                    result.Messages = ex.Message;
                    result.Success = false;
                }
                finally
                {
                    if (result.Success)
                        result.Messages = "新增成功";
                }
            }
            return result;
        }

        public IResult Delete(TViewModel entity)
        {
            //M model = Mapper.Map<T, M>(entity);
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    TEntity model = Mapper.Map<TViewModel, TEntity>(entity);
                    TEntity deleteobj = Entity.GetSingle(Entity.SearchFilters(model));
                    TViewModel DeleteModel = Mapper.Map<TEntity, TViewModel>(deleteobj);
                    PropertyInfo[] deleteproperties = entity.GetType().GetProperties();
                    PropertyInfo[] deletelog = DeleteModel.GetType().GetProperties();
                    foreach (PropertyInfo property in deleteproperties)
                    {
                        if (property.GetValue(entity) != null)
                            deletelog.Where(x => x.Name.Equals(property.Name)).FirstOrDefault().SetValue(DeleteModel, property.GetValue(entity));
                    }
                    AddLog(DeleteModel);
                    Entity.Delete(deleteobj);
                }
                catch (DbEntityValidationException ex)
                {
                    result.Exception = ex;
                    result.Messages = ex.Message;
                    result.Success = false;
                }
                finally
                {
                    if (result.Success)
                        result.Messages = "刪除成功";
                }
            }
            return result;
        }

        public IResult Update(TViewModel entity)
        {
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    TEntity model = Mapper.Map<TViewModel, TEntity>(entity);
                    TEntity tEntity = Entity.GetSingle(Entity.SearchFilters(model));
                    Entity.Update(tEntity, model);
                    AddLog(entity);
                }
                catch (DbEntityValidationException ex)
                {
                    result.Exception = ex;
                    result.Messages = ex.Message;
                    if(ex.EntityValidationErrors.Count()>0)
                    {
                        foreach(var item in ex.EntityValidationErrors)
                        {
                            foreach(var error in item.ValidationErrors)
                            {
                                result.InnerResults.Add(new Infrastructure.Helper.Result.Result(item.IsValid) { Messages = error.ErrorMessage,Title=error.PropertyName,Level=ResultLevel.Danger });                           
                            }
                        }
                    }
                    result.Success = false;
                }
                finally
                {
                    if (result.Success)
                        result.Messages = "修改成功";
                }
            }
            return result;
        }

        public virtual IEnumerable<TViewModel> GetAll(System.Linq.Expressions.Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).Select(Mapper.Map<TEntity, TViewModel>).ToList();
        }

        public virtual IEnumerable<TViewModel> GetAll()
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

        public void AddLog(TViewModel entity)
        {
            var model = Mapper.Map<TViewModel, TLog>(entity);
            ILog.Add(model);
        }

        public TEntity Find(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetSingle(whereCondition);
        }
    }

    //public abstract class BaseLog<M,T,L> : IServiceLog<M>
    //where L : RepositoryBase<T>
    //where T : class
    //{
    //    L Entitylog;
    //    public BaseLog(RepositoryBase<T> obj)
    //    {
    //        Mapper.Initialize(cfg =>
    //        {
    //            cfg.CreateMissingTypeMaps = true;
    //            cfg.CreateMap<T, M>();
    //            cfg.CreateMap<M, T>();
    //        });
    //        Entitylog = (L)obj;
    //    }

    //    public IResult AddLog(M entity)
    //    {
    //        IResult result = new Result();
    //        if (result.Success)
    //        {
    //            try
    //            {
    //                var model = Mapper.Map<M, T>(entity);
    //                Entitylog.Add(model);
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
    //}
}