namespace eDevletPdfCreator._Forms
{
    partial class BrowserScreen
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
            panelTop = new Panel();
            btnTest = new Button();
            panelCenter = new Panel();
            webViewEdevlet = new Microsoft.Web.WebView2.WinForms.WebView2();
            panelTop.SuspendLayout();
            panelCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webViewEdevlet).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnTest);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(800, 48);
            panelTop.TabIndex = 0;
            // 
            // btnTest
            // 
            btnTest.Location = new Point(701, 12);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(75, 23);
            btnTest.TabIndex = 0;
            btnTest.Text = "button1";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.Click += btnTest_Click;
            // 
            // panelCenter
            // 
            panelCenter.Controls.Add(webViewEdevlet);
            panelCenter.Dock = DockStyle.Fill;
            panelCenter.Location = new Point(0, 48);
            panelCenter.Name = "panelCenter";
            panelCenter.Size = new Size(800, 402);
            panelCenter.TabIndex = 0;
            // 
            // webViewEdevlet
            // 
            webViewEdevlet.AllowExternalDrop = true;
            webViewEdevlet.CreationProperties = null;
            webViewEdevlet.DefaultBackgroundColor = Color.White;
            webViewEdevlet.Dock = DockStyle.Fill;
            webViewEdevlet.Location = new Point(0, 0);
            webViewEdevlet.Name = "webViewEdevlet";
            webViewEdevlet.Size = new Size(800, 402);
            webViewEdevlet.TabIndex = 0;
            webViewEdevlet.ZoomFactor = 1D;
            // 
            // BrowserScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelCenter);
            Controls.Add(panelTop);
            Name = "BrowserScreen";
            Text = "BrowserScreen";
            Load += BrowserScreen_Load;
            panelTop.ResumeLayout(false);
            panelCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webViewEdevlet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Button btnTest;
        private Panel panelCenter;
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewEdevlet;
    }
}