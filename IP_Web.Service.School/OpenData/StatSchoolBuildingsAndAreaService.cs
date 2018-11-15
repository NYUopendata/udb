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

        //private List<StatSchoolBuildingsAndAreaViewModel> ReadData(Expression<Func<OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<StatSchoolBuildingsAndAreaViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatSchoolBuildingsAndAreaReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new StatSchoolBuildingsAndAreaViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                                
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         CITY=opendataStudent.CITY,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT.Value,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
        //                         D_9_COUNT = opendataStudent.D_9_COUNT.Value,
        //                         D_10_COUNT = opendataStudent.D_10_COUNT.Value,
        //                         D_11_COUNT = opendataStudent.D_11_COUNT.Value,
                               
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

        //public override List<StatSchoolBuildingsAndAreaViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<StatSchoolBuildingsAndAreaViewModel> GetAll(Expression<Func<OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override StatSchoolBuildingsAndAreaViewModel GetSingle(string pk)
        {
            StatSchoolBuildingsAndAreaViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  {" "
													, "統計說明"
													, "一、學年度：係指【學年度】為篩選條件。"
													, "二、設立別：係指【公立、私立】大學校院等分類。"
													, "三、學校類別：係指【一般大學、技專校院】等。"
													, "四、學校名稱：係指【學校校名】。"
													, "五、縣市別：	係指宿舍位處之所屬縣市別。"
													,"六、校舍總樓地板面積：  包括普通教室、特別教室、實習工場及實驗室、教師研究室、學生研究室、辦公室、會議室、禮堂、圖書館、體育館(含學生活動中心)、餐廳、學生宿舍、單身教職員宿舍、有眷教職員宿舍、其他等。"
													,"七、校地面積總計："
													,"1.  係指【可使用校地、無法使用校地】面積，並以現有使用面積列計，包括租借入者，不包括租借出者。"
													,"(1) 可使用校地：係指可使用校地之面積應等於校舍佔地面積(指建築物之地基)、運動場地(以露天者為限)、其他校地(花圃、空地、道路、未興建之空地，露天停車場等)之面積相加。"
													,"(2) 無法使用校地：係指山坡地….等。"
													,"2.  本表資料不包括學校附設醫院、農林畜牧作業組織(例如附設醫院、附設農場、附設林場)之場地及建築。"
													,"3.  本統計以「平方公尺」為統計單位。"
													,"資料來源：    資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,"縣市別"
						,"校舍總樓地板面積","校地面積總計"
						,"可使用校地小計","可使用校地校舍基地","可使用校地露天運動場地","可使用校地其他校地"
						,"無法使用校地"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						,"CITY"
						, "D_5_COUNT", "D_6_COUNT"
						, "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
						, "D_11_COUNT"

				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校7.校舍及校地面積-以「校」統計";
		}
	}
}
