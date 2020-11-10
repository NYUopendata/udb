using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.Interface
{
    public interface ICardInfo
    {
        string Id { get; set; }
        string Name { get; set; }
        double Total { get; set; }
    }
}