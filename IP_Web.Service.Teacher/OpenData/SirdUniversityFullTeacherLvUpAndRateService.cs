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
    public class 
		SirdUniversityFullTeacherLvUpAndRateService : ServiceBase<SirdUniversityFullTeacherLvUpAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW, SirdUniversityFullTeacherLvUpAndRate>, ISirdUniversityFullTeacherLvUpAndRateService
	{
        public SirdUniversityFullTeacherLvUpAndRateService()
            : this(new SirdUniversityFullTeacherLvUpAndRate())
        {

        }
        public SirdUniversityFullTeacherLvUpAndRateService(SirdUniversityFullTeacherLvUpAndRate obj)
            : base(obj)
        { }

        public override IResult Validation(SirdUniversityFullTeacherLvUpAndRateViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdUniversityFullTeacherLvUpAndRateViewModel> ReadData(Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdUniversityFullTeacherLvUpAndRateViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdUniversityFullTeacherLvUpAndRateReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdUniversityFullTeacherLvUpAndRateViewModel()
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
                                 D_7_COUNT = (int)opendataStudent.D_7_COUNT,
                                 D_8_COUNT = (int)opendataStudent.D_8_COUNT,
                                 D_9_COUNT = (int)opendataStudent.D_9_COUNT,
                                 D_10_COUNT = (int)opendataStudent.D_10_COUNT,
                                 D_11_COUNT = (int)opendataStudent.D_11_COUNT,
                                 D_12_COUNT = (decimal)opendataStudent.D_12_COUNT,
                                 
                                 ACTIVE = opendataStudent.ACTIVE
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)                             
                           
							 .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdUniversityFullTeacherLvUpAndRateViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdUniversityFullTeacherLvUpAndRateViewModel> GetAll(Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdUniversityFullTeacherLvUpAndRateViewModel GetSingle(string pk)
        {
			SirdUniversityFullTeacherLvUpAndRateViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
