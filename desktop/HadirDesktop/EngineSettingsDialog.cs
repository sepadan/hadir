using System.Drawing;
using System.Windows.Forms;

namespace HadirDesktop;

/// <summary>One admin code. No portal activity or idMe credential access.</summary>
public sealed class EngineSettingsDialog : Form
{
    private readonly DpapiRahsiaEnjinStore _store;
    private readonly Func<bool> _adaAktivitiSemasa;
    private readonly TextBox _kod = new() { Dock = DockStyle.Fill, UseSystemPasswordChar = true, MaxLength = 2048, Name = "kodSambungan" };
    private readonly Label _status = new() { Dock = DockStyle.Fill, ForeColor = Color.DimGray, Name = "statusSambungan" };
    private readonly PersaraanAutostartCompanion? _persaraan;
    private readonly Label _companion = new() { Dock = DockStyle.Fill };
    private readonly Button _hentikanCompanion = new() { Text = "Matikan autostart Companion lama", AutoSize = true };
    private readonly Button _pulihkanCompanion = new() { Text = "Pulihkan autostart Companion", AutoSize = true };
    private readonly Button _sambung = new() { Text = "Sambung", AutoSize = true };
    private readonly Button _pulihkan = new() { Text = "Pulihkan tetapan rosak", AutoSize = true };
    private readonly Button _putus = new() { Text = "Putuskan sambungan PC ini", AutoSize = true };
    private readonly Button _tutup = new() { Text = "Tutup", AutoSize = true };
    private readonly CheckBox _semakanTidakPasti = new() { Dock = DockStyle.Fill, Name = "pemulihanBackendTidakDicapai",
        Text = "Pemulihan: backend lama tidak dapat dicapai (perlu pengesahan berasingan)", AutoSize = true };
    private bool _sibuk;
    private readonly CancellationTokenSource _lifetime = new();
    private readonly Label _sasaran = new() { Dock = DockStyle.Fill, Name = "sasaranDeployment", Text = "Sasaran deployment akan dipaparkan selepas kod ditampal." };

    public EngineSettingsDialog(DpapiRahsiaEnjinStore store, HasilMigrasi? migrasi = null, PersaraanAutostartCompanion? persaraan = null, Func<bool>? adaAktivitiSemasa = null)
    {
        _store = store;
        _adaAktivitiSemasa = adaAktivitiSemasa ?? (() => false);
        _persaraan = persaraan;
        Text = "Tetapan Tempatan — HADIR Desktop";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(660, 580);
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 9, AutoScroll = true };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var height in new[] { 110, 28, 34, 60, 88, 42, 52, 52, 42 }) panel.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        panel.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "Jana satu kod di SePadan (Sambungan PC → Jana kod) atau di HADIR (Hantar ke MOEIS → Sambungan Desktop), kemudian tampal kod penuh di bawah. Kod HS1 SePadan luput selepas 15 minit dan sekali guna; kod HC1 Apps Script kekal sehingga digunakan. Ganti PC hanya untuk pemasangan yang masih mempunyai token pada PC ini. Jika PC hilang atau stor setempat dipadam, batalkan PC lama di SePadan dan jana kod PC baharu. Akaun idMe diurus secara berasingan." }, 0, 0);
        panel.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "Kod sambungan", TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        panel.Controls.Add(_kod, 0, 2);
        panel.Controls.Add(_sasaran, 0, 3);
        _kod.TextChanged += (_, _) =>
        {
            try
            {
                var value = KodSambungan.Baca(_kod.Text);
                var trusted = SambunganDesktopClient.SasaranDipercayai(value.ApiUrl, _store.BacaApiUrlUntukPaparan(), new[] { SambunganDesktopClient.BootstrapUrl });
                _sasaran.Text = (trusted ? "Sasaran dipercayai: " : "DITOLAK — sasaran tidak dipercayai: ") + value.ApiUrl;
                _sasaran.ForeColor = trusted ? Color.DarkGreen : Color.Firebrick;
            }
            catch { _sasaran.Text = "Tampal kod penuh untuk melihat deployment sasaran."; }
        };
        var urlSedia = _store.BacaApiUrlUntukPaparan();
        var jenisSedia = urlSedia is null ? "" : SasaranSepadan.SahkanEndpoint(urlSedia) ? "SePadan (HS1)" : "Apps Script (HC1)";
        _status.Text = _store.Status().Sedia
            ? "Sambungan sedia ada" + (jenisSedia.Length > 0 ? " [" + jenisSedia + "]" : "") + " dikekalkan dan akan digunakan semula setiap kali Desktop dibuka selagi token masih sah. Ganti PC hanya untuk pemasangan yang masih mempunyai token pada PC ini; jika stor setempat dipadam, guna kod PC baharu selepas membatalkan PC lama. Mulakan semula selepas menyambung."
            : "Belum ada sambungan yang boleh digunakan. Sambung dengan kod daripada admin, kemudian mulakan semula Desktop.";
        var idSedia = KodSambungan.IdDaripadaToken(_store.Baca()?.RahsiaEnjin);
        if (idSedia is not null) _status.Text = "ID PC: " + idSedia + ". " + _status.Text;
        panel.Controls.Add(_status, 0, 4);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        buttons.Controls.AddRange(new Control[] { _tutup, _sambung, _pulihkan, _putus });
        var lanjutan = new Button { Text = "Lanjutan (legasi)…", AutoSize = true };
        buttons.Controls.Add(lanjutan);
        lanjutan.Click += (_, _) => { if (!_sibuk) { using var d = new LegacyConnectionDialog(_store, _adaAktivitiSemasa); d.ShowDialog(this); } };
        panel.Controls.Add(buttons, 0, 5);
        panel.Controls.Add(_semakanTidakPasti, 0, 6);
        panel.Controls.Add(_companion, 0, 7);
        var legacy = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        legacy.Controls.AddRange(new Control[] { _pulihkanCompanion, _hentikanCompanion });
        panel.Controls.Add(legacy, 0, 8);
        Controls.Add(panel);
        AcceptButton = _sambung; CancelButton = _tutup;
        _tutup.Click += (_, _) => Close();
        _sambung.Click += async (_, _) => await SambungAsync(false);
        _pulihkan.Click += async (_, _) => await SambungAsync(true);
        _putus.Click += (_, _) => PutuskanSambungan();
        _hentikanCompanion.Click += (_, _) => HentikanCompanion();
        _pulihkanCompanion.Click += (_, _) => Jalankan(_persaraan!.Pulihkan());
        FormClosing += (_, e) => { e.Cancel = TangguhTutup(_sibuk, e.CloseReason); if (!e.Cancel) { _lifetime.Cancel(); _kod.Clear(); } };
        KemasKiniCompanion();
    }
    internal static bool TangguhTutup(bool sibuk, CloseReason reason) => sibuk && reason == CloseReason.UserClosing;

    // One local live-activity guard per save entry (pairing normal/restore and legacy).
    // The existing pairing preflight still checks BACKEND jobs; it does not check
    // MainForm's local cycle/claim. No duplicate local guard is added to that preflight.
    internal static bool BenarkanSimpanBackend(Func<bool> adaAktivitiSemasa, Action<string> status)
    {
        if (!adaAktivitiSemasa()) return true;
        status("Tugasan sedang berjalan \u2014 tunggu siap sebelum menyimpan sambungan baharu.");
        return false;
    }

    internal async Task SambungAsync(bool pulihkan)
    {
        if (_sibuk) return;
        if (!BenarkanSimpanBackend(_adaAktivitiSemasa, s => { _status.Text = s; _status.ForeColor = Color.Firebrick; })) return;
        string sasaran, cap;
        try
        {
            using var previewHttp = AppsScriptHttpHandler.BuatHttpClient();
            sasaran = new SambunganDesktopClient(previewHttp).SahkanSasaran(_kod.Text, _store);
            cap = _store.CapSimpanan();
        }
        catch (InvalidOperationException e) { _status.Text = e.Message; _status.ForeColor = Color.Firebrick; return; }
        catch { _status.Text = "Tetapan tempatan tidak dapat diperiksa; tiada kod ditebus."; return; }
        var mengganti = _store.AdaFailBackend;
        if ((pulihkan || mengganti) && MessageBox.Show(this,
            "Sasaran: " + sasaran + "\n\nSambungan semasa: " + (_store.BacaApiUrlUntukPaparan() ?? "tiada/tidak dapat dibaca") +
            "\n\nGanti sambungan pada PC ini? Tugasan aktif mesti selesai dahulu. Pemulihan rosak menyandarkan fail asal. Mulakan semula selepas selesai.",
            "Sahkan penggantian sambungan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        var pulihTidakPasti = _semakanTidakPasti.Checked && mengganti;
        if (pulihTidakPasti && MessageBox.Show(this,
            "Semakan backend lama mungkin gagal. Ini bukan bukti bahawa tugasan belum dihantar. " +
            "Semak PC lama dihentikan dan hasil tidak pasti dengan admin. Jangan hantar semula kehadiran. " +
            "Backend sasaran tetap menyekat tugasan aktif pemilik lama (atau semua pemilik jika ID/deployment lama tidak diketahui). " +
            "Jika deployment berubah, admin mesti menyemak tugasan pada backend lama secara berasingan. Teruskan pemulihan?",
            "Sahkan pemulihan tanpa semakan lama", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        var kod = _kod.Text; _kod.Clear();
        _sibuk = true;
        _semakanTidakPasti.Enabled = _kod.Enabled = _sambung.Enabled = _pulihkan.Enabled = _putus.Enabled = _tutup.Enabled = false;
        _hentikanCompanion.Enabled = _pulihkanCompanion.Enabled = false;
        _status.ForeColor = Color.DimGray; _status.Text = "Menyambung… Tunggu keputusan sebelum menutup dialog.";
        try
        {
            using var http = AppsScriptHttpHandler.BuatHttpClient();
            var id = await new SambunganDesktopClient(http).SambungAsync(kod, _store, pulihkan, _lifetime.Token, mengganti || pulihkan, cap, sahkanSemakanTidakPasti: pulihTidakPasti);
            if (IsDisposed) return;
            _status.ForeColor = Color.DarkGreen;
            _status.Text = "ID PC: " + id + ". Sambungan disimpan. MULAKAN SEMULA HADIR Desktop untuk menggunakan token peranti baharu. Akaun idMe kekal berasingan.";
        }
        catch (InvalidOperationException e) { if (!IsDisposed) { _status.ForeColor = Color.Firebrick; _status.Text = e.Message; } }
        catch { if (!IsDisposed) { _status.ForeColor = Color.Firebrick; _status.Text = "Sambungan tidak dapat disimpan. Semak daftar peranti dalam HADIR sebelum menjana kod baharu."; } }
        finally
        {
            _sibuk = false;
            if (!IsDisposed) { _semakanTidakPasti.Enabled = _kod.Enabled = _sambung.Enabled = _pulihkan.Enabled = _putus.Enabled = _tutup.Enabled = true; KemasKiniCompanion(); }
        }
    }

    /// <summary>
    /// Putuskan sambungan PC ini secara setempat: token dipadam, konfigurasi lain
    /// (contoh klien idMe) dikekalkan. Pembatalan di pelayan dibuat oleh admin.
    /// </summary>
    private void PutuskanSambungan()
    {
        if (_sibuk) return;
        if (!BenarkanSimpanBackend(_adaAktivitiSemasa, s => { _status.Text = s; _status.ForeColor = Color.Firebrick; })) return;
        if (MessageBox.Show(this,
            "Putuskan sambungan PC ini?\n\nToken sambungan dipadam daripada PC ini dan klaim & hantar berhenti selepas Desktop dimulakan semula. " +
            "Akses di pelayan TIDAK dibatalkan: batalkan PC dalam SePadan (Sambungan PC → Batalkan PC) atau daftar peranti HADIR. Akaun idMe tidak terjejas.",
            "Putuskan sambungan PC ini", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        try
        {
            _store.PutuskanSambungan();
            _status.ForeColor = Color.DarkGreen;
            _status.Text = "Sambungan diputuskan pada PC ini. Mulakan semula HADIR Desktop. Untuk menyambung semula, jana kod baharu di SePadan dan tampal di atas.";
            _sasaran.Text = "";
        }
        catch (InvalidOperationException e) { _status.ForeColor = Color.Firebrick; _status.Text = e.Message; }
        catch { _status.ForeColor = Color.Firebrick; _status.Text = "Sambungan tidak dapat diputuskan; tetapan lama dikekalkan."; }
    }

    private void KemasKiniCompanion()
    {
        if (_persaraan is null)
        {
            _companion.Text = "";
            _hentikanCompanion.Visible = _pulihkanCompanion.Visible = false;
            return;
        }
        _companion.Text = _persaraan.TeksStatus();
        _hentikanCompanion.Enabled = _persaraan.AutostartAda();
        _pulihkanCompanion.Enabled = !_persaraan.AutostartAda() && _persaraan.SandaranAda();
    }

    private void HentikanCompanion()
    {
        if (MessageBox.Show(this,
            "Ini memadam entri autostart Companion lama dengan sandaran yang boleh dipulihkan. Proses berjalan dan fail Companion tidak dipadam. Teruskan?",
            "Matikan autostart Companion lama", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            Jalankan(_persaraan!.Hentikan());
    }

    private void Jalankan(HasilPersaraan hasil)
    {
        _status.ForeColor = hasil.Berjaya ? Color.DarkGreen : Color.Firebrick;
        _status.Text = hasil.Mesej;
        KemasKiniCompanion();
    }
}
