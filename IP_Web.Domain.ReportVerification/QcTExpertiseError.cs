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
    public class QcTExpertiseError : RepositoryBase<QCT_EXPERTISE_ERROR>, IQcTExpertiseError
    {
        public QcTExpertiseError()
            : this(new IPContextFactory())
        {

        }
        public QcTExpertiseError(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QCT_EXPERTISE_ERROR, object>> pkFieldExpression
        {
            get { return ent => ent.EXPERTISE_ERROR_KEY; }
        }

        public override Expression<Func<QCT_EXPERTISE_ERROR, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QCT_EXPERTISE_ERROR, bool>> SearchFilters(QCT_EXPERTISE_ERROR obj)
        {
            return x => x.EXPERTISE_ERROR_KEY == obj.EXPERTISE_ERROR_KEY;
        }

        public override Expression<Func<QCT_EXPERTISE_ERROR, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.EXPERTISE_ERROR_KEY == pk;
        }
    }

    public class QcTExpertiseErrorLog : RepositoryBase<QCT_EXPERTISE_ERROR_LOG>, IQcTExpertiseErrorLog
    {
        public QcTExpertiseErrorLog()
            : this(new IPContextFactory())
        {

        }
        public QcTExpertiseErrorLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QCT_EXPERTISE_ERROR_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.EXPERTISE_ERROR_KEY; }
        }

        public override Expression<Func<QCT_EXPERTISE_ERROR_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QCT_EXPERTISE_ERROR_LOG, bool>> SearchFilters(QCT_EXPERTISE_ERROR_LOG obj)
        {
            return x => x.EXPERTISE_ERROR_KEY == obj.EXPERTISE_ERROR_KEY;
        }

        public override Expression<Func<QCT_EXPERTISE_ERROR_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.EXPERTISE_ERROR_KEY == pk;
        }
    }
}
