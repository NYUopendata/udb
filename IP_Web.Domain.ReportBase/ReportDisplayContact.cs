using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportBase
{

    public class ReportDisplayContact : RepositoryBase<SBR_REPORT_DISPLAY_CONTACT>, IReportDisplayContact
    {
        protected override Expression<Func<SBR_REPORT_DISPLAY_CONTACT, object>> pkFieldExpression
        {
            get { return ent => ent.DISPLAY_CONTACT_KEY; }
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_CONTACT, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_CONTACT, bool>> SearchFilters(SBR_REPORT_DISPLAY_CONTACT obj)
        {
            return x => x.DISPLAY_CONTACT_KEY == obj.DISPLAY_CONTACT_KEY;
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_CONTACT, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DISPLAY_CONTACT_KEY == pk;
        }
    }

    public class ReportDisplayContactLog : RepositoryBase<SBR_REPORT_DISPLAY_CONTACT_LOG>, IReportDisplayContactLog
    {
        protected override Expression<Func<SBR_REPORT_DISPLAY_CONTACT_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.DISPLAY_CONTACT_KEY; }
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_CONTACT_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_CONTACT_LOG, bool>> SearchFilters(SBR_REPORT_DISPLAY_CONTACT_LOG obj)
        {
            return x => x.DISPLAY_CONTACT_KEY == obj.DISPLAY_CONTACT_KEY;
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_CONTACT_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DISPLAY_CONTACT_KEY == pk;
        }
    }
}
