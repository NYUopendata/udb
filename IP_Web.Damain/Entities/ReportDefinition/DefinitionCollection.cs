using IP_Web.Domain.Entities.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.ReportDefinition
{
    public interface IDefinitionCollection
    {
        Dictionary<string, List<IStatDefinition>> VersionList { get; }

        void AddVersion(string version, List<IStatDefinition> definitionList);

        List<IStatDefinition> GetVersion(string version);

        List<IStatDefinition> GetVersion(bool isAuthenticated);

        void ExportDefinition(List<IStatDefinition> definitionList, ref List<string> definition);

        string[] ExportDefinitionArray(bool isAuthenticated);
    }

    public class DefinitionCollection : IDefinitionCollection
    {
        private Dictionary<string, List<IStatDefinition>> _versionList { get; set; }

        public Dictionary<string, List<IStatDefinition>> VersionList => _versionList;

        public string Version { get; set; }

        public DefinitionCollection()
        {
            _versionList = new Dictionary<string, List<IStatDefinition>>();
        }

        public void AddVersion(string version, List<IStatDefinition> definitionList)
        {
            if (!_versionList.Keys.Contains(version))
                _versionList.Add(version, definitionList);
        }

        public List<IStatDefinition> GetVersion(string version)
        {
            return _versionList.Where(x => x.Key.Equals(version)).SingleOrDefault().Value;
        }

        public List<IStatDefinition> GetVersion(bool isAuthenticated)
        {
            string version = "Current";
            if (isAuthenticated)
                if (_versionList.Keys.Contains("Test"))
                    version = "Test";
            return _versionList.Where(x => x.Key.Equals(version)).SingleOrDefault().Value;
        }

        public void ExportDefinition(List<IStatDefinition> definitionList, ref List<string> definition)
        {
            if (definitionList != null)
            {
                foreach (var item in definitionList)
                {
                    definition.Add($"{item.Title}{item.Content}");
                    ExportDefinition(item.DefinitionList, ref definition);
                }
            }
        }

        public IEnumerable<IStatDefinition> ExportDefinition(List<IStatDefinition> definitionList)
        {
            List<IStatDefinition> totalDefinitionList = new List<IStatDefinition>();
            foreach (IStatDefinition item in definitionList)
            {
                GetAllChildDefinitions(item);
            }
            return totalDefinitionList;
            void GetAllChildDefinitions(IStatDefinition item)
            {
                totalDefinitionList.Add(item);
                foreach (IStatDefinition subDefinition in item.DefinitionList)
                {
                    GetAllChildDefinitions(subDefinition);
                }
            }
        }

        public string[] ExportDefinitionArray(bool isAuthenticated)
        {
            var definitionList = ExportDefinition(GetVersion(isAuthenticated));
            return definitionList.Select(x => x.Title + x.Content).ToArray();
        }
    }
}