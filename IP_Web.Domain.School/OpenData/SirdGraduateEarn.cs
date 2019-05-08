using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.School.OpenData.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.OpenData
{
    public class SirdGraduateEarn : RepositoryBase<OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW>, ISirdGraduateEarn
    {
        public SirdGraduateEarn()
            : this(new HeipContextFactory())
        {
        }

        public SirdGraduateEarn(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW, bool>> SearchFilters(OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }

        public override IQueryable<OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW> GetQueryable()
        {
            return base.GetQueryable().OrderBy(x=>x.UNIVERSITY_ID).ThenBy(x=>x.ISCED_ID).ThenBy(x=>x.SORTING_CODE);
        }
    }
}
