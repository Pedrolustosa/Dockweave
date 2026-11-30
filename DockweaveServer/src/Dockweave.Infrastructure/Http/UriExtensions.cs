namespace Dockweave.Infrastructure.Http;

public static class UriExtensions
{
    public static Uri ToBaseUri(this string url)
    {
        return new Uri(url.EndsWith('/') ? url : url + "/", UriKind.Absolute);
    }
}
