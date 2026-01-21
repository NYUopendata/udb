using System;
using System.Collections.Generic;
using System.Linq;
using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.OpenDataInputModel.Evaluation.Commands;
using ImportExcel.OpenDataInputModel.Evaluation.Dto;
using ImportExcel.Queries;
using ImportExcel.UnitTests.Infrastructure.InMemory;
using IP_Web.Service.System.Interface;
using NSubstitute;
using Xunit;

namespace ImportExcel.IntegrationTests.EvaluationTests
{
    public class InstituionalEvaluationHandlerTests
    {
        [Fact]
        public void Handle_NullCommand_Throws()
        {
            var handler = CreateHandler(out _);

            Assert.Throws<ArgumentNullException>(() => handler.Handle(null));
        }

        [Fact]
        public void Handle_EmptyRows_Throws()
        {
            var handler = CreateHandler(out _);
            var command = new ImportInstituionalEvaluationsCommand(
                Enumerable.Empty<InstituionalEvaluationDto>(),
                "MOE",
                "2026-01-07");

            Assert.Throws<InvalidOperationException>(() => handler.Handle(command));
        }

        [Fact]
        public void Handle_ValidRows_WritesDataTableAndCommits()
        {
            var universityQuery = Substitute.For<IUniversityQueryService>();
            var sysSequence = Substitute.For<ISysSequenceService>();
            var viewModel = new UniversityViewModel(
                "BUILD",
                "SYSTEM",
                "UNI_KEY_0001",
                "0001",
                "Test University",
                "N",
                "CURRENT");

            universityQuery.Find(Arg.Any<string>(), Arg.Any<bool>()).Returns(viewModel);
            sysSequence.GetsysKey("SEQ_RPT", 2).Returns(new[] { "K1", "K2" });

            InMemoryUnitOfWork captured = null;
            Func<IUnitOfWork> unitOfWorkFactory = () => captured = new InMemoryUnitOfWork();

            var handler = new ImportInstituionalEvaluationsHandler(
                universityQuery,
                sysSequence,
                unitOfWorkFactory,
                new InstituionalEvaluationImportSpecification());

            var rows = new List<InstituionalEvaluationDto>
            {
                new InstituionalEvaluationDto
                {
                    Seq = 1,
                    Start = 2020,
                    End = 2024,
                    UniversityId = "0001",
                    UniversityName = "Test University",
                    Item = "ItemA",
                    Value = "V1"
                },
                new InstituionalEvaluationDto
                {
                    Seq = 2,
                    Start = 2021,
                    End = 2025,
                    UniversityId = "0001",
                    UniversityName = "Test University",
                    Item = "ItemB",
                    Value = "V2"
                }
            };

            var command = new ImportInstituionalEvaluationsCommand(
                rows,
                "MOE",
                "2026-01-07");

            handler.Handle(command);

            Assert.NotNull(captured);
            var table = Assert.Single(captured.CommittedTables);
            Assert.Equal("sird_institutional_evaluation", table.TableName);
            Assert.Equal(2, table.Rows.Count);

            var first = table.Rows[0];
            Assert.Equal("K1", first["institutional_evaluation_key"]);
            Assert.Equal(1, first["version"]);
            Assert.Equal(2020, first["cycle_start"]);
            Assert.Equal(2024, first["cycle_end"]);
            Assert.Equal(1, first["cycle_seq"]);
            Assert.Equal("UNI_KEY_0001", first["university_key"]);
            Assert.Equal("Test University", first["name"]);
            Assert.Equal("ItemA", first["category"]);
            Assert.Equal("V1", first["value"]);
            Assert.Equal("Y", first["HAVE_DATA"]);
            Assert.Equal("N", first["ACTIVE"]);
            Assert.Equal("2026-01-07", first["TRX_DATE"]);
            Assert.Equal("Robot", first["TRX_USER_KEY"]);
            Assert.Equal(1, first["TRX_USER_SERIAL_KEY"]);

            var second = table.Rows[1];
            Assert.Equal("K2", second["institutional_evaluation_key"]);
            Assert.Equal(2, second["cycle_seq"]);
            Assert.Equal("ItemB", second["category"]);
            Assert.Equal("V2", second["value"]);
        }

        private static ImportInstituionalEvaluationsHandler CreateHandler(out InMemoryUnitOfWork unitOfWork)
        {
            var universityQuery = Substitute.For<IUniversityQueryService>();
            var sysSequence = Substitute.For<ISysSequenceService>();
            var localUnitOfWork = new InMemoryUnitOfWork();
            unitOfWork = localUnitOfWork;

            return new ImportInstituionalEvaluationsHandler(
                universityQuery,
                sysSequence,
                () => localUnitOfWork,
                new InstituionalEvaluationImportSpecification());
        }
    }
}
