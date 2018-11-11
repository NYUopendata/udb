using AutoMapper;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Common.Interface;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.BaseInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace IP_Web.Service.Base.BaseModel
{
    public interface ItestBusinessService
    {
        testBaseService GetReturn();
    }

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

    public abstract class BaseService<T1, T2> : IService<T1, T2>, IViewFactory
        where T1 : class
        where T2 : class, new()
    {
        public IBaseRepository<T1> Repository;
        public string ServiceName;
        private Dictionary<string, DataTable> _OtherData;

        private T2 _ViewModel;

        public BaseService(IBaseRepository<T1> respository)
        {
            Repository = respository;
            _ViewModel = new T2();
        }

        public Dictionary<string, DataTable> OtherData
        {
            get { return _OtherData; }
            set { value = _OtherData; }
        }

        public IResult Create(T1 obj)
        {
            IResult result = FormValidation();
            if (result.Success)
            {
                Repository.Create(obj);
            }
            else
            {
            }
            return result;
        }

        IList<T2> IViewFactory.CreateView<T2>()
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<T1, T2>().ReverseMap();
            });
            //Mapper.AssertConfigurationIsValid();
            //var config = new MapperConfiguration(cfg => cfg.CreateMap<T1, T2>());
            //var mapper = new Mapper(config);
            //OrderDto dto = mapper.Map<T2>(T1);
            var viewModel2 = Mapper.Map<IList<T2>>(this.Select());
            return viewModel2;
        }

        public IResult Delete(string key)
        {
            IResult result = FormValidation();
            if (result.Success)
            {
                Repository.Delete(key);
            }
            else
            {
            }
            return result;
        }

        public IResult Delete(T1 obj)
        {
            IResult result = FormValidation();
            if (result.Success)
            {
                Repository.Delete(obj);
            }
            else
            {
            }
            return result;
        }

        public virtual void Dispose()
        {
            if (this.Repository != null)
                this.Repository.Dispose();
        }

        public IResult Edit(T1 obj)
        {
            IResult result = FormValidation();
            if (result.Success)
            {
                Repository.Update(obj);
            }
            else
            {
            }
            return result;
        }

        public virtual T1 Find(string key)
        {
            return this.Repository.Find(key);
        }

        public virtual T1 Find(Expression<Func<T1, bool>> predicate)
        {
            return this.Repository.Find(predicate);
        }

        public virtual IResult FormValidation()
        {
            return new Result();
        }

        //public void Initial()
        //{
        //    Mapper.Initialize(cfg =>
        //    {
        //        cfg.CreateMissingTypeMaps = true;
        //        cfg.CreateMap<T1, T2>().ReverseMap();
        //    });
        //    _DataList = Mapper.Map<ICollection<T2>>(this.SelectAsQuery());
        //}
        public T2 GenerateCurrentData()
        {
            throw new NotImplementedException();
        }

        public virtual IList<T2> GenerateDataList()
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<T1, T2>().ReverseMap();
            });
            //Mapper.AssertConfigurationIsValid();
            //var config = new MapperConfiguration(cfg => cfg.CreateMap<T1, T2>());
            //var mapper = new Mapper(config);
            //OrderDto dto = mapper.Map<T2>(T1);
            var viewModel2 = Mapper.Map<IList<T2>>(this.Select());
            return viewModel2;
        }

        public virtual IEnumerable<T2> GetAll()
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<T1, T2>().ReverseMap();
            });
            var viewModel2 = Mapper.Map<IEnumerable<T2>>(this.Select());
            return viewModel2;
        }

        //public virtual IList<T1> SelectAsQuery(
        //    Expression<Func<T1, bool>> predicate = null,
        //    Expression<Func<T1, string>> orderBy = null,
        //    string includeProperties = "")
        //{
        //    return this.Repository.SelectAsQuery(predicate, orderBy, includeProperties).ToList();
        //}
        public virtual T2 GetByClient(string id)
        {
            throw new NotImplementedException();
        }

        public virtual string GetServiceName()
        {
            return this.ServiceName;
        }

        public Type GetViewType()
        {
            return this._ViewModel.GetType();
        }

        public virtual IList<T1> Select(
            Expression<Func<T1, bool>> predicate = null,
            Expression<Func<T1, string>> orderBy = null,
            string includeProperties = "")
        {
            return Repository.Select(predicate, orderBy, includeProperties).ToList();
        }

        //public virtual TView CreateView<TInput, TView>(TInput input)
        //{
        //    throw new NotImplementedException();
        //}

        //public virtual IList<TView> IViewFactory.CreateView<TView>()
        //{
        //    throw new NotImplementedException();
        //}
        //TView IViewFactory.CreateView<TInput, TView>(TInput input)
        //{
        //    throw new NotImplementedException();
        //}
    }

    public abstract class testBaseService
    {
    }

    public abstract class testBaseService<T> : testBaseService, IService<T> where T : class
    {
        public IBaseRepository<T> Repository;

        public testBaseService(IBaseRepository<T> respository)
        {
            Repository = respository;
        }

        public T Business { get; set; }

        public T Create(T obj)
        {
            throw new NotImplementedException();
        }

        public bool Delete(T obj)
        {
            throw new NotImplementedException();
        }

        public bool Delete(string key)
        {
            throw new NotImplementedException();
        }

        public bool Delete(Expression<Func<T, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public virtual T Find(string key)
        {
            return this.Repository.Find(key);
        }

        public virtual T Find(Expression<Func<T, bool>> predicate)
        {
            return this.Repository.Find(predicate);
        }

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

        public T Update(T obj)
        {
            throw new NotImplementedException();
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

        public abstract string[] ExportStatisticalDefinition(bool IsAuthenticated);

        public abstract string[] ExportSheetHeader(bool IsAuthenticated);

        public abstract string[] ExportSheetColumn(bool IsAuthenticated);

        public abstract string ExportSheetFormName(bool IsAuthenticated);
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
                            System.Console.WriteLine("Property: {0} Error: {1}", validationError.PropertyName, validationError.ErrorMessage);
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

        public virtual List<TViewModel> GetAll(System.Linq.Expressions.Expression<Func<TEntity, bool>> whereCondition)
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

        public void AddLog(TViewModel entity)
        {
            var model = Mapper.Map<TViewModel, TLog>(entity);
            ILog.Add(model);
        }

        public TEntity Find(Expression<Func<TEntity, bool>> whereCondition)
        {
            return Entity.GetSingle(whereCondition);
        }

        public abstract string[] ExportStatisticalDefinition(bool IsAuthenticated);

        public abstract string[] ExportSheetHeader(bool IsAuthenticated);

        public abstract string[] ExportSheetColumn(bool IsAuthenticated);

        public abstract string ExportSheetFormName(bool IsAuthenticated);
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