
using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Threading.Tasks;
using IntellectualProperty.Domain.AggregatesModel;
using IntellectualProperty.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace IntellectualProperty.Infrastructure.Repositories
{
    public class IntellectualPropertyRepository : IIntellectualPropertyRepository
    {
        public IUnitOfWork UnitOfWork => _context;

        private readonly IntellectualPropertyContext _context;

        public IntellectualPropertyRepository(IntellectualPropertyContext context)
        {
            _context = context??throw new ArgumentNullException(nameof(context));
        }

        public IntellectualPropertyOperation Add(IntellectualPropertyOperation data)
        {
            return _context.intellectualProperties.Add(data).Entity;
        }

        public async Task<IntellectualPropertyOperation> GetAsync(string id)
        {
            var intellectualProperty = await _context.intellectualProperties
            .FirstOrDefaultAsync(x => x.IntellectualKey == id);
            return intellectualProperty;
        }

        public async Task<List<IntellectualPropertyOperation>> GetListAsync()
        {
            var intellectualProperties = await _context.intellectualProperties.ToListAsync();

            return intellectualProperties;
        }

        public void Update(IntellectualPropertyOperation data)
        {
            _context.Entry(data).State = EntityState.Modified;
        }

        public void Delete(IntellectualPropertyOperation data)
        {
            _context.intellectualProperties.Remove(data);
        }
    }
}