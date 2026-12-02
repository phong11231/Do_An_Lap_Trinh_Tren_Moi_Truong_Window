using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Dich_Vu
{
    public string Ma_Dich_Vu { get; set; } = null!;

    public string? Ten_Dich_Vu { get; set; }

    public string? Don_Vi_Tinh { get; set; }

    public double? Don_Gia_Rieng { get; set; }

    public string? Dich_Vu1 { get; set; }

    public virtual ICollection<Chi_Tiet_Phieu_Su_Dung_Dich_Vu> Chi_Tiet_Phieu_Su_Dung_Dich_Vus { get; set; } = new List<Chi_Tiet_Phieu_Su_Dung_Dich_Vu>();
}
