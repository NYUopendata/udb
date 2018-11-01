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
    public class SirdIntellectualPropertyUseService : ServiceBase<SirdIntellectualPropertyUseViewModel, OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW, SirdIntellectualPropertyUse>, ISirdIntellectualPropertyUseService
    {
        public SirdIntellectualPropertyUseService()
            : this(new SirdIntellectualPropertyUse())
        {

        }
        public SirdIntellectualPropertyUseService(SirdIntellectualPropertyUse obj)
            : base(obj)
        { }

        public override IResult Validation(SirdIntellectualPropertyUseViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdIntellectualPropertyUseViewModel> ReadData(Expression<Func<OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdIntellectualPropertyUseViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdIntellectualPropertyUseReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdIntellectualPropertyUseViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE = opendataStudent.UNIVERSITY_TYPE,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 Tech_Dollar=opendataStudent.Tech_Dollar.Value,
                                 Economic_Dollar=opendataStudent.Economic_Dollar.Value,
                                 Research_Total=opendataStudent.Research_Total.Value,
                                 Other_Total=opendataStudent.Other_Total.Value,
                                 Non_Total=opendataStudent.Non_Total.Value,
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

        public override List<SirdIntellectualPropertyUseViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdIntellectualPropertyUseViewModel> GetAll(Expression<Func<OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdIntellectualPropertyUseViewModel GetSingle(string pk)
        {
            SirdIntellectualPropertyUseViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
