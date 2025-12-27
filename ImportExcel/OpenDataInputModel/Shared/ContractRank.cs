using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class ContractRank : ValueObject
    {
        public string Id { get; private set; }

        public string Value { get; private set; }

        protected ContractRank()
        { }

        internal ContractRank(string id, string value)
        {
            Id = id;
            Value = value;
        }

        public static ContractRank FromValue(string value) => new ContractRank(TransferToId(value), value);

        /// <summary>
        /// 教授
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateProF() => new ContractRank("Prof", "教授");

        /// <summary>
        /// 副教授
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateAP() => new ContractRank("Associate Prof", "副教授");

        /// <summary>
        /// 助理教授
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateAsstProf() => new ContractRank("Assistant Prof", "助理教授");

        /// <summary>
        /// 講師
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateInstructor() => new ContractRank("Instructor", "講師");

        /// <summary>
        /// 教官
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateMilitaryInstructor() => new ContractRank("Military Instructor", "教官");

        /// <summary>
        /// 護理教師
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateNursingTeacher() => new ContractRank("Nursing Teacher", "護理教師");

        /// <summary>
        /// 護理臨床指導教師
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateClinicalPreceptors() => new ContractRank("Clinical Preceptors", "護理臨床指導教師");

        /// <summary>
        /// 運動教練
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateCoach() => new ContractRank("Coach", "運動教練");

        /// <summary>
        /// 助教
        /// </summary>
        /// <returns></returns>
        public static ContractRank CreateTeachingAssistant() => new ContractRank("Teaching Assistant", "助教");

        private static string TransferToId(string value)
        {
            switch (value)
            {
                case "教授":
                    return "Prof";
                case "副教授":
                    return "Associate Prof";
                case "助理教授":
                    return "Assistant Prof";
                case "講師":
                    return "Instructor";
                case "教官":
                    return "Military Instructor";
                case "護理教師":
                    return "Nursing Teacher";
                case "護理臨床指導教師":
                    return "Clinical Preceptors";
                case "運動教練":
                    return "Coach";
                case "助教":
                    return "Teaching Assistant";
                case "86年03月21日前之助教":
                    return "Teaching Assistant before 86";
                default:
                    return string.Empty;
            }
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(ContractRank), "聘書職級不可為空"));
            if (!string.IsNullOrEmpty(Value) && string.IsNullOrEmpty(Id))
                result.Add(ErrorResult.Validation(nameof(ContractRank), "聘書職級無法轉換為正確代碼"));
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}