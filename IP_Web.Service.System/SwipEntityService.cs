using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System
{
    public class SwipEntityService : ServiceBase<SwipEntityViewModel, SWIP_ENTITY, SwipEntity>, ISwipEntityService
    {
        public SwipEntityService()
            : this(new SwipEntity())
        {

        }
        public SwipEntityService(SwipEntity obj)
            : base(obj)
        { }

        public override IResult Validation(SwipEntityViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }

        private List<SwipEntityViewModel> ReadData(Expression<Func<SWIP_ENTITY, bool>> whereCondition)
        {
            List<SwipEntityViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from swipEntity in db.SWIP_ENTITY.Where(whereCondition)
                             join university in db.SYS_B_UNIVERSITY on swipEntity.ENTITY_KEY equals university.UNIVERSITY_KEY
                             join combobox in db.SSYS_COMBOBOX_LIST on university.UNIVERSITY_TYPE equals combobox.DATA_ID
                             join step in db.SBRM_STEP on swipEntity.STEP_KEY equals step.STEP_KEY
                             join user in db.SYS_B_USER on swipEntity.TRX_USER_KEY equals user.USER_KEY
                             join sqcm in db.SQCM_UNIVERSITY on new { UNIVERSITY_KEY = swipEntity.ENTITY_KEY, STEP_KEY = swipEntity.STEP_KEY }
                             equals new { UNIVERSITY_KEY = sqcm.UNIVERSITY_KEY, STEP_KEY = sqcm.STEP_KEY } into subSqcm
                             from qcUserCount in subSqcm.DefaultIfEmpty()
                             join planCount in db.QC_TEACHER_EXPERTISE on university.UNIVERSITY_KEY equals planCount.UNIVERSITY_KEY into subPlan
                             join finishCount in db.QC_TEACHER_EXPERTISE.Where(x => x.CHECK_STATUS.Equals("Y")) on university.UNIVERSITY_KEY equals finishCount.UNIVERSITY_KEY into subfinish
                             where swipEntity.ACTIVE.Equals("Y") && university.ACTIVE.Equals("N") && combobox.DATA_TYPE.Equals("UNIVERSITY_TYPE")
                             orderby combobox.SORTING_CODE ascending, university.UNIVERSITY_ID descending
                             select new SwipEntityViewModel()
                             {
                                 RPT_SEQ = swipEntity.RPT_SEQ,
                                 ID = swipEntity.RPT_SEQ,
                                 ENTITY_KEY = swipEntity.ENTITY_KEY,
                                 ENTITY_SERIAL_KEY = swipEntity.ENTITY_SERIAL_KEY,
                                 UNIVERSITY_SEQ = combobox.SORTING_CODE,
                                 ENTITY_ID = university.UNIVERSITY_ID,
                                 ENTITY_NAME = university.UNIVERSITY_NAME,
                                 ENTITY_STATUS = swipEntity.ENTITY_STATUS,
                                 ENTITY_TYPE = swipEntity.ENTITY_TYPE,
                                 STEP_KEY = swipEntity.STEP_KEY,
                                 STEP_ID = step.STEP_ID,
                                 STEP_NAME = step.STEP_NAME,
                                 COMMENT = swipEntity.COMMENT,
                                 ACTIVE = swipEntity.ACTIVE,
                                 TRX_DATE = swipEntity.TRX_DATE,
                                 TRX_USER_KEY = swipEntity.TRX_USER_KEY,
                                 TRX_USER_NAME = user.USER_NAME,
                                 QC_USER_COUNT = subSqcm.Count(),
                                 PLAN_COUNT = subPlan.Count(),
                                 FINISH_COUNT = subfinish.Count()

                             }).Distinct().OrderByDescending(x => x.QC_USER_COUNT.Equals(0)).ThenByDescending(x => x.FINISH_COUNT < x.PLAN_COUNT)
                 .ThenBy(x => x.UNIVERSITY_SEQ).ThenBy(x => x.ENTITY_ID).AsNoTracking();
                resultTable = query.ToList();
            }
            //using (IPEntities db = (IPEntities)ContextManager.GetObjectContext("SwipEntityViewModel"))
            //{
            //    var query = (from swipEntity in db.SWIP_ENTITY.Where(whereCondition)
            //                 join university in db.SYS_B_UNIVERSITY on swipEntity.ENTITY_KEY equals university.UNIVERSITY_KEY
            //                 join step in db.SBRM_STEP on swipEntity.STEP_KEY equals step.STEP_KEY
            //                 join user in db.SYS_B_USER on swipEntity.TRX_USER_KEY equals user.USER_KEY
            //                 where swipEntity.ACTIVE.Equals("Y") && university.ACTIVE.Equals("N")
            //                 orderby (university.UNIVERSITY_ID)
            //                 select new SwipEntityViewModel()
            //                 {
            //                     RPT_SEQ = swipEntity.RPT_SEQ,
            //                     ID = swipEntity.RPT_SEQ,
            //                     ENTITY_KEY = swipEntity.ENTITY_KEY,
            //                     ENTITY_SERIAL_KEY = swipEntity.ENTITY_SERIAL_KEY,
            //                     ENTITY_ID = university.UNIVERSITY_ID,
            //                     ENTITY_NAME = university.UNIVERSITY_NAME,
            //                     ENTITY_STATUS = swipEntity.ENTITY_STATUS,
            //                     ENTITY_TYPE = swipEntity.ENTITY_TYPE,
            //                     STEP_KEY = swipEntity.STEP_KEY,
            //                     STEP_ID = step.STEP_ID,
            //                     STEP_NAME = step.STEP_NAME,
            //                     COMMENT = swipEntity.COMMENT,
            //                     ACTIVE = swipEntity.ACTIVE,
            //                     TRX_DATE = swipEntity.TRX_DATE,
            //                     TRX_USER_KEY = swipEntity.TRX_USER_KEY,
            //                     TRX_USER_NAME = user.USER_NAME,
            //                     QC_USER_COUNT = (from sqcm in db.SQCM_UNIVERSITY
            //                                 where sqcm.UNIVERSITY_KEY == swipEntity.ENTITY_KEY && sqcm.STEP_KEY.Equals(swipEntity.STEP_KEY)
            //                                 select new { sqcm.QC_USER_KEY }).Count(),
            //                     PLAN_COUNT = (from qct in db.QC_TEACHER_EXPERTISE
            //                                   where qct.UNIVERSITY_KEY == swipEntity.ENTITY_KEY
            //                                   select new { qct.TEACHER_KEY }).Count(),
            //                     FINISH_COUNT = (from qct in db.QC_TEACHER_EXPERTISE
            //                                     where qct.UNIVERSITY_KEY == swipEntity.ENTITY_KEY && qct.CHECK_STATUS.Equals("Y")
            //                                     select new { qct.TEACHER_KEY }).Count()

            //                 }).AsNoTracking();
               
            //}
            return resultTable;
        }

        public override List<SwipEntityViewModel> GetAll()
        {
            return ReadData(x=>x.ACTIVE.Equals("Y"));
        }

        public override List<SwipEntityViewModel> GetAll(Expression<Func<SWIP_ENTITY, bool>> whereCondition)
        {

            return ReadData(whereCondition);
        }

        public override SwipEntityViewModel GetSingle(string pk)
        {
            SwipEntityViewModel model = this.GetAll(x => x.ENTITY_KEY.Equals(pk)).FirstOrDefault();
            //var universityTable = ContextManager.GetObjectSet(new SYS_B_UNIVERSITY(), "IMPOERT_SYS_B_UNIVERSITY_N").Where(x => x.ACTIVE.Equals("N")).AsNoTracking().ToList();
            //var swipEntityTable = ContextManager.GetObjectSet(new SWIP_ENTITY(), typeof(SWIP_ENTITY).Name).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            //var stepTable = ContextManager.GetObjectSet(new SBRM_STEP(), typeof(SBRM_STEP).Name).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            //var userTable = ContextManager.GetObjectSet(new SYS_B_USER(), typeof(SYS_B_USER).Name).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            //var resultTable = from swipEntity in Entity.GetAll()
            //                  join university in universityTable on swipEntity.ENTITY_KEY equals university.UNIVERSITY_KEY
            //                  join step in stepTable on swipEntity.STEP_KEY equals step.STEP_KEY
            //                  join user in userTable on swipEntity.TRX_USER_KEY equals user.USER_KEY
            //                  where swipEntity.ACTIVE.Equals("Y") && swipEntity.ENTITY_KEY.Equals(pk)
            //                  select new SwipEntityViewModel()
            //                  {
            //                      RPT_SEQ = swipEntity.RPT_SEQ,
            //                      ID = swipEntity.RPT_SEQ,
            //                      ENTITY_KEY = swipEntity.ENTITY_KEY,
            //                      ENTITY_SERIAL_KEY = swipEntity.ENTITY_SERIAL_KEY,
            //                      ENTITY_ID = university.UNIVERSITY_ID,
            //                      ENTITY_NAME = university.UNIVERSITY_NAME,
            //                      ENTITY_STATUS = swipEntity.ENTITY_STATUS,
            //                      ENTITY_TYPE = swipEntity.ENTITY_TYPE,
            //                      STEP_KEY = swipEntity.STEP_KEY,
            //                      STEP_ID = step.STEP_ID,
            //                      STEP_NAME = step.STEP_NAME,
            //                      COMMENT = swipEntity.COMMENT,
            //                      ACTIVE = swipEntity.ACTIVE,
            //                      TRX_DATE = swipEntity.TRX_DATE,
            //                      TRX_USER_KEY = swipEntity.TRX_USER_KEY,
            //                      TRX_USER_NAME = user.USER_NAME,

            //                  };

            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}
	}
}
