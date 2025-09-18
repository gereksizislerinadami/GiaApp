using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

namespace eDevletPdfCreator._Classes._Services
{
    internal static class CookieHttpClientFactory
    {
        /// <summary>
        /// WebView2 içindeki ilgili URI için cookie'leri alıp, CookieContainer ile yapılandırılmış bir HttpClient döner.
        /// </summary>
        public static async Task<HttpClient> CreateHttpClientFromWebViewAsync(CoreWebView2 coreWebView2, Uri uri)
        {
            if (coreWebView2 == null) throw new ArgumentNullException(nameof(coreWebView2));
            if (uri == null) throw new ArgumentNullException(nameof(uri));

            var cookieContainer = new CookieContainer();

            try
            {
                // WebView2 CookieManager'dan cookie'leri al
                var webCookies = await coreWebView2.CookieManager.GetCookiesAsync(uri.ToString());

                foreach (var wc in webCookies)
                {
                    try
                    {
                        // CoreWebView2Cookie -> System.Net.Cookie dönüşümü
                        var domain = wc.Domain ?? uri.Host;
                        // WebView2 cookie domain'leri ".domain" şeklinde gelebilir; Cookie ctor bu formatı kabul eder ama
                        // bazı durumlarda baştaki '.' alınması ihtiyacı olabilir.
                        var netCookie = new Cookie(wc.Name, wc.Value, wc.Path ?? "/", domain.TrimStart('.'));

                        // Expires bilgisi varsa ayarla (CoreWebView2Cookie.Expires Nullable olabilir)
                        try
                        {
                            netCookie.Expires = wc.Expires;
                        }
                        catch
                        {
                            // ignore if not present
                        }

                        // HttpOnly/Secure bayraklarını uygula (Cookie sınıfında HttpOnly/Secure set edilebilir)
                        try { netCookie.HttpOnly = wc.IsHttpOnly; } catch { }
                        try { netCookie.Secure = wc.IsSecure; } catch { }

                        cookieContainer.Add(uri, netCookie);
                    }
                    catch
                    {
                        // Tek bir cookie hatası tüm işlemi bozmasın
                        continue;
                    }
                }
            }
            catch
            {
                // Cookie alma başarısızsa boş CookieContainer ile devam ederiz
            }

            var handler = new HttpClientHandler
            {
                CookieContainer = cookieContainer,
                UseCookies = true,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            // Eğer site https ise TLS/SSL ayarları vs. default handler ile yeterli olur.
            return new HttpClient(handler, disposeHandler: true)
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
        }
    }
}
