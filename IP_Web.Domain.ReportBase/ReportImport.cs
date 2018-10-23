using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;

namespace IP_Web.Domain.ReportBase
{
    public class ReportImport : RepositoryBase<SBR_REPORT_IMPORT>, IReportImport
    {
        public ReportImport()
            : this(new IPContextFactory())
        {

        }
        public ReportImport(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBR_REPORT_IMPORT, object>> pkFieldExpression
        {
            get { return ent => ent.REPORT_IMPORT_KEY; }
        }

        public override Expression<Func<SBR_REPORT_IMPORT, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_REPORT_IMPORT, bool>> SearchFilters(SBR_REPORT_IMPORT obj)
        {
            return x => x.REPORT_IMPORT_KEY == obj.REPORT_IMPORT_KEY;
        }

        public override Expression<Func<SBR_REPORT_IMPORT, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_IMPORT_KEY == pk;
        }
    }

    public class ReportImportLog : RepositoryBase<SBR_REPORT_IMPORT_LOG>, IReportImportLog
    {
        public ReportImportLog()
            : this(new IPContextFactory())
        {

        }
        public ReportImportLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBR_REPORT_IMPORT_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.REPORT_IMPORT_KEY; }
        }

        public override Expression<Func<SBR_REPORT_IMPORT_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_REPORT_IMPORT_LOG, bool>> SearchFilters(SBR_REPORT_IMPORT_LOG obj)
        {
            return x => x.REPORT_IMPORT_KEY == obj.REPORT_IMPORT_KEY;
        }

        public override Expression<Func<SBR_REPORT_IMPORT_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_IMPORT_KEY == pk;
        }
    }
}
