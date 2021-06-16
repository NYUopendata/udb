using System.Linq;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.AggregateModels;
using System.Collections.Generic;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;

namespace IP.Universities.Domain.Repositories
{
    public interface IUniversityRepository:IRepository<University>
    {
        void Add(University entity);
        void Update(University entity);

        Task<bool> Exists (StatId statId);
        Task<University> FindByStatIdAsync(StatId statId);

    }
}