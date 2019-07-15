using IP_Web.Domain.Form;
using IP_Web.Domain.Helper.Result;
using IP_Web.ReportBase.FormModel;
using IP_Web.Service.Report;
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
    public class SystemSettingMailController : ReadOnlyBaseController<SystemSettingMailViewModel>
	{
		// GET: SystemLogErrorMessage


		public SystemSettingMailController()
		   : base(new ReadOnlyAppReportService<SystemSettingMailViewModel>(new SystemSettingMailService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemSettingMail";

		public override string DisplayForm => "_PartialSystemSettingMailList";

		public override string FilterForm => "_PartialSystemSettingMailFilter";

		public override string RptType => "";

		public override string FormName => "系統郵寄設定";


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

			var UserList = ReadOnlyAppReportService.GetAll(null).Select(x => x.SY_smpt_account)/*.Distinct()*/.ToList();

			ViewBag.UserList = new SelectList(UserList.ToList(), "UserList");

			FormModel.Entity = new SystemSettingMailViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}
