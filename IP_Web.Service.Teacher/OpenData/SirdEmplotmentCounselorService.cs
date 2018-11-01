using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Teacher.OpenData
{
    public class SirdEmplotmentCounselorService : ServiceBase<SirdEmplotmentCounselorViewModel, OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, SirdEmplotmentCounselor>, ISirdEmplotmentCounselorService
    {
        public SirdEmplotmentCounselorService()
            : this(new SirdEmplotmentCounselor())
        {

        }
        public SirdEmplotmentCounselorService(SirdEmplotmentCounselor obj)
            : base(obj)
        { }

        public override IResult Validation(SirdEmplotmentCounselorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdEmplotmentCounselorViewModel> ReadData(Expression<Func<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdEmplotmentCounselorViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdEmplotmentCounselorReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdEmplotmentCounselorViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 D_5_COUNT = opendataStudent.D_5_COUNT.Value,
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 ACTIVE = opendataStudent.ACTIVE
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdEmplotmentCounselorViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdEmplotmentCounselorViewModel> GetAll(Expression<Func<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdEmplotmentCounselorViewModel GetSingle(string pk)
        {
            SirdEmplotmentCounselorViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
