using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class HoaDon
{
    public string MaHoaDon { get; set; } = null!;

    public DateOnly? NgayLapHoaDon { get; set; }

    public string? MaNhanVien { get; set; }

    public string? MaPhieuDatPhong { get; set; }

    public double? TongTien { get; set; }

    public virtual NhanVien? MaNhanVienNavigation { get; set; }

    public virtual PhieuDatPhong? MaPhieuDatPhongNavigation { get; set; }
}
