using IP_Web.Damain.Helper.Result.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Service.Interface
{
    public interface IService<TViewModel, TEntity, TRepository>
    {
        //20181101 匯出檔案(統計說明,表頭、colum)改寫至各service取值
        string[] ExportStatisticalDefinition(bool IsAuthenticated);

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
}