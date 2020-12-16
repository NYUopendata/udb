using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportVerification.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportVerification
{
    public class QaOpenDataCurrentStatus : RepositoryBase<QA_OPENDATA_STAT_FORM_CURRENT_STATUS>, IQaOpenDataCurrentStatus
    {
        public QaOpenDataCurrentStatus()
          : this(new IPContextFactory())
        {
        }

        public QaOpenDataCurrentStatus(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, object>> pkFieldExpression
        {
            get { return ent => ent.STAT_UNIVERSITY_ID; }
        }

        public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> GetFilters()
        {
            return null;
        }

        public int GetQaStatFormCurrentStatusYear()
        {
            return GetAll().Select(x => x.YEAR).Distinct().FirstOrDefault().Value;
        }

        public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> SearchFilters(QA_OPENDATA_STAT_FORM_CURRENT_STATUS obj)
        {
            return x => x.STAT_UNIVERSITY_ID == obj.STAT_UNIVERSITY_ID;
        }

        public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.STAT_UNIVERSITY_ID == pk;
        }
    }
}