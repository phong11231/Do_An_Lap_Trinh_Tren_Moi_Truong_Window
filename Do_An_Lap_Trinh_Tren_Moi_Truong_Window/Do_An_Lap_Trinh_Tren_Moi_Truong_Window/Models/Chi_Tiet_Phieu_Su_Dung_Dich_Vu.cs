using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Chi_Tiet_Phieu_Su_Dung_Dich_Vu
{
    public string Ma_Phieu_Su_Dung_Dich_Vu { get; set; } = null!;

    public string Ma_Dich_Vu { get; set; } = null!;

    public DateOnly Ngay_Su_Dung_Dich_Vu { get; set; }

    public int? So_Luong { get; set; }

    public double? Don_Gia_Rieng { get; set; }

    public virtual Dich_Vu Ma_Dich_VuNavigation { get; set; } = null!;

    public virtual Phieu_Su_Dung_Dich_Vu Ma_Phieu_Su_Dung_Dich_VuNavigation { get; set; } = null!;
}
