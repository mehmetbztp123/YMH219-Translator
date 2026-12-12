namespace Translator.Forms
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                sesliOkuma.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblKaynakDil = new Label();
            cmbKaynakDil = new ComboBox();
            btnDilDegistir = new Button();
            lblHedefDil = new Label();
            cmbHedefDil = new ComboBox();
            txtKaynak = new TextBox();
            txtHedef = new TextBox();
            lblBayt = new Label();
            btnCevir = new Button();
            btnTemizle = new Button();
            btnKopyala = new Button();
            btnSesliOku = new Button();
            prgYukleniyor = new ProgressBar();
            stsDurum = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            grpGecmis = new GroupBox();
            lstGecmis = new ListBox();
            btnGecmisKaydet = new Button();
            btnGecmisTemizle = new Button();
            lblGecmisIpucu = new Label();
            stsDurum.SuspendLayout();
            grpGecmis.SuspendLayout();
            SuspendLayout();
            //
            // lblKaynakDil
            //
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Location = new Point(12, 18);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Size = new Size(73, 20);
            lblKaynakDil.Text = "Kaynak dil:";
            //
            // cmbKaynakDil
            //
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.Location = new Point(95, 14);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(200, 28);
            cmbKaynakDil.TabIndex = 0;
            //
            // btnDilDegistir
            //
            btnDilDegistir.Location = new Point(410, 12);
            btnDilDegistir.Name = "btnDilDegistir";
            btnDilDegistir.Size = new Size(60, 32);
            btnDilDegistir.TabIndex = 1;
            btnDilDegistir.Text = "⇄";
            btnDilDegistir.UseVisualStyleBackColor = true;
            btnDilDegistir.Click += btnDilDegistir_Click;
            //
            // lblHedefDil
            //
            lblHedefDil.AutoSize = true;
            lblHedefDil.Location = new Point(482, 18);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Size = new Size(68, 20);
            lblHedefDil.Text = "Hedef dil:";
            //
            // cmbHedefDil
            //
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.Location = new Point(565, 14);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(200, 28);
            cmbHedefDil.TabIndex = 2;
            //
            // txtKaynak
            //
            txtKaynak.Font = new Font("Segoe UI", 11F);
            txtKaynak.Location = new Point(12, 56);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.PlaceholderText = "Çevrilecek metni buraya yazın…";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(420, 200);
            txtKaynak.TabIndex = 3;
            txtKaynak.TextChanged += txtKaynak_TextChanged;
            //
            // txtHedef
            //
            txtHedef.BackColor = SystemColors.Window;
            txtHedef.Font = new Font("Segoe UI", 11F);
            txtHedef.Location = new Point(448, 56);
            txtHedef.Multiline = true;
            txtHedef.Name = "txtHedef";
            txtHedef.PlaceholderText = "Çeviri burada görünecek";
            txtHedef.ReadOnly = true;
            txtHedef.ScrollBars = ScrollBars.Vertical;
            txtHedef.Size = new Size(420, 200);
            txtHedef.TabIndex = 8;
            //
            // lblBayt
            //
            lblBayt.AutoSize = true;
            lblBayt.ForeColor = SystemColors.GrayText;
            lblBayt.Location = new Point(12, 262);
            lblBayt.Name = "lblBayt";
            lblBayt.Size = new Size(85, 20);
            lblBayt.Text = "0 / 500 bayt";
            //
            // btnCevir
            //
            btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCevir.Location = new Point(12, 292);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(130, 40);
            btnCevir.TabIndex = 4;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(150, 292);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(110, 40);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKopyala
            //
            btnKopyala.Location = new Point(448, 292);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(140, 40);
            btnKopyala.TabIndex = 6;
            btnKopyala.Text = "Çeviriyi kopyala";
            btnKopyala.UseVisualStyleBackColor = true;
            btnKopyala.Click += btnKopyala_Click;
            //
            // btnSesliOku
            //
            btnSesliOku.Location = new Point(596, 292);
            btnSesliOku.Name = "btnSesliOku";
            btnSesliOku.Size = new Size(140, 40);
            btnSesliOku.TabIndex = 7;
            btnSesliOku.Text = "🔊 Sesli oku";
            btnSesliOku.UseVisualStyleBackColor = true;
            btnSesliOku.Click += btnSesliOku_Click;
            //
            // prgYukleniyor
            //
            prgYukleniyor.Location = new Point(270, 302);
            prgYukleniyor.MarqueeAnimationSpeed = 30;
            prgYukleniyor.Name = "prgYukleniyor";
            prgYukleniyor.Size = new Size(160, 20);
            prgYukleniyor.Style = ProgressBarStyle.Marquee;
            prgYukleniyor.Visible = false;
            //
            // stsDurum
            //
            stsDurum.ImageScalingSize = new Size(20, 20);
            stsDurum.Items.AddRange(new ToolStripItem[] { lblDurum });
            stsDurum.Location = new Point(0, 589);
            stsDurum.Name = "stsDurum";
            stsDurum.Size = new Size(882, 26);
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(50, 20);
            lblDurum.Text = "Hazır.";
            //
            // grpGecmis
            //
            grpGecmis.Controls.Add(lstGecmis);
            grpGecmis.Controls.Add(btnGecmisKaydet);
            grpGecmis.Controls.Add(btnGecmisTemizle);
            grpGecmis.Controls.Add(lblGecmisIpucu);
            grpGecmis.Location = new Point(12, 345);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new Size(856, 232);
            grpGecmis.TabStop = false;
            grpGecmis.Text = "Çeviri geçmişi";
            //
            // lstGecmis
            //
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.Location = new Point(10, 26);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(836, 144);
            lstGecmis.TabIndex = 9;
            lstGecmis.DoubleClick += lstGecmis_DoubleClick;
            //
            // btnGecmisKaydet
            //
            btnGecmisKaydet.Location = new Point(10, 182);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(210, 36);
            btnGecmisKaydet.TabIndex = 10;
            btnGecmisKaydet.Text = "Geçmişi dosyaya kaydet";
            btnGecmisKaydet.UseVisualStyleBackColor = true;
            btnGecmisKaydet.Click += btnGecmisKaydet_Click;
            //
            // btnGecmisTemizle
            //
            btnGecmisTemizle.Location = new Point(228, 182);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(140, 36);
            btnGecmisTemizle.TabIndex = 11;
            btnGecmisTemizle.Text = "Geçmişi temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = true;
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;
            //
            // lblGecmisIpucu
            //
            lblGecmisIpucu.AutoSize = true;
            lblGecmisIpucu.ForeColor = SystemColors.GrayText;
            lblGecmisIpucu.Location = new Point(380, 190);
            lblGecmisIpucu.Name = "lblGecmisIpucu";
            lblGecmisIpucu.Size = new Size(300, 20);
            lblGecmisIpucu.Text = "İpucu: Bir kayda çift tıklayarak tekrar açabilirsiniz.";
            //
            // AnaForm
            //
            AcceptButton = btnCevir;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 615);
            Controls.Add(lblKaynakDil);
            Controls.Add(cmbKaynakDil);
            Controls.Add(btnDilDegistir);
            Controls.Add(lblHedefDil);
            Controls.Add(cmbHedefDil);
            Controls.Add(txtKaynak);
            Controls.Add(txtHedef);
            Controls.Add(lblBayt);
            Controls.Add(btnCevir);
            Controls.Add(btnTemizle);
            Controls.Add(btnKopyala);
            Controls.Add(btnSesliOku);
            Controls.Add(prgYukleniyor);
            Controls.Add(grpGecmis);
            Controls.Add(stsDurum);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Çok Dilli Sözlük & Çeviri";
            Load += AnaForm_Load;
            FormClosing += AnaForm_FormClosing;
            stsDurum.ResumeLayout(false);
            stsDurum.PerformLayout();
            grpGecmis.ResumeLayout(false);
            grpGecmis.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynakDil;
        private ComboBox cmbKaynakDil;
        private Button btnDilDegistir;
        private Label lblHedefDil;
        private ComboBox cmbHedefDil;
        private TextBox txtKaynak;
        private TextBox txtHedef;
        private Label lblBayt;
        private Button btnCevir;
        private Button btnTemizle;
        private Button btnKopyala;
        private Button btnSesliOku;
        private ProgressBar prgYukleniyor;
        private StatusStrip stsDurum;
        private ToolStripStatusLabel lblDurum;
        private GroupBox grpGecmis;
        private ListBox lstGecmis;
        private Button btnGecmisKaydet;
        private Button btnGecmisTemizle;
        private Label lblGecmisIpucu;
    }
}
