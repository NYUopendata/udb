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
    public class SirdAssistancesForStudentService : ServiceBase<SirdAssistancesForStudentViewModel, OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW, SirdAssistancesForStudent>, ISirdAssistancesForStudentService
    {
        public SirdAssistancesForStudentService()
            : this(new SirdAssistancesForStudent())
        {

        }
        public SirdAssistancesForStudentService(SirdAssistancesForStudent obj)
            : base(obj)
        { }

        public override IResult Validation(SirdAssistancesForStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdAssistancesForStudentViewModel> ReadData(Expression<Func<OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdAssistancesForStudentViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdAssistancesForStudentReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdAssistancesForStudentViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 //SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 D_5_COUNT = opendataStudent.Total_Count.Value,
                                 D_6_COUNT = opendataStudent.Male.Value,
                                 D_7_COUNT = opendataStudent.Female.Value,
                                 D_8_COUNT = opendataStudent.Week_Total_Count.Value,
                                 D_9_COUNT = opendataStudent.Week_Male.Value,
                                 D_10_COUNT = opendataStudent.Week_Female.Value,
                                 D_11_COUNT = opendataStudent.Proportion.Value,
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

        public override List<SirdAssistancesForStudentViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdAssistancesForStudentViewModel> GetAll(Expression<Func<OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdAssistancesForStudentViewModel GetSingle(string pk)
        {
            SirdAssistancesForStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
