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
    public class SirdTuitionTollCollegeService : ServiceBase<SirdTuitionTollCollegeViewModel, OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW, SirdTuitionTollCollege>, ISirdTuitionTollCollegeService
    {
        public SirdTuitionTollCollegeService()
            : this(new SirdTuitionTollCollege())
        {

        }
        public SirdTuitionTollCollegeService(SirdTuitionTollCollege obj)
            : base(obj)
        { }

        public override IResult Validation(SirdTuitionTollCollegeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdTuitionTollCollegeViewModel> ReadData(Expression<Func<OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdTuitionTollCollegeViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdTuitionTollCollegeReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdTuitionTollCollegeViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,                                
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 D_5_COUNT = opendataStudent.D_5_COUNT,
                                 D_6_COUNT = opendataStudent.D_6_COUNT,
                                 D_7_COUNT = opendataStudent.D_7_COUNT,
                                 D_8_COUNT = opendataStudent.D_8_COUNT,
                                 D_9_COUNT = opendataStudent.D_9_COUNT,
                                 D_10_COUNT = opendataStudent.D_10_COUNT,
                                 D_11_COUNT = opendataStudent.D_11_COUNT,
                                 D_12_COUNT = opendataStudent.D_12_COUNT,
                                 D_13_COUNT = opendataStudent.D_13_COUNT,
                                 D_14_COUNT = opendataStudent.D_14_COUNT,
                                 D_15_COUNT = opendataStudent.D_15_COUNT,
                                 D_16_COUNT = opendataStudent.D_16_COUNT,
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

        public override List<SirdTuitionTollCollegeViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdTuitionTollCollegeViewModel> GetAll(Expression<Func<OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdTuitionTollCollegeViewModel GetSingle(string pk)
        {
            SirdTuitionTollCollegeViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
