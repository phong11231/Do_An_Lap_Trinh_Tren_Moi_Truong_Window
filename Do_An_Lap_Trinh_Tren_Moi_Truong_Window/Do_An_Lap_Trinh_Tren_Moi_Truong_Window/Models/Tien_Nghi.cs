using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Tien_Nghi
{
    public string Ma_Tien_Nghi { get; set; } = null!;

    public string? Ten_Tien_Nghi { get; set; }

    public string? Tinh_Trang_Lap_Dat { get; set; }

    public double? Don_Gia_Den_Bu { get; set; }

    public virtual ICollection<Chi_Tiet_Phieu_Den_Bu> Chi_Tiet_Phieu_Den_Bus { get; set; } = new List<Chi_Tiet_Phieu_Den_Bu>();

    public virtual ICollection<Chi_Tiet_Phieu_Lap_Dat> Chi_Tiet_Phieu_Lap_Dats { get; set; } = new List<Chi_Tiet_Phieu_Lap_Dat>();
}
