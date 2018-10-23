using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportVerification.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace IP_Web.Domain.ReportVerification
{
    public class ReportImportError : RepositoryBase<SBR_IMPORT_ERROR>, IReportImportError
    {
        public ReportImportError()
            : this(new IPContextFactory())
        {

        }
        public ReportImportError(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBR_IMPORT_ERROR, object>> pkFieldExpression
        {
            get { return ent => ent.IMPORT_ERROR_KEY; }
        }

        public override Expression<Func<SBR_IMPORT_ERROR, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_IMPORT_ERROR, bool>> SearchFilters(SBR_IMPORT_ERROR obj)
        {
            return x => x.IMPORT_ERROR_KEY == obj.IMPORT_ERROR_KEY;
        }

        public override Expression<Func<SBR_IMPORT_ERROR, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.IMPORT_ERROR_KEY == pk;
        }
    }

    public class ReportImportErrorLog : RepositoryBase<SBR_IMPORT_ERROR_LOG>, IReportImportErrorLog
    {
        public ReportImportErrorLog()
            : this(new IPContextFactory())
        {

        }
        public ReportImportErrorLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBR_IMPORT_ERROR_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.IMPORT_ERROR_KEY; }
        }

        public override Expression<Func<SBR_IMPORT_ERROR_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_IMPORT_ERROR_LOG, bool>> SearchFilters(SBR_IMPORT_ERROR_LOG obj)
        {
            return x => x.IMPORT_ERROR_KEY == obj.IMPORT_ERROR_KEY;
        }

        public override Expression<Func<SBR_IMPORT_ERROR_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.IMPORT_ERROR_KEY == pk;
        }
    }
}
