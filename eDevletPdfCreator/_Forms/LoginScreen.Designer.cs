namespace eDevletPdfCreator._Forms
{
    partial class LoginScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginScreen));
            txtBoxUserName = new TextBox();
            txtBoxPassword = new TextBox();
            chkBoxRememberMe = new CheckBox();
            panelTop = new Panel();
            picBoxLogo = new PictureBox();
            panelCenter = new Panel();
            btnLogin = new Button();
            pictureBox2 = new PictureBox();
            picBoxUsername = new PictureBox();
            lblPassword = new Label();
            lblUserName = new Label();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBoxLogo).BeginInit();
            panelCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBoxUsername).BeginInit();
            SuspendLayout();
            // 
            // txtBoxUserName
            // 
            txtBoxUserName.Font = new Font("Segoe UI", 12F);
            txtBoxUserName.Location = new Point(46, 49);
            txtBoxUserName.Name = "txtBoxUserName";
            txtBoxUserName.Size = new Size(167, 29);
            txtBoxUserName.TabIndex = 1;
            // 
            // txtBoxPassword
            // 
            txtBoxPassword.Font = new Font("Segoe UI", 12F);
            txtBoxPassword.Location = new Point(46, 130);
            txtBoxPassword.Name = "txtBoxPassword";
            txtBoxPassword.Size = new Size(167, 29);
            txtBoxPassword.TabIndex = 2;
            // 
            // chkBoxRememberMe
            // 
            chkBoxRememberMe.AutoSize = true;
            chkBoxRememberMe.Font = new Font("Segoe UI", 7F);
            chkBoxRememberMe.ForeColor = Color.Gray;
            chkBoxRememberMe.Location = new Point(140, 165);
            chkBoxRememberMe.Name = "chkBoxRememberMe";
            chkBoxRememberMe.Size = new Size(73, 16);
            chkBoxRememberMe.TabIndex = 999;
            chkBoxRememberMe.TabStop = false;
            chkBoxRememberMe.Text = "Beni Hatırla";
            chkBoxRememberMe.UseVisualStyleBackColor = true;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(picBoxLogo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(5);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(5);
            panelTop.Size = new Size(259, 87);
            panelTop.TabIndex = 3;
            // 
            // picBoxLogo
            // 
            picBoxLogo.Image = (Image)resources.GetObject("picBoxLogo.Image");
            picBoxLogo.Location = new Point(14, 26);
            picBoxLogo.Name = "picBoxLogo";
            picBoxLogo.Size = new Size(230, 53);
            picBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picBoxLogo.TabIndex = 0;
            picBoxLogo.TabStop = false;
            // 
            // panelCenter
            // 
            panelCenter.Controls.Add(btnLogin);
            panelCenter.Controls.Add(pictureBox2);
            panelCenter.Controls.Add(picBoxUsername);
            panelCenter.Controls.Add(lblPassword);
            panelCenter.Controls.Add(lblUserName);
            panelCenter.Controls.Add(txtBoxUserName);
            panelCenter.Controls.Add(txtBoxPassword);
            panelCenter.Controls.Add(chkBoxRememberMe);
            panelCenter.Dock = DockStyle.Fill;
            panelCenter.Location = new Point(0, 87);
            panelCenter.Margin = new Padding(5);
            panelCenter.Name = "panelCenter";
            panelCenter.Padding = new Padding(5);
            panelCenter.Size = new Size(259, 274);
            panelCenter.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 110, 160);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 110, 160);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 110, 160);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnLogin.Image = (Image)resources.GetObject("btnLogin.Image");
            btnLogin.Location = new Point(90, 202);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(78, 50);
            btnLogin.TabIndex = 1001;
            btnLogin.TabStop = false;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(46, 92);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // picBoxUsername
            // 
            picBoxUsername.Image = (Image)resources.GetObject("picBoxUsername.Image");
            picBoxUsername.Location = new Point(46, 11);
            picBoxUsername.Name = "picBoxUsername";
            picBoxUsername.Size = new Size(32, 32);
            picBoxUsername.SizeMode = PictureBoxSizeMode.Zoom;
            picBoxUsername.TabIndex = 0;
            picBoxUsername.TabStop = false;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblPassword.ForeColor = Color.Gray;
            lblPassword.Location = new Point(84, 99);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(56, 25);
            lblPassword.TabIndex = 1000;
            lblPassword.Text = "Şifre:";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblUserName.ForeColor = Color.Gray;
            lblUserName.Location = new Point(84, 18);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(124, 25);
            lblUserName.TabIndex = 1000;
            lblUserName.Text = "Kullanıcı Adı:";
            // 
            // LoginScreen
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(259, 361);
            Controls.Add(panelCenter);
            Controls.Add(panelTop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginScreen";
            panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picBoxLogo).EndInit();
            panelCenter.ResumeLayout(false);
            panelCenter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBoxUsername).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtBoxUserName;
        private TextBox txtBoxPassword;
        private CheckBox chkBoxRememberMe;
        private Panel panelTop;
        private Panel panelCenter;
        private Label lblPassword;
        private Label lblUserName;
        private PictureBox pictureBox2;
        private PictureBox picBoxUsername;
        private PictureBox picBoxLogo;
        private Button btnLogin;
    }
}