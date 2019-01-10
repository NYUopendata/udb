using IP_Web.ReportBase.DataRequest;
using System.Web.Mvc;
using IP_Web.Damain.Helper.Result;

namespace IP_Web.ReportBase.Interface
{
    public interface IBaseFormAction<M>
    {
        ActionResult Index(int? PageNumber);

        ActionResult Read(FormDataRequest Parameter);

        Result Initial(FormDataRequest Parameter);
    }
}