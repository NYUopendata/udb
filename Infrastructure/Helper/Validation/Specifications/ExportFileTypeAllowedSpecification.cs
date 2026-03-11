using Infrastructure.Helper.Validation.Interface;

namespace Infrastructure.Helper.Validation.Specifications
{
    public class ExportFileTypeAllowedSpecification : ISpecification<string>
    {
        private static readonly string[] AllowedTypes = { "xlsx", "ods", "csv" };

        public bool IsSatisfiedBy(string fileType)
        {
            if (string.IsNullOrWhiteSpace(fileType))
                return false;
            var lower = fileType.ToLowerInvariant();
            foreach (var t in AllowedTypes)
                if (t == lower) return true;
            return false;
        }
    }
}
