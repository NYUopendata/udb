using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace IP_Web.Domain.ReportVerification.Interface
{
    public class QcTeacherExpertise : RepositoryBase<QC_TEACHER_EXPERTISE>, IQcTeacherExpertise
    {
        public QcTeacherExpertise()
            : this(new IPContextFactory())
        {

        }
        public QcTeacherExpertise(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QC_TEACHER_EXPERTISE, object>> pkFieldExpression
        {
            get { return ent => ent.QC_TEACHER_KEY; }
        }

        public override Expression<Func<QC_TEACHER_EXPERTISE, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QC_TEACHER_EXPERTISE, bool>> SearchFilters(QC_TEACHER_EXPERTISE obj)
        {
            return x => x.QC_TEACHER_KEY == obj.QC_TEACHER_KEY;
        }

        public override Expression<Func<QC_TEACHER_EXPERTISE, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.QC_TEACHER_KEY == pk;
        }
    }

    public class QcTeacherExpertiseLog : RepositoryBase<QC_TEACHER_EXPERTISE_LOG>, IQcTeacherExpertiseLog
    {
        public QcTeacherExpertiseLog()
            : this(new IPContextFactory())
        {

        }
        public QcTeacherExpertiseLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QC_TEACHER_EXPERTISE_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.QC_TEACHER_KEY; }
        }

        public override Expression<Func<QC_TEACHER_EXPERTISE_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QC_TEACHER_EXPERTISE_LOG, bool>> SearchFilters(QC_TEACHER_EXPERTISE_LOG obj)
        {
            return x => x.QC_TEACHER_KEY == obj.QC_TEACHER_KEY;
        }

        public override Expression<Func<QC_TEACHER_EXPERTISE_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.QC_TEACHER_KEY == pk;
        }
    }
}
