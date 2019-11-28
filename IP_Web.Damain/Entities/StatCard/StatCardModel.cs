using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using IP_Web.Domain.Entities.StatCard.StatCardItem;
using IP_Web.Domain.Entities.StatCard.StatCardItem.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.Entities.StatCard
{
    public abstract class StatCardModel : IStatCardModel
    {
        public StatCardModel()
        {
            _sampleList = new List<ISataCardItem>();
        }

        public StatCardModel(IEnumerable<IOpenDataSampleData> population, string elementId)
        {
            _sampleList = new List<ISataCardItem>();
            OrigenalPopulation = population;
            _elementId = elementId;
            if (population != null && population.Count() > 0)
            {
                CurrentPeriod = OrigenalPopulation.Max(x => x.Year);
                if (population.Any(x => x.ObjectId.Equals(_elementId)&&x.Year.Equals(CurrentPeriod))) HaveTargetData = true;
            }
        }

        public string CurrentObjectId => _elementId;
        private string _elementId { get; set; }
        public string AlertMessage { get; set; }

        public string CardTitle
        {
            get
            {
                if (string.IsNullOrEmpty(CurrentPeriod.ToString()) && string.IsNullOrEmpty(ReportName))
                    return "未設定名稱與年度";
                else
                {
                    string yearTitle;
                    if(HaveTargetData)
                    {
                        if (IsFiscalYear)
                            yearTitle = "年度";
                        else
                            yearTitle = "學年度";
                        return $"{CurrentPeriod}{yearTitle}{ReportName}";
                    }
                    else
                        return $"{ReportName}";
                }

            }
        }

        public string Definition { get; set; }
        public string ReportName { get; set; }
        public int CurrentPeriod { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string ParameterRequest { get; set; }
        public bool HaveTargetData { get; set; }
        private bool _isMutiItem { get; set; }
        public bool IsMutiItem => _isMutiItem;
        public string UnitOfMeasurement { get; set; }
        public StatCardType CardType => _cardType;
        private StatCardType _cardType { get; set; }
        private List<ISataCardItem> _sampleList { get; set; }
        public List<ISataCardItem> SampleList => _sampleList;
        public IEnumerable<IOpenDataSampleData> OrigenalPopulation { get; set; }
        public bool UnableToSummary { get; set; }
        public bool IsFiscalYear { get ; set ; }

        public void AddSampleData(IEnumerable<IOpenDataSampleData> sample, string objectId)
        {
            OpenDataItem statCard = new OpenDataItem(sample, objectId);
            statCard.CreateCurrentYearSource(this.CurrentPeriod);
            statCard.CreateLastYearSource(this.CurrentPeriod);
            _sampleList.Add(statCard);
            if (_sampleList.Count > 1)
                _isMutiItem = true;
        }

        public void AddSampleData(IEnumerable<IOpenDataSampleData> sample, string objectId, string itemName)
        {
            OpenDataItem statCard = new OpenDataItem(sample, objectId, itemName);
            statCard.CreateCurrentYearSource(this.CurrentPeriod);
            statCard.CreateLastYearSource(this.CurrentPeriod);
            _sampleList.Add(statCard);
            if (_sampleList.Count > 1)
                _isMutiItem = true;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sample">樣本數據</param>
        /// <param name="objectId">樣本數據Primary Key</param>
        /// <param name="itemName">項目名稱</param>
        /// <param name="unitOfMeasurement">單位</param>
        public void AddSampleData(IEnumerable<IOpenDataSampleData> sample, string objectId, string itemName, string unitOfMeasurement)
        {
            OpenDataItem statCard = new OpenDataItem(sample, objectId, itemName);
            statCard.UnitOfMeasurement = unitOfMeasurement;
            statCard.CreateCurrentYearSource(this.CurrentPeriod);
            statCard.CreateLastYearSource(this.CurrentPeriod);
            _sampleList.Add(statCard);
            if (_sampleList.Count > 1)
                _isMutiItem = true;
        }
    }
}