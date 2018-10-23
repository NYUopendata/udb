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
    public class SirdStudySituationInterscholastic : RepositoryBase<OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW>
        , ISirdStudySituationInterscholastic
    {
        public SirdStudySituationInterscholastic()
            : this(new HeipContextFactory())
        {
        }

        public SirdStudySituationInterscholastic(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW, bool>> SearchFilters(OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }
    }
}
