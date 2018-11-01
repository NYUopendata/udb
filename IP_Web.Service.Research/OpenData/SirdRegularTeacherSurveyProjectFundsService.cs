using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Research.OpenData.Interface;
using IP_Web.Service.Research.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Research.OpenData
{
    public class SirdRegularTeacherSurveyProjectFundsService : ServiceBase<SirdRegularTeacherSurveyProjectFundsViewModel, OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW, SirdRegularTeacherSurveyProjectFunds>, ISirdRegularTeacherSurveyProjectFundsService
    {
        public SirdRegularTeacherSurveyProjectFundsService()
            : this(new SirdRegularTeacherSurveyProjectFunds())
        {

        }
        public SirdRegularTeacherSurveyProjectFundsService(SirdRegularTeacherSurveyProjectFunds obj)
            : base(obj)
        { }

        public override IResult Validation(SirdRegularTeacherSurveyProjectFundsViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdRegularTeacherSurveyProjectFundsViewModel> ReadData(Expression<Func<OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdRegularTeacherSurveyProjectFundsViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdRegularTeacherSurveyProjectFundsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdRegularTeacherSurveyProjectFundsViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 Teacher_Count = opendataStudent.Teacher_Count,
                                 Detials_Total = opendataStudent.Detials_Total.Value,
                                 Gov_Total = opendataStudent.Gov_Total.Value,
                                 Ent_Total = opendataStudent.Ent_Total.Value,
                                 Other_Total = opendataStudent.Other_Total.Value,
                                 Sch_Dollar = opendataStudent.Sch_Dollar.Value,
                                 S_Each_Teacher=opendataStudent.S_Each_Teacher,
                                 Geo_Each_Teacher = opendataStudent.Geo_Each_Teacher,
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

        public override List<SirdRegularTeacherSurveyProjectFundsViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdRegularTeacherSurveyProjectFundsViewModel> GetAll(Expression<Func<OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdRegularTeacherSurveyProjectFundsViewModel GetSingle(string pk)
        {
            SirdRegularTeacherSurveyProjectFundsViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
