using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Khach_Hang
{
    public string Ma_Khach_Hang { get; set; } = null!;

    public string? Ten_Khach_Hang { get; set; }

    public string? CCCD { get; set; }

    public string? Quoc_Tich { get; set; }

    public string? So_Dien_Thoai_Khach_Hang { get; set; }

    public string? Gioi_Tinh_Khach_Hang { get; set; }

    public virtual ICollection<Phieu_Dat_Phong> Phieu_Dat_Phongs { get; set; } = new List<Phieu_Dat_Phong>();
}
