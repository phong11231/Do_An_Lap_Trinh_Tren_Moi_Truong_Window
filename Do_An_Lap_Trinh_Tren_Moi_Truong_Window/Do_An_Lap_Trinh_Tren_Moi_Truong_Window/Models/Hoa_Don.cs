using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Hoa_Don
{
    public string Ma_Hoa_Don { get; set; } = null!;

    public DateOnly? Ngay_Lap_Hoa_Don { get; set; }

    public string? Ma_Nhan_Vien { get; set; }

    public string? Ma_Phieu_Dat_Phong { get; set; }

    public double? Tong_Tien { get; set; }

    public virtual Nhan_Vien? Ma_Nhan_VienNavigation { get; set; }

    public virtual Phieu_Dat_Phong? Ma_Phieu_Dat_PhongNavigation { get; set; }
}
