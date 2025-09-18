namespace eDevletPdfCreator._Classes._Storage
{
    /// <summary>
    /// Ayar verilerinin kalıcılığı için soyutlama
    /// </summary>
    internal interface ISettingsRepository
    {
        AppSettings Load();
        void Save(AppSettings settings);
        void Clear();
    }
}