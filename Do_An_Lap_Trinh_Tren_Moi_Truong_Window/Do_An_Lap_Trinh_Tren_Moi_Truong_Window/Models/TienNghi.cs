using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class TienNghi
{
    public string MaTienNghi { get; set; } = null!;

    public string? TenTienNghi { get; set; }

    public virtual ICollection<ChiTietPhieuDenBu> ChiTietPhieuDenBus { get; set; } = new List<ChiTietPhieuDenBu>();

    public virtual ICollection<ChiTietPhieuLapDat> ChiTietPhieuLapDats { get; set; } = new List<ChiTietPhieuLapDat>();
}
