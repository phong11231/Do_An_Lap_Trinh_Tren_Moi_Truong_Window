using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class ChiTietPhieuLapDat
{
    public string MaPhieuLapDat { get; set; } = null!;

    public string MaTienNghi { get; set; } = null!;

    public string? TinhTrang { get; set; }

    public virtual PhieuLapDat MaPhieuLapDatNavigation { get; set; } = null!;

    public virtual TienNghi MaTienNghiNavigation { get; set; } = null!;
}
