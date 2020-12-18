using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using IntellectualProperty.Domain.AggregatesModel;
using IntellectualProperty.Domain.SeedWork;
using IntellectualProperty.Infrastructure.EntityConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace IntellectualProperty.Infrastructure
{
    public class IntellectualPropertyContext:DbContext,IUnitOfWork
    {
        public const string DefaultSchema = "IntellectualProperty";

        public DbSet<IntellectualPropertyOperation> intellectualProperties{ get; set; }

        private IDbContextTransaction _currentTransaction;

        public IDbContextTransaction GetCurrentTransaction() => _currentTransaction;

        public bool HasActiveTransaction => _currentTransaction != null;
        public IntellectualPropertyContext(DbContextOptions<IntellectualPropertyContext> options):base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new IntellectualPropertyEntityTypeConfiguration());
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

        public async Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            var result = await base.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}