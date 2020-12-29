using System.Security.Cryptography.X509Certificates;
using System;
using System.Collections.Generic;
using System.Linq;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.Entities
{
    public class University:Entity,IAggregateRoot
    {
        /// <summary>
        /// 唯一識別碼
        /// </summary>
        /// <value></value>
        public string UniversityKey { get; set; }
        /// <summary>
        /// 設立別
        /// </summary>
        /// <value></value>
        public Category Category { get; private set; }

        private int _categoryId;

        /// <summary>
        /// 體系
        /// </summary>
        /// <value></value>
        public EducationSystem EducationSystem { get; private set; }

        private int _educationSystemId;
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
        public string StatId { get; private set; }
        /// <summary>
        /// 學校中文名稱
        /// </summary>
        /// <value></value>
        public string ChtName { get; private set; }
        /// <summary>
        /// 學校英文名稱
        /// </summary>
        /// <value></value>

        public string EngName { get; private set; }
        /// <summary>
        /// 經營狀態
        /// </summary>
        /// <value></value>
        public UniversityState State { get; private set; }

        private int _StateId;

        private Information _information;

        public Information Information => _information;

        private List<Location> _locations;

        public IEnumerable<Location> Locations => _locations.AsReadOnly();

        protected University()
        {
            _locations = new List<Location>();
        }
        public University(Category category, EducationSystem educationSystem
        , string externalId, string statId
        ,string chtName,string engName=null) : this()
        {
            Category = category;
            EducationSystem = educationSystem;
            ExternalId = externalId;
            StatId = statId;
            ChtName = chtName;
            EngName = engName;
            State = UniversityState.Current;
        }

        public static University CreateNew(
            Category category, EducationSystem educationSystem
        , string externalId, string statId
        , string chtName, string engName = null) => new University(category, educationSystem
        , externalId, statId, chtName, engName);

        public void AddNewInformation(string comment,string url)
        {
            var info=new Information(this.StatId, comment, url);
            if (_information == null)
                _information = info;
            if (!_information.Equals(new Information(this.StatId, comment, url)))
                _information = info;
        }

        public void AddLocation(Location location)
        {
            if (!_locations.Any(x => x.Name == location.Name))
            {
                location.UniversityStatId = this.StatId;
                _locations.Add(location);
            }
        }

        public IEnumerable<University> Merge(University[] oldUniversities)
        {
            foreach (var university in oldUniversities)
            {
                university.ChangeState(UniversityState.Mergered);
                university.ParentId = this.UniversityKey;
            }
            oldUniversities.ToList()
                .ForEach(x =>
                {
                    x.ChangeState(UniversityState.Mergered);
                    x.SetParentId(this.UniversityKey);
                });
            // List<University> mergedList = new List<University>();
            // mergedList.AddRange(oldUniversities);
            return oldUniversities;
        }

        public University Reorganize(University newUniversity)
        {
            this.SetParentId(newUniversity.UniversityKey);
            this.ChangeState(UniversityState.Reorganized);
            return this;
        }

        public University Rename(string chtName, string @engName=null)
        {
            if (string.IsNullOrEmpty(chtName))
                throw new ArgumentNullException(nameof(chtName));
            this.ChtName = chtName;
            if (!string.IsNullOrEmpty(engName))
                this.EngName = engName;
            return this;
        }

        public University Recode(string statId)
        {
            this.StatId = statId;
            return this;
        }

        public University Close()
        {
            ChangeState(UniversityState.Close);
            return this;
        }

        private void SetParentId(string id)
        {
            ParentId = id;
        }

        private void ChangeState(UniversityState state)
        {
            State = state;
        }
    }
}