using IP_Web.DataAccess.Repository.Interface;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.BaseInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseInterface
{
    public interface IService : IDisposable
    {
        Dictionary<string, IRepository> Parameters { get; }
    }

    public interface IService<TEntity> : IDisposable where TEntity : class
    {
        TEntity Find(string key);

        TEntity Find(Expression<Func<TEntity, bool>> predicate);

        IList<TEntity> Select(Expression<Func<TEntity, bool>> predicate = null,
            Expression<Func<TEntity, string>> orderBy = null,
            string includeProperties = "");

        IList<TEntity> SelectAsQuery(Expression<Func<TEntity, bool>> predicate = null, Expression<Func<TEntity, string>> orderBy = null, string includeProperties = "");

        TEntity Create(TEntity obj);

        TEntity Update(TEntity obj);

        bool Delete(TEntity obj);

        bool Delete(string key);

        bool Delete(Expression<Func<TEntity, bool>> predicate);
    }

    public interface IService<T1, TView> : IServiceViewData<TView>, IDisposable
        where T1 : class
        where TView : class
    {
        T1 Find(string key);

        T1 Find(Expression<Func<T1, bool>> predicate);

        IList<T1> Select(
            Expression<Func<T1, bool>> predicate = null,
            Expression<Func<T1, string>> orderBy = null,
            string includeProperties = "");

        IResult FormValidation();

        IResult Create(T1 obj);

        IResult Edit(T1 obj);

        IResult Delete(string key);

        IResult Delete(T1 obj);

        //IList<T1> SelectAsQuery(
        //    Expression<Func<T1, bool>> predicate = null,
        //    Expression<Func<T1, string>> orderBy = null,
        //    string includeProperties = "");
    }

    public interface IService<TViewModel, TEntity, TRepository>
    {
        //20181101 匯出檔案(統計說明,表頭、colum)改寫至各service取值
        string[] ExportStatisticalDefinition(bool IsAuthenticated);

		string ExportSheetFormName(bool IsAuthenticated);

		string[] ExportSheetHeader(bool IsAuthenticated);

        string[] ExportSheetColumn(bool IsAuthenticated);

        TEntity Find(Expression<Func<TEntity, bool>> whereCondition);

        TViewModel GetSingle(Expression<Func<TEntity, bool>> whereCondition);

        TViewModel GetSingle(string pk);

        IResult Validation(TViewModel entity);

        IResult Add(TViewModel entity);

        IResult Delete(TViewModel entity);

        IResult Update(TViewModel entity);

        List<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition);

        List<TViewModel> GetAll();

        IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition);

        long Count(Expression<Func<TEntity, bool>> whereCondition);

        long Count();
    }

    public interface IServiceLog<M, L>
    {
        void AddLog(M entity);
    }

    public interface IExcuteCommandService<T1, TView> : IDisposable
        where T1 : class
        where TView : class
    {
    }

    public interface IServiceViewData<T>
    {
        T GenerateCurrentData();

        IList<T> GenerateDataList();

        //Dictionary<string, IRepository<T>> OtherData { get; set; }
    }

    //public interface IFormAction<T2> : IDisposable where T2 : class
    //{
    //    //T2 GetByClient(string id);

    //    //IQueryable<T2> GetAll();

    //    IResult Create(string Json);

    //    IResult Update(string Json);

    //    IResult Delete(string Key);

    //    bool IsExists(string SeqID);

    //    IEnumerable<T2> Pagination(int pageindex, int pagesize);

    //    IEnumerable<T2> Filter(string json);

    //    IEnumerable<T2> Sorting(string json);

    //    Dictionary<string, object> GenerateCollection();
    //}
}