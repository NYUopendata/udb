using Infrastructure.Helper.Result.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Result
{
    public class Result : IResult
    {
        public Guid ID
        {
            get;
            private set;
        }

        public bool Success
        {
            get;
            set;
        }

        public string Messages
        {
            get;
            set;
        }

        public Exception Exception
        {
            get;
            set;
        }

        public List<IResult> InnerResults
        {
            get;
            private set;
        }

        public string Title { get; set; }
        public ResultLevel Level { get; set; }

        public Result()
            : this(false)
        {
        }

        public Result(bool success)
        {
            ID = Guid.NewGuid();
            Success = success;
            InnerResults = new List<IResult>();
        }

        public void Add(IResult result)
        {
            if (result.Success == false)
                Success = false;
            result.Level = result.Success ? ResultLevel.Success : ResultLevel.Warning;
            InnerResults.Add(result);
        }
    }
}