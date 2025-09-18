using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using eDevletPdfCreator._Classes._Services;
using eDevletPdfCreator._Classes._UI;

namespace eDevletPdfCreator._Forms
{
    public partial class MainScreen : Form
    {
        private readonly NavigationService _navigationService;
        private readonly PdfProcessingService _pdfProcessingService;
        private ILoggingService _logger = null!;

        public MainScreen()
        {
            InitializeComponent();
            _navigationService = new NavigationService();
            _pdfProcessingService = new PdfProcessingService();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeLogging();
        }

        private void InitializeLogging()
        {
            ListViewInfoManager.Initialize(listViewInfo, new ListViewInfoConfig
            {
                TimeColumnWidth = 90,
                StatusColumnWidth = 120,
                SectionColumnWidth = 160,
                MessageColumnWidth = -2,
                GridLines = true,
                FullRowSelect = true,
                AutoScroll = true,
                TimeFormat = "HH mm ss",
                ColorizeByLevel = true
            });

            _logger = new ListViewLoggingService(listViewInfo);
            _logger.LogInfo("Uygulama", "Uygulama hazır.");
        }

        private void btnOpenBrowser_Click(object sender, EventArgs e)
        {
            var existingBrowser = _navigationService.GetActiveBrowserScreen();
            if (existingBrowser == null)
            {
                _navigationService.ShowOrActivateBrowserScreen();
                _logger.LogInfo("Tarayıcı", "BrowserScreen açıldı.");
            }
            else
            {
                _navigationService.ShowOrActivateBrowserScreen();
                _logger.LogInfo("Tarayıcı", "BrowserScreen öne getirildi.");
            }
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                var browser = _navigationService.GetActiveBrowserScreen();
                if (browser?.WebViewControl?.CoreWebView2 == null)
                {
                    _logger.LogError("PDF", "BrowserScreen açık değil veya hazır değil.");
                    return;
                }

                await ProcessPdfCreation(browser);
            }
            catch (Exception ex)
            {
                _logger.LogError("PDF", $"Hata: {ex.Message}");
            }
        }

        private async Task ProcessPdfCreation(BrowserScreen browser)
        {
            var targetUri = new Uri("https://www.turkiye.gov.tr/nvi-adres-bilgilerim");
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var pdfPath = Path.Combine(desktop, "nvi-adres-bilgilerim.pdf");

            _logger.LogInfo("PDF", "PDF oluşturma işlemi başlatılıyor...");

            var result = await _pdfProcessingService.CreatePdfFromWebPageAsync(
                browser.WebViewControl.CoreWebView2,
                targetUri,
                pdfPath,
                "Sistemde Kayıtlı Adres Bilgileriniz");

            if (result.Success)
            {
                if (result.ItemCount == 0)
                {
                    _logger.LogWarning("PDF", "Uyarı: DL verisi bulunamadı. PDF yine de oluşturuldu (boş).");
                }
                _logger.LogSuccess("PDF", $"PDF kaydedildi: {result.OutputPath}");
            }
            else
            {
                _logger.LogError("PDF", $"PDF oluşturma hatası: {result.ErrorMessage}");
            }
        }
    }
}