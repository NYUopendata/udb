using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace IP_Web.Domain
{
    public class Teacher : RepositoryBase<SYS_B_TEACHER>, ITeacher
    {
        public Teacher()
            : this(new IPContextFactory())
        {
        }
        public Teacher(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_TEACHER, object>> pkFieldExpression
        {
            get { return x => x.TEACHER_KEY; }
        }

        public override Expression<Func<SYS_B_TEACHER, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_TEACHER, bool>> SearchFilters(SYS_B_TEACHER obj)
        {
            return x => x.TEACHER_KEY == obj.TEACHER_KEY;
        }

        public override Expression<Func<SYS_B_TEACHER, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.TEACHER_KEY == pk;
        }
    }
    public class TeacherLog : RepositoryBase<SYS_B_TEACHER_LOG>, ITeacherLog
    {
        public TeacherLog()
            : this(new IPContextFactory())
        {
        }
        public TeacherLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_TEACHER_LOG, object>> pkFieldExpression
        {
            get { return x => x.TEACHER_KEY; }
        }

        public override Expression<Func<SYS_B_TEACHER_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_TEACHER_LOG, bool>> SearchFilters(SYS_B_TEACHER_LOG obj)
        {
            return x => x.TEACHER_KEY == obj.TEACHER_KEY;
        }

        public override Expression<Func<SYS_B_TEACHER_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.TEACHER_KEY == pk;
        }
    }
}
