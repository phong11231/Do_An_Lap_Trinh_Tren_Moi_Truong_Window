using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Phieu_Lap_Dat
{
    public string Ma_Phieu_Lap_Dat { get; set; } = null!;

    public DateOnly? Ngay_Lap_Dat { get; set; }

    public string? Ma_Nhan_Vien { get; set; }

    public string? Ma_Phong { get; set; }

    public string? Hanh_Dong { get; set; }

    public virtual ICollection<Chi_Tiet_Phieu_Lap_Dat> Chi_Tiet_Phieu_Lap_Dats { get; set; } = new List<Chi_Tiet_Phieu_Lap_Dat>();

    public virtual Nhan_Vien? Ma_Nhan_VienNavigation { get; set; }

    public virtual Phong? Ma_PhongNavigation { get; set; }
}
