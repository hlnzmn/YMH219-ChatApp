namespace YMH219_ChatApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblDurum = new Label();
            txtKullaniciAdi = new TextBox();
            txtIp = new TextBox();
            txtPort = new TextBox();
            txtMesaj = new TextBox();
            btnSunucuBaslat = new Button();
            btnBaglan = new Button();
            btnKes = new Button();
            btnGonder = new Button();
            lstIstemciler = new ListBox();
            lstMesajlar = new ListBox();
            SuspendLayout();

            lblDurum.AutoSize = true;
            lblDurum.ForeColor = Color.Red;
            lblDurum.Location = new Point(357, 63);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(172, 25);
            lblDurum.TabIndex = 0;
            lblDurum.Text = "Durum: Bağlantı Yok";

            txtKullaniciAdi.Location = new Point(394, 127);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(150, 31);
            txtKullaniciAdi.TabIndex = 1;
            txtKullaniciAdi.Text = "Ogrenci1";

            txtIp.Location = new Point(265, 181);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(150, 31);
            txtIp.TabIndex = 2;
            txtIp.Text = "127.0.0.1";

            txtPort.Location = new Point(440, 181);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(150, 31);
            txtPort.TabIndex = 3;
            txtPort.Text = "5000";

            txtMesaj.Location = new Point(596, 181);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(194, 31);
            txtMesaj.TabIndex = 4;

            btnSunucuBaslat.Location = new Point(216, 256);
            btnSunucuBaslat.Name = "btnSunucuBaslat";
            btnSunucuBaslat.Size = new Size(159, 34);
            btnSunucuBaslat.TabIndex = 5;
            btnSunucuBaslat.Text = "Sunucu Başlat";
            btnSunucuBaslat.UseVisualStyleBackColor = true;
            btnSunucuBaslat.Click += btnSunucuBaslat_Click;

            btnBaglan.Location = new Point(379, 256);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(122, 34);
            btnBaglan.TabIndex = 6;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            btnBaglan.Click += btnBaglan_Click;

            btnKes.Enabled = false;
            btnKes.Location = new Point(507, 256);
            btnKes.Name = "btnKes";
            btnKes.Size = new Size(146, 34);
            btnKes.TabIndex = 7;
            btnKes.Text = "Bağlantıyı Kes";
            btnKes.UseVisualStyleBackColor = true;
            btnKes.Click += btnKes_Click;

            btnGonder.Enabled = false;
            btnGonder.Location = new Point(240, 218);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(175, 34);
            btnGonder.TabIndex = 8;
            btnGonder.Text = "Mesaj Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;

            lstIstemciler.FormattingEnabled = true;
            lstIstemciler.Location = new Point(379, 309);
            lstIstemciler.Name = "lstIstemciler";
            lstIstemciler.Size = new Size(195, 129);
            lstIstemciler.TabIndex = 9;

            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.Location = new Point(12, 12);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(198, 404);
            lstMesajlar.TabIndex = 10;

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstMesajlar);
            Controls.Add(lstIstemciler);
            Controls.Add(btnGonder);
            Controls.Add(btnKes);
            Controls.Add(btnBaglan);
            Controls.Add(btnSunucuBaslat);
            Controls.Add(txtMesaj);
            Controls.Add(txtPort);
            Controls.Add(txtIp);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblDurum);
            Name = "Form1";
            Text = "YMH219 - TCP Chat Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDurum;
        private TextBox txtKullaniciAdi;
        private TextBox txtIp;
        private TextBox txtPort;
        private TextBox txtMesaj;
        private Button btnSunucuBaslat;
        private Button btnBaglan;
        private Button btnKes;
        private Button btnGonder;
        private ListBox lstIstemciler;
        private ListBox lstMesajlar;
    }
}