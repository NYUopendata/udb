// Compile-time substitute only. A probe must never read deployed configuration.
namespace System.Configuration;

internal static class ConfigurationManager
{
    public static System.Collections.Specialized.NameValueCollection AppSettings =>
        throw new InvalidOperationException("Deployed configuration is unavailable in this isolated probe.");
}
