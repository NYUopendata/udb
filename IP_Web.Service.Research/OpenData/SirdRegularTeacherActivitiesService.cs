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
    public class SirdRegularTeacherActivitiesService : ServiceBase<SirdRegularTeacherActivitiesViewModel, OPENDATA_R_SIRD_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW, SirdRegularTeacherActivities>, ISirdRegularTeacherActivitiesService
	{
        public SirdRegularTeacherActivitiesService()
            : this(new SirdRegularTeacherActivities())
        {

        }
        public SirdRegularTeacherActivitiesService(SirdRegularTeacherActivities obj)
            : base(obj)
        { }

        public override IResult Validation(SirdRegularTeacherActivitiesViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdRegularTeacherActivitiesViewModel> ReadData(Expression<Func<OPENDATA_R_SIRD_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdRegularTeacherActivitiesViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdRegularTeacherActivitiesReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_R_SIRD_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdRegularTeacherActivitiesViewModel()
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
        //                         D_5_COUNT = opendataStudent.D_5_COUNT,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT,
        //                         D_9_COUNT = opendataStudent.D_9_COUNT,
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                      .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdRegularTeacherActivitiesViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdRegularTeacherActivitiesViewModel> GetAll(Expression<Func<OPENDATA_R_SIRD_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdRegularTeacherActivitiesViewModel GetSingle(string pk)
        {
			SirdRegularTeacherActivitiesViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  { " "
													  , "統計說明"
													  , "一、年度[歷史資料]：係指【年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  ,"五、系所名稱：係指【學校系、所、學位學程】之名稱。"
													  ,"六、展演活動名稱：係指展演活動名稱。"
													  ,"七、展演主辦單位：係指活動之主辦單位全銜。"
													  ,"八、展演活動辦理國別/地區：係指該展演活動之舉行地區之國家(地區)區域別，包括【中華民國；東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家，詳細國家之區域別，請參閱後附表。"
													  ,"九、展演活動起迄日期：係指該展演活動之開始及結束日期，例如：YYYY/MM/DD。"
													  ,"十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「研19.專任教師展演活動資料表明細表」、【教育部技職司技專校院校務資料庫】之「研19.專任教師展演活動資料表明細表」提供，並以每年3月統計前一年度資料為主。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱"
					, "展演活動名稱", "展演主辦單位","展演活動辦理國家(地區)區域別"
					, "展演活動起迄日-開始日期", "展演活動起迄日-結束日期" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "ISCED_ID", "ISCED_NAME"
						, "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "研9-1.專任教師展演活動-以「系(所)」統計";
		}
	}
}
