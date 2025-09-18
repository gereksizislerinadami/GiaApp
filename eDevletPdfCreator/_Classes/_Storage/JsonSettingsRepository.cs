using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace eDevletPdfCreator._Classes._Storage
{
    /// <summary>
    /// JSON dosya tabanlı ayar depolama sorumluluğu
    /// </summary>
    internal sealed class JsonSettingsRepository : ISettingsRepository
    {
        private readonly string _filePath;

        public JsonSettingsRepository(string? filePath = null)
        {
            _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        }

        public AppSettings Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath, Encoding.UTF8);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json);
                    if (settings != null)
                        return settings;
                }
            }
            catch { /* okuma hatası olursa varsayılan döner */ }

            return new AppSettings(); // default değerler
        }

        public void Save(AppSettings settings)
        {
            try
            {
                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json, Encoding.UTF8);
            }
            catch { /* hata durumunda sessizce geç */ }
        }

        public void Clear()
        {
            try
            {
                if (File.Exists(_filePath))
                    File.Delete(_filePath);
            }
            catch { /* yok say */ }
        }
    }
}