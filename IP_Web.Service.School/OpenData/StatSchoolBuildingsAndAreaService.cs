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
    public class StatSchoolBuildingsAndAreaService : ServiceBase<StatSchoolBuildingsAndAreaViewModel, OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW, StatSchoolBuildingsAndArea>, IStatSchoolBuildingsAndAreaService
    {
        public StatSchoolBuildingsAndAreaService()
            : this(new StatSchoolBuildingsAndArea())
        {

        }
        public StatSchoolBuildingsAndAreaService(StatSchoolBuildingsAndArea obj)
            : base(obj)
        { }

        public override IResult Validation(StatSchoolBuildingsAndAreaViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatSchoolBuildingsAndAreaViewModel> ReadData(Expression<Func<OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatSchoolBuildingsAndAreaViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatSchoolBuildingsAndAreaReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatSchoolBuildingsAndAreaViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,                                
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 CITY=opendataStudent.CITY,
                                 D_5_COUNT = opendataStudent.D_5_COUNT.Value,
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 D_9_COUNT = opendataStudent.D_9_COUNT.Value,
                                 D_10_COUNT = opendataStudent.D_10_COUNT.Value,
                                 D_11_COUNT = opendataStudent.D_11_COUNT.Value,
                               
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

        public override List<StatSchoolBuildingsAndAreaViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatSchoolBuildingsAndAreaViewModel> GetAll(Expression<Func<OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatSchoolBuildingsAndAreaViewModel GetSingle(string pk)
        {
            StatSchoolBuildingsAndAreaViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
