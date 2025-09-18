using eDevletPdfCreator._Classes._Services;
using static eDevletPdfCreator._Classes._Services.LoginService;

namespace eDevletPdfCreator._Forms
{
    public partial class LoginScreen : Form
    {
        private readonly LoginService _loginService;
        private readonly SettingsService _settingsService;
        private readonly NavigationService _navigationService;

        public LoginScreen()
        {
            InitializeComponent();
            _loginService = new LoginService();
            _settingsService = new SettingsService();
            _navigationService = new NavigationService();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadSavedCredentials();
        }

        private void LoadSavedCredentials()
        {
            var settings = _settingsService.GetCurrentSettings();
            if (settings.RememberMe)
            {
                txtBoxUserName.Text = settings.UserName ?? string.Empty;
                txtBoxPassword.Text = settings.Password ?? string.Empty;
                chkBoxRememberMe.Checked = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtBoxUserName.Text?.Trim() ?? string.Empty;
            var password = txtBoxPassword.Text ?? string.Empty;

            try
            {
                var result = _loginService.ValidateCredentials(username, password);

                if (result == LoginResult.Success)
                {
                    _settingsService.UpdateLoginSettings(username, password, chkBoxRememberMe.Checked);
                    _navigationService.NavigateToMainScreen(this);
                }
                else
                {
                    HandleLoginFailure(result);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında bir hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleLoginFailure(LoginResult result)
        {
            switch (result)
            {
                case LoginResult.InvalidUserName:
                    MessageBox.Show("Kullanıcı adı hatalı.", "Giriş başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBoxUserName.SelectAll();
                    txtBoxUserName.Focus();
                    break;
                case LoginResult.InvalidPassword:
                    MessageBox.Show("Şifre hatalı.", "Giriş başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBoxPassword.SelectAll();
                    txtBoxPassword.Focus();
                    break;
            }
        }
    }
}