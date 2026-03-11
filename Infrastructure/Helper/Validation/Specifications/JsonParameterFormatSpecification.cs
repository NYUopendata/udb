using Infrastructure.Helper.Validation.Interface;
using Newtonsoft.Json.Linq;

namespace Infrastructure.Helper.Validation.Specifications
{
    public class JsonParameterFormatSpecification : ISpecification<string>
    {
        public bool IsSatisfiedBy(string parameter)
        {
            if (string.IsNullOrWhiteSpace(parameter))
                return false;
            try
            {
                var token = JToken.Parse(parameter);
                return token is JObject;
            }
            catch
            {
                return false;
            }
        }
    }
}
