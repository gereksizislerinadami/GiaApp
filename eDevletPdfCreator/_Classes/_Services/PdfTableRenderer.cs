using System;
using System.Collections.Generic;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace eDevletPdfCreator._Classes._Services
{
    internal sealed class PdfTableRenderer
    {
        /// <summary>
        /// İki sütunlu tablo (Alan | Değer) üretir ve verilen yola PDF olarak kaydeder.
        /// </summary>
        public void RenderKeyValueTable(string title, IList<DlItem> items, string outputPdfPath)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            if (string.IsNullOrWhiteSpace(outputPdfPath)) throw new ArgumentNullException(nameof(outputPdfPath));

            var doc = new Document();
            doc.Info.Title = title ?? "Bilgiler";

            // Section ekle ve PageSetup'ı orada ayarla (DefaultPageSetup'a dokunmuyoruz!)
            var section = doc.AddSection();

            // İstersen DefaultPageSetup'tan klonlayıp atayabilirsin:
            // section.PageSetup = doc.DefaultPageSetup.Clone();
            section.PageSetup.LeftMargin = Unit.FromMillimeter(15);
            section.PageSetup.RightMargin = Unit.FromMillimeter(15);
            section.PageSetup.TopMargin = Unit.FromMillimeter(15);
            section.PageSetup.BottomMargin = Unit.FromMillimeter(15);

            // Başlık
            var h = section.AddParagraph(title ?? "Bilgiler");
            h.Format.Font.Name = "Segoe UI";   // TR karakterler için uygun bir font
            h.Format.Font.Size = 12;
            h.Format.Font.Bold = true;
            h.Format.SpaceAfter = Unit.FromPoint(10);

            // Tablo
            var table = section.AddTable();
            table.Borders.Width = 0.5;
            table.Format.Font.Name = "Segoe UI"; // tablonun fontu
            table.Format.Font.Size = 10;

            // Sütunlar
            table.AddColumn(Unit.FromCentimeter(5));   // Alan
            table.AddColumn(Unit.FromCentimeter(11));  // Değer

            // Başlık satırı
            var header = table.AddRow();
            header.HeadingFormat = true;
            header.Shading.Color = Colors.LightGray;
            header.Format.Font.Bold = true;
            header.Cells[0].AddParagraph("Alan");
            header.Cells[1].AddParagraph("Değer");

            // Veri satırları
            foreach (var it in items)
            {
                var row = table.AddRow();
                row.VerticalAlignment = VerticalAlignment.Top;
                row.Cells[0].AddParagraph(it.Term ?? "");
                row.Cells[1].AddParagraph(it.Value ?? "");
            }

            var renderer = new PdfDocumentRenderer(); // unicode parametresi yok
            renderer.Document = doc;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(outputPdfPath);
        }
    }
}
