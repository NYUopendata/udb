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
    public class SirdUniversityPartTimeTeacherNotRehireReasons : RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW>, ISirdUniversityPartTimeTeacherNotRehireReasons
	{
        public SirdUniversityPartTimeTeacherNotRehireReasons()
            : this(new HeipContextFactory())
        {
        }

        public SirdUniversityPartTimeTeacherNotRehireReasons(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW, bool>> SearchFilters(OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }
    }
}
