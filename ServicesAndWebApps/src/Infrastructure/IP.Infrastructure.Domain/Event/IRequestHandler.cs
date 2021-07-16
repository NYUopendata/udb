using System.Threading;
using System.Threading.Tasks;

namespace IP.Infrastructure.Domain.Event
{
    public interface IRequestHandler<in TRequest,TResponse>
    where TRequest:IRequest<TResponse>
    {
        Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
    }
}