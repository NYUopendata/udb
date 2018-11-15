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
    public class SirdTuitionTollCollegeService : ServiceBase<SirdTuitionTollCollegeViewModel, OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW, SirdTuitionTollCollege>, ISirdTuitionTollCollegeService
    {
        public SirdTuitionTollCollegeService()
            : this(new SirdTuitionTollCollege())
        {

        }
        public SirdTuitionTollCollegeService(SirdTuitionTollCollege obj)
            : base(obj)
        { }

        public override IResult Validation(SirdTuitionTollCollegeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdTuitionTollCollegeViewModel> ReadData(Expression<Func<OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdTuitionTollCollegeViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdTuitionTollCollegeReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdTuitionTollCollegeViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                                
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
        //                         D_11_COUNT = opendataStudent.D_11_COUNT,
        //                         D_12_COUNT = opendataStudent.D_12_COUNT,
        //                         D_13_COUNT = opendataStudent.D_13_COUNT,
        //                         D_14_COUNT = opendataStudent.D_14_COUNT,
        //                         D_15_COUNT = opendataStudent.D_15_COUNT,
        //                         D_16_COUNT = opendataStudent.D_16_COUNT,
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

        //public override List<SirdTuitionTollCollegeViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdTuitionTollCollegeViewModel> GetAll(Expression<Func<OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdTuitionTollCollegeViewModel GetSingle(string pk)
        {
            SirdTuitionTollCollegeViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items = {" "
													, "統計說明"
													, "一、學年度：係指【學年度】為篩選條件。"
													, "二、設立別：係指【公立、私立】大學校院等分類。"
													, "三、學校類別：係指【一般大學、技專校院】等。"
													, "四、學校名稱：係指【學校校名】。"
													, "五、日間學制學士班："
													,"1.  日間【學士班】，包括大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													,"2.  本表資料僅呈現學校【醫學系、牙醫學系、醫學院、工學院、理農學院、商學院、文法學院以及其他】等分類之學雜費收費基準。"
													, "六、日間學制副學士："
													,"1.  日間【副學士】，包括日間二專、五專等學制班別。"
													,"2.  本表資料僅呈現學校【工業類、商管類、醫護類、其他】等分類之學雜費收費基準。"
													,"七、資料來源：資料由【教育部高教司】、【教育部技職司】提供，以每年10月15日為統計基準日。"
													,"八、備註：本表之各項金額數據以新臺幣「元」為統計單位。"

						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,"日間學制學士班學雜費收費基準(單位：元)-醫學系"
						,"日間學制學士班學雜費收費基準(單位：元)-牙醫學系"
						,"日間學制學士班學雜費收費基準(單位：元)-醫學院"
						,"日間學制學士班學雜費收費基準(單位：元)-工學院"
						,"日間學制學士班學雜費收費基準(單位：元)-理農學院"
						,"日間學制學士班學雜費收費基準(單位：元)-商學院"
						,"日間學制學士班學雜費收費基準(單位：元)-文法學院"
						,"日間學制學士班學雜費收費基準(單位：元)-其他"
						,"日間學制副學士學雜費收費基準(五專後2年、二專)(單位：元)-工業類"
						,"日間學制副學士學雜費收費基準(五專後2年、二專)(單位：元)-商管類"
						,"日間學制副學士學雜費收費基準(五專後2年、二專)(單位：元)-醫護類"
						,"日間學制副學士學雜費收費基準(五專後2年、二專)(單位：元)-其他"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						, "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
						, "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT"

				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校1-2.日間學士班以下學費、雜費收費基準-以「學院」統計";
		}
	}
}
