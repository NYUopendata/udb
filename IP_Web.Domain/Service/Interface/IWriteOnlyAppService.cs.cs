using Infrastructure.Helper.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IWriteOnlyAppService<in TEntity>
    where TEntity : class
    {
        ValidationResult Create(TEntity orderDetail);

        ValidationResult Update(TEntity orderDetail);

        ValidationResult Remove(TEntity orderDetail);
    }
}