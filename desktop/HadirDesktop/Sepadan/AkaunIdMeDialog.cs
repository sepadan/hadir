using System.Drawing;
using System.Windows.Forms;

namespace HadirDesktop.Sepadan;

/// <summary>
/// Borang akaun idMe. Tetingkap Windows, bukan paparan web, supaya kata laluan tidak melalui skrip paparan. Nilai yang disimpan tidak
/// pernah dibaca semula ke dalam borang. Suis log masuk automatik berada pada halaman MOEIS dan Tetapan.
/// </summary>
public sealed class AkaunIdMeDialog : Form
{
    private readonly IKredensialIdMeStore _akaun;
    private readonly IIdMeLoginSettingsStore _tetapan;
    private readonly bool _ada;
    internal readonly TextBox Pengguna = new(), KataLaluan = new() { UseSystemPasswordChar = true }, Frasa = new() { UseSystemPasswordChar = true };
    internal readonly CheckBox TanpaFrasa = new() { Text = "Teruskan walaupun frasa keselamatan tidak dapat dibaca" };
    internal readonly Label Mesej = new();
    internal readonly Button Simpan = new() { Text = "Simpan", TabIndex = 90 }, Batal = new() { Text = "Batal", DialogResult = DialogResult.Cancel, TabIndex = 91 };

    public AkaunIdMeDialog(IKredensialIdMeStore akaun, IIdMeLoginSettingsStore tetapan, bool gelap)
    {
        (_akaun, _tetapan) = (akaun, tetapan);
        var s = akaun.Status();
        _ada = s.Ada && !s.Rosak;
        // Warna sama seperti app.css.
        Color W(int terang, int malam) => Color.FromArgb(255, Color.FromArgb(gelap ? malam : terang));
        Color kad = W(0xffffff, 0x1b2d28), dalam = W(0xf5faf7, 0x16261f), teks = W(0x153e39, 0xe4f1eb), redup = W(0x4c655f, 0xa4bcb3), garis = W(0xd5e5dd, 0x2c443c), aksen = W(0x116354, 0x8fdcc0);
        int U(int n) => LogicalToDeviceUnits(n);
        var lebar = U(400);

        Text = "Akaun idMe";
        Font = new Font("Segoe UI", 10f);
        (BackColor, ForeColor) = (kad, teks);
        (FormBorderStyle, MaximizeBox, MinimizeBox, ShowInTaskbar, StartPosition) = (FormBorderStyle.FixedDialog, false, false, false, FormStartPosition.CenterParent);

        // Kedudukan dikira terus. TableLayoutPanel dengan AutoSize kadangkala mengira lajur lebih lebar daripada borang dan memotong butang.
        List<(Control C, int Bawah)> susunan = [];
        void Tambah(Control c, int bawah) { susunan.Add((c, U(bawah))); Controls.Add(c); }
        Label Teks(string t, Color w, float saiz = 10f, FontStyle gaya = FontStyle.Regular) => new() { Text = t, ForeColor = w, AutoSize = false, UseMnemonic = false, UseCompatibleTextRendering = false, Font = new Font("Segoe UI", saiz, gaya) };
        Tambah(Teks(_ada ? "Akaun " + s.PenggunaSamar + " disimpan" : s.Ada ? "Akaun tersimpan rosak. Isi semula." : "Belum ada akaun disimpan", teks, 12f, FontStyle.Bold), 2);
        Tambah(Teks(_ada ? "Isi ketiga-tiga medan hanya untuk menukar akaun." : "Disulitkan oleh Windows pada PC ini dan tidak dihantar ke SePadan.", redup, 9.5f), 16);
        void Medan(string nama, TextBox t)
        {
            Tambah(Teks(nama, teks, 10f, FontStyle.Bold), 4);
            // TextBox satu baris tidak boleh ditinggikan, jadi bingkai panel memberi ruang di sekelilingnya.
            var p = new Panel { BackColor = garis, Padding = new Padding(1), Height = U(38) };
            var d = new Panel { Dock = DockStyle.Fill, BackColor = dalam };
            (t.BorderStyle, t.BackColor, t.ForeColor, t.AccessibleName, t.Width) = (BorderStyle.None, dalam, teks, nama, lebar - U(22));
            t.Location = new Point(U(10), (U(36) - t.PreferredHeight) / 2);
            d.Click += (_, _) => t.Focus();
            t.Enter += (_, _) => p.BackColor = aksen;
            t.Leave += (_, _) => p.BackColor = garis;
            d.Controls.Add(t);
            p.Controls.Add(d);
            Tambah(p, 14);
        }
        Medan("ID pengguna (No. Kad Pengenalan)", Pengguna);
        Medan("Kata laluan", KataLaluan);
        Medan("Frasa Kunci Keselamatan", Frasa);
        (TanpaFrasa.Checked, TanpaFrasa.Height) = (tetapan.Baca().BenarkanTerusTanpaFrasa, U(26));
        Tambah(TanpaFrasa, 0);
        Tambah(Teks("Frasa yang dapat dibaca tetapi berbeza sentiasa menghentikan log masuk.", redup, 9.5f), 10);
        TanpaFrasa.UseCompatibleTextRendering = false;
        (Mesej.AutoSize, Mesej.UseMnemonic, Mesej.UseCompatibleTextRendering, Mesej.ForeColor) = (false, false, false, W(0xa3202f, 0xffb0b8));
        Tambah(Mesej, 8);

        foreach (var (b, utama) in new[] { (Simpan, true), (Batal, false) })
        {
            (b.UseCompatibleTextRendering, b.FlatStyle, b.Size) = (false, FlatStyle.Flat, new Size(U(104), U(38)));
            (b.BackColor, b.ForeColor, b.FlatAppearance.BorderColor) = utama ? (aksen, W(0xffffff, 0x0b2a22), aksen) : (kad, teks, garis);
            Controls.Add(b);
        }
        void Susun()
        {
            var y = U(20);
            foreach (var (c, bawah) in susunan)
            {
                var tinggi = c is Label l ? Math.Max(l == Mesej ? U(22) : 0, TextRenderer.MeasureText(l.Text, l.Font, new Size(lebar - U(6), 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + U(2)) : c.Height;
                c.SetBounds(U(24), y, lebar, tinggi);
                y += tinggi + bawah;
            }
            Simpan.Location = new Point(U(24) + lebar - Simpan.Width, y);
            Batal.Location = new Point(Simpan.Left - U(8) - Batal.Width, y);
            ClientSize = new Size(lebar + U(48), Simpan.Bottom + U(20));
        }
        Mesej.TextChanged += (_, _) => Susun();
        Susun();
        (AcceptButton, CancelButton) = (Simpan, Batal);
        Simpan.Click += (_, _) => { if (SimpanAkaun()) DialogResult = DialogResult.OK; };
        HandleCreated += (_, _) => TetingkapSepadan.WarnaBingkai(Handle, gelap, kad);
    }

    /// <summary>Semua medan kosong mengekalkan akaun sedia ada; jika ada yang diisi, ketiga-tiganya diperlukan.</summary>
    internal bool SimpanAkaun()
    {
        string p = Pengguna.Text.Trim(), k = KataLaluan.Text, f = Frasa.Text.Trim();
        var kosong = p.Length == 0 && k.Length == 0 && f.Length == 0;
        if (!(kosong && _ada) && (p.Length == 0 || k.Length == 0 || f.Length == 0)) { Mesej.Text = "Isi ID pengguna, kata laluan dan frasa keselamatan."; return false; }
        try
        {
            if (!kosong) _akaun.Simpan(p, k, f);
            var t = _tetapan.Baca();
            t.BenarkanTerusTanpaFrasa = TanpaFrasa.Checked;
            _tetapan.Simpan(t);
        }
        catch (Exception e) { Mesej.Text = "Tidak dapat disimpan (" + e.GetType().Name + ")."; return false; }
        KataLaluan.Clear();
        Frasa.Clear();
        return true;
    }
}
