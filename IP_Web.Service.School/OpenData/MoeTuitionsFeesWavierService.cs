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

        //private List<MoeTuitionsFeesWavierViewModel> ReadData(Expression<Func<OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<MoeTuitionsFeesWavierViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("MoeTuitionsFeesWavierReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new MoeTuitionsFeesWavierViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         SEMESTER = opendataStudent.SEMESTER,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT,
        //                         D_9_COUNT = opendataStudent.D_9_COUNT,
        //                         D_10_COUNT = opendataStudent.D_10_COUNT,
                                 
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                     .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<MoeTuitionsFeesWavierViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<MoeTuitionsFeesWavierViewModel> GetAll(Expression<Func<OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override MoeTuitionsFeesWavierViewModel GetSingle(string pk)
        {
            MoeTuitionsFeesWavierViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =   {" "
													, "統計說明"
													, "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													, "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
													, "三、設立別：係指【公立、私立】大學校院等分類。"
													, "四、學校類別：係指【一般大學、技專校院】等。"
													, "五、學校名稱：係指【學校校名】。"
													, "六、學雜費減免人數：係指學校各類就學優待減免學雜費補助對象，包括【低收入戶學生、中低收入戶學生、身心障礙學生及身心障礙人士子女、特殊境遇家庭之子女及原住民學生】等分類。"
													, "七、資料來源：資料由【教育部高教司】、【教育部技職司】提供，並以每年10月提供前一學年度資料。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "學期", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,"小計","低收入戶學生","中低收入戶學生","身心障礙學生及身心障礙人士子女","特殊境遇家庭之子女","原住民學生"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
					, "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
					};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校12.學雜費減免人數-以「校」統計";
		}
	}
}
