using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared.Command
{
    public interface IEventHandler<in T>
    {
        void Handle(T request);
    }

    public interface IEventHandler<in TRequest,out TReponse>
    {
        TReponse Handle(TRequest request);
    }
    public interface IEventRequest
    {

    }

    public interface IEventRequest<out TResponse> : IEventRequest
    {

    }
}
