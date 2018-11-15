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
using Newtonsoft.Json;
using IP_Web.ReportBase.MemoryCache;

namespace IP_Web.Service.Student.OpenData
{
    public class SirdStudySituationMinorService : ServiceBase<SirdStudySituationMinorViewModel, OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW, SirdStudySituationMinor>, ISirdStudySituationMinorService
    {
        public SirdStudySituationMinorService()
            : this(new SirdStudySituationMinor())
        {
        }

        public SirdStudySituationMinorService(SirdStudySituationMinor obj)
            : base(obj)
        { }

        public override IResult Validation(SirdStudySituationMinorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdStudySituationMinorViewModel> ReadData(Expression<Func<OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdStudySituationMinorViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdStudySituationMinorStatisticsReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y")
        //                     select new SirdStudySituationMinorViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         SEMESTER = opendataStudent.SEMESTER,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         ISCED_ID = opendataStudent.ISCED_ID,
        //                         HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         ISCED_NAME = opendataStudent.ISCED_NAME,
        //                         HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
        //                         ACTIVE = opendataStudent.ACTIVE,
        //                         SORTING_CODE = opendataStudent.SORTING_CODE.Value,
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .ThenBy(x => x.SEMESTER)
        //                     .ThenBy(x => x.ISCED_ID)
        //                     .ThenBy(x => x.SORTING_CODE).AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdStudySituationMinorViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdStudySituationMinorViewModel> GetAll(Expression<Func<OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdStudySituationMinorViewModel GetSingle(string pk)
        {
            SirdStudySituationMinorViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

        public int GetTourCardTotal(string UniversityKey, string IscedId, string EduSystemId)
        {
            IEnumerable<SirdStudySituationMinorViewModel> FilterCard = GetAll();
            if (UniversityKey != null && UniversityKey.Length > 0)
                FilterCard = FilterCard.Where(x => x.UNIVERSITY_KEY.Equals(UniversityKey));
            if (IscedId != null && IscedId.Length > 0 && IscedId != "N")
                FilterCard = FilterCard.Where(x => x.ISCED_ID.StartsWith(IscedId));
            if (EduSystemId != null && EduSystemId.Length > 0 && EduSystemId != "N")
                FilterCard = FilterCard.Where(x => EduSystemId.Contains(x.HEIP_SYSTEM_ID));
            var card = (from filterdata in FilterCard.Where(x => x.SEMESTER.Equals(2))
                        group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, }
                        into TourCard
                        select new
                        {
                            Total = TourCard.Sum(x => x.D_6_COUNT),
                        }).SingleOrDefault();
            return card.Total;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items ={" "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
													  , "三、設立別：係指【公立、私立】大學校院等分類。"
													  , "四、學校類別：係指【一般大學、技專校院】等。"
													  , "五、學校名稱：係指【學校校名】。"
													  , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
													  , "七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  , "八、修讀輔系人次：係指學生經行政單位或系所登記確認為具修讀輔系之【男、女】身份者，包括在學學生以前申請通過者(未達修業期滿)及新申請通過者之人次，但不包括中途放棄及已取得資格者。"
													  , "九、資料來源：資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年3月及10月統計前一學期資料。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated)
						,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別"
						, "修讀輔系人次小計", "修讀輔系人次男", "修讀輔系人次女" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
						, "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "學7.修讀輔系人次-以「系(所)」統計";
		}
	}
}