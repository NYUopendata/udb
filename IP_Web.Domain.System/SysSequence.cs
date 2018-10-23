using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;

namespace IP_Web.Domain.System
{
    public class SysSequence : RepositoryBase<SYS_SEQ>, ISysSequence
    {
        public SysSequence()
            : this(new IPContextFactory())
        {
        }

        public SysSequence(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_SEQ, object>> pkFieldExpression
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public override Expression<Func<SYS_SEQ, bool>> GetFilters()
        {
            return x => x.ID == "1" ;
        }

        public override Expression<Func<SYS_SEQ, bool>> SearchFilters(SYS_SEQ update)
        {
            return x => x.ID == update.ID;
        }

        public override Expression<Func<SYS_SEQ, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.ID == pk;
        }
    }
}
