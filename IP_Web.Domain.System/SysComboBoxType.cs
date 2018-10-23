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
    public class SysComboBoxType : RepositoryBase<SSYS_COMBOBOX_LIST_TYPE>, ISysComboBoxType
    {

        public SysComboBoxType()
            : this(new IPContextFactory())
        {
        }

        public SysComboBoxType(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SSYS_COMBOBOX_LIST_TYPE, object>> pkFieldExpression
        {
            get { return ent => ent.DATA_TYPE; }
        }

        public override Expression<Func<SSYS_COMBOBOX_LIST_TYPE, bool>> GetFilters()
        {
            throw new NotImplementedException();
        }

        public override Expression<Func<SSYS_COMBOBOX_LIST_TYPE, bool>> SearchFilters(SSYS_COMBOBOX_LIST_TYPE obj)
        {
            return x => x.DATA_TYPE == obj.DATA_TYPE;
        }

        public override Expression<Func<SSYS_COMBOBOX_LIST_TYPE, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DATA_TYPE == pk;
        }
    }
}
