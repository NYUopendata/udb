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
    public class StudbChineseDegreeSuspensionStatus : RepositoryBase<OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW>, IStudbChineseDegreeSuspensionStatus
    {
        public StudbChineseDegreeSuspensionStatus()
            : this(new HeipContextFactory())
        {
        }

        public StudbChineseDegreeSuspensionStatus(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW, object>> pkFieldExpression
        {
            get { return ent => ent.UNIVERSITY_ID; }
        }

        public override Expression<Func<OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW, bool>> GetFilters()
        {
            return x => x.ACTIVE == "N";
        }

        public override Expression<Func<OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW, bool>> SearchFilters(OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW obj)
        {
            return x => x.UNIVERSITY_ID == obj.UNIVERSITY_ID;
        }

        public override Expression<Func<OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_ID == pk;
        }
    }
}
