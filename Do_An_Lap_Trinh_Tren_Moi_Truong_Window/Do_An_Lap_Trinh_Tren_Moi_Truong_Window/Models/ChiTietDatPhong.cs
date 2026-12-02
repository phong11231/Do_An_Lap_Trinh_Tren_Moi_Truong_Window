using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class ChiTietDatPhong
{
    public string MaPhieuDatPhong { get; set; } = null!;

    public string MaPhong { get; set; } = null!;

    public double? GiaPhong { get; set; }

    public virtual PhieuDatPhong MaPhieuDatPhongNavigation { get; set; } = null!;

    public virtual Phong MaPhongNavigation { get; set; } = null!;
}
