using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Chi_Tiet_Dat_Phong
{
    public string Ma_Phieu_Dat_Phong { get; set; } = null!;

    public string Ma_Phong { get; set; } = null!;

    public double? Gia_Phong { get; set; }

    public virtual Phieu_Dat_Phong Ma_Phieu_Dat_PhongNavigation { get; set; } = null!;

    public virtual Phong Ma_PhongNavigation { get; set; } = null!;
}
