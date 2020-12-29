using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.Entities;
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

        public University Add(University university)
        {
            throw new NotImplementedException();
        }

        public void Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<University>> FindAsync(Expression<Func<University, bool>> predicate)
        {
            return await _context.Universities
            .Include(x => x.Category)
            .Include(x => x.EducationSystem)
            .Include(x=>x.State)
           .Where(predicate).ToListAsync();
        }

        public async Task<IEnumerable<University>> FindByCategoryAsync(Category category)
        {
            return await _context.Universities.Where(x => x.Category == category).ToListAsync();
        }

        public async Task<IEnumerable<University>> FindByEducationSystemAsync(EducationSystem educationSystem)
        {
            return await _context.Universities.Where(x => x.EducationSystem == educationSystem).ToListAsync();
        }

        public async Task<IEnumerable<University>> FindByUniversityStateAsync(UniversityState state)
        {
            return await _context.Universities.Where(x => x.State == state).ToListAsync();
        }

        public async Task<University> FindByIdAsync(string StatId)
        {
            return await _context.Universities.Where(x =>x.StatId==StatId).SingleOrDefaultAsync();
        }

        public IQueryable<University> GetListAsync()
        {
            return _context.Universities.AsQueryable();
        }

        public University Update(University university)
        {
            throw new NotImplementedException();
        }
    }
}