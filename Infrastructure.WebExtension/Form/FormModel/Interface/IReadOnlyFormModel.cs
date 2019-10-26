using Infrastructure.WebExtension.Form.DataRequest.Interface;
using Infrastructure.WebExtension.Form.FormData.Interface;
using Infrastructure.WebExtension.Form.FormInfo.Interface;
using Infrastructure.WebExtension.Form.FormModel.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormModel.Interface
{
    public interface IReadOnlyFormModel<TViewModel> : IFilterFormModel<TViewModel>, IFormData<TViewModel>, IReadOnlyFormInfo, IFormDataRequest
    {
    }
}