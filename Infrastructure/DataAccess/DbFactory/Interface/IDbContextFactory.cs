using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess.DbFactory.Interface
{
    public interface IDbContextFactory
    {
        TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext;

        IDbSet<T> GetObjectSet<T>() where T : class;

        DbContext ObjectContext { get; }

        DbContext GetDbContext();

        int SaveChanges();

        int TransactionSaveChanges();

        void Terminate();
    }
}