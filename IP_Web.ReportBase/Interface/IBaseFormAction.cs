using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using IP_Web.ReportBase.FormModel;
using IP_Web.ReportBase.ExecuteResult;

namespace IP_Web.ReportBase.Interface
{
    public interface IBaseFormAction<M>
    {
        ActionResult Index(int? PageNumber);
        ActionResult Read(FormDataRequest Parameter);
        Result Initial(FormDataRequest Parameter);
        
    }






}
