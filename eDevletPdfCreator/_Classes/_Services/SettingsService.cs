using eDevletPdfCreator._Classes._Storage;

namespace eDevletPdfCreator._Classes._Services
{
    /// <summary>
    /// Ayar yönetimi iş mantığı sorumluluğu
    /// </summary>
    internal sealed class SettingsService
    {
        private readonly ISettingsRepository _repository;

        public SettingsService(ISettingsRepository? repository = null)
        {
            _repository = repository ?? new JsonSettingsRepository();
        }

        public AppSettings GetCurrentSettings()
        {
            return _repository.Load();
        }

        public void UpdateLoginSettings(string? username, string? password, bool rememberMe)
        {
            var settings = _repository.Load();
            
            if (rememberMe)
            {
                settings.UserName = username;
                settings.Password = password;
                settings.RememberMe = true;
            }
            else
            {
                settings.UserName = null;
                settings.Password = null;
                settings.RememberMe = false;
            }

            _repository.Save(settings);
        }

        public void ClearAllSettings()
        {
            _repository.Clear();
        }
    }
}