using IntellectualProperty.Domain.AggregatesModel;
using IntellectualProperty.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;

namespace IntellectualProperty.Infrastructure
{
    public class IntellectualPropertyContext:DbContext,IUnitOfWork
    {
        public const string DefaultSchema = "IntellectualProperty";

        public DbSet<IntellectualPropertyOperation> intellectualProperties{ get; set; }
        public IntellectualPropertyContext()
        {
            
        }


    }
}