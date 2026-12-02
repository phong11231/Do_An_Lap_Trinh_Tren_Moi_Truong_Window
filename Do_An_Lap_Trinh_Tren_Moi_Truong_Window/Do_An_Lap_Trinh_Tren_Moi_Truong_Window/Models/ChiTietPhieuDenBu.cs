using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class ChiTietPhieuDenBu
{
    public string MaPhieuDenBu { get; set; } = null!;

    public string MaTienNghi { get; set; } = null!;

    public int? SoLuongDenBu { get; set; }

    public double? DonGiaDenBu { get; set; }

    public virtual PhieuDenBu MaPhieuDenBuNavigation { get; set; } = null!;

    public virtual TienNghi MaTienNghiNavigation { get; set; } = null!;
}
