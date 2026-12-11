using CeviriUygulamasi.Models;
using CeviriUygulamasi.Services;

namespace CeviriUygulamasi;

public partial class AnaForm : Form
{
    private readonly ICeviriServisi _servis;
    private readonly GecmisServisi _gecmis;
    private CancellationTokenSource? _iptal; // null değilse bir istek sürüyor demektir

    // CEVIRI_API_ADRESI ve CEVIRI_GECMIS_DOSYASI ortam değişkenleri yalnızca test içindir
    // (ör. çevrimdışı hatayı göstermek veya ayrı bir geçmiş dosyası kullanmak).
    public AnaForm() : this(
        new CeviriServisi(Environment.GetEnvironmentVariable("CEVIRI_API_ADRESI")),
        new GecmisServisi(Environment.GetEnvironmentVariable("CEVIRI_GECMIS_DOSYASI")))
    {
    }

    public AnaForm(ICeviriServisi servis, GecmisServisi gecmis)
    {
        InitializeComponent();
        _servis = servis;
        _gecmis = gecmis;
        DilleriYukle();
    }

    private async void AnaForm_Load(object? sender, EventArgs e)
    {
        try
        {
            await _gecmis.YukleAsync();
        }
        catch (GecmisHatasi hata)
        {
            DurumYaz(hata.Message, Color.Firebrick);
        }
        GecmisiGoster();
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

        // Hatalı girişi istek başlamadan yakala; arayüz "çevriliyor" moduna hiç geçmesin
        try
        {
            CeviriServisi.GirdiyiDogrula(txtKaynak.Text, kaynak, hedef);
        }
        catch (CeviriHatasi hata)
        {
            DurumYaz(hata.Message, Color.Firebrick);
            MessageBox.Show(this, hata.Message, "Eksik veya hatalı giriş", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtKaynak.Focus();
            return;
        }

        IstekBasladi(kaynak, hedef);
        try
        {
            CeviriKaydi kayit = await _servis.CevirAsync(txtKaynak.Text, kaynak, hedef, _iptal!.Token);
            txtHedef.Text = kayit.CeviriMetni;

            string oran = kayit.Benzerlik is double b ? $" · eşleşme %{b * 100:0}" : "";
            DurumYaz($"Çeviri tamamlandı: {kaynak.Ad} → {hedef.Ad}{oran}", Color.DarkGreen);

            await GecmiseEkleAsync(kayit);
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

    // ---------------- Geçmiş ----------------

    private async Task GecmiseEkleAsync(CeviriKaydi kayit)
    {
        try
        {
            await _gecmis.EkleAsync(kayit);
        }
        catch (GecmisHatasi hata)
        {
            // Çeviri başarılı oldu; yalnızca dosyaya yazılamadı, bunu bildirmek yeterli
            DurumYaz(hata.Message, Color.Firebrick);
        }
        GecmisiGoster();
    }

    private void GecmisiGoster()
    {
        lstGecmis.BeginUpdate();
        lstGecmis.Items.Clear();
        foreach (CeviriKaydi kayit in _gecmis.Kayitlar)
            lstGecmis.Items.Add(kayit);
        lstGecmis.EndUpdate();
        grpGecmis.Text = $"Çeviri Geçmişi ({_gecmis.Kayitlar.Count})";
    }

    private void lstGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (lstGecmis.SelectedItem is not CeviriKaydi kayit || _iptal != null)
            return;

        // Kayıttaki dil kodu listede yoksa mevcut seçim korunur
        if (DilListesi.KodaGoreBul(kayit.KaynakDilKodu) is Dil kaynak)
            cmbKaynak.SelectedItem = kaynak;
        if (DilListesi.KodaGoreBul(kayit.HedefDilKodu) is Dil hedef)
            cmbHedef.SelectedItem = hedef;

        txtKaynak.Text = kayit.KaynakMetin;
        txtHedef.Text = kayit.CeviriMetni;
        DurumYaz($"Geçmişten yüklendi ({kayit.Tarih:dd.MM.yyyy HH:mm}).", SystemColors.ControlText);
    }

    private async void btnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Kayitlar.Count == 0)
            return;

        DialogResult cevap = MessageBox.Show(this, "Tüm çeviri geçmişi silinsin mi?", "Geçmişi Temizle",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            await _gecmis.TemizleAsync();
            DurumYaz("Çeviri geçmişi temizlendi.", SystemColors.ControlText);
        }
        catch (GecmisHatasi hata)
        {
            DurumYaz(hata.Message, Color.Firebrick);
        }
        GecmisiGoster();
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
