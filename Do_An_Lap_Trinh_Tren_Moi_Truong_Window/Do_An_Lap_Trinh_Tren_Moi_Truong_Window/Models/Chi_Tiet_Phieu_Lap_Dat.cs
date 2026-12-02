using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Chi_Tiet_Phieu_Lap_Dat
{
    public string Ma_Phieu_Lap_Dat { get; set; } = null!;

    public string Ma_Tien_Nghi { get; set; } = null!;

    public string? Tinh_Trang { get; set; }

    public virtual Phieu_Lap_Dat Ma_Phieu_Lap_DatNavigation { get; set; } = null!;

    public virtual Tien_Nghi Ma_Tien_NghiNavigation { get; set; } = null!;
}
