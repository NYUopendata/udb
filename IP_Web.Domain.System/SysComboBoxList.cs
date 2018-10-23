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
    public class SysComboBoxList : RepositoryBase<SSYS_COMBOBOX_LIST>, ISysComboBoxList
    {
        public SysComboBoxList()
            : this(new IPContextFactory())
        {
        }

        public SysComboBoxList(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SSYS_COMBOBOX_LIST, object>> pkFieldExpression
        {
            get { return ent => ent.COMBOBOX_KEY; }
        }

        public override Expression<Func<SSYS_COMBOBOX_LIST, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SSYS_COMBOBOX_LIST, bool>> SearchFilters(SSYS_COMBOBOX_LIST obj)
        {
            return x => x.COMBOBOX_KEY == obj.COMBOBOX_KEY;
        }

        public override Expression<Func<SSYS_COMBOBOX_LIST, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.COMBOBOX_KEY == pk;
        }
    }
}
