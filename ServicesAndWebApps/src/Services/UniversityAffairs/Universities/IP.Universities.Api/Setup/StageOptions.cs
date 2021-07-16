using System.Collections.Generic;

namespace IP.Universities.Api.Setup
{
    public sealed class StageOptions
    {
        public const string Stage = "Stages";

        public string Action { get; set; }

        public List<StageProfile> Profiles { get; set; }
    }

    public sealed class StageProfile
    {
        public string Name { get; set; }
        public string  ConnectionString { get; set; }
    }
}