using System.Collections;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{
    public class Organize:Entity
    {
        public AcademicYear Year { get; private set; }

        public ExternalId ExternalId{ get; private set; }

        public Category Category => Category.FromName(_category);
        private string _category;

        public EducationSystem EducationSystem => EducationSystem.FromName(_educationSystem);

        private string _educationSystem;

        public ChtName ChtName { get; private set;}

        public EngName EngName { get; private set;}

        public WebAddress Url { get; private set;}

        public Comment Comment { get; private set;}

        private List<History> _history;
        public IEnumerable<History> History => _history.AsReadOnly();


    }
}