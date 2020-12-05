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

        public string[] GetExportSheetColumn(string reportId, bool IsAuthenticated, ExportColumnType sheetColumn, string formName=null)
        {
            bool HasNextVersion = ObjectSet.Any(x => x.STATUS == "NEXT");
            string status = IsAuthenticated & HasNextVersion ? "NEXT" : "NOW";          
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
            if(!string.IsNullOrEmpty(formName))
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

        public string[] GetExportSheetHeader(string reportId, bool IsAuthenticated)
        {
            throw new NotImplementedException();
        }
    }
}
