using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.Interface
{
    public interface ISataCard
    {
        string CurrentObjectId { get; }

        IEnumerable<double> NumberList { get; }
    }
}