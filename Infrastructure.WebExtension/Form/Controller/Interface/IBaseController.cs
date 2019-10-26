using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.Controller.Interface
{
    public interface IBaseController<TViewModel>
    {
    }

    public interface IBaseController<TViewModel, TEntity>
    {
    }

    public interface IBaseController<TViewModel, TEntity, TRepository>
    {
    }
}