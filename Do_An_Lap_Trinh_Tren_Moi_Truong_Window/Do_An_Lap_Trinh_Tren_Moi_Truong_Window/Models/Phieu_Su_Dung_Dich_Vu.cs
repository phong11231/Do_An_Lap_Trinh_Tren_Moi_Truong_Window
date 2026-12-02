using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Phieu_Su_Dung_Dich_Vu
{
    public string Ma_Phieu_Su_Dung_Dich_Vu { get; set; } = null!;

    public string? Ma_Nhan_Vien { get; set; }

    public string? Ma_Phieu_Dat_Phong { get; set; }

    public virtual ICollection<Chi_Tiet_Phieu_Su_Dung_Dich_Vu> Chi_Tiet_Phieu_Su_Dung_Dich_Vus { get; set; } = new List<Chi_Tiet_Phieu_Su_Dung_Dich_Vu>();

    public virtual Nhan_Vien? Ma_Nhan_VienNavigation { get; set; }

    public virtual Phieu_Dat_Phong? Ma_Phieu_Dat_PhongNavigation { get; set; }
}
