using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Command
{
    public sealed class CreateAssistantImplementationFlattenFormatCommand
    {
        public string Year { get; set; }
        public string UniversityKey { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }

        //工讀助學金純助學型
        // Properties for Work-Study Scholarship - Pure Assistance Type
        public int WorkStudyPureAssistanceNumber { get; set; }

        public decimal WorkStudyPureAssistanceAmount { get; set; }
        public decimal WorkStudyPureAssistanceHours { get; set; }

        //工讀助學金勞僱型
        // Properties for Work-Study Scholarship - Labor Employment Type
        public int WorkStudyLaborEmploymentNumber { get; set; }

        public decimal WorkStudyLaborEmploymentAmount { get; set; }
        public decimal WorkStudyLaborEmploymentHours { get; set; }

        //工讀助學金附服務負擔型
        // Properties for Work-Study Scholarship - Service-Obligation Type
        public int WorkStudyServiceObligationNumber { get; set; }

        public decimal WorkStudyServiceObligationAmount { get; set; }
        public decimal WorkStudyServiceObligationHours { get; set; }

        //生活助學金純助學型

        // Properties for Living Scholarship - Pure Assistance Type
        public int LivingPureAssistanceNumber { get; set; }

        public decimal LivingPureAssistanceAmount { get; set; }
        public decimal LivingPureAssistanceHours { get; set; }

        //生活助學金附服務負擔型
        // Properties for Living Scholarship - Service-Obligation Type
        public int LivingServiceObligationNumber { get; set; }

        public decimal LivingServiceObligationAmount { get; set; }
        public decimal LivingServiceObligationHours { get; set; }

        public CreateAssistantImplementationFlattenFormatCommand()
        {
        }

        //create constructor for parameters
        public CreateAssistantImplementationFlattenFormatCommand(
            string year,
            string universityKey,
            string universityId,
            string universityName,
            int workStudyPureAssistanceNumber,
            decimal workStudyPureAssistanceAmount,
            decimal workStudyPureAssistanceHours,
            int workStudyLaborEmploymentNumber,
            decimal workStudyLaborEmploymentAmount,
            decimal workStudyLaborEmploymentHours,
            int workStudyServiceObligationNumber,
            decimal workStudyServiceObligationAmount,
            decimal workStudyServiceObligationHours,
            int livingPureAssistanceNumber,
            decimal livingPureAssistanceAmount,
            decimal livingPureAssistanceHours,
            int livingServiceObligationNumber,
            decimal livingServiceObligationAmount,
            decimal livingServiceObligationHours)
        {
            Year = year;
            UniversityKey = universityKey;
            UniversityId = universityId;
            UniversityName = universityName;
            WorkStudyPureAssistanceNumber = workStudyPureAssistanceNumber;
            WorkStudyPureAssistanceAmount = workStudyPureAssistanceAmount;
            WorkStudyPureAssistanceHours = workStudyPureAssistanceHours;
            WorkStudyLaborEmploymentNumber = workStudyLaborEmploymentNumber;
            WorkStudyLaborEmploymentAmount = workStudyLaborEmploymentAmount;
            WorkStudyLaborEmploymentHours = workStudyLaborEmploymentHours;
            WorkStudyServiceObligationNumber = workStudyServiceObligationNumber;
            WorkStudyServiceObligationAmount = workStudyServiceObligationAmount;
            WorkStudyServiceObligationHours = workStudyServiceObligationHours;
            LivingPureAssistanceNumber = livingPureAssistanceNumber;
            LivingPureAssistanceAmount = livingPureAssistanceAmount;
            LivingPureAssistanceHours = livingPureAssistanceHours;
            LivingServiceObligationNumber = livingServiceObligationNumber;
            LivingServiceObligationAmount = livingServiceObligationAmount;
            LivingServiceObligationHours = livingServiceObligationHours;
        }
    }
}