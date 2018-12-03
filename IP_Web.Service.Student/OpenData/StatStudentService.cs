using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Extension.Pagination;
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
using IP_Web.Service.Student.OpenData.PageParameter;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Student.OpenData.ToruCard;
using Newtonsoft.Json;

namespace IP_Web.Service.Student.OpenData
{
    public class StatStudentService : FilterService<StatStudentViewModel, OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW, StatStudent>, IStatStudentService
    {
        public StatStudentService()
            : this(new StatStudent())
        {
        }

        public StatStudentService(StatStudent obj)
            : base(obj)
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "六、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "七、在學學生數："
                                                      ,"1.係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來台就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
                                                      ,"2.不包括「附設進修專校及附設進修學院」之在學學生數，若欲查詢請連結下列網址。"
                                                      ,"網址：http://stats.moe.gov.tw/files/ebook/higher/106/106_highera-temp.xls"
                                                      , "八、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "在學學生數小計"
                    , "在學學生數男", "在學學生數女" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
			return "學1-1.正式學籍在學學生人數-以「系(所)」統計";
        }

		private StudentParameterRequest parameters;
		public override IEnumerable<StatStudentViewModel> FilterExecuting(string Parameter)
        {
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<StudentParameterRequest>(Parameter);
                if (!string.IsNullOrEmpty(parameters.AuditStatus) && parameters.AuditStatus.Equals("Y"))
                    AddCondition(x=>x.ACTIVE.Equals("N"));
                else
                    AddCondition(x => x.ACTIVE.Equals("Y"));
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));

				if (parameters.UniversityId != null && parameters.UniversityId.Length > 0)
					AddCondition(x => x.UNIVERSITY_ID.Equals(parameters.UniversityId));


				base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            else
                base.AddCondition(x => x.ACTIVE.Equals("Y"));

            return FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatStudentViewModel> FilterCard = FilterExecuting(Parameter);

			//StudentParameterRequest parameters = ParameterTranslate.Deserialize<StudentParameterRequest>(Parameter);

			StatStudentCardModel card;

			//string[] UniversityArrary = new string[] { "0026", "0034" };


			if (parameters.UniversityId.Equals("0026"))
			{
			
					card = (from filterdata in FilterCard
							where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR)) 
							&& filterdata.UNIVERSITY_ID.Equals(parameters.UniversityId)
							group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_ID, } into TourCard
											 select new StatStudentCardModel()
											 {
												 Year = TourCard.Key.YEAR,
												 Total = TourCard.Sum(x => x.D_6_COUNT),
												 Definition = "",
											 }).SingleOrDefault();
				
				return card;
			}
			else
			{
				card = (from filterdata in FilterCard
						where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR))
						group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
						select new StatStudentCardModel()
						{
							Year = TourCard.Key.YEAR,
							Total = TourCard.Sum(x => x.D_6_COUNT),
							Definition = "",
						}).SingleOrDefault();
				return card;
			}

          
        }
    }
}
