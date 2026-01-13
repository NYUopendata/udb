using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears;
using ImportExcel.Queries;
using System;

namespace ImportExcel.UnitTests.TestData
{
    // Uses FullTimeTeacherArrears until a DTO is introduced for this report.
    public class FullTimeTeacherArrearsDtoBuilder
    {
        private string _year = "111";
        private string _semester = "1";
        private string _periodKey = "PERIOD_KEY_111_1";
        private string _universityId = "0001";
        private string _universityName = "Test University";
        private string _universityKey = "UNIV_KEY_0001";
        private string _buildType = "U";
        private string _educationSystem = "D";
        private string _universityState = "CURRENT";
        private bool _universityIsOld;
        private string _departmentId = "D001";
        private string _departmentName = "Test Department";
        private string _name = "Test Teacher";
        private string _hasBackPay = "N";
        private string _date = "-";
        private string _reason = "-";
        private string _dataSource = "HEDB";
        private string _rowKey = "ROW_KEY_0001";
        private int _serialKey = 1;

        public FullTimeTeacherArrearsDtoBuilder WithYear(string year)
        {
            _year = year;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithSemester(string semester)
        {
            _semester = semester;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithPeriodKey(string periodKey)
        {
            _periodKey = periodKey;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithUniversityId(string universityId)
        {
            _universityId = universityId;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithUniversityName(string universityName)
        {
            _universityName = universityName;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithUniversityKey(string universityKey)
        {
            _universityKey = universityKey;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithUniversityIsOld(bool isOld)
        {
            _universityIsOld = isOld;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithUniversityState(string state)
        {
            _universityState = state;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithBuildType(string buildType)
        {
            _buildType = buildType;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithEducationSystem(string educationSystem)
        {
            _educationSystem = educationSystem;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithDepartmentId(string departmentId)
        {
            _departmentId = departmentId;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithDepartmentName(string departmentName)
        {
            _departmentName = departmentName;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithHasBackPay(string hasBackPay)
        {
            _hasBackPay = hasBackPay;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithDate(string date)
        {
            _date = date;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithReason(string reason)
        {
            _reason = reason;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithDataSource(string dataSource)
        {
            _dataSource = dataSource;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithRowKey(string rowKey)
        {
            _rowKey = rowKey;
            return this;
        }

        public FullTimeTeacherArrearsDtoBuilder WithSerialKey(int serialKey)
        {
            _serialKey = serialKey;
            return this;
        }

        public FullTimeTeacherArrears Build()
        {
            return new FullTimeTeacherArrears
            {
                FullTeacherArrearsKey = _rowKey,
                FullTeacherArrearsSerialKey = _serialKey,
                DataSource = _dataSource,
                Period = CreatePeriod(_year, _semester, _periodKey),
                University = CreateUniversity(_universityId, _universityName, _universityKey, _buildType, _educationSystem, _universityIsOld, _universityState),
                Department = AcademicDepartment.FromString(_departmentId, _departmentName),
                Name = _name,
                HasBackPay = YesOrNo.FromString(_hasBackPay),
                Date = _date,
                Reason = _reason
            };
        }

        private static Period CreatePeriod(string year, string semester, string periodKey)
        {
            var normalizedSemester = NormalizeSemester(semester);
            var periodQueryService = new FixedPeriodQueryService(year, normalizedSemester, periodKey);
            return Period.FromString(year, semester, periodQueryService);
        }

        private static UniversityInfo CreateUniversity(
            string universityId,
            string universityName,
            string universityKey,
            string buildType,
            string educationSystem,
            bool isOld,
            string state)
        {
            var normalizedId = (universityId ?? string.Empty).PadLeft(4, '0');
            var model = new UniversityViewModel(
                buildType,
                educationSystem,
                universityKey,
                normalizedId,
                universityName,
                isOld ? "Y" : "N",
                state);
            return UniversityInfo.FromString(model);
        }

        private sealed class FixedPeriodQueryService : IPeriodQueryService
        {
            private readonly string _year;
            private readonly string _semester;
            private readonly string _periodKey;

            public FixedPeriodQueryService(string year, string semester, string periodKey)
            {
                _year = year;
                _semester = semester;
                _periodKey = periodKey;
            }

            public PeriodViewModel Find(string year, string semester)
            {
                if (!string.Equals(year, _year, StringComparison.Ordinal) ||
                    !string.Equals(semester, _semester, StringComparison.Ordinal))
                {
                    return null;
                }

                return new PeriodViewModel(_periodKey, _year, _semester);
            }
        }

        private static string NormalizeSemester(string semester)
        {
            switch (semester)
            {
                case "\u4e0a":
                    return "1";
                case "\u4e0b":
                    return "2";
                default:
                    return semester;
            }
        }
    }
}
