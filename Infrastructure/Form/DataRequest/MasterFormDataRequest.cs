using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Form.DataRequest
{
    public class MasterFormDataRequest : FormDataRequest
    {
        public string MasterPrimaryKey { get; set; }

        public string DetialPrimaryKey { get; set; }
    }
}