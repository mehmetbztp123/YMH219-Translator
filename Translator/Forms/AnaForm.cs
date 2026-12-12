using System.Text;
using Translator.Models;
using Translator.Services;

namespace Translator.Forms
{
    public partial class AnaForm : Form
    {
        // Form, çevirinin nasıl yapıldığını bilmez; sadece servise sorar.
        private readonly ICeviriServisi ceviriServisi;
        private readonly GecmisServisi gecmisServisi = new();
        private readonly SesliOkumaServisi sesliOkuma = new();

        public AnaForm() : this(new CeviriServisi()) { }

        public AnaForm(ICeviriServisi ceviriServisi)
        {
            InitializeComponent();
            this.ceviriServisi = ceviriServisi;
            DilleriYukle();

            // Okuma bittiğinde buton metnini geri al (olay farklı bir iş parçacığından gelebilir).
            sesliOkuma.OkumaBitti += (s, e) =>
            {
                if (IsHandleCreated && !IsDisposed)
                    BeginInvoke(() => btnSesliOku.Text = "🔊 Sesli oku");
            };
        }

        private void DilleriYukle()
        {
            cmbKaynakDil.Items.AddRange(Dil.HazirDiller.Cast<object>().ToArray());
            cmbHedefDil.Items.AddRange(Dil.HazirDiller.Cast<object>().ToArray());
            cmbKaynakDil.SelectedIndex = 0; // Türkçe
            cmbHedefDil.SelectedIndex = 1;  // İngilizce
        }

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            if (cmbKaynakDil.SelectedItem is not Dil kaynak || cmbHedefDil.SelectedItem is not Dil hedef)
            {
                DurumGoster("Lütfen kaynak ve hedef dili seçin.", hata: true);
                return;
            }

            string metin = txtKaynak.Text.Trim();
            string? hataMesaji = null;

            MesgulModu(true);
            try
            {
                // await sayesinde istek sürerken arayüz donmaz.
                string ceviri = await ceviriServisi.CevirAsync(metin, kaynak.Kod, hedef.Kod);
                txtHedef.Text = ceviri;

                gecmisServisi.Ekle(new CeviriKaydi
                {
                    Tarih = DateTime.Now,
                    KaynakDil = kaynak.Kod,
                    HedefDil = hedef.Kod,
                    KaynakMetin = metin,
                    CevrilmisMetin = ceviri
                });
                GecmisiYenile();
            }
            catch (CeviriHatasi ex)
            {
                hataMesaji = ex.Message;
            }
            catch (Exception ex)
            {
                hataMesaji = "Beklenmeyen bir hata oluştu: " + ex.Message;
            }
            finally
            {
                MesgulModu(false);
            }

            // Mesaj kutusu, yükleniyor göstergesi kapandıktan sonra gösterilir.
            if (hataMesaji == null)
            {
                DurumGoster($"Çeviri tamamlandı ({kaynak.Ad} → {hedef.Ad}).");
            }
            else
            {
                DurumGoster(hataMesaji, hata: true);
                MessageBox.Show(hataMesaji, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDilDegistir_Click(object? sender, EventArgs e)
        {
            (cmbKaynakDil.SelectedIndex, cmbHedefDil.SelectedIndex) =
                (cmbHedefDil.SelectedIndex, cmbKaynakDil.SelectedIndex);

            // Çeviri varsa metinleri de yer değiştir
            if (!string.IsNullOrWhiteSpace(txtHedef.Text))
                (txtKaynak.Text, txtHedef.Text) = (txtHedef.Text, txtKaynak.Text);
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtHedef.Clear();
            DurumGoster("Hazır.");
            txtKaynak.Focus();
        }

        private void btnKopyala_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtHedef.Text))
            {
                DurumGoster("Kopyalanacak bir çeviri yok.", hata: true);
                return;
            }
            Clipboard.SetText(txtHedef.Text);
            DurumGoster("Çeviri panoya kopyalandı.");
        }

        private void txtKaynak_TextChanged(object? sender, EventArgs e)
        {
            int bayt = Encoding.UTF8.GetByteCount(txtKaynak.Text);
            lblBayt.Text = $"{bayt} / {CeviriServisi.MaksimumBayt} bayt";
            lblBayt.ForeColor = bayt > CeviriServisi.MaksimumBayt ? Color.Firebrick : SystemColors.GrayText;
        }

        private void btnSesliOku_Click(object? sender, EventArgs e)
        {
            if (sesliOkuma.OkuyorMu)
            {
                sesliOkuma.Durdur();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHedef.Text))
            {
                DurumGoster("Okunacak bir çeviri yok.", hata: true);
                return;
            }

            try
            {
                string dil = (cmbHedefDil.SelectedItem as Dil)?.Kod ?? "en";
                bool sesVar = sesliOkuma.Oku(txtHedef.Text, dil);
                btnSesliOku.Text = "■ Durdur";
                DurumGoster(sesVar
                    ? "Çeviri sesli okunuyor…"
                    : "Bu dil için Windows'ta yüklü ses yok; varsayılan sesle okunuyor.");
            }
            catch (Exception ex)
            {
                DurumGoster("Sesli okuma başlatılamadı: " + ex.Message, hata: true);
            }
        }

        // ---------------- Geçmiş işlemleri ----------------

        private async void AnaForm_Load(object? sender, EventArgs e)
        {
            await gecmisServisi.YukleAsync();
            GecmisiYenile();
        }

        private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Form kapanırken beklemek gerektiği için burada senkron kayıt yapılır.
            try
            {
                gecmisServisi.Sakla();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Geçmiş kaydedilemese bile uygulama sorunsuz kapanmalı.
            }
        }

        private void GecmisiYenile()
        {
            lstGecmis.BeginUpdate();
            lstGecmis.Items.Clear();
            lstGecmis.Items.AddRange(gecmisServisi.Kayitlar.Cast<object>().ToArray());
            lstGecmis.EndUpdate();
            btnGecmisKaydet.Enabled = btnGecmisTemizle.Enabled = lstGecmis.Items.Count > 0;
        }

        private void lstGecmis_DoubleClick(object? sender, EventArgs e)
        {
            if (lstGecmis.SelectedItem is not CeviriKaydi kayit) return;

            DilSec(cmbKaynakDil, kayit.KaynakDil);
            DilSec(cmbHedefDil, kayit.HedefDil);
            txtKaynak.Text = kayit.KaynakMetin;
            txtHedef.Text = kayit.CevrilmisMetin;
            DurumGoster("Geçmişteki çeviri açıldı.");
        }

        private static void DilSec(ComboBox kutu, string kod)
        {
            for (int i = 0; i < kutu.Items.Count; i++)
                if (kutu.Items[i] is Dil d && d.Kod == kod)
                {
                    kutu.SelectedIndex = i;
                    return;
                }
        }

        private async void btnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Çeviri geçmişini kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt|JSON dosyası (*.json)|*.json",
                FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                await gecmisServisi.DisaAktarAsync(dialog.FileName);
                DurumGoster("Geçmiş kaydedildi: " + dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                DurumGoster("Dosya kaydedilemedi.", hata: true);
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGecmisTemizle_Click(object? sender, EventArgs e)
        {
            var onay = MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            gecmisServisi.Temizle();
            GecmisiYenile();
            DurumGoster("Geçmiş temizlendi.");
        }

        // ---------------- Yardımcı metotlar ----------------

        /// <summary>İstek sürerken butonları kilitler ve yükleniyor çubuğunu gösterir.</summary>
        private void MesgulModu(bool mesgul)
        {
            btnCevir.Enabled = !mesgul;
            btnDilDegistir.Enabled = !mesgul;
            prgYukleniyor.Visible = mesgul;
            UseWaitCursor = mesgul;
            if (mesgul) DurumGoster("Çevriliyor, lütfen bekleyin…");
        }

        private void DurumGoster(string mesaj, bool hata = false)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
        }
    }
}
