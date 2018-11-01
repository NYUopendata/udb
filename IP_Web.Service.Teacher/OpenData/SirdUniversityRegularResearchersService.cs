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
    public class SirdUniversityRegularResearchersService : ServiceBase<SirdUniversityRegularResearchersViewModel, OPENDATA_T_SIRD_UNIVERSITY_REGULAR_RESEARCHERS_REPORT_VIEW, SirdUniversityRegularResearchers>, ISirdUniversityRegularResearchersService
	{
        public SirdUniversityRegularResearchersService()
            : this(new SirdUniversityRegularResearchers())
        {

        }
        public SirdUniversityRegularResearchersService(SirdUniversityRegularResearchers obj)
            : base(obj)
        { }

        public override IResult Validation(SirdUniversityRegularResearchersViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdUniversityRegularResearchersViewModel> ReadData(Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_REGULAR_RESEARCHERS_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdUniversityRegularResearchersViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdUniversityRegularResearchersReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_T_SIRD_UNIVERSITY_REGULAR_RESEARCHERS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdUniversityRegularResearchersViewModel()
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
								 AREA=opendataStudent.AREA,
								 D_5_COUNT=opendataStudent.D_5_COUNT.Value,
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 D_9_COUNT = opendataStudent.D_9_COUNT.Value,
                                 
                                 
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

        public override List<SirdUniversityRegularResearchersViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdUniversityRegularResearchersViewModel> GetAll(Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_REGULAR_RESEARCHERS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdUniversityRegularResearchersViewModel GetSingle(string pk)
        {
			SirdUniversityRegularResearchersViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
