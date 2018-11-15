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
    public class SirdJointDualTransnationalDegreeService : ServiceBase<SirdJointDualTransnationalDegreeViewModel, OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW, SirdJointDualTransnationalDegree>, ISirdJointDualTransnationalDegreeService
    {
        public SirdJointDualTransnationalDegreeService()
            : this(new SirdJointDualTransnationalDegree())
        {

        }
        public SirdJointDualTransnationalDegreeService(SirdJointDualTransnationalDegree obj)
            : base(obj)
        { }

        public override IResult Validation(SirdJointDualTransnationalDegreeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdJointDualTransnationalDegreeViewModel> ReadData(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdJointDualTransnationalDegreeViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdJointDualDegreeCaseViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdJointDualTransnationalDegreeViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,                                
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,                              
        //                         AREA_ID = opendataStudent.AREA_ID,
        //                         AREA=opendataStudent.AREA,
        //                         COOPERATION_SCHOOL = opendataStudent.COOPERATION_SCHOOL.Value,                                                                                      
        //                         ACTIVE = opendataStudent.ACTIVE,
        //                         //SORTING_CODE = opendataStudent.SORTING_CODE.Value,
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)                            
        //                    // .ThenBy(x => x.SORTING_CODE)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdJointDualTransnationalDegreeViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdJointDualTransnationalDegreeViewModel> GetAll(Expression<Func<OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdJointDualTransnationalDegreeViewModel GetSingle(string pk)
        {
            SirdJointDualTransnationalDegreeViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[]  arStats_Items =  {" "
													, "統計說明"
													, "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													, "二、設立別：係指【公立、私立】大學校院等分類。"
													, "三、學校類別：係指【一般大學、技專校院】等。"
													, "四、學校名稱：係指【學校校名】。"
													, "五、合作學校國家(地區)區域別：係指學校辦理國際及兩岸學術交流之【合作學校國家(地區)區域別】，包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】等。詳細國家之區域別，請參閱後附表。"
													, "六、建立跨國學位合作(雙聯學制)學校數：係指統計期間內仍有合約效益之學校與國外及兩岸大學「建立跨國學位合作(雙聯學制) 」之外國學校數。"
													, "七、資料來源：資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年10月統計前一學年度資料。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {
					ExportSheetFormName(IsAuthenticated)
					,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
					, "合作學校國家(地區)區域別", "建立跨國(境)學位合作(雙聯學制)學校數"
				   };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						, "AREA", "COOPERATION_SCHOOL"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "學11.學校建立跨國學位合作（雙聯學制）之校數-以「校」統計";
		}
	}
}
