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
    public class SystemMaintainanceDataController : ReadOnlyBaseController<SystemMaintainanceDataViewModel>
	{
		// GET: SystemLogErrorMessage


		public SystemMaintainanceDataController()
		   : base(new ReadOnlyAppReportService<SystemMaintainanceDataViewModel>(new SystemMaintainanceDataService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemMaintainanceData";

		public override string DisplayForm => "_PartialSystemMaintainanceDataList";

		public override string FilterForm => "_PartialSystemMaintainanceDataFilter";

		public override string RptType => "";

		public override string FormName => "網站項目維護";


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

			var UserList = ReadOnlyAppReportService.GetAll(null).Select(x => x.PD_name)/*.Distinct()*/.ToList();

			ViewBag.UserList = new SelectList(UserList.ToList(), "UserList");

			FormModel.Entity = new SystemMaintainanceDataViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}
