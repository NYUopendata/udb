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
    public class SirdSchoolFeesChargesStandardsService : ServiceBase<SirdSchoolFeesChargesStandardsViewModel, OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, SirdSchoolFeesChargesStandards>, ISirdSchoolFeesChargesStandardsService
	{
        public SirdSchoolFeesChargesStandardsService()
            : this(new SirdSchoolFeesChargesStandards())
        {

        }
        public SirdSchoolFeesChargesStandardsService(SirdSchoolFeesChargesStandards obj)
            : base(obj)
        { }

        public override IResult Validation(SirdSchoolFeesChargesStandardsViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdSchoolFeesChargesStandardsViewModel> ReadData(Expression<Func<OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdSchoolFeesChargesStandardsViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdSchoolFeesChargesStandardsReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdSchoolFeesChargesStandardsViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
								// ISCED_ID=opendataStudent.ISCED_ID,
								// ISCED_NAME=opendataStudent.ISCED_NAME,
								// HEIP_SYSTEM_ID=opendataStudent.HEIP_SYSTEM_ID,
								// HEIP_SYSTEM_NAME=opendataStudent.HEIP_SYSTEM_NAME,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT,
                               
                                 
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

        //public override List<SirdSchoolFeesChargesStandardsViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdSchoolFeesChargesStandardsViewModel> GetAll(Expression<Func<OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdSchoolFeesChargesStandardsViewModel GetSingle(string pk)
        {
			SirdSchoolFeesChargesStandardsViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items = { " "
													  , "統計說明"
													  , "一、學年度：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  ,"五、系所名稱：係指【學校系、所、學位學程之名稱】。"
													  ,"六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  ,"七、學費收費基準：學費收費基準。"
													  ,"八、雜費收費基準：雜費收費基準。"
													  ,"九、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校24.日間學制班以下學費、雜費收費基準-以「系(所)」統計」、【教育部技職司技專校院校務資料庫】之「表13-8.學校學制資料表」提供，以每年10月15日為統計基準日。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,"系所名稱"
						,"學制班別(日間)"
						,"學費收費基準"
						,"雜費收費基準"
						};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_NAME","HEIP_SYSTEM_NAME"
						, "D_5_COUNT", "D_6_COUNT"
						//, "D_9_COUNT"
                        //, "D_10_COUNT"

                };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校1-1.日間學制班以下學費、雜費收費基準-以「系(所)」統計";
		}
	}
}
