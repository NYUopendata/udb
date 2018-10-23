using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System
{
    public class SysFile : RepositoryBase<SYS_B_FILE>, ISysFile
    {
        public SysFile()
            : this(new IPContextFactory())
        {
        }

        public SysFile(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_FILE, object>> pkFieldExpression
        {
            get { return ent => ent.FILE_KEY; }
        }

        public override Expression<Func<SYS_B_FILE, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public bool HasSignatureFile(Expression<Func<SYS_B_FILE, bool>> whereCondition)
        {
            return this.GetAll(whereCondition).Count() > 0 ? true : false;
        }

        public override Expression<Func<SYS_B_FILE, bool>> SearchFilters(SYS_B_FILE obj)
        {
            return x => x.FILE_KEY == obj.FILE_KEY;
        }

        public override Expression<Func<SYS_B_FILE, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.FILE_KEY == pk;
        }
    }

    public class SysFileLog : RepositoryBase<SYS_B_FILE_LOG>, ISysFileLog
    {
        public SysFileLog()
            : this(new IPContextFactory())
        {
        }

        public SysFileLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_FILE_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.FILE_KEY; }
        }

        public override Expression<Func<SYS_B_FILE_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_FILE_LOG, bool>> SearchFilters(SYS_B_FILE_LOG obj)
        {
            return x => x.FILE_KEY == obj.FILE_KEY;
        }

        public override Expression<Func<SYS_B_FILE_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.FILE_KEY == pk;
        }
    }
}
