using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Research.OpenData.Interface;
using IP_Web.Service.Research.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Research.OpenData
{
    public class SirdPatentAndAuthorizedCountRatioService : ServiceBase<SirdPatentAndAuthorizedCountRatioViewModel, OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW, SirdPatentAndAuthorizedCountRatio>, ISirdPatentAndAuthorizedCountRatioService
    {
        public SirdPatentAndAuthorizedCountRatioService()
            : this(new SirdPatentAndAuthorizedCountRatio())
        {

        }
        public SirdPatentAndAuthorizedCountRatioService(SirdPatentAndAuthorizedCountRatio obj)
            : base(obj)
        { }

        public override IResult Validation(SirdPatentAndAuthorizedCountRatioViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdPatentAndAuthorizedCountRatioViewModel> ReadData(Expression<Func<OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdPatentAndAuthorizedCountRatioViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdPatentAndAuthorizedCountRatioReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdPatentAndAuthorizedCountRatioViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE,
                                 UNIVERSITY_TYPE = opendataStudent.UNIVERSITY_TYPE,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 Roc_Total=opendataStudent.Roc_Total.Value,
                                 Roc_New_Item=opendataStudent.Roc_New_Item.Value,
                                 Us_Total=opendataStudent.Us_Total.Value,
                                 Other_Total=opendataStudent.Other_Total.Value,
                                 Other_New_Item=opendataStudent.Other_New_Item.Value,
                                 Authorised_Total=opendataStudent.Authorised_Total.Value,
                                 Authorised_New_Item=opendataStudent.Authorised_New_Item.Value,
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

        public override List<SirdPatentAndAuthorizedCountRatioViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdPatentAndAuthorizedCountRatioViewModel> GetAll(Expression<Func<OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdPatentAndAuthorizedCountRatioViewModel GetSingle(string pk)
        {
            SirdPatentAndAuthorizedCountRatioViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
