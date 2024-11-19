using ImportExcel.Report;
using Xunit;

namespace Infrastructure.Shared.Report
{

    public class ReportSpec
    {
        [Fact]
        public void Test_CreateNew_ReportRow()
        {
            // Given
            var entity = FakeEntity.CreateNew("112", "0001", "123123", "測試學系", "2");
            var rowIndex = 1;
            // When
            var row = new TestReportRow(rowIndex, entity);
            // Then
            Assert.Equal(rowIndex, row.RowIndex);
            Assert.Equal(entity, row.Row);
        }

        [Fact]
        public void Test_Row_Valid()
        {
            // Given
            var entity = FakeEntity.CreateNew("112", "0001", "123123", "測試學系", "2");
            var rowIndex = 1;
            var row = new TestReportRow(rowIndex,entity);
            // When
            row.Validate();
            // Then
            Assert.True(row.IsValid);
            Assert.Empty(row.Errors);
        }

        [Fact]
        public void Test_Row_Invalid()
        {
            // Given
            var entity = FakeEntity.CreateNew("112", "00012", "123123", "測試學系", "2");
            var rowIndex = 1;
            var row = new TestReportRow(rowIndex, entity);
            // When
            row.Validate();
            // Then
            Assert.False(row.IsValid);
            Assert.NotEmpty(row.Errors);
        }

        [Fact]
        public void Test_Row_Additional_Invalid()
        {
            // Given
            // the custom rule is that the department name is "測試學系" and the count is 1
            var entity = FakeEntity.CreateNew("112", "0001", "123123", "測試學系", "1");
            var rowIndex = 1;
            var row = new TestReportRow(rowIndex, entity);
            // When
            row.Validate();
            // Then
            Assert.False(row.IsValid);
            Assert.NotEmpty(row.Errors);
        }
    }
}
