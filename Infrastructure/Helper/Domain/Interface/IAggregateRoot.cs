using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Domain.Interface
{
    public interface IAggregateRoot
    {
        string RootId { get; }
    }
}