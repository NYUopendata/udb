using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using System.Collections;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SwipEntityController : MasterBaseController<SwipEntityViewModel, SWIP_ENTITY, ISwipEntity>
    {
        public SwipEntityController()
            : this(new SwipEntityService())
        {
        }

        public SwipEntityController(SwipEntityService service)
            : base(service)
        {
        }

        public override string AddNewForm
        {
            get
            {
                return "SwipEntityAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "SwipEntity";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "SwipEntityDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_SwipEntityList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "SwipEntityEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "學校DIP資料設定";
            }
        }

        public override Boolean IsDetialEditForm
        {
            get
            {
                return false;
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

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
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}