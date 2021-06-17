using System.Security.Cryptography.X509Certificates;
using System.Collections;
using System.Collections.Generic;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.Kernel;
using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.Validations;
using IP.Universities.Domain.Event;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{

    public class Organize : AggregateRoot
    {
        public AcademicYear Year { get; private set; }
        public Category Category => Category.FromName(_category);
        private string _category;

        public EducationSystem EducationSystem => EducationSystem.FromName(_educationSystem);

        private string _educationSystem;

        public ExternalId ExternalId { get; private set; }

        public StatId StatId{ get; private set;}

        public ChtName ChtName { get; private set; }

        public EngName EngName { get; private set; }

        public WebAddress Url { get; private set; }

        public Comment Comment { get; private set; }

        public OperationState State { get; private set; }

        private List<History> _history;
        public IEnumerable<History> History => _history.AsReadOnly();

        protected Organize()
        {
            _history = new List<History>();
        }

        public Organize(string year,
            string externalId,
            string category,
            string edu,
            string statId):this()
        {
            Year =AcademicYear.FromString(year);
            ExternalId = ExternalId.FromString(externalId);
            _category =category;
            _educationSystem =edu;
            StatId = StatId.University(statId);
            State=OperationState.InActive;
        }

        internal Organize SetChineseName(string name)
        {
            ChtName = ChtName.FromString(name);
            return this;
        }

        internal Organize SetEnglishName(string name)
        {
            EngName=EngName.FromString(name);
            return this;
        }

        internal Organize SetUrl(string url)
        {
            Url = WebAddress.FromString(url);
            return this;
        }

        internal Organize SetComment(string content)
        {
            Comment = Comment.FromString(content,800);
            return this;
        }

        public static Organize New(string year,
             string externalId,string statId,
             string category,string education,
             string chtName,string engName,
             string url,string comment)
             =>new Organize(year, externalId, category, education, statId)
                .SetChineseName(chtName)
                .SetEnglishName(engName)
                .SetUrl(url)
                .SetComment(comment);

        public void RequestToPublish() 
            =>Apply(new OrganizeSendToReview(this.Id));
        public void Publish()
            =>Apply(new OrganizePublished(this.Id));
        public void AddHistory(string mileStone, string date, string comment)
            => Apply(new HistoryCreated(mileStone, date, comment));

        protected override void When(INotification @event)
        {
            switch(@event)
            {
                case OrganizeSendToReview e:
                    State = OperationState.PendingforReview;
                    break;
                case OrganizePublished e:
                    State = OperationState.Active;
                    break;
                case HistoryCreated e:
                    var newHistory = new History(Apply);
                    ApplyToEntity(newHistory, e);
                    _history.Add(newHistory);
                    break;
            }
        }

        protected override void EnsureValidState()
        {
            var valid = new OrganizeValidation(this);
            valid.Validate();
        }
    }
}