using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Teacher.OpenData.Interface;
using System;
using System.Linq.Expressions;

namespace IP_Web.Domain.Teacher.OpenData
{
    public class SirdEmplotmentCounselor_New : RepositoryBase<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW>, ISirdEmplotmentCounselor_New
    {
        public SirdEmplotmentCounselor_New()
            : this(new HeipContextFactory())
        {
        }

        public SirdEmplotmentCounselor_New(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, bool>> SearchFilters(OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }
    }
}