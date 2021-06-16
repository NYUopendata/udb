using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
using IP.Universities.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IP.Universities.Infrastructure.Repositories
{
    public class UniversityRepository : IUniversityRepository
    {

        private readonly UniversityContext _context;
        public IUnitOfWork UnitOfWork => _context;

        public UniversityRepository(UniversityContext context)
        {
            _context=context?? throw new ArgumentNullException(nameof(context));
        }

        public void Add(University entity)
        {
            _context.Universities.Add(entity);
        }

        public void Update(University entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }

        public async Task<bool> Exists(StatId statId)
        {
            return await FindByStatIdAsync(statId)!=null;
        }

        public async Task<University> FindByStatIdAsync(StatId statId)
        {
            var university = await _context.Universities.Where(x=>x.StatId==statId)
                .FirstOrDefaultAsync();
            return university;
        }
    }
}