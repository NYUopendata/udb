using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Validation
{
    public class DepartmentRegistrationRateValidation
    {
        private DepartmentRegistrationRate _entity;
        public DepartmentRegistrationRateValidation(DepartmentRegistrationRate entity)
        {
            _entity = entity;
        }

        public bool Validate()
        {
            return true;
        }
    }
}
