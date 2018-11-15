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
    public class SirdGraduateEarnService : ServiceBase<SirdGraduateEarnViewModel, OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW, SirdGraduateEarn>, ISirdGraduateEarnService
    {
        public SirdGraduateEarnService()
            : this(new SirdGraduateEarn())
        {

        }
        public SirdGraduateEarnService(SirdGraduateEarn obj)
            : base(obj)
        { }

        public override IResult Validation(SirdGraduateEarnViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdGraduateEarnViewModel> ReadData(Expression<Func<OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdGraduateEarnViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdGraduateEarnReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdGraduateEarnViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR.Value,                                 
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         ISCED_ID = opendataStudent.ISCED_ID,
        //                         ISCED_NAME = opendataStudent.ISCED_NAME,
        //                         SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
        //                         SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT.Value,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
        //                         D_9_COUNT = opendataStudent.D_9_COUNT.Value,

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

        //public override List<SirdGraduateEarnViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdGraduateEarnViewModel> GetAll(Expression<Func<OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdGraduateEarnViewModel GetSingle(string pk)
        {
            SirdGraduateEarnViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
													, "五、系所名稱：係指【學校系、所、學位學程之名稱】。"
													, "六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													,"七、畢業專業學分數：係指系所規劃新生於入學時，應修習畢業之【專業必修；專業選修】學分數，惟不包括「畢業通識/共同學分數」及「實習學分」及「畢業實習學分數」等。"
													,"八、畢業通識/共同學分數："
													,"1.係指系所規劃新生於入學時，應修【畢業通識/共同(包括軍訓、體育、勞作教育等)】之必、選修學分數。"
													,"2.若學校系所未將「通識/共同學分數」之選修科目列為畢業條件者，則以0列計。"
													,"九、畢業實習學分數 ：係指系所規劃新生於入學時，應修【畢業實習學分數】，包括校內、校外之必修學分。"
													,"十、畢業其他畢業學分數 ：  係指包括「自由選修」等其他無法歸類之畢業學分數。"
													,"十一、畢業總學分數：  係指系所規劃新生於入學時之畢業總學分數。"
													,"十二、備註：  本表不呈現已停招之系所資訊。"
													,"十三、資料來源 ：   資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供。"

						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼","系所名稱","學制班別(日間)"
						,"畢業專業學分數","畢業通識/共同學分數","畢業實習學分數","畢業其他畢業學分數","畢業總學分數"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID","ISCED_NAME","SYSTEM_NAME"
						, "D_5_COUNT", "D_6_COUNT","D_7_COUNT","D_8_COUNT","D_9_COUNT"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校3.日間學士班以下畢業學分結構-以「系(所)」統計";
		}
	}
}
