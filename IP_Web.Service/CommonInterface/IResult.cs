using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Interface
{
    public interface IResult
    {
        Guid ID { get; }

        bool Success { get; set; }

        string Messages { get; set; }

        Exception Exception { get; set; }

        List<IResult> InnerResults { get; }
    }
}
