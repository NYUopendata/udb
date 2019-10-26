using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Validation.Attribute
{
    //public class PhoneNumberCheckAttribute : ValidationAttribute
    //{
    //    public string PhoneNumber { get; private set; }

    //    public PhoneNumberCheckAttribute(string phoneNumber)
    //    {
    //        PhoneNumber = phoneNumber;
    //    }

    //    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    //    {
    //        string AreaNumber, Number = string.Empty;
    //        if (string.IsNullOrEmpty(PhoneNumber))
    //            return new ValidationResult(GetErrorMessage(validationContext));
    //        string[] strSplit = PhoneNumber.Split('-');
    //        if (strSplit.Length < 1)
    //            return new ValidationResult(GetErrorMessage(validationContext));
    //        AreaNumber = strSplit[0];
    //        Number = strSplit[1];
    //        if (string.IsNullOrEmpty(AreaNumber) && string.IsNullOrEmpty(Number))
    //            return new ValidationResult(GetErrorMessage(validationContext));
    //        if (!string.IsNullOrEmpty(AreaNumber))
    //        {
    //            if (AreaNumber.Contains("無") || Number.Contains("無"))
    //                return ValidationResult.Success;
    //        }
    //        if (!string.IsNullOrEmpty(Number))
    //        {
    //            if (Number.Contains("無"))
    //                return ValidationResult.Success;
    //        }
    //        if (Number.Contains("轉"))
    //            Number = Number.Substring(0, Number.IndexOf("轉"));
    //        switch (AreaNumber)
    //        {
    //            case "02":
    //                if (Number.Replace("-", "").Length == 8) return ValidationResult.Success;
    //                break;

    //            case "03":
    //                if (Number.Replace("-", "").Length == 7) return ValidationResult.Success;
    //                break;

    //            case "037":
    //                if (Number.Replace("-", "").Length == 6) return ValidationResult.Success;
    //                break;

    //            case "04":
    //                if (Number.StartsWith("2") || Number.StartsWith("3"))
    //                    if (Number.Replace("-", "").Length == 8) return ValidationResult.Success;
    //                if (Number.StartsWith("7") || Number.StartsWith("8"))
    //                    if (Number.Replace("-", "").Length == 7) return ValidationResult.Success;
    //                break;

    //            case "049":
    //                if (Number.Replace("-", "").Length == 7) return ValidationResult.Success;
    //                break;

    //            case "05":
    //                if (Number.Replace("-", "").Length == 7) return ValidationResult.Success;
    //                break;

    //            case "06":
    //                if (Number.Replace("-", "").Length == 7) return ValidationResult.Success;
    //                break;

    //            case "07":
    //                if (Number.Replace("-", "").Length == 7) return ValidationResult.Success;
    //                break;

    //            case "089":
    //                if (Number.Replace("-", "").Length == 6) return ValidationResult.Success;
    //                break;

    //            case "08":
    //                if (Number.Replace("-", "").Length == 7) return ValidationResult.Success;
    //                break;

    //            case "082":
    //                if (Number.Replace("-", "").Length == 6) return ValidationResult.Success;
    //                break;
    //        }
    //        return ValidationResult.Success;
    //    }

    //    private string GetErrorMessage(ValidationContext validationContext)
    //    {
    //        // 有帶 ErrorMessage 的話優先使用
    //        // [AgeCheck(18, 120, ErrorMessage="xxx")]
    //        if (!string.IsNullOrEmpty(this.ErrorMessage))
    //        {
    //            return this.ErrorMessage;
    //        }

    //        // 自訂錯誤訊息
    //        return $"{validationContext.DisplayName} 電話格式錯誤";
    //    }
    //}
}