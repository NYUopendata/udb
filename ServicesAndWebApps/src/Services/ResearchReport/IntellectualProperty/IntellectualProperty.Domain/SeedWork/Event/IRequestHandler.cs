using System.Threading.Tasks;
using System.Threading;
namespace IntellectualProperty.Domain.SeedWork.Event
{
    public interface IRequestHandler<in TRequest,TResponse>
    where TRequest:IRequest<TResponse>
    {
        Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
    }
}