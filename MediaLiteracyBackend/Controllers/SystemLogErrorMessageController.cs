using IP_Web.Domain.Form;
using IP_Web.Domain.Helper.Result;
using Media.Domain.SystemLog.ServiceLayer;
using Media.Domain.SystemLog.ServiceLayer.ViewModel;
using MediaLiteracyBackend.Models.BaseController;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.Report;


namespace MediaLiteracyBackend.Controllers
{
    public class SystemLogErrorMessageController : ReadOnlyBaseController<SystemLogErrorMessageViewModel>
	{
        // GET: SystemLogErrorMessage
    

		public SystemLogErrorMessageController()
		   : base(new ReadOnlyAppReportService<SystemLogErrorMessageViewModel>(new SystemLogErrorMessageService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemLogErrorMessage";

		public override string DisplayForm => "_PartialSystemLogErrorMessageList";

		public override string FilterForm => "_PartialSystemLogErrorMessageFilter";

		public override string RptType => "";

		public override string FormName => "錯誤訊息紀錄";

		public override Result Initial(FormDataRequest Parameter)
		{
			Result InitialResult = new Result();
			///Check
			///
			//var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
			//    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

			//ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
			//ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
			//ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
			//ViewBag.universityList = DropDownList.GetCurrentUniversityList();

			var UserList = ReadOnlyAppReportService.GetAll(null).Select(x => x.UP_user)/*.Distinct()*/.ToList();
			
			ViewBag.UserList = new SelectList(UserList.ToList(), "UserList");

			FormModel.Entity = new SystemLogErrorMessageViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}