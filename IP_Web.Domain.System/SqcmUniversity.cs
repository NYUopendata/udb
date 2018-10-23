using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System
{
    public class SqcmUniversity : RepositoryBase<SQCM_UNIVERSITY>, ISqcmUniversity
    {
        public SqcmUniversity()
            : this(new IPContextFactory())
        {
        }

        public SqcmUniversity(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SQCM_UNIVERSITY, object>> pkFieldExpression
        {
            get { return ent => ent.QC_ENTITY_KEY; }
        }

        public override Expression<Func<SQCM_UNIVERSITY, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SQCM_UNIVERSITY, bool>> SearchFilters(SQCM_UNIVERSITY obj)
        {
            return x => x.QC_ENTITY_KEY == obj.QC_ENTITY_KEY;
        }

        public override Expression<Func<SQCM_UNIVERSITY, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.QC_ENTITY_KEY == pk;
        }
    }
    public class SqcmUniversityLog : RepositoryBase<SQCM_UNIVERSITY_LOG>, ISqcmUniversityLog
    {
        public SqcmUniversityLog()
            : this(new IPContextFactory())
        {
        }

        public SqcmUniversityLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SQCM_UNIVERSITY_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.QC_ENTITY_KEY; }
        }

        public override Expression<Func<SQCM_UNIVERSITY_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SQCM_UNIVERSITY_LOG, bool>> SearchFilters(SQCM_UNIVERSITY_LOG obj)
        {
            return x => x.QC_ENTITY_KEY == obj.QC_ENTITY_KEY;
        }

        public override Expression<Func<SQCM_UNIVERSITY_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.QC_ENTITY_KEY == pk;
        }
    }
}
