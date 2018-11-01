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
    public class MoeTuitionsFeesWavierService : ServiceBase<MoeTuitionsFeesWavierViewModel, OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW, MoeTuitionsFeesWavier>, IMoeTuitionsFeesWavierService
    {
        public MoeTuitionsFeesWavierService()
            : this(new MoeTuitionsFeesWavier())
        {

        }
        public MoeTuitionsFeesWavierService(MoeTuitionsFeesWavier obj)
            : base(obj)
        { }

        public override IResult Validation(MoeTuitionsFeesWavierViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<MoeTuitionsFeesWavierViewModel> ReadData(Expression<Func<OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<MoeTuitionsFeesWavierViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("MoeTuitionsFeesWavierReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new MoeTuitionsFeesWavierViewModel()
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
                                 D_5_COUNT = opendataStudent.D_5_COUNT,
                                 D_6_COUNT = opendataStudent.D_6_COUNT,
                                 D_7_COUNT = opendataStudent.D_7_COUNT,
                                 D_8_COUNT = opendataStudent.D_8_COUNT,
                                 D_9_COUNT = opendataStudent.D_9_COUNT,
                                 D_10_COUNT = opendataStudent.D_10_COUNT,
                                 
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

        public override List<MoeTuitionsFeesWavierViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<MoeTuitionsFeesWavierViewModel> GetAll(Expression<Func<OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override MoeTuitionsFeesWavierViewModel GetSingle(string pk)
        {
            MoeTuitionsFeesWavierViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
