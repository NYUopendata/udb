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
    public class SirdFullTeacherAndForeignExpertAcadExchangeService : ServiceBase<SirdFullTeacherAndForeignExpertAcadExchangeViewModel, OPENDATA_R_SIRD_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, SirdFullTeacherAndForeignExpertAcadExchange>, ISirdFullTeacherAndForeignExpertAcadExchangeService
	{
        public SirdFullTeacherAndForeignExpertAcadExchangeService()
            : this(new SirdFullTeacherAndForeignExpertAcadExchange())
        {

        }
        public SirdFullTeacherAndForeignExpertAcadExchangeService(SirdFullTeacherAndForeignExpertAcadExchange obj)
            : base(obj)
        { }

        public override IResult Validation(SirdFullTeacherAndForeignExpertAcadExchangeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdFullTeacherAndForeignExpertAcadExchangeViewModel> ReadData(Expression<Func<OPENDATA_R_SIRD_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdFullTeacherAndForeignExpertAcadExchangeViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdFullTeacherAndForeignExpertAcadExchangeReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_R_SIRD_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdFullTeacherAndForeignExpertAcadExchangeViewModel()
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
								 AREA=opendataStudent.AREA,
								 D_3_COUNT=opendataStudent.D_3_COUNT.Value,
								 D_4_COUNT=opendataStudent.D_4_COUNT.Value,
         //                        D_5_COUNT = opendataStudent.D_5_COUNT.Value,
         //                        D_6_COUNT = opendataStudent.D_6_COUNT.Value,
         //                        D_7_COUNT = opendataStudent.D_7_COUNT.Value,
         //                        D_8_COUNT = opendataStudent.D_8_COUNT.Value,
         //                        D_9_COUNT = opendataStudent.D_9_COUNT.Value,
         //                        D_10_COUNT = opendataStudent.D_10_COUNT.Value,
								 //D_11_COUNT = opendataStudent.D_11_COUNT.Value,
								 //D_12_COUNT = opendataStudent.D_12_COUNT.Value,
								 //D_13_COUNT = opendataStudent.D_13_COUNT.Value,
								 //D_14_COUNT = opendataStudent.D_14_COUNT.Value,
								 ACTIVE = opendataStudent.ACTIVE
                             })
                              .OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
							 .ThenBy(x => x.ISCED_ID)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdFullTeacherAndForeignExpertAcadExchangeViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdFullTeacherAndForeignExpertAcadExchangeViewModel> GetAll(Expression<Func<OPENDATA_R_SIRD_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdFullTeacherAndForeignExpertAcadExchangeViewModel GetSingle(string pk)
        {
			SirdFullTeacherAndForeignExpertAcadExchangeViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
