using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseInterface
{
    public interface IFormService
    {
        //Notice GetByClient(string id);

        void initial();
    }

    public interface IViewBuilder<TView>
    {
        IList<TView> Build();
    }

    public interface IViewBuilder<TInput, TView>
    {
        TView Build(TInput input);
    }

    //public class ProductDetailsViewBuilder : IViewBuilder<Notice>
    //{
    //    IList<Notice> IViewBuilder<Notice>.Build()
    //    {
    //        throw new System.NotImplementedException();
    //    }
    //}
}