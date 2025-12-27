using ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.Commands;
using ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.AggregateModel
{
    public sealed class MemberOfTheBoardRelativesByBloodReport
    {
        public IEnumerable<MemberOfTheBoardRelativeByBlood> Rows => _rows.AsReadOnly();
        public List<MemberOfTheBoardRelativeByBlood> _rows;
        private Agent_Conn _agentRepository;
        private IUniversityQueryService _university;


        internal MemberOfTheBoardRelativesByBloodReport(IUniversityQueryService university,Agent_Conn agentRepository)
        {
            _rows = new List<MemberOfTheBoardRelativeByBlood>();
            _agentRepository = agentRepository;
            _university = university;
        }

        public static MemberOfTheBoardRelativesByBloodReport CreateNew(IUniversityQueryService university, Agent_Conn agentRepository) 
                => new MemberOfTheBoardRelativesByBloodReport(university, agentRepository);

        public void AddDataRow(AddMemberOfTheBoardRelativeByBloodCommand command)
        {
            var entity = MemberOfTheBoardRelativeByBlood.CreateNew(AcademicYear.FromValue(command.Year), UniversityInfo.FromString(command.UniversityId, _university), Count.FromString(command.Count));
            if(entity.IsValid())
                _rows.Add(entity);
        }

        public void BatchInsert(BatchInsertMemberOfTheBoardRelativeByBloodCommand command)
        {
            BatchInsertMemberOfTheBoardRelativeByBloodCommandCommandHandler batchInsert = new BatchInsertMemberOfTheBoardRelativeByBloodCommandCommandHandler(_agentRepository);
            batchInsert.Handle(command);
        }
    }
}
