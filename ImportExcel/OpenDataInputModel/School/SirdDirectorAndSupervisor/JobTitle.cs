using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor
{
    public class JobTitle
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        internal JobTitle(string value)
        {
            switch (value)
            {
                case "董事長":
                    Id = "Chairman";
                    break;

                case "董事":
                    Id = "Director";
                    break;

                case "監察人":
                    Id = "Controller";
                    break;

                case "公益監察人":
                    Id = "PublicController";
                    break;

                default:
                    Id = value;
                    break;
            }
            Value = value;
        }

        public static JobTitle FromValue(string value) => new JobTitle(value);
        public static implicit operator string(JobTitle jobTitle) => jobTitle.Id;
    }
}
