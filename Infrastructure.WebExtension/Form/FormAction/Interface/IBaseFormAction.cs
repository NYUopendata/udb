using System.Web.Mvc;
using Infrastructure.Helper.Result.Interface;

namespace Infrastructure.WebExtension.Form.FormAction.Interface
{
    public interface IBaseFormAction<M>
    {
        ActionResult Index(int? PageNumber);

        ActionResult Read(FormDataRequest Parameter);

        IResult Initial(FormDataRequest Parameter);
    }
}