using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace IP_Web.Domain.ReportBase
{

    public enum ExportColumnType
    {
        Header,Column
    }

    public class ReportDisplayForm : RepositoryBase<SBR_REPORT_DISPLAY_FORM>, IReportDisplayForm
    {
        protected override Expression<Func<SBR_REPORT_DISPLAY_FORM, object>> pkFieldExpression
        {
            get { return ent => ent.REPORT_DISPLAY_FORM_KEY; }
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_FORM, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        /// <summary>
        /// 取得表冊是否含有下一代欄位設定
        /// </summary>
        /// <param name="reportId">表冊識別名稱</param>
        /// <returns></returns>
        public bool ColumnSettingHasNextVersion(string reportId)
        {
            if (string.IsNullOrEmpty(reportId))
                throw new ArgumentNullException(nameof(reportId));
            return ObjectSet.Any(x => x.REPORT_ID.Equals(reportId) & x.STATUS == "NEXT");
        }

        /// <summary>
        /// 取得excel匯出時，所需要的標題列與資料欄位
        /// </summary>
        /// <param name="reportId">表冊識別名稱</param>
        /// <param name="IsAuthenticated">是否登入</param>
        /// <param name="sheetColumn">識別取出值是標題，或是資料欄位</param>
        /// <param name="formName">預設值為null，當取出值為標題列時，需填寫表冊名稱</param>
        /// <returns>以陣列形式按照排列順序輸出標題或欄位</returns>
        public string[] GetExportSheetColumn(string reportId, bool IsAuthenticated, ExportColumnType sheetColumn, string formName=null)
        {
            string status = IsAuthenticated & ColumnSettingHasNextVersion(reportId) ? "NEXT" : "NOW";          
            List<string> value = new List<string>();
            var data = ObjectSet
                        .Where(x => x.ACTIVE == "Y" && x.REPORT_ID == reportId && x.STATUS == status)
                        .OrderBy(x => x.SHEET_SEQ).Select(x=>new { x.SHEET_COLUMN,x.SHEET_HEADER}).ToList();
            switch (sheetColumn)
            {
                case ExportColumnType.Header:
                    value.AddRange(data.Select(x => x.SHEET_HEADER).ToArray());
                    break;
                case ExportColumnType.Column:
                    value.AddRange(data.Select(x => x.SHEET_COLUMN).ToArray());
                    break;
            }
            if(!string.IsNullOrEmpty(formName)&& sheetColumn== ExportColumnType.Header)
                value.Insert(0,formName);
            return value.ToArray();
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_FORM, bool>> SearchFilters(SBR_REPORT_DISPLAY_FORM obj)
        {
            return x => x.REPORT_DISPLAY_FORM_KEY == obj.REPORT_DISPLAY_FORM_KEY;
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_FORM, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_DISPLAY_FORM_KEY.ToString() == pk;
        }

    }
}
