using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using IP_Web.ReportBase.ExecuteResult;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Student.OpenData
{
    public class SirdJointDualDegreeCaseService : ServiceBase<SirdJointDualDegreeCaseViewModel, OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, SirdJointDualDegreeCase>, ISirdJointDualDegreeCaseService
    {
        public SirdJointDualDegreeCaseService()
            : this(new SirdJointDualDegreeCase())
        {

        }
        public SirdJointDualDegreeCaseService(SirdJointDualDegreeCase obj)
            : base(obj)
        { }

        public override IResult Validation(SirdJointDualDegreeCaseViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdJointDualDegreeCaseViewModel> ReadData(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdJointDualDegreeCaseViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdJointDualDegreeCaseViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdJointDualDegreeCaseViewModel()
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
                                 AREA_ID = opendataStudent.AREA_ID,
                                 AREA = opendataStudent.AREA,
                                 COUNT = opendataStudent.COUNT.Value,                                                        
                                 ACTIVE = opendataStudent.ACTIVE,
                                 SORTING_CODE = opendataStudent.SORTING_CODE.Value,
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.ISCED_ID)
                             .ThenBy(x => x.SORTING_CODE)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdJointDualDegreeCaseViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdJointDualDegreeCaseViewModel> GetAll(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdJointDualDegreeCaseViewModel GetSingle(string pk)
        {
            SirdJointDualDegreeCaseViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
