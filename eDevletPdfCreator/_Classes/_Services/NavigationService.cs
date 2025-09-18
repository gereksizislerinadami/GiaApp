using System.Linq;
using System.Windows.Forms;
using eDevletPdfCreator._Forms;

namespace eDevletPdfCreator._Classes._Services
{
    /// <summary>
    /// Form navigasyonu ve pencere yönetimi sorumluluğu
    /// </summary>
    internal sealed class NavigationService
    {
        public void NavigateToMainScreen(Form currentForm)
        {
            var mainScreen = new MainScreen();
            mainScreen.FormClosed += (s, args) => currentForm.Close();
            mainScreen.Show();
            currentForm.Hide();
        }

        public void ShowOrActivateBrowserScreen()
        {
            var existingForm = Application.OpenForms.OfType<BrowserScreen>().FirstOrDefault();
            if (existingForm == null)
            {
                var form = new BrowserScreen();
                form.Show();
            }
            else
            {
                if (existingForm.WindowState == FormWindowState.Minimized)
                    existingForm.WindowState = FormWindowState.Normal;

                existingForm.BringToFront();
                existingForm.Activate();
            }
        }

        public BrowserScreen? GetActiveBrowserScreen()
        {
            return Application.OpenForms.OfType<BrowserScreen>().FirstOrDefault();
        }
    }
}