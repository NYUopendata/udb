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
     public class SirdJointDualDegreeCase108 : RepositoryBase<OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW>, ISirdJointDualDegreeCase108
    {
        public SirdJointDualDegreeCase108()
            : this(new HeipContextFactory())
        {
        }

        public SirdJointDualDegreeCase108(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE.Equals("Y");
        }

        public override Expression<Func<OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, bool>> SearchFilters(OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }
    }
}
