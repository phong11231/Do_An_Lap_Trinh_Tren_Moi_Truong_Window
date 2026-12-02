using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class PhieuDenBu
{
    public string MaPhieuDenBu { get; set; } = null!;

    public DateOnly? NgayLapPhieu { get; set; }

    public double? TongTienDenBu { get; set; }

    public string? MaNhanVien { get; set; }

    public string? MaPhieuDatPhong { get; set; }

    public virtual ICollection<ChiTietPhieuDenBu> ChiTietPhieuDenBus { get; set; } = new List<ChiTietPhieuDenBu>();

    public virtual PhieuDatPhong? MaPhieuDatPhongNavigation { get; set; }
}
