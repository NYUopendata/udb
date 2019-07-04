using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Form.Interface
{
    public interface IMasterDetial
    {
        string MasterPrimaryKey { get; set; }

        string DetialPrimaryKey { get; set; }
    }
}