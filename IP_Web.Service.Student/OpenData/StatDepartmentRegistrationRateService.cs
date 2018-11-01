using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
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
    public class StatDepartmentRegistrationRateService : ServiceBase<StatDepartmentRegistrationRateViewModel, OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW, StatDepartmentRegistrationRate>, IStatDepartmentRegistrationRateService
    {
        public StatDepartmentRegistrationRateService()
            : this(new StatDepartmentRegistrationRate())
        {

        }
        public StatDepartmentRegistrationRateService(StatDepartmentRegistrationRate obj)
            : base(obj)
        { }

        public override IResult Validation(StatDepartmentRegistrationRateViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatDepartmentRegistrationRateViewModel> ReadData(Expression<Func<OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatDepartmentRegistrationRateViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatDepartmentRegistrationRateStatisticsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatDepartmentRegistrationRateViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 ISCED_ID = opendataStudent.ISCED_ID,
                                 DNS_ID = opendataStudent.DNS_ID,
                                 LEVEL_ID = opendataStudent.LEVEL_ID,
                                 HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 ISCED_NAME = opendataStudent.ISCED_NAME,
                                 HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
                                 DNS_NAME = opendataStudent.DNS_NAME,
                                 LEVEL_NAME = opendataStudent.LEVEL_NAME,
                                 D_5_COUNT =opendataStudent.D_5_COUNT,
                                 D_6_COUNT =opendataStudent.D_6_COUNT,
                                 D_7_COUNT = opendataStudent.D_7_COUNT,
                                 D_8_COUNT =opendataStudent.D_8_COUNT.Value,
                                 D_9_COUNT =opendataStudent.D_9_COUNT,
                                 D_10_COUNT = opendataStudent.D_10_COUNT,
                                 ACTIVE = opendataStudent.ACTIVE,
                                 SORTING_CODE = opendataStudent.SORTING_CODE.Value,
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER)
                             .ThenBy(x => x.ISCED_ID)
                             .ThenBy(x => x.SORTING_CODE).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<StatDepartmentRegistrationRateViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatDepartmentRegistrationRateViewModel> GetAll(Expression<Func<OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatDepartmentRegistrationRateViewModel GetSingle(string pk)
        {
            StatDepartmentRegistrationRateViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
