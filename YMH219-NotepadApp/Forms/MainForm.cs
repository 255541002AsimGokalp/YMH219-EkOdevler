using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp.Forms;

public class MainForm : Form
{
    private readonly NotDeposu _depo = new();
    private List<Not> _notlar = new();
    private Not? _seciliNot;

    private readonly MenuStrip _menuStrip = new();
    private readonly TextBox _txtArama = new();
    private readonly ComboBox _cmbKategoriFiltre = new();
    private readonly ListBox _lstNotlar = new();
    private readonly Label _lblNotSayisi = new();

    private readonly TextBox _txtBaslik = new();
    private readonly ComboBox _cmbKategori = new();
    private readonly Label _lblTarihler = new();
    private readonly RichTextBox _rtbIcerik = new();

    private readonly Button _btnYeni = new();
    private readonly Button _btnKaydet = new();
    private readonly Button _btnSil = new();
    private readonly Button _btnTxtDisaAktar = new();
    private readonly Button _btnJsonKaydet = new();
    private readonly Button _btnJsonYukle = new();
    private readonly CheckBox _chkOtomatikKaydet = new();

    private readonly StatusStrip _statusStrip = new();
    private readonly ToolStripStatusLabel _lblDurum = new();

    public MainForm()
    {
        Text = "YMH 219 - Not Defteri Uygulaması (File I/O & JSON)";
        Size = new Size(980, 640);
        MinimumSize = new Size(860, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout();
        BindEvents();
        BaslangictaYukle();
    }

    private void InitializeLayout()
    {
        var dosyaMenu = new ToolStripMenuItem("Dosya");
        var mnuYeni = new ToolStripMenuItem("Yeni Not", null, (_, _) => YeniNotHazirla());
        var mnuJsonYukle = new ToolStripMenuItem("JSON Dosyasından Yükle...", null, (_, _) => DosyadanJsonYukle());
        var mnuJsonKaydet = new ToolStripMenuItem("JSON Olarak Kaydet...", null, (_, _) => DosyayaJsonKaydet());
        var mnuTxtAktar = new ToolStripMenuItem("Seçili Notu .txt Olarak Dışa Aktar...", null, (_, _) => SeciliNotuTxtDisaAktar());
        var mnuCikis = new ToolStripMenuItem("Çıkış", null, (_, _) => Close());

        dosyaMenu.DropDownItems.AddRange(new ToolStripItem[]
        {
            mnuYeni,
            new ToolStripSeparator(),
            mnuJsonYukle,
            mnuJsonKaydet,
            mnuTxtAktar,
            new ToolStripSeparator(),
            mnuCikis
        });
        _menuStrip.Items.Add(dosyaMenu);
        MainMenuStrip = _menuStrip;

        _lblDurum.Text = "Durum: Hazır";
        _statusStrip.Items.Add(_lblDurum);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 310,
            FixedPanel = FixedPanel.Panel1,
            Padding = new Padding(8)
        };

        var leftLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(4)
        };
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblAra = new Label { Text = "Notlarda Ara:", AutoSize = true, Margin = new Padding(0, 0, 0, 4) };
        _txtArama.Dock = DockStyle.Fill;
        _txtArama.PlaceholderText = "Başlık veya içerik ara...";

        _cmbKategoriFiltre.Dock = DockStyle.Fill;
        _cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbKategoriFiltre.Items.AddRange(new object[] { "Tümü", "Genel", "Ders", "İş", "Kişisel", "Önemli" });
        _cmbKategoriFiltre.SelectedIndex = 0;
        _cmbKategoriFiltre.Margin = new Padding(0, 6, 0, 6);

        _lstNotlar.Dock = DockStyle.Fill;
        _lstNotlar.IntegralHeight = false;

        _lblNotSayisi.Text = "Toplam: 0 not";
        _lblNotSayisi.AutoSize = true;
        _lblNotSayisi.ForeColor = Color.DimGray;
        _lblNotSayisi.Margin = new Padding(0, 6, 0, 0);

        leftLayout.Controls.Add(lblAra, 0, 0);
        leftLayout.Controls.Add(_txtArama, 0, 1);
        leftLayout.Controls.Add(_cmbKategoriFiltre, 0, 2);
        leftLayout.Controls.Add(_lstNotlar, 0, 3);
        leftLayout.Controls.Add(_lblNotSayisi, 0, 4);
        split.Panel1.Controls.Add(leftLayout);

        var rightLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(8, 4, 4, 4)
        };
        rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var headerPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            AutoSize = true
        };
        headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));

        headerPanel.Controls.Add(new Label { Text = "Başlık:", AutoSize = true }, 0, 0);
        headerPanel.Controls.Add(new Label { Text = "Kategori:", AutoSize = true }, 1, 0);

        _txtBaslik.Dock = DockStyle.Fill;
        _txtBaslik.PlaceholderText = "Not başlığını girin...";
        _txtBaslik.Margin = new Padding(0, 4, 8, 4);

        _cmbKategori.Dock = DockStyle.Fill;
        _cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbKategori.Items.AddRange(new object[] { "Genel", "Ders", "İş", "Kişisel", "Önemli" });
        _cmbKategori.SelectedIndex = 0;
        _cmbKategori.Margin = new Padding(0, 4, 0, 4);

        headerPanel.Controls.Add(_txtBaslik, 0, 1);
        headerPanel.Controls.Add(_cmbKategori, 1, 1);

        _lblTarihler.Text = "Oluşturma: - | Son Düzenleme: -";
        _lblTarihler.AutoSize = true;
        _lblTarihler.ForeColor = Color.DimGray;
        _lblTarihler.Margin = new Padding(0, 4, 0, 6);

        var lblIcerik = new Label { Text = "İçerik:", AutoSize = true, Margin = new Padding(0, 2, 0, 4) };

        _rtbIcerik.Dock = DockStyle.Fill;
        _rtbIcerik.Font = new Font("Segoe UI", 10f);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 8, 0, 0)
        };

        ConfigureButton(_btnYeni, "Yeni Not", Color.FromArgb(52, 152, 219));
        ConfigureButton(_btnKaydet, "Kaydet / Güncelle", Color.FromArgb(46, 204, 113));
        ConfigureButton(_btnSil, "Sil", Color.FromArgb(231, 76, 60));
        ConfigureButton(_btnTxtDisaAktar, ".txt Dışa Aktar", Color.FromArgb(155, 89, 182));
        ConfigureButton(_btnJsonKaydet, "JSON Kaydet", Color.FromArgb(52, 73, 94));
        ConfigureButton(_btnJsonYukle, "JSON Yükle", Color.FromArgb(127, 140, 141));

        _chkOtomatikKaydet.Text = "Otomatik Kaydet";
        _chkOtomatikKaydet.Checked = true;
        _chkOtomatikKaydet.AutoSize = true;
        _chkOtomatikKaydet.Margin = new Padding(10, 8, 0, 0);

        buttonPanel.Controls.AddRange(new Control[]
        {
            _btnYeni, _btnKaydet, _btnSil, _btnTxtDisaAktar, _btnJsonKaydet, _btnJsonYukle, _chkOtomatikKaydet
        });

        rightLayout.Controls.Add(headerPanel, 0, 0);
        rightLayout.Controls.Add(_lblTarihler, 0, 1);
        rightLayout.Controls.Add(lblIcerik, 0, 2);
        rightLayout.Controls.Add(_rtbIcerik, 0, 3);
        rightLayout.Controls.Add(buttonPanel, 0, 4);
        split.Panel2.Controls.Add(rightLayout);

        Controls.Add(split);
        Controls.Add(_menuStrip);
        Controls.Add(_statusStrip);
    }

    private static void ConfigureButton(Button btn, string text, Color backColor)
    {
        btn.Text = text;
        btn.AutoSize = true;
        btn.Height = 34;
        btn.Padding = new Padding(8, 2, 8, 2);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = backColor;
        btn.ForeColor = Color.White;
        btn.Cursor = Cursors.Hand;
        btn.Margin = new Padding(0, 0, 6, 6);
    }

    private void BindEvents()
    {
        _txtArama.TextChanged += (_, _) => ListeyiYenile();
        _cmbKategoriFiltre.SelectedIndexChanged += (_, _) => ListeyiYenile();
        _lstNotlar.SelectedIndexChanged += (_, _) => SeciliNotuGoster();

        _btnYeni.Click += (_, _) => YeniNotHazirla();
        _btnKaydet.Click += (_, _) => NotuKaydetVeyaGuncelle();
        _btnSil.Click += (_, _) => SeciliNotuSil();
        _btnTxtDisaAktar.Click += (_, _) => SeciliNotuTxtDisaAktar();
        _btnJsonKaydet.Click += (_, _) => DosyayaJsonKaydet();
        _btnJsonYukle.Click += (_, _) => DosyadanJsonYukle();
    }

    private void BaslangictaYukle()
    {
        try
        {
            _notlar = _depo.Yukle();
            ListeyiYenile();
            DurumGuncelle($"{_notlar.Count} not otomatik olarak yüklendi.");
        }
        catch (FileNotFoundException)
        {
            _notlar = new List<Not>();
            ListeyiYenile();
            DurumGuncelle("Henüz kayıtlı not dosyası yok. Yeni not ekleyebilirsiniz.");
        }
        catch (Exception ex)
        {
            _notlar = new List<Not>();
            ListeyiYenile();
            MessageBox.Show(
                "Not dosyası okunurken bir hata oluştu:" + Environment.NewLine + ex.Message,
                "Dosya Okuma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            DurumGuncelle("Hata: Not dosyası okunamadı.");
        }
    }

    private void ListeyiYenile()
    {
        string arama = _txtArama.Text.Trim().ToLowerInvariant();
        string seciliKategori = _cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";

        var filtrelenmis = _notlar
            .Where(n => seciliKategori == "Tümü" || n.Kategori == seciliKategori)
            .Where(n => string.IsNullOrEmpty(arama)
                        || n.Baslik.ToLowerInvariant().Contains(arama)
                        || n.Icerik.ToLowerInvariant().Contains(arama))
            .OrderByDescending(n => n.DuzenlemeTarihi)
            .ToList();

        _lstNotlar.BeginUpdate();
        _lstNotlar.Items.Clear();
        foreach (var not in filtrelenmis)
        {
            _lstNotlar.Items.Add(not);
        }
        _lstNotlar.EndUpdate();

        _lblNotSayisi.Text = $"Gösterilen: {filtrelenmis.Count} / Toplam: {_notlar.Count} not";
    }

    private void SeciliNotuGoster()
    {
        if (_lstNotlar.SelectedItem is not Not secili)
        {
            return;
        }

        _seciliNot = secili;
        _txtBaslik.Text = secili.Baslik;
        _cmbKategori.SelectedItem = _cmbKategori.Items.Contains(secili.Kategori) ? secili.Kategori : "Genel";
        _rtbIcerik.Text = secili.Icerik;
        _lblTarihler.Text = $"Oluşturma: {secili.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son Düzenleme: {secili.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        DurumGuncelle($"Seçili not: {secili.Baslik}");
    }

    private void YeniNotHazirla()
    {
        _seciliNot = null;
        _lstNotlar.ClearSelected();
        _txtBaslik.Clear();
        _rtbIcerik.Clear();
        _cmbKategori.SelectedIndex = 0;
        _lblTarihler.Text = "Oluşturma: Yeni Not | Son Düzenleme: -";
        _txtBaslik.Focus();
        DurumGuncelle("Yeni not oluşturuluyor...");
    }

    private void NotuKaydetVeyaGuncelle()
    {
        string baslik = _txtBaslik.Text.Trim();
        string icerik = _rtbIcerik.Text.Trim();
        string kategori = _cmbKategori.SelectedItem?.ToString() ?? "Genel";

        if (string.IsNullOrWhiteSpace(baslik))
        {
            MessageBox.Show("Lütfen not için bir başlık girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtBaslik.Focus();
            return;
        }

        if (_seciliNot == null)
        {
            var yeniNot = new Not
            {
                Baslik = baslik,
                Icerik = icerik,
                Kategori = kategori,
                OlusturmaTarihi = DateTime.Now,
                DuzenlemeTarihi = DateTime.Now
            };
            _notlar.Add(yeniNot);
            _seciliNot = yeniNot;
            DurumGuncelle($"Yeni not eklendi: {yeniNot.Baslik}");
        }
        else
        {
            _seciliNot.Baslik = baslik;
            _seciliNot.Icerik = icerik;
            _seciliNot.Kategori = kategori;
            _seciliNot.DuzenlemeTarihi = DateTime.Now;
            DurumGuncelle($"Not güncellendi: {_seciliNot.Baslik}");
        }

        _lblTarihler.Text = $"Oluşturma: {_seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son Düzenleme: {_seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";

        if (_chkOtomatikKaydet.Checked)
        {
            VarsayilanDosyayaKaydet();
        }

        ListeyiYenile();
    }

    private void SeciliNotuSil()
    {
        if (_seciliNot == null)
        {
            MessageBox.Show("Silmek için listeden bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onay = MessageBox.Show(
            $"'{_seciliNot.Baslik}' başlıklı notu silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        string silinenBaslik = _seciliNot.Baslik;
        _notlar.Remove(_seciliNot);
        YeniNotHazirla();

        if (_chkOtomatikKaydet.Checked)
        {
            VarsayilanDosyayaKaydet();
        }

        ListeyiYenile();
        DurumGuncelle($"Not silindi: {silinenBaslik}");
    }

    private void VarsayilanDosyayaKaydet()
    {
        try
        {
            _depo.Kaydet(_notlar);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Notlar kaydedilirken hata oluştu:" + Environment.NewLine + ex.Message,
                "Kaydetme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void DosyayaJsonKaydet()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Notları JSON Olarak Kaydet",
            Filter = "JSON Dosyası (*.json)|*.json",
            FileName = "notlar.json"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _depo.Kaydet(_notlar, dialog.FileName);
            DurumGuncelle($"Notlar JSON olarak kaydedildi: {Path.GetFileName(dialog.FileName)}");
            MessageBox.Show("Tüm notlar JSON formatında başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "JSON kaydetme hatası:" + Environment.NewLine + ex.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void DosyadanJsonYukle()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "JSON Not Dosyası Seç",
            Filter = "JSON Dosyası (*.json)|*.json"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _notlar = _depo.Yukle(dialog.FileName);
            YeniNotHazirla();
            ListeyiYenile();
            if (_chkOtomatikKaydet.Checked)
            {
                VarsayilanDosyayaKaydet();
            }
            DurumGuncelle($"{_notlar.Count} not yüklendi: {Path.GetFileName(dialog.FileName)}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "JSON yükleme hatası:" + Environment.NewLine + ex.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            DurumGuncelle("Hata: Seçilen JSON dosyası yüklenemedi.");
        }
    }

    private void SeciliNotuTxtDisaAktar()
    {
        if (_seciliNot == null)
        {
            MessageBox.Show("Dışa aktarmak için önce bir not seçin veya kaydedin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string guvenliDosyaAdi = string.Concat(_seciliNot.Baslik.Split(Path.GetInvalidFileNameChars()));
        if (string.IsNullOrWhiteSpace(guvenliDosyaAdi))
        {
            guvenliDosyaAdi = "not";
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Notu Düz Metin (.txt) Olarak Dışa Aktar",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"{guvenliDosyaAdi}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _depo.TxtDisaAktar(_seciliNot, dialog.FileName);
            DurumGuncelle($"Not .txt olarak dışa aktarıldı: {Path.GetFileName(dialog.FileName)}");
            MessageBox.Show("Seçili not düz metin (.txt) olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Dışa aktarma hatası:" + Environment.NewLine + ex.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void DurumGuncelle(string mesaj)
    {
        _lblDurum.Text = $"Durum: {mesaj}";
    }
}