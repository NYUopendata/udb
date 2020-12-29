using System.Linq;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.Entities;
using System.Collections.Generic;

namespace IP.Universities.Domain.Repositories
{
    public interface IUniversityRepository:IRepository<University>
    {
        University Add(University university);
        University Update(University university);

        void Delete(int Id);

        IQueryable<University> GetListAsync();
        Task<University> FindByIdAsync(string StatId);
        Task<IEnumerable<University>> FindAsync(Expression<Func<University, bool>> predicate);
        Task<IEnumerable<University>> FindByCategoryAsync(Category category);

        Task<IEnumerable<University>> FindByEducationSystemAsync(EducationSystem educationSystem);

        Task<IEnumerable<University>> FindByUniversityStateAsync(UniversityState state);

    }
}