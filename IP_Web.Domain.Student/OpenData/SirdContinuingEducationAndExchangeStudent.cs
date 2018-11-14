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
    public class SirdContinuingEducationAndExchangeStudent : RepositoryBase<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW>, ISirdContinuingEducationAndExchangeStudent
    {
        public SirdContinuingEducationAndExchangeStudent()
            : this(new HeipContextFactory())
        {
        }

        public SirdContinuingEducationAndExchangeStudent(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, bool>> SearchFilters(OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }

		public override IList<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW> GetAll(Expression<Func<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, bool>> whereCondition)
		{
			return base.GetAll(whereCondition).OrderBy(x => x.YEAR)							
											  .ThenBy(x => x.UNIVERSITY_ID)
											  .ThenBy(x => x.ISCED_ID)
											  .ThenBy(x => x.SORTING_CODE).ToList(); 
		}
	}
}
