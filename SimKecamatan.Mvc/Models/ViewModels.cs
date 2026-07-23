namespace SimKecamatan.Mvc.Models;

// ===================== Auth =====================
public class LoginViewModel
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}

public class SessionUser
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiredAt { get; set; }
}

// ===================== Generic Paged Result =====================
public class PagedResultViewModel<T>
{
    public List<T> Data { get; set; } = new();
    public int Halaman { get; set; }
    public int PerHalaman { get; set; }
    public int TotalRecord { get; set; }
    public int TotalHalaman { get; set; }
}

// ===================== Warga =====================
public class WargaViewModel
{
    public string NIK { get; set; } = string.Empty;
    public string NamaLengkap { get; set; } = string.Empty;
    public string NoWhatsApp { get; set; } = string.Empty;
    public string JenisKelamin { get; set; } = "L";
    public string? TempatLahir { get; set; }
    public DateTime? TanggalLahir { get; set; }
    public string Alamat { get; set; } = string.Empty;
    public string? RT { get; set; }
    public string? RW { get; set; }
    public string? Kelurahan { get; set; }
    public string? Kecamatan { get; set; }
    public string? Pekerjaan { get; set; }
}

// ===================== Jenis Surat =====================
public class JenisSuratViewModel
{
    public int IDJenisSurat { get; set; }
    public string KodeSurat { get; set; } = string.Empty;
    public string NamaSurat { get; set; } = string.Empty;
    public int EstimasiHari { get; set; }
    public bool Aktif { get; set; } = true;
}

// ===================== Pengajuan Surat =====================
public class PengajuanSuratViewModel
{
    public Guid IDPengajuan { get; set; }
    public string NomorRegistrasi { get; set; } = string.Empty;
    public string NIK { get; set; } = string.Empty;
    public string? NamaLengkap { get; set; }
    public int IDJenisSurat { get; set; }
    public string? NamaSurat { get; set; }
    public DateTime TanggalPengajuan { get; set; }
    public string StatusBerkas { get; set; } = "Antrean";
    public string? Keterangan { get; set; }
}

public class CreatePengajuanViewModel
{
    public string NIK { get; set; } = string.Empty;
    public int IDJenisSurat { get; set; }
    public string? Keterangan { get; set; }
    public List<JenisSuratViewModel> DaftarJenisSurat { get; set; } = new();
}

public class UpdateStatusViewModel
{
    public Guid IDPengajuan { get; set; }
    public string StatusBerkas { get; set; } = string.Empty;
    public string? Keterangan { get; set; }
}

// ===================== Akun Login (khusus Admin) =====================
public class AkunViewModel
{
    public int IdAkun { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? NIP { get; set; }
    public string Role { get; set; } = "Operator";
    public bool StatusAktif { get; set; } = true;
    public DateTime? LastLogin { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAkunViewModel
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? NIP { get; set; }
    public string Role { get; set; } = "Operator";
}

// ===================== Dashboard =====================
public class DashboardViewModel
{
    public int TotalWarga { get; set; }
    public int TotalPengajuan { get; set; }
    public int TotalAntrean { get; set; }
    public int TotalDiproses { get; set; }
    public int TotalSiapTte { get; set; }
    public int TotalSelesai { get; set; }
    public int TotalDitolak { get; set; }
    public int TotalAkun { get; set; }
    public List<JenisSuratStat> PerJenisSurat { get; set; } = new();
}

public class JenisSuratStat
{
    public string JenisSurat { get; set; } = string.Empty;
    public int Jumlah { get; set; }
}

// ===================== TTE Camat =====================
public class TteRequestViewModel
{
    public Guid IdPengajuan { get; set; }
    public string Passphrase { get; set; } = string.Empty;
}
