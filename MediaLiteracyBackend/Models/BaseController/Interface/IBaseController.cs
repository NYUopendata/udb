using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MediaLiteracyBackend.Models.BaseController.Interface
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