using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

namespace eDevletPdfCreator._Classes._Services
{
    internal sealed class HtmlFetchService
    {
        /// <summary>
        /// Belirtilen URI'ye WebView2 cookie'leriyle istek atar ve gelen HTML'i destinationPath'e yazar.
        /// </summary>
        public async Task DownloadHtmlWithWebViewCookiesAsync(CoreWebView2 coreWebView2, Uri uri, string destinationPath)
        {
            if (coreWebView2 == null) throw new ArgumentNullException(nameof(coreWebView2));
            if (uri == null) throw new ArgumentNullException(nameof(uri));
            if (string.IsNullOrWhiteSpace(destinationPath)) throw new ArgumentNullException(nameof(destinationPath));

            using var httpClient = await CookieHttpClientFactory.CreateHttpClientFromWebViewAsync(coreWebView2, uri);

            using var response = await httpClient.GetAsync(uri);
            response.EnsureSuccessStatusCode();

            // İçeriği UTF-8 string olarak al (sunucu farklı encoding dönebilir; ihtiyaç halinde encoding tespiti ekle)
            var content = await response.Content.ReadAsStringAsync();

            // Dosyaya yazarız (varsayım: masaüstü yolu geçerli ve yazılabilir)
            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath) ?? Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
            await File.WriteAllTextAsync(destinationPath, content, System.Text.Encoding.UTF8);
        }
    }
}