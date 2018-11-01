using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using IP_Web.DataAccess.Repository;

namespace IP_Web.Service.System
{
    public class SqcmUniversityService : ServiceBase<SqcmUniversityViewModel, SQCM_UNIVERSITY, SqcmUniversity, SQCM_UNIVERSITY_LOG>, ISqcmUniversityService
    {
        public SqcmUniversityService()
            : this(new SqcmUniversity(), new SqcmUniversityLog())
        {

        }
        public SqcmUniversityService(SqcmUniversity obj, SqcmUniversityLog log)
            : base(obj, log)
        { }

        public override IResult Validation(SqcmUniversityViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SqcmUniversityViewModel> ReadData(Expression<Func<SQCM_UNIVERSITY, bool>> whereCondition)
        {
            List<SqcmUniversityViewModel> resultTable;

            var sqcmEntityTable = IPContextManager.GetObjectSet(new SQCM_UNIVERSITY(), ContextManager.DataAccessIP).Where(whereCondition).AsNoTracking().ToList();
            var universityTable = IPContextManager.GetObjectSet(new SYS_B_UNIVERSITY(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var checkColumnTable = IPContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var qcTypeTable = IPContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var ComboBoxTable = IPContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var stepTable = IPContextManager.GetObjectSet(new SBRM_STEP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var UserTable = IPContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();

            var query = from sqcmEntity in sqcmEntityTable
                        join university in universityTable on sqcmEntity.UNIVERSITY_KEY equals university.UNIVERSITY_KEY
                        join checkColumn in ComboBoxTable.Where(x=>x.DATA_TYPE.Equals("CHECK_COLUMN")) on sqcmEntity.UNIVERSITY_DATA_TYPE equals checkColumn.DATA_ID
                        join qcType in ComboBoxTable.Where(x=> x.DATA_TYPE.Equals("QC_TYPE")) on sqcmEntity.QC_TYPE equals qcType.DATA_ID
                        join step in stepTable on sqcmEntity.STEP_KEY equals step.STEP_KEY
                        join qcUser in UserTable on sqcmEntity.QC_USER_KEY equals qcUser.USER_KEY
                        join trxUser in UserTable on sqcmEntity.TRX_USER_KEY equals trxUser.USER_KEY
                        where sqcmEntity.ACTIVE.Equals("Y") && university.ACTIVE.Equals("N")
                        select new SqcmUniversityViewModel()
                              {
                            RPT_SEQ = sqcmEntity.RPT_SEQ,
                            ID = sqcmEntity.RPT_SEQ,
                            QC_ENTITY_KEY = sqcmEntity.QC_ENTITY_KEY,
                            QC_ENTITY_SERIAL_KEY = sqcmEntity.QC_ENTITY_SERIAL_KEY,
                            QC_TYPE = sqcmEntity.QC_TYPE,
                            QC_TYPE_NAME = qcType.DATA_NAME,
                            UNIVERSITY_DATA_TYPE = sqcmEntity.UNIVERSITY_DATA_TYPE,
                            UNIVERSITY_DATA_TYPE_NAME = checkColumn.DATA_NAME,
                            UNIVERSITY_KEY = sqcmEntity.UNIVERSITY_KEY,
                            //UNIVERSITY_SERIAL_KEY = sqcmEntity.UNIVERSITY_SERIAL_KEY.GetValueOrDefault(),
                            UNIVERSITY_NAME = university.UNIVERSITY_NAME,
                            STEP_KEY = sqcmEntity.STEP_KEY,
                            STEP_ID = step.STEP_ID,
                            STEP_NAME = step.STEP_NAME,
                            QC_USER_KEY = sqcmEntity.QC_USER_KEY,
                            QC_USER_NAME = qcUser.USER_NAME,
                            QC_USER_SERIAL_KEY = sqcmEntity.QC_USER_SERIAL_KEY,
                            QC_DATE = sqcmEntity.QC_DATE,
                            ACTIVE = sqcmEntity.ACTIVE,
                            TRX_DATE = sqcmEntity.TRX_DATE,
                            TRX_USER_KEY = sqcmEntity.TRX_USER_KEY,
                            TRX_USER_NAME = trxUser.USER_NAME,
                        };
            resultTable = query.ToList();
            //using (IPEntities db = (IPEntities)ContextManager.GetObjectContext("!23"))
            //{
            //    var query = (from sqcmEntity in db.SQCM_UNIVERSITY.Where(whereCondition)
            //                 join university in db.SYS_B_UNIVERSITY on sqcmEntity.UNIVERSITY_KEY equals university.UNIVERSITY_KEY
            //                 join checkColumn in db.SSYS_COMBOBOX_LIST.Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_COLUMN")) on sqcmEntity.UNIVERSITY_DATA_TYPE equals checkColumn.DATA_ID
            //                 join qcType in db.SSYS_COMBOBOX_LIST.Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("QC_TYPE")) on sqcmEntity.QC_TYPE equals qcType.DATA_ID
            //                 join step in db.SBRM_STEP on sqcmEntity.STEP_KEY equals step.STEP_KEY
            //                 join qcUser in db.SYS_B_USER on sqcmEntity.QC_USER_KEY equals qcUser.USER_KEY
            //                 join trxUser in db.SYS_B_USER on sqcmEntity.TRX_USER_KEY equals trxUser.USER_KEY
            //                 where sqcmEntity.ACTIVE.Equals("Y") && university.ACTIVE.Equals("N")
            //                 select new SqcmUniversityViewModel()
            //                 {
            //                     RPT_SEQ = sqcmEntity.RPT_SEQ,
            //                     ID = sqcmEntity.RPT_SEQ,
            //                     QC_ENTITY_KEY = sqcmEntity.QC_ENTITY_KEY,
            //                     QC_ENTITY_SERIAL_KEY = sqcmEntity.QC_ENTITY_SERIAL_KEY,
            //                     QC_TYPE = sqcmEntity.QC_TYPE,
            //                     QC_TYPE_NAME = qcType.DATA_NAME,
            //                     UNIVERSITY_DATA_TYPE = sqcmEntity.UNIVERSITY_DATA_TYPE,
            //                     UNIVERSITY_DATA_TYPE_NAME = checkColumn.DATA_NAME,
            //                     UNIVERSITY_KEY = sqcmEntity.UNIVERSITY_KEY,
            //                     //UNIVERSITY_SERIAL_KEY = sqcmEntity.UNIVERSITY_SERIAL_KEY.GetValueOrDefault(),
            //                     UNIVERSITY_NAME = university.UNIVERSITY_NAME,
            //                     STEP_KEY = sqcmEntity.STEP_KEY,
            //                     STEP_ID = step.STEP_ID,
            //                     STEP_NAME = step.STEP_NAME,
            //                     QC_USER_KEY = sqcmEntity.QC_USER_KEY,
            //                     QC_USER_NAME = qcUser.USER_NAME,
            //                     QC_USER_SERIAL_KEY = sqcmEntity.QC_USER_SERIAL_KEY,
            //                     QC_DATE = sqcmEntity.QC_DATE,
            //                     ACTIVE = sqcmEntity.ACTIVE,
            //                     TRX_DATE = sqcmEntity.TRX_DATE,
            //                     TRX_USER_KEY = sqcmEntity.TRX_USER_KEY,
            //                     TRX_USER_NAME = trxUser.USER_NAME,

            //                 }).AsNoTracking().ToList();
            //resultTable = query.ToList();
            //db.Dispose();
            //}

            //var universityTable = ContextManager.GetObjectSet(new SYS_B_UNIVERSITY(), "IMPOERT_SYS_B_UNIVERSITY_N").Where(x => x.ACTIVE.Equals("N")).AsNoTracking().ToList();
            //var stepTable = ContextManager.GetObjectSet(new SBRM_STEP(), typeof(SBRM_STEP).Name).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            //var userTable = ContextManager.GetObjectSet(new SYS_B_USER(), typeof(SYS_B_USER).Name).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            //var CheckColumnList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "CHECK_COLUMN").Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_COLUMN")).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();
            //var qcTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "QC_TYPE").Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("QC_TYPE")).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();
            //var resultTable = from sqcmEntity in Entity.GetAll()
            //                  join university in universityTable on sqcmEntity.UNIVERSITY_KEY equals university.UNIVERSITY_KEY
            //                  join checkColumn in CheckColumnList on sqcmEntity.UNIVERSITY_DATA_TYPE equals checkColumn.DATA_ID
            //                  join qcType in qcTypeList on sqcmEntity.QC_TYPE equals qcType.DATA_ID
            //                  join step in stepTable on sqcmEntity.STEP_KEY equals step.STEP_KEY
            //                  join user in userTable on sqcmEntity.TRX_USER_KEY equals user.USER_KEY
            //                  join qcuser in userTable on sqcmEntity.QC_USER_KEY equals qcuser.USER_KEY
            //                  where sqcmEntity.ACTIVE.Equals("Y")
            //                  select new SqcmUniversityViewModel()
            //                  {
            //                      RPT_SEQ = sqcmEntity.RPT_SEQ,
            //                      ID = sqcmEntity.RPT_SEQ,
            //                      QC_ENTITY_KEY = sqcmEntity.QC_ENTITY_KEY,
            //                      QC_ENTITY_SERIAL_KEY = sqcmEntity.QC_ENTITY_SERIAL_KEY,
            //                      QC_TYPE = sqcmEntity.QC_TYPE,
            //                      QC_TYPE_NAME = qcType.DATA_NAME,
            //                      UNIVERSITY_DATA_TYPE = sqcmEntity.UNIVERSITY_DATA_TYPE,
            //                      UNIVERSITY_DATA_TYPE_NAME = checkColumn.DATA_NAME,
            //                      UNIVERSITY_KEY = sqcmEntity.UNIVERSITY_KEY,
            //                      UNIVERSITY_SERIAL_KEY = sqcmEntity.UNIVERSITY_SERIAL_KEY == null ? 0 : Convert.ToInt32(sqcmEntity.UNIVERSITY_SERIAL_KEY),
            //                      UNIVERSITY_NAME = university.UNIVERSITY_NAME,
            //                      STEP_KEY = sqcmEntity.STEP_KEY,
            //                      STEP_ID = step.STEP_ID,
            //                      STEP_NAME = step.STEP_NAME,
            //                      QC_USER_KEY = sqcmEntity.QC_USER_KEY,
            //                      QC_USER_NAME = qcuser.USER_NAME,
            //                      QC_USER_SERIAL_KEY = sqcmEntity.QC_USER_SERIAL_KEY,
            //                      QC_DATE = sqcmEntity.QC_DATE,
            //                      ACTIVE = sqcmEntity.ACTIVE,
            //                      TRX_DATE = sqcmEntity.TRX_DATE,
            //                      TRX_USER_KEY = sqcmEntity.TRX_USER_KEY,
            //                      TRX_USER_NAME = user.USER_NAME,

            //                  };

            return resultTable.ToList();
        }

        public override List<SqcmUniversityViewModel> GetAll()
        {
            return ReadData(x=>x.ACTIVE.Equals("Y"));
        }

        public override List<SqcmUniversityViewModel> GetAll(Expression<Func<SQCM_UNIVERSITY, bool>> whereCondition)
        {
            List<SqcmUniversityViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from sqcmEntity in db.SQCM_UNIVERSITY.Where(whereCondition)
                             join university in db.SYS_B_UNIVERSITY on sqcmEntity.UNIVERSITY_KEY equals university.UNIVERSITY_KEY
                             join checkColumn in db.SSYS_COMBOBOX_LIST.Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_COLUMN")) on sqcmEntity.UNIVERSITY_DATA_TYPE equals checkColumn.DATA_ID
                             join qcType in db.SSYS_COMBOBOX_LIST.Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("QC_TYPE")) on sqcmEntity.QC_TYPE equals qcType.DATA_ID
                             join step in db.SBRM_STEP on sqcmEntity.STEP_KEY equals step.STEP_KEY
                             join qcUser in db.SYS_B_USER on sqcmEntity.QC_USER_KEY equals qcUser.USER_KEY
                             join trxUser in db.SYS_B_USER on sqcmEntity.TRX_USER_KEY equals trxUser.USER_KEY
                             where sqcmEntity.ACTIVE.Equals("Y") && university.ACTIVE.Equals("N")
                             select new SqcmUniversityViewModel()
                             {
                                 RPT_SEQ = sqcmEntity.RPT_SEQ,
                                 ID = sqcmEntity.RPT_SEQ,
                                 QC_ENTITY_KEY = sqcmEntity.QC_ENTITY_KEY,
                                 QC_ENTITY_SERIAL_KEY = sqcmEntity.QC_ENTITY_SERIAL_KEY,
                                 QC_TYPE = sqcmEntity.QC_TYPE,
                                 QC_TYPE_NAME = qcType.DATA_NAME,
                                 UNIVERSITY_DATA_TYPE = sqcmEntity.UNIVERSITY_DATA_TYPE,
                                 UNIVERSITY_DATA_TYPE_NAME = checkColumn.DATA_NAME,
                                 UNIVERSITY_KEY = sqcmEntity.UNIVERSITY_KEY,
                                 //UNIVERSITY_SERIAL_KEY = sqcmEntity.UNIVERSITY_SERIAL_KEY.GetValueOrDefault(),
                                 UNIVERSITY_NAME = university.UNIVERSITY_NAME,
                                 STEP_KEY = sqcmEntity.STEP_KEY,
                                 STEP_ID = step.STEP_ID,
                                 STEP_NAME = step.STEP_NAME,
                                 QC_USER_KEY = sqcmEntity.QC_USER_KEY,
                                 QC_USER_NAME = qcUser.USER_NAME,
                                 QC_USER_SERIAL_KEY = sqcmEntity.QC_USER_SERIAL_KEY,
                                 QC_DATE = sqcmEntity.QC_DATE,
                                 ACTIVE = sqcmEntity.ACTIVE,
                                 TRX_DATE = sqcmEntity.TRX_DATE,
                                 TRX_USER_KEY = sqcmEntity.TRX_USER_KEY,
                                 TRX_USER_NAME = trxUser.USER_NAME,

                             }).AsNoTracking().ToList();
                resultTable = query;
                //db.Dispose();
            }
            return resultTable;
        }

        public override SqcmUniversityViewModel GetSingle(string pk)
        {
            SqcmUniversityViewModel model = this.GetAll(x => x.QC_ENTITY_KEY.Equals(pk)).FirstOrDefault();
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
