using System.Text;
using Translator.Models;
using Translator.Services;

namespace Translator.Forms
{
    public partial class AnaForm : Form
    {
        // Form, çevirinin nasıl yapıldığını bilmez; sadece servise sorar.
        private readonly ICeviriServisi ceviriServisi;

        public AnaForm() : this(new CeviriServisi()) { }

        public AnaForm(ICeviriServisi ceviriServisi)
        {
            InitializeComponent();
            this.ceviriServisi = ceviriServisi;
            DilleriYukle();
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

            MesgulModu(true);
            try
            {
                // await sayesinde istek sürerken arayüz donmaz.
                string ceviri = await ceviriServisi.CevirAsync(txtKaynak.Text, kaynak.Kod, hedef.Kod);
                txtHedef.Text = ceviri;
                DurumGoster($"Çeviri tamamlandı ({kaynak.Ad} → {hedef.Ad}).");
            }
            catch (CeviriHatasi ex)
            {
                DurumGoster(ex.Message, hata: true);
                MessageBox.Show(ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                DurumGoster("Beklenmeyen hata: " + ex.Message, hata: true);
                MessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                MesgulModu(false);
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
