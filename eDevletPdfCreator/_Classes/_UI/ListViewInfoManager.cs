using System;
using System.Drawing;
using System.Windows.Forms;

namespace eDevletPdfCreator._Classes._UI
{
    internal enum InfoLevel
    {
        Info,
        Success,
        Warning,
        Error
    }

    internal sealed class ListViewInfoConfig
    {
        // Sütun genişlikleri
        public int TimeColumnWidth { get; set; } = 90;   // "HH mm ss" için ideal
        public int StatusColumnWidth { get; set; } = 120;  // "ℹ️ bilgi", "✅ başarılı" vs.
        public int SectionColumnWidth { get; set; } = 160;  // "İndirme", "Oturum", "Dosya" vb.
        public int MessageColumnWidth { get; set; } = -2;   // kalan alan

        // Görünüm
        public bool GridLines { get; set; } = true;
        public bool FullRowSelect { get; set; } = true;
        public bool AutoScroll { get; set; } = true;

        // Zaman formatı
        public string TimeFormat { get; set; } = "HH mm ss"; // istenen biçim
        public bool ColorizeByLevel { get; set; } = true;       // satırı seviyeye göre renklendir
    }

    internal static class ListViewInfoManager
    {
        public static void Initialize(ListView listView, ListViewInfoConfig? config = null)
        {
            if (listView == null) throw new ArgumentNullException(nameof(listView));
            config ??= new ListViewInfoConfig();

            RunOnUi(listView, () =>
            {
                listView.BeginUpdate();

                listView.View = View.Details;
                listView.FullRowSelect = config.FullRowSelect;
                listView.GridLines = config.GridLines;
                listView.HideSelection = false;
                listView.MultiSelect = false;

                listView.Columns.Clear();
                listView.Columns.Add("Zaman", config.TimeColumnWidth, HorizontalAlignment.Left);
                listView.Columns.Add("Durum", config.StatusColumnWidth, HorizontalAlignment.Left);
                listView.Columns.Add("Bölüm", config.SectionColumnWidth, HorizontalAlignment.Left);
                listView.Columns.Add("Bilgi Mesajı", config.MessageColumnWidth, HorizontalAlignment.Left);

                listView.Items.Clear();

                listView.EndUpdate();

                listView.Tag = config;
            });
        }

        public static void AddMessage(ListView listView, string section, string message, InfoLevel level = InfoLevel.Info)
        {
            if (listView == null) throw new ArgumentNullException(nameof(listView));
            if (string.IsNullOrWhiteSpace(message)) return;

            var config = (listView.Tag as ListViewInfoConfig) ?? new ListViewInfoConfig();
            var timeStr = DateTime.Now.ToString(config.TimeFormat);
            var status = $"{LevelToIcon(level)} {LevelToText(level)}"; // ör: "✅ başarılı"

            RunOnUi(listView, () =>
            {
                listView.BeginUpdate();

                var item = new ListViewItem(timeStr);
                item.SubItems.Add(status);
                item.SubItems.Add(section ?? string.Empty);
                item.SubItems.Add(message);

                if (config.ColorizeByLevel)
                    ApplyLevelColor(item, level);

                listView.Items.Add(item);

                if (config.AutoScroll && listView.Items.Count > 0)
                    listView.EnsureVisible(listView.Items.Count - 1);

                listView.EndUpdate();
            });
        }

        public static void Clear(ListView listView)
        {
            if (listView == null) throw new ArgumentNullException(nameof(listView));
            RunOnUi(listView, () => listView.Items.Clear());
        }

        private static string LevelToIcon(InfoLevel level) => level switch
        {
            InfoLevel.Info => "ℹ️",
            InfoLevel.Success => "✅",
            InfoLevel.Warning => "⚠️",
            InfoLevel.Error => "❌",
            _ => "ℹ️"
        };

        // Türkçe durum metni
        private static string LevelToText(InfoLevel level) => level switch
        {
            InfoLevel.Info => "bilgi",
            InfoLevel.Success => "başarılı",
            InfoLevel.Warning => "uyarı",
            InfoLevel.Error => "hata",
            _ => "bilgi"
        };

        private static void ApplyLevelColor(ListViewItem item, InfoLevel level)
        {
            switch (level)
            {
                case InfoLevel.Success: item.ForeColor = Color.SeaGreen; break;
                case InfoLevel.Warning: item.ForeColor = Color.DarkOrange; break;
                case InfoLevel.Error: item.ForeColor = Color.Firebrick; break;
                default: item.ForeColor = SystemColors.WindowText; break;
            }
        }

        private static void RunOnUi(Control control, Action action)
        {
            if (control.InvokeRequired) control.Invoke(action);
            else action();
        }
    }
}
