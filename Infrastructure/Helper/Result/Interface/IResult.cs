using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Result.Interface
{
    public enum ResultLevel
    {
        Info, Success, Danger, Warning
    }

    public interface IResult
    {
        Guid ID { get; }

        ResultLevel Level { get; set; }

        bool Success { get; set; }

        string Title { get; set; }

        string Messages { get; set; }

        Exception Exception { get; set; }

        List<IResult> InnerResults { get; }
    }
}