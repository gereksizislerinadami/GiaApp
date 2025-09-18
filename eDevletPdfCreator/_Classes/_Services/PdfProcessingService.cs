using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

namespace eDevletPdfCreator._Classes._Services
{
    /// <summary>
    /// PDF oluşturma işlemlerinin koordinasyonu sorumluluğu
    /// </summary>
    internal sealed class PdfProcessingService
    {
        private readonly HtmlContentFetcher _htmlFetcher;
        private readonly DefinitionListParser _parser;
        private readonly PdfTableRenderer _renderer;

        public PdfProcessingService()
        {
            _htmlFetcher = new HtmlContentFetcher();
            _parser = new DefinitionListParser();
            _renderer = new PdfTableRenderer();
        }

        public async Task<PdfProcessingResult> CreatePdfFromWebPageAsync(
            CoreWebView2 webView, 
            Uri targetUri, 
            string outputPath, 
            string title = "Bilgiler")
        {
            try
            {
                // HTML içeriği al
                var html = await _htmlFetcher.FetchHtmlWithWebViewCookiesAsync(webView, targetUri);
                
                // DL/DT/DD parse et
                var items = _parser.ParseAll(html);
                
                // PDF oluştur
                _renderer.RenderKeyValueTable(title, items, outputPath);
                
                return new PdfProcessingResult
                {
                    Success = true,
                    OutputPath = outputPath,
                    ItemCount = items.Count
                };
            }
            catch (Exception ex)
            {
                return new PdfProcessingResult
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }

    public class PdfProcessingResult
    {
        public bool Success { get; set; }
        public string? OutputPath { get; set; }
        public int ItemCount { get; set; }
        public string? ErrorMessage { get; set; }
    }
}