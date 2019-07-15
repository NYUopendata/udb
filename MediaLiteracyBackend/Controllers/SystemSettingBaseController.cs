using IP_Web.Domain.Form;
using MediaLiteracyBackend.Models.BaseController;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Controllers
{
    public class SystemSettingBaseController : ReadOnlyBaseController<SystemSettingBaseViewModel>
	{
		// GET: SystemLogErrorMessage


		public SystemSettingBaseController()
		   : base(new ReadOnlyAppReportService<SystemSettingBaseViewModel>(new SystemSettingBaseService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemSettingBase";

		public override string DisplayForm => "_PartialSystemSettingBaseList";

		public override string FilterForm => "_PartialSystemSettingBaseFilter";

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

			FormModel.Entity = new SystemSettingBaseViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}
