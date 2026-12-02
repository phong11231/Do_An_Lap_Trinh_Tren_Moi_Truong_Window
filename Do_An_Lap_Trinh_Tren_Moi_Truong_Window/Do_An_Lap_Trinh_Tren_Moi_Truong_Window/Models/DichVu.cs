using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class DichVu
{
    public string MaDichVu { get; set; } = null!;

    public string? TenDichVu { get; set; }

    public string? DonViTinh { get; set; }

    public double? DonGiaRieng { get; set; }

    public string? DichVu1 { get; set; }

    public virtual ICollection<ChiTietPhieuSuDungDichVu> ChiTietPhieuSuDungDichVus { get; set; } = new List<ChiTietPhieuSuDungDichVu>();
}
