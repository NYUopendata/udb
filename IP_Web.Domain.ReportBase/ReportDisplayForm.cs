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
