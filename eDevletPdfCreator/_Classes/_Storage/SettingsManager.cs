using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace eDevletPdfCreator._Classes._Storage
{
    /// <summary>
    /// Backward compatibility için korunmuş static wrapper
    /// Yeni kod SettingsService kullanmalı
    /// </summary>
    [Obsolete("Use SettingsService instead for better testability and SRP compliance")]
    internal static class SettingsManager
    {
        private static readonly ISettingsRepository _repository = new JsonSettingsRepository();

        public static AppSettings Load()
        {
            return _repository.Load();
        }

        public static void Save(AppSettings settings)
        {
            _repository.Save(settings);
        }

        public static void Clear()
        {
            _repository.Clear();
        }
    }
}