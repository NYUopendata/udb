using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Helper.Domain.Interface
{
    public interface Handles<T>
        where T : DomainEvent
    {
        void Handle(T args);
    }
}