using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Student.OpenData
{
    public class SirdProlongedStudyStudentService : ServiceBase<SirdProlongedStudyStudentViewModel, OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, SirdProlongedStudyStudent>, ISirdProlongedStudyStudentService
    {
        public SirdProlongedStudyStudentService()
            : this(new SirdProlongedStudyStudent())
        {

        }
        public SirdProlongedStudyStudentService(SirdProlongedStudyStudent obj)
            : base(obj)
        { }

        public override IResult Validation(SirdProlongedStudyStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdProlongedStudyStudentViewModel> ReadData(Expression<Func<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdProlongedStudyStudentViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdProlongedStudyStudentViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdProlongedStudyStudentViewModel()
                             {
                                 Year = opendataStudent.Year,
                                 //Semester = opendataStudent.Semester,
                                 University_ID = opendataStudent.University_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 Department_ID = opendataStudent.Department_ID,
                                 HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
                                 // AREA_ID = opendataStudent.AREA_ID,
                                 University_Kind = opendataStudent.University_Kind,
                                 University_Type = opendataStudent.University_Type,
                                 University_Name = opendataStudent.University_Name,                                
                                 Department_Name = opendataStudent.Department_Name,
                                 System_Name = opendataStudent.System_Name,
                                 Gender=opendataStudent.Gender,
                                 Gender_ID=opendataStudent.Gender_ID,
                                 Factor_count = opendataStudent.Factor_count,
                                 Factor1 = opendataStudent.Factor1,
                                 Factor2 = opendataStudent.Factor2,
                                 Factor3 = opendataStudent.Factor3,
                                 Factor4 = opendataStudent.Factor4,
                                 Factor5 = opendataStudent.Factor5,
                                 Factor6 = opendataStudent.Factor6,
                                 Factor7 = opendataStudent.Factor7,
								 Factor8 = opendataStudent.Factor8,
								 ACTIVE = opendataStudent.ACTIVE,
                                 SORTING_CODE = opendataStudent.SORTING_CODE.Value,
                             }).OrderBy(x => x.Year)
                             .ThenBy(x => x.University_ID)
                             .ThenBy(x => x.Department_ID)
                             .ThenBy(x => x.SORTING_CODE)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdProlongedStudyStudentViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdProlongedStudyStudentViewModel> GetAll(Expression<Func<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdProlongedStudyStudentViewModel GetSingle(string pk)
        {
            SirdProlongedStudyStudentViewModel model = this.GetAll(x => x.University_ID.Equals(pk)).FirstOrDefault();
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
