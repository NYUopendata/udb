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
    public class SirdGraudatedMasterAndDoctorateThesis : RepositoryBase<OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW>, ISirdGraudatedMasterAndDoctorateThesis
    {
        public SirdGraudatedMasterAndDoctorateThesis()
            : this(new HeipContextFactory())
        {
        }

        public SirdGraudatedMasterAndDoctorateThesis(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW , object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_KEY; }
        }

        public override Expression<Func<OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW , bool>> GetFilters()
        {
            return x => x.ACTIVE == "N";
        }

        public override Expression<Func<OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW , bool>> SearchFilters(OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW  obj)
        {
            return x => x.UNIVERSITY_KEY == obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW , bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_KEY == pk;
        }

        public override IEnumerable<OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW > GetAll(Expression<Func<OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW , bool>> whereCondition)
        {
            return base.GetAll(whereCondition).OrderBy(x => x.YEAR)
                                              .ThenBy(x => x.UNIVERSITY_KEY)
                                              .ToList(); ;
        }
    }
}