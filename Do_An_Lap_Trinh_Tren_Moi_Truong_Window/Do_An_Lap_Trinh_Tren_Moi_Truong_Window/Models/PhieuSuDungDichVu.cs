using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class PhieuSuDungDichVu
{
    public string MaPhieuSuDungDichVu { get; set; } = null!;

    public string? MaNhanVien { get; set; }

    public string? MaPhieuDatPhong { get; set; }

    public virtual ICollection<ChiTietPhieuSuDungDichVu> ChiTietPhieuSuDungDichVus { get; set; } = new List<ChiTietPhieuSuDungDichVu>();

    public virtual NhanVien? MaNhanVienNavigation { get; set; }

    public virtual PhieuDatPhong? MaPhieuDatPhongNavigation { get; set; }
}
