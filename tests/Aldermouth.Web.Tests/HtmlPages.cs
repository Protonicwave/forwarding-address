using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace Aldermouth.Web.Tests;

public static class HtmlPages
{
    public static async Task<IDocument> Open(this HttpClient client, string address) =>
        new HtmlParser().ParseDocument(await client.GetStringAsync(address));

    public static string[] Texts(this IParentNode parent, string selector) =>
        [.. parent.QuerySelectorAll(selector).Select(element => element.TextContent.Replace('\u00a0', ' ').Trim())];
}
