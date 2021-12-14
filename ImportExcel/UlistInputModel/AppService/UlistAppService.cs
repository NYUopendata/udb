using ImportExcel.Kernal.FileMapping;
using ImportExcel.UlistInputModel.Commands;
using ImportExcel.UlistInputModel.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.AppService
{
    public class UlistAppService
    {
        public  IFileMapping<UniversityInfoCommand> UniversityInfoCommandList { get; private set; }

        private 

        public UlistAppService()
        {
            UniversityInfoCommandList = new UniversityInfoMapping();
        }

        public void AddUniversity(string[] headers,string[] values)
            =>UniversityInfoCommandList.CreateDataFormFile(headers, values);
    }
}
