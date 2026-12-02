using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class PhieuDatPhong
{
    public string MaPhieuDatPhong { get; set; } = null!;

    public string? NgayLapPhieuDatPhong { get; set; }

    public DateOnly? NgayNhanPhong { get; set; }

    public DateOnly? NgayTraDuKien { get; set; }

    public double? TienCoc { get; set; }

    public string? MaNhanVien { get; set; }

    public string? MaKhachHang { get; set; }

    public virtual ICollection<ChiTietDatPhong> ChiTietDatPhongs { get; set; } = new List<ChiTietDatPhong>();

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual KhachHang? MaKhachHangNavigation { get; set; }

    public virtual NhanVien? MaNhanVienNavigation { get; set; }

    public virtual ICollection<PhieuDenBu> PhieuDenBus { get; set; } = new List<PhieuDenBu>();

    public virtual ICollection<PhieuSuDungDichVu> PhieuSuDungDichVus { get; set; } = new List<PhieuSuDungDichVu>();
}
