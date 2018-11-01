using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.School.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.School.OpenData.Interface;
using IP_Web.Service.School.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.School.OpenData
{
    public class SirdGraduateEarnService : ServiceBase<SirdGraduateEarnViewModel, OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW, SirdGraduateEarn>, ISirdGraduateEarnService
    {
        public SirdGraduateEarnService()
            : this(new SirdGraduateEarn())
        {

        }
        public SirdGraduateEarnService(SirdGraduateEarn obj)
            : base(obj)
        { }

        public override IResult Validation(SirdGraduateEarnViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdGraduateEarnViewModel> ReadData(Expression<Func<OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdGraduateEarnViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdGraduateEarnReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdGraduateEarnViewModel()
                             {
                                 YEAR = opendataStudent.YEAR.Value,                                 
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 ISCED_ID = opendataStudent.ISCED_ID,
                                 ISCED_NAME = opendataStudent.ISCED_NAME,
                                 SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
                                 SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
                                 D_5_COUNT = opendataStudent.D_5_COUNT.Value,
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 D_9_COUNT = opendataStudent.D_9_COUNT.Value,

                                 ACTIVE = opendataStudent.ACTIVE
                             })
                             .OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdGraduateEarnViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdGraduateEarnViewModel> GetAll(Expression<Func<OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdGraduateEarnViewModel GetSingle(string pk)
        {
            SirdGraduateEarnViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
