using System;
using System.Collections.Generic;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;
using HtmlAgilityPack;

namespace eDevletPdfCreator._Classes._Services
{
    internal sealed class DlItem
    {
        public string Term { get; set; } = "";
        public string Value { get; set; } = "";
    }

    /// <summary>
    /// HTML içinden tüm dl/dt/dd ikililerini sırayla çıkarır.
    /// Çoklu dl bloklarını da destekler.
    /// </summary>
    internal sealed class DefinitionListParser
    {
        public List<DlItem> ParseAll(string html)
        {
            var list = new List<DlItem>();
            if (string.IsNullOrWhiteSpace(html)) return list;

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            // İstersen sadece adr/compact sınıflarını hedefleyebilirsin:
            // var dlNodes = doc.DocumentNode.SelectNodes("//dl[contains(@class,'adr') or contains(@class,'compact')]");
            var dlNodes = doc.DocumentNode.SelectNodes("//dl");
            if (dlNodes == null || dlNodes.Count == 0)
                return list; // hiç dl yoksa boş dön

            foreach (var dl in dlNodes)
            {
                HtmlNode? currentDt = null;
                foreach (var child in dl.ChildNodes)
                {
                    if (child.NodeType != HtmlNodeType.Element) continue;
                    var name = child.Name?.ToLowerInvariant();
                    if (name == "dt")
                    {
                        currentDt = child;
                    }
                    else if (name == "dd")
                    {
                        if (currentDt != null)
                        {
                            var term = NormalizeText(currentDt.InnerText);
                            var value = NormalizeText(child.InnerText);

                            if (!string.IsNullOrWhiteSpace(term))
                                list.Add(new DlItem { Term = term, Value = value });

                            currentDt = null;
                        }
                    }
                }
            }

            return list;
        }

        private static string NormalizeText(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var t = HtmlEntity.DeEntitize(s).Trim();
            // non-breaking space ( ) → normal boşluk
            t = t.Replace('\u00A0', ' ');
            // birden çok boşluğu teke indir
            t = System.Text.RegularExpressions.Regex.Replace(t, @"\s+", " ");
            return t;
        }
    }
}
