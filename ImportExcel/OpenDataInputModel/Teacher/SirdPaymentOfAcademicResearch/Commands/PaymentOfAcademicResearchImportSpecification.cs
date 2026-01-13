using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Dto;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Commands
{
    public class PaymentOfAcademicResearchImportSpecification
    {
        public void Validate(IEnumerable<PaymentOfAcademicResearchDto> dtos)
        {
            if (dtos == null)
                throw new ArgumentNullException(nameof(dtos));

            if (!dtos.Any())
                throw new InvalidOperationException("No payment of academic research data to import.");
        }
    }
}
