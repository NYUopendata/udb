using IP_Web.Domain.Form;
using IP_Web.Domain.Helper.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Models.Form.Interface
{
    public interface IBaseAction<TViewModel>
    {
        ActionResult Index(int? PageNumber);

        ActionResult Read(FormDataRequest Parameter);

        Result Initial(FormDataRequest Parameter);
    }
}