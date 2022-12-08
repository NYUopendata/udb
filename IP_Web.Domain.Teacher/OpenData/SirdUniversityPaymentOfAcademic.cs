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
    public class SirdUniversityPaymentOfAcademic : RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW>, ISirdUniversityPaymentOfAcademic
	{
        public SirdUniversityPaymentOfAcademic()
            : this(new HeipContextFactory())
        {
        }

        public SirdUniversityPaymentOfAcademic(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW, bool>> SearchFilters(OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }
    }
}
