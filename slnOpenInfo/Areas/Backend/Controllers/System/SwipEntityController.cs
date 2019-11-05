using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using System.Collections;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.System.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using System.Collections.Generic;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SwipEntityController : MasterBaseController<SwipEntityViewModel, SWIP_ENTITY, ISwipEntity>
    {
        private readonly ISwipEntityService _swipEntityService;

        public SwipEntityController(ISwipEntityService swipEntityService)
            : base(swipEntityService)
        {
            _swipEntityService = swipEntityService;
            FormModel.FormName = "學校DIP資料設定";
            FormModel.ControllerName = "SwipEntity";
            FormModel.DisplayForm = "_SwipEntityList";
            FormModel.FilterForm = string.Empty;
            FormModel.RptType = string.Empty;
        }

        public override string AddNewForm => "SwipEntityAddNew";
        public override string DeleteForm => "SwipEntityDelete";

        public override string EditForm => "SwipEntityEdit";

        public override bool IsDetialEditForm => false;

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override Result AfterConfirm(SwipEntityViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            var universityTable = ContextManager.GetObjectSet(new SYS_B_UNIVERSITY(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("N")).OrderBy(x => x.UNIVERSITY_ID).AsNoTracking().ToList();
            var periodTable = ContextManager.GetObjectSet(new SYS_B_PERIOD(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var swipEntityTable = ContextManager.GetObjectSet(new SWIP_ENTITY(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var qcStepList = ContextManager.GetObjectSet(new SBRM_STEP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.STEP_TYPE.Equals("QC")).Select(c => new { c.STEP_KEY, c.STEP_NAME }).AsNoTracking().ToList();
            IEnumerable UserDifference = (from university in universityTable
                                          join period in periodTable on university.RPT_MST_KEY equals period.PERIOD_KEY
                                          where !(
                                       from universityChose in universityTable
                                       join swip in swipEntityTable on universityChose.UNIVERSITY_KEY equals swip.ENTITY_KEY
                                       select universityChose.UNIVERSITY_KEY).Contains(university.UNIVERSITY_KEY)
                                          orderby university.UNIVERSITY_ID ascending
                                          select new
                                          {
                                              UNIVERSITY_KEY = university.UNIVERSITY_KEY,
                                              UNIVERSITY_NAME = period.YEAR + "-" + period.SEMESTER + "-" + university.IMPORT_TYPE + "-" + university.UNIVERSITY_NAME,
                                          });
            ViewBag.ENTITY = new SelectList(UserDifference, "UNIVERSITY_KEY", "UNIVERSITY_NAME");
            ViewBag.STEP = new SelectList(qcStepList, "STEP_KEY", "STEP_NAME");
            Dictionary<string, string> stage = new Dictionary<string, string>
            {
                { "Ulist", "大專校院一覽表" },
                { "OpenData", "大專校院資訊公開" }
            };
            ViewBag.comboStage = new SelectList(stage, "Key", "Value");

            Dictionary<string, string> operationMode = new Dictionary<string, string>
            {
                { "QC", "開始檢核" },
                { "Finished", "已完成" }
            };
            ViewBag.comboEntityStatus = new SelectList(operationMode, "Key", "Value");
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public ActionResult Close(FormDataRequest Parameter)
        {
            SwipEntityViewModel targetObject = _swipEntityService.GetSingle(x => x.ENTITY_KEY.Equals(Parameter.PrimaryKey));
            if (targetObject.PLAN_COUNT != targetObject.FINISH_COUNT)
            {
                Result systemResult = new Result();
                systemResult.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "尚未檢核完成" });
                return PartialView("_MessageBox", systemResult);
            }

            targetObject.ENTITY_STATUS = "Finish";
            targetObject.TRX_MODE = FormMode.Modify.ToString();
            targetObject.LOCAL_HOST_IP = Request.UserHostAddress;
            targetObject.LOCAL_HOST_NAME = Request.Url.Host;
            IResult result = _swipEntityService.Update(targetObject);
            return RedirectToAction("Index", Parameter.PageNumber);
        }
    }
}