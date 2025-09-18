namespace eDevletPdfCreator._Forms
{
    partial class MainScreen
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
            label1 = new Label();
            txtBoxCustomerCode = new TextBox();
            btnCheck = new Button();
            btnOpenBrowser = new Button();
            btnStart = new Button();
            panelTop = new Panel();
            panelCenter = new Panel();
            listViewInfo = new ListView();
            btnTest = new Button();
            panelTop.SuspendLayout();
            panelCenter.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(8, 9);
            label1.Name = "label1";
            label1.Size = new Size(129, 25);
            label1.TabIndex = 0;
            label1.Text = "Müşteri Kodu:";
            // 
            // txtBoxCustomerCode
            // 
            txtBoxCustomerCode.Font = new Font("Segoe UI", 13F);
            txtBoxCustomerCode.Location = new Point(8, 37);
            txtBoxCustomerCode.Name = "txtBoxCustomerCode";
            txtBoxCustomerCode.Size = new Size(138, 31);
            txtBoxCustomerCode.TabIndex = 1;
            // 
            // btnCheck
            // 
            btnCheck.Font = new Font("Segoe UI", 12F);
            btnCheck.Location = new Point(152, 37);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(75, 31);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "Kontrol";
            btnCheck.UseVisualStyleBackColor = true;
            // 
            // btnOpenBrowser
            // 
            btnOpenBrowser.Font = new Font("Segoe UI", 9F);
            btnOpenBrowser.Location = new Point(615, 37);
            btnOpenBrowser.Name = "btnOpenBrowser";
            btnOpenBrowser.Size = new Size(75, 31);
            btnOpenBrowser.TabIndex = 2;
            btnOpenBrowser.Text = "Tarayıcı Aç";
            btnOpenBrowser.UseVisualStyleBackColor = true;
            btnOpenBrowser.Click += btnOpenBrowser_Click;
            // 
            // btnStart
            // 
            btnStart.Font = new Font("Segoe UI", 12F);
            btnStart.Location = new Point(615, 74);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 31);
            btnStart.TabIndex = 2;
            btnStart.Text = "Başlat";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnTest);
            panelTop.Controls.Add(txtBoxCustomerCode);
            panelTop.Controls.Add(label1);
            panelTop.Controls.Add(btnOpenBrowser);
            panelTop.Controls.Add(btnStart);
            panelTop.Controls.Add(btnCheck);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(5);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(5);
            panelTop.Size = new Size(698, 112);
            panelTop.TabIndex = 3;
            // 
            // panelCenter
            // 
            panelCenter.Controls.Add(listViewInfo);
            panelCenter.Dock = DockStyle.Fill;
            panelCenter.Location = new Point(0, 112);
            panelCenter.Margin = new Padding(5);
            panelCenter.Name = "panelCenter";
            panelCenter.Padding = new Padding(5);
            panelCenter.Size = new Size(698, 338);
            panelCenter.TabIndex = 4;
            // 
            // listViewInfo
            // 
            listViewInfo.Dock = DockStyle.Fill;
            listViewInfo.Location = new Point(5, 5);
            listViewInfo.Name = "listViewInfo";
            listViewInfo.Size = new Size(688, 328);
            listViewInfo.TabIndex = 0;
            listViewInfo.UseCompatibleStateImageBehavior = false;
            // 
            // btnTest
            // 
            btnTest.Location = new Point(527, 40);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(75, 23);
            btnTest.TabIndex = 3;
            btnTest.Text = "button1";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.Click += btnTest_Click;
            // 
            // MainScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(698, 450);
            Controls.Add(panelCenter);
            Controls.Add(panelTop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainScreen";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelCenter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtBoxCustomerCode;
        private Button btnCheck;
        private Button btnOpenBrowser;
        private Button btnStart;
        private Panel panelTop;
        private Panel panelCenter;
        private ListView listViewInfo;
        private Button btnTest;
    }
}