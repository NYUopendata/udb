using ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Shared.Services;
using System;
using Xunit;

namespace ImportExcel.FunctionalTests.ParserTests
{
    public class ExcelToCommandParserServiceTests
    {
        private readonly ExcelToCommandParserService _sut = new ExcelToCommandParserService();

        [Fact]
        public void ExcelToCommandParser_HappyPath_ParseSuccess()
        {
            var headers = new[] { "週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值" };
            var values = new[] { "1", "2020", "2024", "U001", "測試大學", "評鑑項目A", "通過" };

            var result = _sut.Parse<CreateInstituionalEvaluationCommand>(values, headers, findByColumnAttribute: true);

            Assert.Equal(1, result.Seq);
            Assert.Equal(2020, result.Start);
            Assert.Equal(2024, result.End);
            Assert.Equal("U001", result.UniversityId);
            Assert.Equal("測試大學", result.UniversityName);
            Assert.Equal("評鑑項目A", result.Item);
            Assert.Equal("通過", result.Value);
        }

        [Fact]
        public void ExcelToCommandParser_HappyPath_AliasHeader_ParseSuccess()
        {
            var headers = new[] { "學校編號" };
            var values = new[] { "U001" };

            var result = _sut.Parse<MultiHeaderCommand>(values, headers, findByColumnAttribute: true);

            Assert.Equal("U001", result.UniversityId);
        }

        [Fact]
        public void ExcelToCommandParser_Negative_MissingHeader_DefaultValue()
        {
            var headers = new[] { "週期", "起", "迄", "學校代碼", "學校名稱", "項目" }; // 缺少 "值"
            var values = new[] { "1", "2020", "2024", "U001", "測試大學", "評鑑項目A" };

            var result = _sut.Parse<CreateInstituionalEvaluationCommand>(values, headers, findByColumnAttribute: true);

            Assert.Null(result.Value);
        }

        [Fact]
        public void ExcelToCommandParser_Edge_EmptyRow_ParseWithDefaults()
        {
            var headers = new[] { "週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值" };
            var values = new[] { "", "", "", "", "", "", "" };

            var result = _sut.Parse<CreateInstituionalEvaluationCommand>(values, headers, findByColumnAttribute: true);

            Assert.Equal(0, result.Seq);
            Assert.Equal(0, result.Start);
            Assert.Equal(0, result.End);
            Assert.Equal(string.Empty, result.UniversityId);
            Assert.Equal(string.Empty, result.UniversityName);
            Assert.Equal(string.Empty, result.Item);
            Assert.Equal(string.Empty, result.Value);
        }

        [Fact]
        public void ExcelToCommandParser_Exception_TypeConversionFailure()
        {
            var headers = new[] { "週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值" };
            var values = new[] { "ABC", "2020", "2024", "U001", "測試大學", "評鑑項目A", "通過" };

            Assert.Throws<FormatException>(() =>
                _sut.Parse<CreateInstituionalEvaluationCommand>(values, headers, findByColumnAttribute: true));
        }

        private class MultiHeaderCommand
        {
            [Header("學校代碼", "學校編號")]
            public string UniversityId { get; set; }
        }
    }
}
