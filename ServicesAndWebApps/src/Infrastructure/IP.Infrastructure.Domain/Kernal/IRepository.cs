namespace IP.Infrastructure.Domain.Kernal
{
     public interface IRepository<T>where T: IAggregateRoot
    {
        IUnitOfWork UnitOfWork { get; }
    }
}