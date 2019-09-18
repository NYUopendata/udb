using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IReadOnlyReportService<TViewModel>
    {
        IEnumerable<TViewModel> FilterResult { get; }

        IEnumerable<TViewModel> FilterExecuting(string Parameter, bool IsAudit);

        IEnumerable<TViewModel> AddCondition(Expression<Func<TViewModel, bool>> Column);
    }
}