using AutoMapper;
using IP_Web.DataAccess.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseModel
{
    //public interface IReportViewService<TViewModel, TView> : IDisposable where TView : class
    //{
    //    List<TViewModel> GetAll(Expression<Func<TView, bool>> whereCondition);

    //    List<TViewModel> GetAll();

    //    IQueryable<TView> Query(Expression<Func<TView, bool>> whereCondition);

    //    long Count(Expression<Func<TView, bool>> whereCondition);

    //    long Count();

    //    FormModel<TViewModel> Filter(string Parameter, int CurrentPageNumber, int CurrentPageSize);
    //}

    //public abstract class ReportViewService<TViewModel, TView> : IReportViewService<TViewModel, TView>
    //     where TView : ReportView<TView>
    //{
    //    private TView _ReportView;
    //    private FormModel<TViewModel> FormModel { get; set; }

    //    public ReportViewService(IReportView<TView> obj)
    //    {
    //        FormModel = new FormModel<TViewModel>();
    //        Mapper.Initialize(cfg =>
    //        {
    //            cfg.CreateMissingTypeMaps = true;
    //            cfg.CreateMap<TView, TViewModel>();
    //            cfg.CreateMap<TViewModel, TView>();
    //        });
    //        _ReportView = (TView)obj;
    //    }

    //    public long Count(Expression<Func<TView, bool>> whereCondition)
    //    {
    //        return _ReportView.GetQueryable().Where(whereCondition).Count();
    //    }

    //    public long Count()
    //    {
    //        return _ReportView.GetQueryable().Count();
    //    }

    //    public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter);

    //    private IPagination<TViewModel> FilterExecuted(string Parameter, int CurrentPageNumber, int CurrentPageSize)
    //    {
    //        IEnumerable<TViewModel> FilterDate = FilterExecuting(Parameter);
    //        return FilterDate.AsPagination(CurrentPageNumber, CurrentPageSize);
    //    }

    //    public FormModel<TViewModel> Filter(string Parameter, int CurrentPageNumber, int CurrentPageSize)
    //    {
    //        FormModel.FilterParameters = Parameter;
    //        FormModel.DataList = FilterExecuted(Parameter, CurrentPageNumber, CurrentPageSize);
    //        FormModel.PageNumber = FormModel.DataList.PageNumber;
    //        FormModel.PageSize = FormModel.DataList.PageSize;
    //        return FormModel;
    //    }

    //    public List<TViewModel> GetAll(Expression<Func<TView, bool>> whereCondition)
    //    {
    //        return _ReportView.GetQueryable().Where(whereCondition).Select(Mapper.Map<TView, TViewModel>).ToList();
    //    }

    //    public List<TViewModel> GetAll()
    //    {
    //        return _ReportView.GetQueryable().Select(Mapper.Map<TView, TViewModel>).ToList();
    //    }

    //    public IQueryable<TView> Query(Expression<Func<TView, bool>> whereCondition)
    //    {
    //        return _ReportView.GetQueryable().Where(whereCondition).AsQueryable();
    //    }

    //    public void Dispose()
    //    {
    //        if (this._ReportView != null)
    //            this._ReportView.Dispose();
    //    }
    //}
}