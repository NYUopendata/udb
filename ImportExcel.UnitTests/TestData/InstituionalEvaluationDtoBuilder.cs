using ImportExcel.OpenDataInputModel.Evaluation.Dto;

namespace ImportExcel.UnitTests.TestData
{
    public class InstituionalEvaluationDtoBuilder
    {
        private int _seq = 1;
        private int _start = 2020;
        private int _end = 2024;
        private string _universityId = "0001";
        private string _universityName = "Test University";
        private string _item = "Test Item";
        private string _value = "1";

        public InstituionalEvaluationDtoBuilder WithSeq(int seq)
        {
            _seq = seq;
            return this;
        }

        public InstituionalEvaluationDtoBuilder WithStart(int start)
        {
            _start = start;
            return this;
        }

        public InstituionalEvaluationDtoBuilder WithEnd(int end)
        {
            _end = end;
            return this;
        }

        public InstituionalEvaluationDtoBuilder WithUniversityId(string universityId)
        {
            _universityId = universityId;
            return this;
        }

        public InstituionalEvaluationDtoBuilder WithUniversityName(string universityName)
        {
            _universityName = universityName;
            return this;
        }

        public InstituionalEvaluationDtoBuilder WithItem(string item)
        {
            _item = item;
            return this;
        }

        public InstituionalEvaluationDtoBuilder WithValue(string value)
        {
            _value = value;
            return this;
        }

        public InstituionalEvaluationDto Build()
        {
            return new InstituionalEvaluationDto
            {
                Seq = _seq,
                Start = _start,
                End = _end,
                UniversityId = _universityId,
                UniversityName = _universityName,
                Item = _item,
                Value = _value
            };
        }
    }
}
