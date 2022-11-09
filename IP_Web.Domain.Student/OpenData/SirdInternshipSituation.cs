using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Student.OpenData.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.OpenData
{
    public class SirdInternshipSituation : RepositoryBase<OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW>, ISirdInternshipSituation
    {
        public SirdInternshipSituation()
            : this(new HeipContextFactory())
        {
        }

        public SirdInternshipSituation(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE == "N";
        }

        public override Expression<Func<OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, bool>> SearchFilters(OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }

        public override IEnumerable<OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW> GetAll(Expression<Func<OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, bool>> whereCondition)
        {
            return base.GetAll(whereCondition).OrderBy(x => x.YEAR)
                                              .ThenBy(x => x.UNIVERSITY_ID)
                                              .ToList(); ;
        }
    }
}