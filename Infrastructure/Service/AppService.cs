using Infrastructure.Helper.Validation;
using Infrastructure.Service.Interface;
using IP_Web.DataContext.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Service
{
    //public class AppService<TContext> : ITransactionAppService<TContext>
    //    where TContext : IDbContext, new()
    //{
    //    private IUnitOfWork<TContext> _uow;

    //    public AppService()
    //    {
    //        ValidationResult = new ValidationResult();
    //    }

    //    protected ValidationResult ValidationResult { get; private set; }

    //    public virtual void BeginTransaction()
    //    {
    //        _uow = ServiceLocator.Current.GetInstance<IUnitOfWork<TContext>>();
    //        _uow.BeginTransaction();
    //    }

    //    public virtual void Commit()
    //    {
    //        _uow.SaveChanges();
    //    }
    //}
}
