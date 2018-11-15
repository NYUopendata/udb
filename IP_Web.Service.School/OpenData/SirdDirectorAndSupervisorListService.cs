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
    public class SirdDirectorAndSupervisorListService : ServiceBase<SirdDirectorAndSupervisorListViewModel, OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW, SirdDirectorAndSupervisorList>, ISirdDirectorAndSupervisorListService
	{
        public SirdDirectorAndSupervisorListService()
            : this(new SirdDirectorAndSupervisorList())
        {

        }
        public SirdDirectorAndSupervisorListService(SirdDirectorAndSupervisorList obj)
            : base(obj)
        { }

        public override IResult Validation(SirdDirectorAndSupervisorListViewModel entity)
        {
			Result result = new Result
			{
				Success = true
			};
			return result;
        }

        //private List<SirdDirectorAndSupervisorListViewModel> ReadData(Expression<Func<OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdDirectorAndSupervisorListViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdDirectorAndSupervisorListReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdDirectorAndSupervisorListViewModel()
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
								// D_7_COUNT = opendataStudent.D_7_COUNT,
								// D_8_COUNT = opendataStudent.D_8_COUNT,
								// D_9_COUNT = opendataStudent.D_9_COUNT,
								// D_10_COUNT = opendataStudent.D_10_COUNT,
								// D_11_COUNT = opendataStudent.D_11_COUNT,

								// ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                     .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdDirectorAndSupervisorListViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdDirectorAndSupervisorListViewModel> GetAll(Expression<Func<OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdDirectorAndSupervisorListViewModel GetSingle(string pk)
        {
			SirdDirectorAndSupervisorListViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  { " "
													  , "統計說明"
													  , "一、學年度：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  ,"五、學校財團法人名稱：係指學校所屬之【財團法人名稱】，即為各法人捐助章程所訂名稱。"
													  ,"六、類別：係指學校【董事、監察人、公益監察人】等類別。"
													  ,"七、性別：係指學校董事、監察人、公益監察人之【男、女】別。"
													  ,"八、姓名：係指學校之【董事、監察人、公益監察人】之【姓名】。"
													  ,"九、屆次：係指學校之【董事】之屆次。"
													  ,"十、任期起迄年月日：係指上述身分之【任期起迄年月日】。"
													  ,"十一、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校25.私立學校董事、監察人名單及其任期資訊統計」、【教育部技職司技專校院校務資料庫】之「表10-2.學校董事會暨財團法人現況明細表」提供，以每年10月15日為統計基準日。"
													  ,"十二、備註：本表不包括一貫道崇德學院資訊。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,"學校財團法人名稱"
						,"類別"
						,"性別"
						,"姓名"
						,"屆次"
						,"任期起年月日"
						,"任期迄年月日"
						};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						, "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
						, "D_10_COUNT", "D_11_COUNT"

				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校13.私立學校董事、監察人名單及其任期資訊-以「校」統計";
		}
	}
}
