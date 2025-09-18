using eDevletPdfCreator._Classes._UI;

namespace eDevletPdfCreator._Classes._Services
{
    /// <summary>
    /// Loglama işlemleri için soyutlama
    /// </summary>
    internal interface ILoggingService
    {
        void LogInfo(string section, string message);
        void LogWarning(string section, string message);
        void LogError(string section, string message);
        void LogSuccess(string section, string message);
    }
}