using AutoMapper;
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
    public abstract class EditService<M, T, E> : IEditBaseService<M, T, E>
        where E : RepositoryBase<T>
        where T : class
    {
        public E Entity;

        private IFilterBaseService<M, T, E> _filterModel;
        public EditService(RepositoryBase<T> obj)
        {
            ModelMapper(obj);
        }

        public EditService(RepositoryBase<T> obj, FilterService<M, T, E> filterModel)
        {
            _filterModel = filterModel;
            ModelMapper(obj);
        }

        public  void ModelMapper(RepositoryBase<T> obj)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<T, M>();
                cfg.CreateMap<M, T>();
            });
            Entity = (E)obj;
        }

        public virtual M GetSingle(Expression<Func<T, bool>> whereCondition)
        {
            var model = Entity.GetQueryable().Where(whereCondition).FirstOrDefault();
            return Mapper.Map<T, M>(model);

        }

        public virtual M GetSingle(string pk)
        {
            T model = Entity.GetQueryable().Where(Entity.SearchFiltersByPk(pk)).FirstOrDefault();
            return Mapper.Map<T, M>(model);
        }

        public abstract IResult Validation(M entity);

        public IResult Add(M entity)
        {
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    var model = Mapper.Map<M, T>(entity);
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

        public IResult Delete(M entity)
        {
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    T model = Mapper.Map<M, T>(entity);
                    T deleteobj = Entity.GetSingle(Entity.SearchFilters(model));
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

        public IResult Update(M entity)
        {
            IResult result = Validation(entity);
            if (result.Success)
            {
                try
                {
                    T model = Mapper.Map<M, T>(entity);
                    T tEntity = Entity.GetSingle(Entity.SearchFilters(model));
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
        public T Find(Expression<Func<T, bool>> whereCondition)
        {
            return Entity.GetSingle(whereCondition);
        }

        public T Load(object Pk)
        {
            return Entity.Load(Pk);
        }

        public virtual List<M> GetAll(Expression<Func<T, bool>> whereCondition)
        {

            return _filterModel.GetAll(whereCondition);
        }

        public virtual List<M> GetAll()
        {
            return _filterModel.GetAll();
        }

        public IQueryable<T> Query(Expression<Func<T, bool>> whereCondition)
        {
            return _filterModel.Query(whereCondition);
        }

        public long Count(Expression<Func<T, bool>> whereCondition)
        {
            return _filterModel.Count(whereCondition);
        }

        public long Count()
        {
            return _filterModel.Count();
        }

        public List<M> GetAllbyMemory(string itemName, Expression<Func<T, bool>> whereCondition)
        {
            return _filterModel.GetAllbyMemory(itemName, whereCondition);
        }
    }
}
