using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using eDevletPdfCreator._Classes._Services;
using Microsoft.Web.WebView2.WinForms;

namespace eDevletPdfCreator._Forms
{
    public partial class BrowserScreen : Form
    {
        public BrowserScreen()
        {
            InitializeComponent();
        }


        // WebView2 kontrolünü dışarıya expose et
        public WebView2 WebViewControl => webViewEdevlet;

        private async void btnTest_Click(object sender, EventArgs e)
        {
            await Task.Yield();
        }

        

        private async void BrowserScreen_Load(object sender, EventArgs e)
        {
            await webViewEdevlet.EnsureCoreWebView2Async();
            webViewEdevlet.Source = new Uri("https://giris.turkiye.gov.tr/Giris/gir");
        }
    }
}