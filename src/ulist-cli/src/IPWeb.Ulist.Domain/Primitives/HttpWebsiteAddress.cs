namespace IPWeb.Ulist.Domain.Primitives;

/// <summary>可供網頁可達性檢查的HTTP／HTTPS網址；不接受其他協定或內嵌帳密。</summary>
public sealed class HttpWebsiteAddress
{
    public Uri Uri { get; }
    private HttpWebsiteAddress(Uri uri) => Uri = uri;

    public static HttpWebsiteAddress? Parse(string value)
    {
        if (!System.Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https") || uri.Host.Length == 0 || uri.UserInfo.Length != 0)
            return null;
        return new(new UriBuilder(uri) { Fragment = "" }.Uri);
    }
}
