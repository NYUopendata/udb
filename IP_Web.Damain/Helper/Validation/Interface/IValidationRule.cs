using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Helper.Validation.Interface
{
    public interface IValidationRule<in TEntity>
    {
        string ErrorMessage { get; }

        bool Valid(TEntity entity);
    }
}