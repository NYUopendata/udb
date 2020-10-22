using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Repository.Interface;
using IP_Web.Domain.Teacher.OpenData.Interface;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.OpenData
{
    public class SirdFullTeacherArrears : RepositoryBase<OPENDATA_T_SIRD_FULL_TEACHER_ARREARS_REPORT_VIEW>, ISirdFullTeacherArrears
    {

        public SirdFullTeacherArrears()
            : this(new HeipContextFactory())
        {
        }

        public SirdFullTeacherArrears(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_T_SIRD_FULL_TEACHER_ARREARS_REPORT_VIEW, object>> pkFieldExpression
        {
                get { return ent => ent.STAT_UNIVERSITY_ID; }
        }

        public IEnumerable<OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW> GetAll(Expression<Func<OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public override Expression<Func<OPENDATA_T_SIRD_FULL_TEACHER_ARREARS_REPORT_VIEW, bool>> GetFilters()=> x=>x.Active.Equals("Y");

        public override Expression<Func<OPENDATA_T_SIRD_FULL_TEACHER_ARREARS_REPORT_VIEW, bool>> SearchFilters(OPENDATA_T_SIRD_FULL_TEACHER_ARREARS_REPORT_VIEW obj)
        {
            return x => x.STAT_UNIVERSITY_ID == obj.STAT_UNIVERSITY_ID;
        }


        public override Expression<Func<OPENDATA_T_SIRD_FULL_TEACHER_ARREARS_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.STAT_UNIVERSITY_ID == pk;
        }
    }
}
