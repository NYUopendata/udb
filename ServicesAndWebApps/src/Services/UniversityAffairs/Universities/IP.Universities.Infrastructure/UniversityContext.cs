using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.DataContext;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.Entities;
using IP.Universities.Infrastructure.EntityConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Storage;

namespace IP.Universities.Infrastructure
{
    public class UniversityContext:DbContext,IUnitOfWork
    {
        public DbSet<University> Universities { get; set; }
        public DbSet<Information> Information { get; set; }
        public DbSet<Location> Locations { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<EducationSystem> EducationSystems { get; set; }
        public DbSet<UniversityState> UniversityStaties { get; set; }

        public const string DefaultSchema = "UniversityAffairs";

        private IDbContextTransaction _currentTransaction;

        public IDbContextTransaction GetCurrentTransaction() => _currentTransaction;

        public bool HasActiveTransaction => _currentTransaction != null;

        public UniversityContext(DbContextOptions<UniversityContext> options):base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UniversitiesEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new InformationEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new LocationEntityTypeConfiguration());

        }
        
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            if(_currentTransaction!=null)return null;
            _currentTransaction = await Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);

            return _currentTransaction;
        }

        public async Task CommitTransactionAsync(IDbContextTransaction transaction)
        {
            if(transaction==null)throw new ArgumentNullException(nameof(transaction));
            if(transaction!=_currentTransaction)throw new InvalidOperationException($"Transaction {transaction.TransactionId} is not current");

            try
            {
                await SaveChangesAsync();
                transaction.Commit();
            }
            catch
            {
                RollbackTransaction();
                throw;
            }
            finally
            {
                if(_currentTransaction!=null)
                {
                    _currentTransaction.Dispose();
                    _currentTransaction = null;
                }
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                _currentTransaction?.Rollback();
            }
            finally
            {
                if(_currentTransaction!=null)
                {
                    _currentTransaction.Dispose();
                    _currentTransaction = null;
                }
            }
        }
        
        public async Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default)
        {
            var result = await base.SaveChangesAsync(cancellationToken);

            return true;
        }
    }

    public class UniversityContextDesignFactory : IDesignTimeDbContextFactory<UniversityContext>
    {
        public UniversityContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UniversityContext>();
            // optionsBuilder.UseSqlServer(@"Data Source=140.125.243.111;Initial Catalog=IP.Services.UniversityAffairs.University;Persist Security Info=True;User ID=sa;password=qwer%TGB;");
            optionsBuilder.UseSqlServer(@"Data Source=127.0.0.1;Initial Catalog=IP.Services.University;Persist Security Info=True;User ID=SA;password=qwer%TGB;");
            return new UniversityContext(optionsBuilder.Options);
        }
    }
}