using IP_Web.Domain.Form;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.Report;
using Media.Domain.SystemMaintainance.ServiceLayer;
using Media.Domain.SystemMaintainance.ServiceLayer.ViewModel;
using Media.Domain.SystemSetting.ServiceLayer;
using Media.Domain.SystemSetting.ServiceLayer.ViewModel;
using MediaLiteracyBackend.Models.BaseController;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Controllers
{
    public class SystemMaintainanceIdentityTypeController : ReadOnlyBaseController<SystemMaintainanceIdentityTypeViewModel>
	{
		// GET: SystemLogErrorMessage


		public SystemMaintainanceIdentityTypeController()
		   : base(new ReadOnlyAppReportService<SystemMaintainanceIdentityTypeViewModel>(new SystemMaintainanceIdentityTypeService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemMaintainanceIdentityType";

		public override string DisplayForm => "_PartialSystemMaintainanceIdentityTypeList";

		public override string FilterForm => "_PartialSystemMaintainanceIdentityTypeFilter";

		public override string RptType => "";

		public override string FormName => "稿件身分類別";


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

			var UserList = ReadOnlyAppReportService.GetAll(null).Select(x => x.PT_name)/*.Distinct()*/.ToList();

			ViewBag.UserList = new SelectList(UserList.ToList(), "UserList");

			FormModel.Entity = new SystemMaintainanceIdentityTypeViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}
