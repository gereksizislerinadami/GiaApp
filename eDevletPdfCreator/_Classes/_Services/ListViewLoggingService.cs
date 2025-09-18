using System.Windows.Forms;
using eDevletPdfCreator._Classes._UI;

namespace eDevletPdfCreator._Classes._Services
{
    /// <summary>
    /// ListView tabanlı loglama sorumluluğu
    /// </summary>
    internal sealed class ListViewLoggingService : ILoggingService
    {
        private readonly ListView _listView;

        public ListViewLoggingService(ListView listView)
        {
            _listView = listView ?? throw new System.ArgumentNullException(nameof(listView));
        }

        public void LogInfo(string section, string message)
        {
            ListViewInfoManager.AddMessage(_listView, section, message, InfoLevel.Info);
        }

        public void LogWarning(string section, string message)
        {
            ListViewInfoManager.AddMessage(_listView, section, message, InfoLevel.Warning);
        }

        public void LogError(string section, string message)
        {
            ListViewInfoManager.AddMessage(_listView, section, message, InfoLevel.Error);
        }

        public void LogSuccess(string section, string message)
        {
            ListViewInfoManager.AddMessage(_listView, section, message, InfoLevel.Success);
        }
    }
}