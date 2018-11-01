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
    public class SirdRegularTeacherClassHourService : ServiceBase<SirdRegularTeacherClassHourViewModel, OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW, SirdRegularTeacherClassHour>, ISirdRegularTeacherClassHourService
    {
        public SirdRegularTeacherClassHourService()
            : this(new SirdRegularTeacherClassHour())
        {

        }
        public SirdRegularTeacherClassHourService(SirdRegularTeacherClassHour obj)
            : base(obj)
        { }

        public override IResult Validation(SirdRegularTeacherClassHourViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdRegularTeacherClassHourViewModel> ReadData(Expression<Func<OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdRegularTeacherClassHourViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdRegularTeacherStatisticsClassHourReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdRegularTeacherClassHourViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 ISCED_ID = opendataStudent.ISCED_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 ISCED_NAME = opendataStudent.ISCED_NAME,
                                 D_5_COUNT = opendataStudent.D_5_COUNT.Value,
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 D_9_COUNT = opendataStudent.D_9_COUNT.Value,
                                 ACTIVE = opendataStudent.ACTIVE
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER)
                             .ThenBy(x => x.ISCED_ID).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdRegularTeacherClassHourViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdRegularTeacherClassHourViewModel> GetAll(Expression<Func<OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdRegularTeacherClassHourViewModel GetSingle(string pk)
        {
            SirdRegularTeacherClassHourViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
