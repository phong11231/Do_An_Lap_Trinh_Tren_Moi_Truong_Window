using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Phong
{
    public string Ma_Phong { get; set; } = null!;

    public int? So_Nguoi_Toi_Da { get; set; }

    public double? Don_Gia_Theo_Ngay { get; set; }

    public string? Loai_Phong { get; set; }

    public string? Trang_Thai { get; set; }

    public string? Ma_Khu_Vuc { get; set; }

    public virtual ICollection<Chi_Tiet_Dat_Phong> Chi_Tiet_Dat_Phongs { get; set; } = new List<Chi_Tiet_Dat_Phong>();

    public virtual Khu_Vuc? Ma_Khu_VucNavigation { get; set; }

    public virtual ICollection<Phieu_Lap_Dat> Phieu_Lap_Dats { get; set; } = new List<Phieu_Lap_Dat>();
}
