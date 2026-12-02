using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Chi_Tiet_Phieu_Den_Bu
{
    public string Ma_Phieu_Den_Bu { get; set; } = null!;

    public string Ma_Tien_Nghi { get; set; } = null!;

    public int? So_Luong_Den_Bu { get; set; }

    public double? Don_Gia_Den_Bu { get; set; }

    public virtual Phieu_Den_Bu Ma_Phieu_Den_BuNavigation { get; set; } = null!;

    public virtual Tien_Nghi Ma_Tien_NghiNavigation { get; set; } = null!;
}
