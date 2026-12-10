using CeviriUygulamasi.Models;
using CeviriUygulamasi.Services;

namespace CeviriUygulamasi;

public partial class AnaForm : Form
{
    private readonly ICeviriServisi _servis;
    private CancellationTokenSource? _iptal; // null değilse bir istek sürüyor demektir

    // CEVIRI_API_ADRESI ortam değişkeni yalnızca test içindir (ör. çevrimdışı hatayı göstermek).
    public AnaForm() : this(new CeviriServisi(Environment.GetEnvironmentVariable("CEVIRI_API_ADRESI")))
    {
    }

    public AnaForm(ICeviriServisi servis)
    {
        InitializeComponent();
        _servis = servis;
        DilleriYukle();
    }

    private void DilleriYukle()
    {
        // İki ComboBox'a ayrı liste veriyoruz; aynı listeyi paylaşırlarsa seçimleri birbirine bağlanır
        cmbKaynak.DataSource = DilListesi.Tumu.ToList();
        cmbHedef.DataSource = DilListesi.Tumu.ToList();
        cmbKaynak.SelectedItem = DilListesi.KodaGoreBul("tr");
        cmbHedef.SelectedItem = DilListesi.KodaGoreBul("en");
    }

    // ---------------- Çeviri ----------------

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        if (_iptal != null)
        {
            _iptal.Cancel(); // istek sürerken buton "İptal" görevi görür
            return;
        }
        await CevirAsync();
    }

    private async Task CevirAsync()
    {
        if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef)
            return;

        IstekBasladi(kaynak, hedef);
        try
        {
            CeviriKaydi kayit = await _servis.CevirAsync(txtKaynak.Text, kaynak, hedef, _iptal!.Token);
            txtHedef.Text = kayit.CeviriMetni;

            string oran = kayit.Benzerlik is double b ? $" · eşleşme %{b * 100:0}" : "";
            DurumYaz($"Çeviri tamamlandı: {kaynak.Ad} → {hedef.Ad}{oran}", Color.DarkGreen);
        }
        catch (CeviriHatasi hata)
        {
            DurumYaz(hata.Message, Color.Firebrick);
            MessageBox.Show(this, hata.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (OperationCanceledException)
        {
            DurumYaz("Çeviri isteği iptal edildi.", SystemColors.ControlText);
        }
        finally
        {
            IstekBitti();
        }
    }

    private void IstekBasladi(Dil kaynak, Dil hedef)
    {
        _iptal = new CancellationTokenSource();
        btnCevir.Text = "İptal";
        cmbKaynak.Enabled = cmbHedef.Enabled = btnDegistir.Enabled = false;
        txtKaynak.ReadOnly = true;
        prgIstek.Visible = true;
        DurumYaz($"Çevriliyor ({kaynak.Ad} → {hedef.Ad})...", SystemColors.ControlText);
    }

    private void IstekBitti()
    {
        _iptal?.Dispose();
        _iptal = null;
        btnCevir.Text = "Çevir";
        cmbKaynak.Enabled = cmbHedef.Enabled = btnDegistir.Enabled = true;
        txtKaynak.ReadOnly = false;
        prgIstek.Visible = false;
    }

    private void DurumYaz(string mesaj, Color renk)
    {
        lblDurum.Text = mesaj;
        lblDurum.ForeColor = renk;
    }

    // ---------------- Diğer kontroller ----------------

    private async void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true; // metne satır sonu eklenmesin
            if (_iptal == null)
                await CevirAsync();
        }
    }

    private void txtKaynak_TextChanged(object? sender, EventArgs e)
    {
        int uzunluk = txtKaynak.Text.Trim().Length;
        lblKarakter.Text = $"{uzunluk} / {CeviriServisi.AzamiKarakter}";
        lblKarakter.ForeColor = uzunluk > CeviriServisi.AzamiKarakter ? Color.Firebrick : SystemColors.GrayText;
    }

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        object? eskiKaynak = cmbKaynak.SelectedItem;
        cmbKaynak.SelectedItem = cmbHedef.SelectedItem;
        cmbHedef.SelectedItem = eskiKaynak;

        if (txtHedef.Text.Length > 0)
        {
            txtKaynak.Text = txtHedef.Text;
            txtHedef.Clear();
        }
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtHedef.Text.Length == 0)
        {
            DurumYaz("Kopyalanacak bir çeviri yok.", SystemColors.ControlText);
            return;
        }
        Clipboard.SetText(txtHedef.Text);
        DurumYaz("Çeviri panoya kopyalandı.", SystemColors.ControlText);
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        txtKaynak.Clear();
        txtHedef.Clear();
        DurumYaz("Hazır", SystemColors.ControlText);
        txtKaynak.Focus();
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        (_servis as IDisposable)?.Dispose();
    }
}
