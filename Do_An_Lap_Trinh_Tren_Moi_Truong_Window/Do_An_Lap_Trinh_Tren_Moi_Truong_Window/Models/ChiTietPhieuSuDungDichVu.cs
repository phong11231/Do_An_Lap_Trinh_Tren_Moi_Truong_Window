using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class ChiTietPhieuSuDungDichVu
{
    public string MaPhieuSuDungDichVu { get; set; } = null!;

    public string MaDichVu { get; set; } = null!;

    public DateOnly NgaySuDungDichVu { get; set; }

    public int? SoLuong { get; set; }

    public double? DonGiaRieng { get; set; }

    public virtual DichVu MaDichVuNavigation { get; set; } = null!;

    public virtual PhieuSuDungDichVu MaPhieuSuDungDichVuNavigation { get; set; } = null!;
}
