using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Teacher.OpenData
{
    public class SirdUniversityUnqualifiedAcadDirectorService : ServiceBase<SirdUniversityUnqualifiedAcadDirectorViewModel, OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW, SirdUniversityUnqualifiedAcadDirector>, ISirdUniversityUnqualifiedAcadDirectorService
	{
        public SirdUniversityUnqualifiedAcadDirectorService()
            : this(new SirdUniversityUnqualifiedAcadDirector())
        {

        }
        public SirdUniversityUnqualifiedAcadDirectorService(SirdUniversityUnqualifiedAcadDirector obj)
            : base(obj)
        { }

        public override IResult Validation(SirdUniversityUnqualifiedAcadDirectorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdUniversityUnqualifiedAcadDirectorViewModel> ReadData(Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdUniversityUnqualifiedAcadDirectorViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdUniversityUnqualifiedAcadDirectorViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdUniversityUnqualifiedAcadDirectorViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                                 
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,                                 
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         D_5_COUNT=opendataStudent.D_5_COUNT,
        //                         D_6_COUNT=opendataStudent.D_6_COUNT,                                 
                                
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID).AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdUniversityUnqualifiedAcadDirectorViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdUniversityUnqualifiedAcadDirectorViewModel> GetAll(Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdUniversityUnqualifiedAcadDirectorViewModel GetSingle(string pk)
        {
			SirdUniversityUnqualifiedAcadDirectorViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  
						{
							 " "
													  , "統計說明"
													  , "一、學年度：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  ,"五、身分類別：係指該名主管之身分為【學術(學院)主管、學術(系所)主管、學術(學位學程)主管、學術(特殊專班)主管、學術(境外專班)主管】等類別。"
													  ,"六、學術主管不符合聘任資格之單位名稱：係指學校該學院、系(所、學位學程)主管不符合聘任資格之單位名稱，亦即不符合大學法第13條規定職級之單位名稱。"
													  ,"七、資料來源：資料由【教育部高教司大學校院校務資料庫】之「教1.專兼任教師明細表」、「職2. 校長、一級行政主管及學術主管明細資料表」【教育部技職司技專校院校務資料庫】之「表1-1.教師基本資料表」、「校長、一級行政主管、學術主管及各類中心主管明細資料表」提供，以每年10月15日為統計基準日。"

						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
					,"身分類別","學術主管不符合聘任資格之單位名稱"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
										  ,"D_5_COUNT","D_6_COUNT"
									   };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "教13. 學校學術主管不符合聘任資格統計表-以「校」統計";
		}
	}
}
