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
    public class SirdJointDualDegreeStudentService : ServiceBase<SirdJointDualDegreeStudentViewModel, OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW, SirdJointDualDegreeStudent>, ISirdJointDualDegreeStudentService
    {
        public SirdJointDualDegreeStudentService()
            : this(new SirdJointDualDegreeStudent())
        {

        }
        public SirdJointDualDegreeStudentService(SirdJointDualDegreeStudent obj)
            : base(obj)
        { }

        public override IResult Validation(SirdJointDualDegreeStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdJointDualDegreeStudentViewModel> ReadData(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdJointDualDegreeStudentViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdJointDualDegreeCaseViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdJointDualDegreeStudentViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 ISCED_ID = opendataStudent.ISCED_ID,
                                 HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
                                 // AREA_ID = opendataStudent.AREA_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,                                
                                 ISCED_NAME = opendataStudent.ISCED_NAME,
                                 HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,  
                                 SubTotal=opendataStudent.S1_COUNT,                         
                                 AREA_ID = opendataStudent.AREA_ID,
                                 AREA=opendataStudent.AREA,
                                 L_SubTotal=opendataStudent.L_SubTotal.Value,
                                 L_Male=opendataStudent.L_Male.Value,
                                 L_Female=opendataStudent.L_Female.Value,
                                 F_SubTotal=opendataStudent.F_SubTotal.Value,
                                 F_Male=opendataStudent.F_Male.Value,
                                 F_Female=opendataStudent.F_Female.Value,                                                       
                                 ACTIVE = opendataStudent.ACTIVE,
                                // SORTING_CODE = opendataStudent.SORTING_CODE.Value,
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.ISCED_ID)
                             //.ThenBy(x => x.SORTING_CODE)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdJointDualDegreeStudentViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdJointDualDegreeStudentViewModel> GetAll(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdJointDualDegreeStudentViewModel GetSingle(string pk)
        {
            SirdJointDualDegreeStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
