using System.Diagnostics.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.Kernel;
using IP.Universities.Domain.Event;
using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.AggregateModels
{
    public enum OperationState
    {
        InActive,
        PendingforReview,
        Active
    }
    public class University:AggregateRoot
    {
        private string _universityKey;
        /// <summary>
        /// 唯一識別碼
        /// </summary>
        /// <value></value>
        public string UniversityKey => _universityKey;
        /// <summary>
        /// 設立別
        /// </summary>
        /// <value></value>
        public Category Category => Category.FromName(_category);
        private string _category;

        /// <summary>
        /// 體系
        /// </summary>
        /// <value></value>
        public EducationSystem EducationSystem => EducationSystem.FromName(_educationSystem);

        private string _educationSystem;

        /// <summary>
        /// 父節點識別碼
        /// </summary>
        /// <value>併校、重組時，該識別碼會寫入新學校識別碼</value>
        public string ParentId { get; private set; }
        /// <summary>
        /// 校務資料庫學校識別碼
        /// </summary>
        /// <value></value>
        public string ExternalId { get; private set; }
        /// <summary>
        /// 統計處識別碼
        /// </summary>
        /// <value></value>
        public StatId StatId { get; private set; }
        /// <summary>
        /// 學校中文名稱
        /// </summary>
        /// <value></value>
        public ChtName ChtName { get; private set; }
        /// <summary>
        /// 學校英文名稱
        /// </summary>
        /// <value></value>

        public EngName EngName { get; private set; }
        /// <summary>
        /// 經營狀態
        /// </summary>
        /// <value></value>
        public MileStone MileStone => MileStone.FromName(_mileStone);

        private string _mileStone;

        public OperationState State { get; private set; }

        // private Information _information;

        // public Information Information => _information;

        // private List<Location> _locations;

        // public IEnumerable<Location> Locations => _locations.AsReadOnly();

        protected University()
        {
            // _locations = new List<Location>();
        }
        public University(
            Category category,
            EducationSystem educationSystem,
            string statId,
            ChtName chtName,
            EngName engName) : this()
        {
            _category = category.Name;
            _educationSystem=educationSystem.Name;
            StatId = StatId.University(statId);
            ChtName = chtName;
            EngName = engName;
            _mileStone = MileStone.Current.Name;
            _universityKey = $"{Category.Id}-{EducationSystem.Id}-{StatId}";
        }

        public static University New(Category category,
        EducationSystem educationSystem,
        string statId,
        ChtName chtName,
        EngName engName)
        {
            var university = new University(
                category,
                educationSystem,
                statId,
                chtName,
                engName);
            university.AddDomainEvent(new UniversityCreated(
                university.StatId,
                university.Category.Name,
                university.EducationSystem.Name,
                university.ChtName,
                university.EngName));
            return university;
        }

        // public void AddNewInformation(string comment,string url)
        // {
        //     var info=new Information(this.StatId, comment, url);
        //     if (_information == null)
        //         _information = info;
        //     if (!_information.Equals(new Information(this.StatId, comment, url)))
        //         _information = info;
        // }

        // public void AddLocation(Location location)
        // {
        //     if (!_locations.Any(x => x.Name == location.Name))
        //     {
        //         location.UniversityStatId = this.StatId;
        //         _locations.Add(location);
        //     }
        // }

        public void Recode(string statId,string universityKey=null)
        {
            if(string.IsNullOrEmpty(universityKey))
            {
                UpdateStatId(statId);
                return;
            }
            _mileStone = MileStone.Recode.Name;
            ParentId=universityKey;
            AddDomainEvent(new UniversityRecoded(this, universityKey, statId));
        }

        private void UpdateStatId(string statId)
        {
            StatId = StatId.University(statId);
            AddDomainEvent(new UniversityStatIdUpdated(statId));
        }

        public void SourceBinding(string externalId)
        {
            ExternalId = externalId;
            AddDomainEvent(new UniversityDataSourceBound(Id, externalId));
        }

        public void UpdateName(string chtName, string engName)
        {
            this.ChtName = ChtName.FromString(chtName);
            this.EngName = EngName.FromString(engName);
            AddDomainEvent(new UniversityRenamed(Id,chtName,engName));
        }

        public void MergeWith(University university)
        {
            _mileStone = MileStone.Mergered.Name;
            ParentId=university.UniversityKey;
            AddDomainEvent(new UniversityMergered(university));
        }

        public void ReorganizeTo(University newUniversity)
        {
            _mileStone = MileStone.Reorganized.Name;
            ParentId=newUniversity.UniversityKey;
            AddDomainEvent(new UniversityReorganized(newUniversity));
        }
        
        public void Close()
        {
            _mileStone = MileStone.Close.Name;
            AddDomainEvent(new UniversityClosed(this));
        }

        // public IEnumerable<University> Merge(University[] oldUniversities)
        // {
        //     foreach (var university in oldUniversities)
        //     {
        //         university.ChangeState(MileStone.Mergered);
        //         university.ParentId = this.UniversityKey;
        //     }
        //     oldUniversities.ToList()
        //         .ForEach(x =>
        //         {
        //             x.ChangeState(MileStone.Mergered);
        //             x.SetParentId(this.UniversityKey);
        //         });
        //     return oldUniversities;
        // }
        protected override void When(INotification @event)
        {
            switch(@event)
            {
                case UniversityCreated e:
                    _category = Category.FromName(e.Category).Name;
                    _educationSystem = EducationSystem.FromName(e.EducationSystem).Name;
                    StatId = StatId.University(e.StatId);
                    ChtName = ChtName.FromString(e.ChtName);
                    EngName = EngName.FromString(e.EngName);
                    _mileStone = MileStone.Current.Name;
                    break;
                case UniversityRenamed e:
                    ChtName=ChtName.FromString(e.ChtName);
                    EngName = EngName.FromString(e.EngName);
                    break;
                case UniversityRecoded e:
                    _mileStone = MileStone.Recode.Name;
                    break;
                case UniversityClosed e:
                    _mileStone = MileStone.Close.Name;
                    break;
                case UniversityReorganized e:
                    _mileStone = MileStone.Reorganized.Name;
                    break;
                case UniversityMergered e:
                    _mileStone = MileStone.Mergered.Name;
                    break;
            }
        }

        protected override void EnsureValidState()
        {
            throw new NotImplementedException();
        }
    }
}