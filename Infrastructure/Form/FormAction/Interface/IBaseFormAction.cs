using System.Web.Mvc;
using Infrastructure.Helper.Result;

namespace Infrastructure.Form.FormAction.Interface
{
    public interface IBaseFormAction<M>
    {
        ActionResult Index(int? PageNumber);

        ActionResult Read(FormDataRequest Parameter);

        Result Initial(FormDataRequest Parameter);
    }
}