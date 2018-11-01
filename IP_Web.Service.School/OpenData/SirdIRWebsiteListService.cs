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
    public class SirdIRWebsiteListService : ServiceBase<SirdIRWebsiteListViewModel, OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW, SirdIRWebsiteList>, ISirdIRWebsiteListService
	{
        public SirdIRWebsiteListService()
            : this(new SirdIRWebsiteList())
        {

        }
        public SirdIRWebsiteListService(SirdIRWebsiteList obj)
            : base(obj)
        { }

        public override IResult Validation(SirdIRWebsiteListViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdIRWebsiteListViewModel> ReadData(Expression<Func<OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdIRWebsiteListViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdIRWebsiteListReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdIRWebsiteListViewModel()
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
								 D_7_COUNT=opendataStudent.D_7_COUNT,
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

        public override List<SirdIRWebsiteListViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdIRWebsiteListViewModel> GetAll(Expression<Func<OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdIRWebsiteListViewModel GetSingle(string pk)
        {
			SirdIRWebsiteListViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
