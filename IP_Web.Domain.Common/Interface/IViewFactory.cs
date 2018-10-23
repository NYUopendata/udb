using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Interface
{
    public interface IViewFactory
    {
        IList<TView> CreateView<TView>();

        Type GetViewType();

        string GetServiceName();

        //TView CreateView<TInput, TView>(TInput input);
    }
}