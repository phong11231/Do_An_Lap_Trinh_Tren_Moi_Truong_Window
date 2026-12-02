using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Phieu_Den_Bu
{
    public string Ma_Phieu_Den_Bu { get; set; } = null!;

    public DateOnly? Ngay_Lap__Phieu { get; set; }

    public double? Tong_Tien_Den_Bu { get; set; }

    public string? Ma_Nhan_Vien { get; set; }

    public string? Ma_Phieu_Dat_Phong { get; set; }

    public virtual ICollection<Chi_Tiet_Phieu_Den_Bu> Chi_Tiet_Phieu_Den_Bus { get; set; } = new List<Chi_Tiet_Phieu_Den_Bu>();

    public virtual Phieu_Dat_Phong? Ma_Phieu_Dat_PhongNavigation { get; set; }
}
