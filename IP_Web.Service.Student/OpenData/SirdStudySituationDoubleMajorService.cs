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
    public class SirdStudySituationDoubleMajorService : ServiceBase<SirdStudySituationDoubleMajorViewModel, OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW, SirdStudySituationDoubleMajor>, ISirdStudySituationDoubleMajorService
    {
        public SirdStudySituationDoubleMajorService()
            : this(new SirdStudySituationDoubleMajor())
        {

        }
        public SirdStudySituationDoubleMajorService(SirdStudySituationDoubleMajor obj)
            : base(obj)
        { }

        public override IResult Validation(SirdStudySituationDoubleMajorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdStudySituationDoubleMajorViewModel> ReadData(Expression<Func<OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdStudySituationDoubleMajorViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdStudySituationDoubleMajorStatisticsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdStudySituationDoubleMajorViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 ISCED_ID = opendataStudent.ISCED_ID,
                                 HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 ISCED_NAME = opendataStudent.ISCED_NAME,
                                 HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 ACTIVE = opendataStudent.ACTIVE,
                                 SORTING_CODE = opendataStudent.SORTING_CODE.Value,
                             }).OrderBy(x=>x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x=>x.SEMESTER)
                             .ThenBy(x=>x.ISCED_ID)
                             .ThenBy(x=>x.SORTING_CODE).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdStudySituationDoubleMajorViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdStudySituationDoubleMajorViewModel> GetAll(Expression<Func<OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdStudySituationDoubleMajorViewModel GetSingle(string pk)
        {
            SirdStudySituationDoubleMajorViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
