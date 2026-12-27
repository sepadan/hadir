namespace HadirDesktop.Sepadan;

/// <summary>Kelas dan nama REKAAN untuk demo dan simulator. Tiada murid sebenar.</summary>
public static class DataRekaan
{
    public static readonly string[] Kelas = ["1 BIJAK", "2 BIJAK", "3 BIJAK", "4 BIJAK", "5 BIJAK", "6 BIJAK"];
    private static readonly string[] Depan = ["ADAM", "BALQIS", "CHONG", "DEVI", "EMAN", "FARAH", "GOPAL", "HANA", "IZZAT", "JIA", "KAMAL", "LINA"];
    private static readonly string[] Belakang = ["REKAAN SATU", "REKAAN DUA", "REKAAN TIGA", "REKAAN EMPAT", "REKAAN LIMA", "REKAAN ENAM"];
    public static readonly (string Kategori, string Label, string[] Sebab)[] Katalog =
    [
        ("A", "PDPR", ["PEMBELAJARAN DI RUMAH"]), ("B", "AKTIVITI LUAR SEKOLAH", ["WAKIL SEKOLAH"]),
        ("D", "MASALAH KESIHATAN", ["DEMAM", "SAKIT MATA", "TEMUJANJI HOSPITAL/KLINIK"]),
        ("J", "MASALAH KELUARGA", ["BALIK KAMPUNG", "KEMATIAN AHLI KELUARGA TERDEKAT"]), ("N", "PONTENG", ["BANGUN LEWAT"]),
    ];

    public static string[] Murid(string kelas) =>
        Depan.Select(d => d + " " + (Array.IndexOf(Kelas, kelas) is >= 0 and var i ? Belakang[i] : "REKAAN")).ToArray();
}
