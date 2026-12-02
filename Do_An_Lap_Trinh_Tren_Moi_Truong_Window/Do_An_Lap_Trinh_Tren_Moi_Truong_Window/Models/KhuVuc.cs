using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class KhuVuc
{
    public string MaKhuVuc { get; set; } = null!;

    public string? TenKhuVuc { get; set; }

    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
}
