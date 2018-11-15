using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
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

namespace IP_Web.Service.Student.OpenData
{
    public class SirdJointDualDegreeStudentService : ServiceBase<SirdJointDualDegreeStudentViewModel, OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW, SirdJointDualDegreeStudent>, ISirdJointDualDegreeStudentService
    {
        public SirdJointDualDegreeStudentService()
            : this(new SirdJointDualDegreeStudent())
        {

        }
        public SirdJointDualDegreeStudentService(SirdJointDualDegreeStudent obj)
            : base(obj)
        { }

        public override IResult Validation(SirdJointDualDegreeStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdJointDualDegreeStudentViewModel> ReadData(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdJointDualDegreeStudentViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdJointDualDegreeCaseViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdJointDualDegreeStudentViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         SEMESTER = opendataStudent.SEMESTER,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         ISCED_ID = opendataStudent.ISCED_ID,
        //                         HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
        //                         // AREA_ID = opendataStudent.AREA_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,                                
        //                         ISCED_NAME = opendataStudent.ISCED_NAME,
        //                         HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,  
        //                         SubTotal=opendataStudent.S1_COUNT,                         
        //                         AREA_ID = opendataStudent.AREA_ID,
        //                         AREA=opendataStudent.AREA,
        //                         L_SubTotal=opendataStudent.L_SubTotal.Value,
        //                         L_Male=opendataStudent.L_Male.Value,
        //                         L_Female=opendataStudent.L_Female.Value,
        //                         F_SubTotal=opendataStudent.F_SubTotal.Value,
        //                         F_Male=opendataStudent.F_Male.Value,
        //                         F_Female=opendataStudent.F_Female.Value,                                                       
        //                         ACTIVE = opendataStudent.ACTIVE,
        //                        // SORTING_CODE = opendataStudent.SORTING_CODE.Value,
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .ThenBy(x => x.ISCED_ID)
        //                     //.ThenBy(x => x.SORTING_CODE)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdJointDualDegreeStudentViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdJointDualDegreeStudentViewModel> GetAll(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdJointDualDegreeStudentViewModel GetSingle(string pk)
        {
            SirdJointDualDegreeStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
													, "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
													, "七、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													, "八、合作學校國家(地區)區域別："
													,"1.	雙聯學制：係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第6條修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。"
													,"2.	合作學校國家(地區)區域別：係指學校與國外大學建立學術合作關係簽訂合作合約辦理雙聯學制之【合作學校國家(地區)區域別】，包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家，詳細國家之區域別，請參閱後附表。"
													, "九、修讀雙聯學制之本國學生、外國學生人數：係指修讀雙聯學制之【本國學生、外國學生】之【男、女】人數。"
													//, "十、在學學生數(日間)(107.12新增)："
													//,"1.	係指學校當學年度(3月15日、10月15日)具備正式學籍之各日間學制在學學生總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
													//,"2.  配合教育部統計處「學科標準分類」第5次修正作業，本欄數據修正為107.12新增公布。"
													,"十、資料來源：資料由【教育部統計處】(107.12新增)、【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年3月及10月統計前一學期資料。"

						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {
					ExportSheetFormName(IsAuthenticated),"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別(日間)"
                    //,"在學學生數"
					, "合作學校國家(地區)區域別"
					, "修讀雙聯學制學生人數本國學生小計","修讀雙聯學制學生人數本國學生男","修讀雙聯學制學生人數本國學生女"
					, "修讀雙聯學制學生人數外國學生小計","修讀雙聯學制學生人數外國學生男","修讀雙聯學制學生人數外國學生女"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
                        //,"SubTotal"
						, "AREA"
						, "L_SubTotal","L_Male","L_Female"
						,"F_SubTotal","F_Male","F_Female"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "學10.日間學制修讀雙聯學制學生數-以「系(所)」統計";
		}
	}
}
