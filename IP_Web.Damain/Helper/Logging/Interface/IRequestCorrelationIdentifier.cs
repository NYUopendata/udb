using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Helper.Logging.Interface
{
    public interface IRequestCorrelationIdentifier
    {
        string CorrelationID { get; }
    }
}