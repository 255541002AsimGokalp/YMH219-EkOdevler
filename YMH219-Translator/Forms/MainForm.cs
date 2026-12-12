using YMH219_Translator.Models;
using YMH219_Translator.Services;

namespace YMH219_Translator.Forms;

public class MainForm : Form
{
    private readonly CeviriServisi _ceviriServisi = new();
    private List<CeviriKaydi> _gecmis = new();
    private bool _isTranslating;

    private readonly ComboBox _cmbKaynakDil = new();
    private readonly ComboBox _cmbHedefDil = new();
    private readonly Button _btnDilDegistir = new();
    private readonly Button _btnCevir = new();
    private readonly Button _btnTemizle = new();
    private readonly Button _btnKopyala = new();
    private readonly Button _btnGecmisKaydet = new();
    private readonly Button _btnGecmisTemizle = new();

    private readonly RichTextBox _rtbKaynak = new();
    private readonly RichTextBox _rtbHedef = new();
    private readonly ListBox _lstGecmis = new();
    private readonly Label _lblKarakter = new();

    private readonly StatusStrip _statusStrip = new();
    private readonly ToolStripStatusLabel _lblDurum = new();
    private readonly ToolStripProgressBar _progressBar = new();

    public MainForm()
    {
        Text = "YMH 219 - Çok Dilli Sözlük ve Çeviri Uygulaması (MyMemory API)";
        Size = new Size(1020, 660);
        MinimumSize = new Size(880, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout();
        DilleriDoldur();
        BindEvents();
        GecmisiBaslangictaYukle();
    }

    private void InitializeLayout()
    {
        _lblDurum.Text = "Durum: Hazır (MyMemory API)";
        _lblDurum.Spring = true;
        _lblDurum.TextAlign = ContentAlignment.MiddleLeft;

        _progressBar.Style = ProgressBarStyle.Marquee;
        _progressBar.MarqueeAnimationSpeed = 30;
        _progressBar.Visible = false;
        _progressBar.Width = 140;

        _statusStrip.Items.Add(_lblDurum);
        _statusStrip.Items.Add(_progressBar);

        var mainSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 710,
            Padding = new Padding(10)
        };

        var leftLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(4)
        };
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var topBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            AutoSize = true,
            Padding = new Padding(0, 0, 0, 8)
        };
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var lblKaynakDil = new Label { Text = "Kaynak Dil:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 6, 0) };
        _cmbKaynakDil.Dock = DockStyle.Fill;
        _cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;

        ConfigureButton(_btnDilDegistir, "<->", Color.FromArgb(52, 73, 94));
        _btnDilDegistir.Margin = new Padding(8, 0, 8, 0);
        _btnDilDegistir.Height = 30;

        var lblHedefDil = new Label { Text = "Hedef Dil:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 6, 0) };
        _cmbHedefDil.Dock = DockStyle.Fill;
        _cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;

        topBar.Controls.Add(lblKaynakDil, 0, 0);
        topBar.Controls.Add(_cmbKaynakDil, 1, 0);
        topBar.Controls.Add(_btnDilDegistir, 2, 0);
        topBar.Controls.Add(lblHedefDil, 3, 0);
        topBar.Controls.Add(_cmbHedefDil, 4, 0);

        var sourceGroup = new GroupBox { Text = "Çevrilecek Metin", Dock = DockStyle.Fill, Padding = new Padding(8) };
        _rtbKaynak.Dock = DockStyle.Fill;
        _rtbKaynak.Font = new Font("Segoe UI", 10.5f);
        sourceGroup.Controls.Add(_rtbKaynak);

        var targetGroup = new GroupBox { Text = "Çeviri Sonucu", Dock = DockStyle.Fill, Padding = new Padding(8) };
        _rtbHedef.Dock = DockStyle.Fill;
        _rtbHedef.Font = new Font("Segoe UI", 10.5f);
        _rtbHedef.ReadOnly = true;
        _rtbHedef.BackColor = Color.FromArgb(248, 249, 250);
        targetGroup.Controls.Add(_rtbHedef);

        var actionPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 8, 0, 0)
        };

        ConfigureButton(_btnCevir, "Çevir", Color.FromArgb(46, 204, 113));
        ConfigureButton(_btnKopyala, "Sonucu Kopyala", Color.FromArgb(52, 152, 219));
        ConfigureButton(_btnTemizle, "Temizle", Color.FromArgb(231, 76, 60));

        _lblKarakter.Text = "Karakter: 0 / 500";
        _lblKarakter.AutoSize = true;
        _lblKarakter.ForeColor = Color.DimGray;
        _lblKarakter.Margin = new Padding(12, 10, 0, 0);

        actionPanel.Controls.AddRange(new Control[] { _btnCevir, _btnKopyala, _btnTemizle, _lblKarakter });

        leftLayout.Controls.Add(topBar, 0, 0);
        leftLayout.Controls.Add(sourceGroup, 0, 1);
        leftLayout.Controls.Add(targetGroup, 0, 2);
        leftLayout.Controls.Add(actionPanel, 0, 3);
        mainSplit.Panel1.Controls.Add(leftLayout);

        var rightLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(4)
        };
        rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblGecmis = new Label
        {
            Text = "Çeviri Geçmişi (Tıklayarak Geri Yükle):",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 6)
        };

        _lstGecmis.Dock = DockStyle.Fill;
        _lstGecmis.IntegralHeight = false;

        var historyButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 0)
        };
        ConfigureButton(_btnGecmisKaydet, "Dışa Aktar (.json)", Color.FromArgb(155, 89, 182));
        ConfigureButton(_btnGecmisTemizle, "Geçmişi Sil", Color.FromArgb(127, 140, 141));
        historyButtons.Controls.AddRange(new Control[] { _btnGecmisKaydet, _btnGecmisTemizle });

        rightLayout.Controls.Add(lblGecmis, 0, 0);
        rightLayout.Controls.Add(_lstGecmis, 0, 1);
        rightLayout.Controls.Add(historyButtons, 0, 2);
        mainSplit.Panel2.Controls.Add(rightLayout);

        Controls.Add(mainSplit);
        Controls.Add(_statusStrip);
    }

    private static void ConfigureButton(Button btn, string text, Color backColor)
    {
        btn.Text = text;
        btn.AutoSize = true;
        btn.Height = 34;
        btn.Padding = new Padding(10, 2, 10, 2);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = backColor;
        btn.ForeColor = Color.White;
        btn.Cursor = Cursors.Hand;
        btn.Margin = new Padding(0, 0, 8, 4);
    }

    private void DilleriDoldur()
    {
        var diller1 = CeviriServisi.VarsayilanDilleriGetir();
        var diller2 = CeviriServisi.VarsayilanDilleriGetir();

        _cmbKaynakDil.DataSource = diller1;
        _cmbHedefDil.DataSource = diller2;

        _cmbKaynakDil.SelectedIndex = 0; // Türkçe
        _cmbHedefDil.SelectedIndex = 1;  // İngilizce
    }

    private void BindEvents()
    {
        _btnCevir.Click += async (_, _) => await CevirIsleminiBaslatAsync();
        _btnDilDegistir.Click += (_, _) => DilleriDegistir();
        _btnTemizle.Click += (_, _) => MetinleriTemizle();
        _btnKopyala.Click += (_, _) => SonucuKopyala();
        _btnGecmisKaydet.Click += (_, _) => GecmisiDisaAktar();
        _btnGecmisTemizle.Click += (_, _) => GecmisiTemizle();
        _lstGecmis.SelectedIndexChanged += (_, _) => GecmistenYukle();
        _rtbKaynak.TextChanged += (_, _) => KarakterSayisiniGuncelle();
        FormClosing += (_, _) => _ceviriServisi.Dispose();
    }

    private void GecmisiBaslangictaYukle()
    {
        _gecmis = _ceviriServisi.GecmisiYukle();
        GecmisListesiniYenile();
    }

    private void GecmisListesiniYenile()
    {
        _lstGecmis.BeginUpdate();
        _lstGecmis.Items.Clear();
        foreach (var kayit in _gecmis)
        {
            _lstGecmis.Items.Add(kayit);
        }
        _lstGecmis.EndUpdate();
    }

    private async Task CevirIsleminiBaslatAsync()
    {
        if (_isTranslating)
        {
            return;
        }

        string metin = _rtbKaynak.Text.Trim();
        if (string.IsNullOrWhiteSpace(metin))
        {
            MessageBox.Show("Lütfen çevirmek istediğiniz metni girin.", "Eksik Girdi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _rtbKaynak.Focus();
            return;
        }

        if (metin.Length > 500)
        {
            MessageBox.Show("Ücretsiz MyMemory API tek seferde en fazla 500 karakter desteklemektedir.", "Karakter Sınırı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var kaynak = _cmbKaynakDil.SelectedItem as DilSecenegi;
        var hedef = _cmbHedefDil.SelectedItem as DilSecenegi;
        if (kaynak == null || hedef == null)
        {
            return;
        }

        try
        {
            YukleniyorDurumu(true, $"Çevriliyor ({kaynak.Ad} -> {hedef.Ad})...");
            string sonuc = await _ceviriServisi.CevirAsync(metin, kaynak.Kod, hedef.Kod);
            _rtbHedef.Text = sonuc;

            var kayit = new CeviriKaydi
            {
                KaynakDil = kaynak.Kod,
                HedefDil = hedef.Kod,
                KaynakMetin = metin,
                CevrilenMetin = sonuc,
                Tarih = DateTime.Now
            };
            _gecmis.Insert(0, kayit);
            _ceviriServisi.GecmisiKaydet(_gecmis);
            GecmisListesiniYenile();

            YukleniyorDurumu(false, "Çeviri başarıyla tamamlandı.");
        }
        catch (Exception ex)
        {
            YukleniyorDurumu(false, "Çeviri sırasında hata oluştu.");
            MessageBox.Show(
                "Çeviri gerçekleştirilemedi:" + Environment.NewLine + ex.Message,
                "Ağ / Servis Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void YukleniyorDurumu(bool aktif, string mesaj)
    {
        _isTranslating = aktif;
        _btnCevir.Enabled = !aktif;
        _btnDilDegistir.Enabled = !aktif;
        _progressBar.Visible = aktif;
        _lblDurum.Text = "Durum: " + mesaj;
    }

    private void DilleriDegistir()
    {
        int kaynakIdx = _cmbKaynakDil.SelectedIndex;
        _cmbKaynakDil.SelectedIndex = _cmbHedefDil.SelectedIndex;
        _cmbHedefDil.SelectedIndex = kaynakIdx;

        if (!string.IsNullOrWhiteSpace(_rtbHedef.Text))
        {
            string gecici = _rtbKaynak.Text;
            _rtbKaynak.Text = _rtbHedef.Text;
            _rtbHedef.Text = gecici;
        }
    }

    private void MetinleriTemizle()
    {
        _rtbKaynak.Clear();
        _rtbHedef.Clear();
        _lblDurum.Text = "Durum: Alanlar temizlendi.";
        _rtbKaynak.Focus();
    }

    private void SonucuKopyala()
    {
        if (string.IsNullOrWhiteSpace(_rtbHedef.Text))
        {
            MessageBox.Show("Kopyalanacak çeviri metni bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Clipboard.SetText(_rtbHedef.Text);
        _lblDurum.Text = "Durum: Çeviri sonucu panoya kopyalandı.";
    }

    private void GecmistenYukle()
    {
        if (_lstGecmis.SelectedItem is not CeviriKaydi secili)
        {
            return;
        }

        _rtbKaynak.Text = secili.KaynakMetin;
        _rtbHedef.Text = secili.CevrilenMetin;
        DilSec(_cmbKaynakDil, secili.KaynakDil);
        DilSec(_cmbHedefDil, secili.HedefDil);
        _lblDurum.Text = $"Durum: Geçmişten yüklendi ({secili.Tarih:dd.MM.yyyy HH:mm}).";
    }

    private static void DilSec(ComboBox cmb, string dilKodu)
    {
        for (int i = 0; i < cmb.Items.Count; i++)
        {
            if (cmb.Items[i] is DilSecenegi dil && dil.Kod == dilKodu)
            {
                cmb.SelectedIndex = i;
                break;
            }
        }
    }

    private void GecmisiDisaAktar()
    {
        if (_gecmis.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak çeviri geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Çeviri Geçmişini Kaydet",
            Filter = "JSON Dosyası (*.json)|*.json",
            FileName = "ceviri_gecmisi.json"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _ceviriServisi.GecmisiKaydet(_gecmis, dialog.FileName);
            _lblDurum.Text = "Durum: Çeviri geçmişi dışa aktarıldı.";
            MessageBox.Show("Çeviri geçmişi JSON olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kaydetme hatası:" + Environment.NewLine + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GecmisiTemizle()
    {
        if (_gecmis.Count == 0)
        {
            return;
        }

        var onay = MessageBox.Show("Tüm çeviri geçmişini silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        _gecmis.Clear();
        _ceviriServisi.GecmisiKaydet(_gecmis);
        GecmisListesiniYenile();
        _lblDurum.Text = "Durum: Çeviri geçmişi temizlendi.";
    }

    private void KarakterSayisiniGuncelle()
    {
        int len = _rtbKaynak.Text.Length;
        _lblKarakter.Text = $"Karakter: {len} / 500";
        _lblKarakter.ForeColor = len > 500 ? Color.Crimson : Color.DimGray;
    }
}
