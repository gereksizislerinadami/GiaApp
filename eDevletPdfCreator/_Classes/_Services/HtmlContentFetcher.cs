using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

namespace eDevletPdfCreator._Classes._Services
{
    /// <summary>
    /// WebView2 cookie'leriyle HTML içeriği string olarak getirme.
    /// </summary>
    internal sealed class HtmlContentFetcher
    {
        public async Task<string> FetchHtmlWithWebViewCookiesAsync(CoreWebView2 coreWebView2, Uri uri)
        {
            if (coreWebView2 == null) throw new ArgumentNullException(nameof(coreWebView2));
            if (uri == null) throw new ArgumentNullException(nameof(uri));

            using var httpClient = await CookieHttpClientFactory.CreateHttpClientFromWebViewAsync(coreWebView2, uri);

            using var response = await httpClient.GetAsync(uri);
            response.EnsureSuccessStatusCode();

            // Not: Gerekirse ReadAsByteArrayAsync + encoding tespiti eklenebilir.
            return await response.Content.ReadAsStringAsync();
        }
    }
}
