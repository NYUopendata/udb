using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Helper.Domain.Interface
{
    public interface IAggregateRoot
    {
        string RootId { get; }
    }
}