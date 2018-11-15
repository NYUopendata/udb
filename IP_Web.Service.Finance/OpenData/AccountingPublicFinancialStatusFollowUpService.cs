using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Finance.OpenData.Interface;
using IP_Web.Service.Finance.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Finance.OpenData
{
    public class AccountingPublicFinancialStatusFollowUpService : ServiceBase<AccountingPublicFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, AccountingPublicFinancialStatusFollowUp>, IAccountingPublicFinancialStatusFollowUpService
    {
        public AccountingPublicFinancialStatusFollowUpService()
            : this(new AccountingPublicFinancialStatusFollowUp())
        {

        }
        public AccountingPublicFinancialStatusFollowUpService(AccountingPublicFinancialStatusFollowUp obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingPublicFinancialStatusFollowUpViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<AccountingPublicFinancialStatusFollowUpViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<AccountingPublicFinancialStatusFollowUpViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingPublicFinancialStatusFollowUpViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new AccountingPublicFinancialStatusFollowUpViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                               
        //                         UNIVERSITY_KEY= opendataStudent.UNIVERSITY_KEY,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         AUDIT_RANGE = opendataStudent.AUDIT_RANGE,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT==0?" " : opendataStudent.D_5_COUNT.Value.ToString(),
        //                         D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
        //                         D_9_COUNT = opendataStudent.D_9_COUNT.Value,
        //                         D_10_COUNT = opendataStudent.D_10_COUNT.Value,
        //                         D_11_COUNT = opendataStudent.D_11_COUNT,
        //                         D_12_COUNT = opendataStudent.D_12_COUNT,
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

        //public override List<AccountingPublicFinancialStatusFollowUpViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<AccountingPublicFinancialStatusFollowUpViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override AccountingPublicFinancialStatusFollowUpViewModel GetSingle(string pk)
        {
            AccountingPublicFinancialStatusFollowUpViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =   {" "
													, "統計說明"
													, "一、查核年度：係指【查核年度】為篩選條件。"
													, "二、設立別：係指【國立】大學校院等分類。"
													, "三、學校類別：係指【一般大學、技專校院】等。"
													, "四、學校名稱：係指【學校校名】。"
													, "五、受查範圍(年度)：抽查國立大學校院年度預算執行情形與接受本部補助及委辦計畫經費運用情形，學校之財務狀況資料年度，係於每年1月1日開始，至12月31日終了，並以年度開始日之中華民國紀元年次為其會計年度名稱。"
													, "六、未發現重大異常情形：本部對該校財務狀況抽查未發現重大異常，且未違反相關規定。"
													, "七、須持續追蹤改善："
													,"1. 建議改進事項：違反相關規定或流程，該校須辦理改善。"
													,"2. 更正事項：違反相關規定或流程，該校須進行事項之更正。"
													,"3. 收回事項：違反相關規定或流程，該校須辦理款項之收回。"
													,"4. 其他事項：違反相關規定或流程，該校須辦理非以上各項之情事。"
													, "八、備註："
													,"1. 本部持續追蹤改善結果說明：本部預計每半年定期更新後續追蹤改善結果。"
													,"2. 本表不包括臺北市立大學資訊。"
													, "九、資料來源：資料由【教育部會計處】提供，以會計處每年抽查之資料為基礎公告。"

						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated), "查核年度","設立別","學校類別" , "學校統計處代碼","學校名稱"
						, "受查範圍(年度)" , "未發現重大異常情形"
						, "建議改進事項(件)", "更正事項(件)","收回事項(件)"
						,"查明事項(件)","其他事項(件)"
						 ,"本部持續追蹤改善結果說明"
						,"備註"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AUDIT_RANGE", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
						, "D_10_COUNT", "D_11_COUNT", "D_12_COUNT"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "財1-6.查核國立各校財務狀況結果及追蹤辦理情形-以「校」統計";
		}
	}
}
