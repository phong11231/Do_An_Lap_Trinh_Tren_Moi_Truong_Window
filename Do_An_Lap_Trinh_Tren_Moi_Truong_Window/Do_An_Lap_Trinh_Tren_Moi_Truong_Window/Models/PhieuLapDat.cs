using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class PhieuLapDat
{
    public string MaPhieuLapDat { get; set; } = null!;

    public DateOnly? NgayLapDat { get; set; }

    public string? MaNhanVien { get; set; }

    public string? MaPhong { get; set; }

    public virtual ICollection<ChiTietPhieuLapDat> ChiTietPhieuLapDats { get; set; } = new List<ChiTietPhieuLapDat>();

    public virtual NhanVien? MaNhanVienNavigation { get; set; }

    public virtual Phong? MaPhongNavigation { get; set; }
}
