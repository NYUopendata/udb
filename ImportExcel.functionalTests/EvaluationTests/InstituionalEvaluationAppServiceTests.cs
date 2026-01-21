using System;
using System.Collections.Generic;
using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.OpenDataInputModel.Evaluation.AppService;
using ImportExcel.OpenDataInputModel.Evaluation.Dto;
using ImportExcel.Queries;
using ImportExcel.UnitTests.Infrastructure.InMemory;
using IP_Web.Service.System.Interface;
using NSubstitute;
using Xunit;

namespace ImportExcel.FunctionalTests.EvaluationTests
{
    public class InstituionalEvaluationAppServiceTests
    {
        [Fact]
        public void Import_builds_report_rows_with_expected_mappings()
        {
            var universityQuery = Substitute.For<IUniversityQueryService>();
            var sysSequence = Substitute.For<ISysSequenceService>();
            var viewModel = new UniversityViewModel(
                "BUILD",
                "SYSTEM",
                "UNI_KEY_0001",
                "0001",
                "Query University",
                "N",
                "CURRENT");

            universityQuery.Find(Arg.Any<string>(), Arg.Any<bool>()).Returns(viewModel);
            sysSequence.GetsysKey("SEQ_RPT", 1).Returns(new[] { "K1" });

            InMemoryUnitOfWork captured = null;
            Func<IUnitOfWork> unitOfWorkFactory = () => captured = new InMemoryUnitOfWork();

            var service = new InstituionalEvaluationAppService(
                universityQuery,
                sysSequence,
                unitOfWorkFactory);

            var rows = new List<InstituionalEvaluationDto>
            {
                new InstituionalEvaluationDto
                {
                    Seq = 3,
                    Start = 2022,
                    End = 2026,
                    UniversityId = "0001",
                    UniversityName = "Dto University",
                    Item = "Item A",
                    Value = "V1"
                }
            };

            service.Import(rows, "教育部_校務評鑑.xlsx", "2026-01-18");

            Assert.NotNull(captured);
            var table = Assert.Single(captured.CommittedTables);
            Assert.Equal("sird_institutional_evaluation", table.TableName);
            Assert.Single(table.Rows);

            var row = table.Rows[0];
            Assert.Equal("K1", row["institutional_evaluation_key"]);
            Assert.Equal(1, row["version"]);
            Assert.Equal(2022, row["cycle_start"]);
            Assert.Equal(2026, row["cycle_end"]);
            Assert.Equal(3, row["cycle_seq"]);
            Assert.Equal("MOE", row["data_source"]);
            Assert.Equal("UNI_KEY_0001", row["university_key"]);
            Assert.Equal("Dto University", row["name"]);
            Assert.Equal("Item A", row["category"]);
            Assert.Equal("V1", row["value"]);
            Assert.Equal("Y", row["HAVE_DATA"]);
            Assert.Equal("N", row["ACTIVE"]);
            Assert.Equal("2026-01-18", row["TRX_DATE"]);
            Assert.Equal("Robot", row["TRX_USER_KEY"]);
            Assert.Equal(1, row["TRX_USER_SERIAL_KEY"]);
        }
    }
}
