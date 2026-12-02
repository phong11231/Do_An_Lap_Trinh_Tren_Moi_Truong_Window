using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Phieu_Dat_Phong
{
    public string Ma_Phieu_Dat_Phong { get; set; } = null!;

    public string? Ngay_Lap_Phieu_Dat_Phong { get; set; }

    public DateOnly? Ngay_Nhan_Phong { get; set; }

    public DateOnly? Ngay_Tra_Du_Kien { get; set; }

    public double? Tien_Coc { get; set; }

    public string? Ma_Nhan_Vien { get; set; }

    public string? Ma_Khach_Hang { get; set; }

    public virtual ICollection<Chi_Tiet_Dat_Phong> Chi_Tiet_Dat_Phongs { get; set; } = new List<Chi_Tiet_Dat_Phong>();

    public virtual ICollection<Hoa_Don> Hoa_Dons { get; set; } = new List<Hoa_Don>();

    public virtual Khach_Hang? Ma_Khach_HangNavigation { get; set; }

    public virtual Nhan_Vien? Ma_Nhan_VienNavigation { get; set; }

    public virtual ICollection<Phieu_Den_Bu> Phieu_Den_Bus { get; set; } = new List<Phieu_Den_Bu>();

    public virtual ICollection<Phieu_Su_Dung_Dich_Vu> Phieu_Su_Dung_Dich_Vus { get; set; } = new List<Phieu_Su_Dung_Dich_Vu>();
}
