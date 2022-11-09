using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Teacher.OpenData.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.OpenData
{
    public class SirdUniversityRetirePrivateSchool : RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW>, ISirdUniversityRetirePrivateSchool
    {
        public SirdUniversityRetirePrivateSchool()
            : this(new HeipContextFactory())
        {
        }

        public SirdUniversityRetirePrivateSchool(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, bool>> SearchFilters(OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }
    }
}
