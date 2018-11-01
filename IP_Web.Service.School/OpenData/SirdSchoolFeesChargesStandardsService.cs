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
    public class SirdSchoolFeesChargesStandardsService : ServiceBase<SirdSchoolFeesChargesStandardsViewModel, OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, SirdSchoolFeesChargesStandards>, ISirdSchoolFeesChargesStandardsService
	{
        public SirdSchoolFeesChargesStandardsService()
            : this(new SirdSchoolFeesChargesStandards())
        {

        }
        public SirdSchoolFeesChargesStandardsService(SirdSchoolFeesChargesStandards obj)
            : base(obj)
        { }

        public override IResult Validation(SirdSchoolFeesChargesStandardsViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdSchoolFeesChargesStandardsViewModel> ReadData(Expression<Func<OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdSchoolFeesChargesStandardsViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdSchoolFeesChargesStandardsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdSchoolFeesChargesStandardsViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
								 ISCED_ID=opendataStudent.ISCED_ID,
								 ISCED_NAME=opendataStudent.ISCED_NAME,
								 HEIP_SYSTEM_ID=opendataStudent.HEIP_SYSTEM_ID,
								 HEIP_SYSTEM_NAME=opendataStudent.HEIP_SYSTEM_NAME,
                                 D_5_COUNT = (int)opendataStudent.D_5_COUNT,
                                 D_6_COUNT = (int)opendataStudent.D_6_COUNT,
                               
                                 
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

        public override List<SirdSchoolFeesChargesStandardsViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdSchoolFeesChargesStandardsViewModel> GetAll(Expression<Func<OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdSchoolFeesChargesStandardsViewModel GetSingle(string pk)
        {
			SirdSchoolFeesChargesStandardsViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
