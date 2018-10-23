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

namespace IP_Web.Domain.Student.OpenData.Interface
{
     public class SirdProlongedStudyStudent : RepositoryBase<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW>, ISirdProlongedStudyStudent
    {
        public SirdProlongedStudyStudent()
            : this(new HeipContextFactory())
        {
        }

        public SirdProlongedStudyStudent(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.University_ID; }
        }

        public override Expression<Func<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, bool>> SearchFilters(OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW obj)
        {
            return x => x.University_ID == obj.University_ID;
        }

        public override Expression<Func<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.University_ID == pk;
        }
    }
}
