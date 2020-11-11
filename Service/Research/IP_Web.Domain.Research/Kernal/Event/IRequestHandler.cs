using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Kernal.Event
{
    public interface IRequestHandler<in TRequest, TResponse>
    where TRequest: IRequest<TResponse>
    {
        Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
    }
}
