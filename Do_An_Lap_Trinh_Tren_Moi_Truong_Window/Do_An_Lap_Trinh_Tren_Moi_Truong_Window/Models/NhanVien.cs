using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class NhanVien
{
    public string MaNhanVien { get; set; } = null!;

    public string? TenNhanVien { get; set; }

    public string? Cccd { get; set; }

    public string? ChucVu { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual ICollection<PhieuDatPhong> PhieuDatPhongs { get; set; } = new List<PhieuDatPhong>();

    public virtual ICollection<PhieuLapDat> PhieuLapDats { get; set; } = new List<PhieuLapDat>();

    public virtual ICollection<PhieuSuDungDichVu> PhieuSuDungDichVus { get; set; } = new List<PhieuSuDungDichVu>();
}
