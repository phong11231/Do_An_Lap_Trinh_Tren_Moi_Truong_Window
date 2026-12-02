using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Khu_Vuc
{
    public string Ma_Khu_Vuc { get; set; } = null!;

    public string? Ten_Khu_Vuc { get; set; }

    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
}
