using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using IP_Web.ReportBase.ExecuteResult;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Student.OpenData
{
    public class SirdJointDualDegreeCaseService : ServiceBase<SirdJointDualDegreeCaseViewModel, OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, SirdJointDualDegreeCase>, ISirdJointDualDegreeCaseService
    {
        public SirdJointDualDegreeCaseService()
            : this(new SirdJointDualDegreeCase())
        {

        }
        public SirdJointDualDegreeCaseService(SirdJointDualDegreeCase obj)
            : base(obj)
        { }

        public override IResult Validation(SirdJointDualDegreeCaseViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdJointDualDegreeCaseViewModel> ReadData(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdJointDualDegreeCaseViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdJointDualDegreeCaseViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdJointDualDegreeCaseViewModel()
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
        //                         AREA_ID = opendataStudent.AREA_ID,
        //                         AREA = opendataStudent.AREA,
        //                         COUNT = opendataStudent.COUNT.Value,                                                        
        //                         ACTIVE = opendataStudent.ACTIVE,
        //                         SORTING_CODE = opendataStudent.SORTING_CODE.Value,
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .ThenBy(x => x.ISCED_ID)
        //                     .ThenBy(x => x.SORTING_CODE)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdJointDualDegreeCaseViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdJointDualDegreeCaseViewModel> GetAll(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdJointDualDegreeCaseViewModel GetSingle(string pk)
        {
            SirdJointDualDegreeCaseViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  {" "
													, "統計說明"
													, "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													, "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
													, "三、設立別：係指【公立、私立】大學校院等分類。"
													, "四、學校類別：係指【一般大學、技專校院】等。"
													, "五、學校名稱：係指【學校校名】。"
													, "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
													, "七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													, "八、合作學校國家(地區)區域別：係指學校辦理國際及兩岸學術交流【合作學校國別(地區)區域別】，包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家，詳細國家之區域別，請參閱後附表。"
													, "九、雙聯合作案件數：係指統計期間內仍有合約效益之學校與國外及兩岸大學「建立跨國學位合作(雙聯學制) 」之外國學校數"
													, "十、資料來源：資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年3月及10月統計前一學期資料。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {
					ExportSheetFormName(IsAuthenticated),"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別"
					, "合作學校國家(地區)區域別", "雙聯合作案件數"
				   };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
						, "AREA", "COUNT"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "學9.學校雙聯合作案件數-以「系(所)」統計";
		}
	}
}
