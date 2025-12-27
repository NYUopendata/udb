using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class Telecom
    {
        public string AreaNumber { get; private set; }

        public string Number { get; private set; }

        public string Extension { get; private set; }

        public Telecom()
        {
        }

        internal Telecom(string areaNumber, string number, string extension)
        {
            AreaNumber = areaNumber;
            Number = number;
            Extension = extension;
        }

        private const string ROCTelecomEncodeFormat = @"(^02)([0-9]{8})|^03[0-9]{7}|^037[0-9]{6}|(^042|^043)[0-9]{7}|(^047|^048)[0-9]{6}|(^049)([0-9]{7})|(^05)([0-9]{7})|(^06)([0-9]{7})|(^07)([0-9]{7})|(^089)([0-9]{6})|(^08)([0-9]{7})|(^082)([0-9]{6}|(^0836)([0-9]{5}))";

        public static bool IsCorrectFormat(string areaNumber, string number)
            => Regex.IsMatch(areaNumber + Regex.Replace(number, "[^0-9]", ""), ROCTelecomEncodeFormat);

        public static Telecom FromString(string areaNumber, string number, string extension)
            => new Telecom(areaNumber, number, extension);

        public static implicit operator string(Telecom tele) => $"{tele.AreaNumber}-{tele.Number}";

        public IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            if (string.IsNullOrEmpty(AreaNumber))
                errors.Add(ErrorResult.Validation(nameof(AreaNumber), "區域號碼不可為空"));
            if (string.IsNullOrEmpty(Number))
                errors.Add(ErrorResult.Validation(nameof(Number), "電話號碼不可為空"));
            if (string.IsNullOrEmpty(Extension))
                errors.Add(ErrorResult.Validation(nameof(Extension), "分機不可為空"));
            if (!IsCorrectFormat(AreaNumber, Number))
                errors.Add(ErrorResult.Validation(nameof(Telecom), "電話號碼格式錯誤"));
            return errors;
        }
    }
}