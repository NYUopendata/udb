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

    public interface IService<T> : IDisposable where T : class
    {
        T Find(string key);

        T Find(Expression<Func<T, bool>> predicate);

        IList<T> Select(Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, string>> orderBy = null,
            string includeProperties = "");

        IList<T> SelectAsQuery(Expression<Func<T, bool>> predicate = null, Expression<Func<T, string>> orderBy = null, string includeProperties = "");

        T Create(T obj);

        T Update(T obj);

        bool Delete(T obj);

        bool Delete(string key);

        bool Delete(Expression<Func<T, bool>> predicate);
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
    public interface IService<M, T, E>
    {
		//20181101 匯出檔案(統計說明,表頭、colum)改寫至各service取值
		string[] ExportStatisticalDefinition(bool IsAuthenticated);
		string[] ExportSheetHeader(bool IsAuthenticated);
		string[] ExportSheetColumn(bool IsAuthenticated);

		T Find(Expression<Func<T, bool>> whereCondition);
        M GetSingle(Expression<Func<T, bool>> whereCondition);

        M GetSingle(string pk);

        IResult Validation(M entity);

        IResult Add(M entity);

        IResult Delete(M entity);

        IResult Update(M entity);

        List<M> GetAll(Expression<Func<T, bool>> whereCondition);

        List<M> GetAll();

        IQueryable<T> Query(Expression<Func<T, bool>> whereCondition);

        long Count(Expression<Func<T, bool>> whereCondition);

        long Count();
    }

    public interface IServiceLog<M,L>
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