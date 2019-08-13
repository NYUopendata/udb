using IP_Web.Domain.Form;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.Report;
using Media.Domain.SystemLog.ServiceLayer;
using Media.Domain.SystemLog.ServiceLayer.ViewModel;
using MediaLiteracyBackend.Models.BaseController;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Controllers
{
    public class SystemLogLoginController : ReadOnlyBaseController<SystemLogLoginViewModel>
	{
		// GET: SystemLogErrorMessage


		public SystemLogLoginController()
		   : base(new ReadOnlyAppReportService<SystemLogLoginViewModel>(new SystemLogLoginService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemLogLogin";

		public override string DisplayForm => "_PartialSystemLogLoginList";

		public override string FilterForm => "_PartialSystemLogLoginFilter";

		public override string RptType => "";

		public override string FormName => "系統登入紀錄";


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

			var UserList = ReadOnlyAppReportService.GetAll(null).Select(x => x.LL_lacc)/*.Distinct()*/.ToList();

			ViewBag.UserList = new SelectList(UserList.ToList(), "UserList");

			FormModel.Entity = new SystemLogLoginViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}
