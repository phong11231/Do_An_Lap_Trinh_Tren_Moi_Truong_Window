using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Nhan_Vien
{
    public string Ma_Nhan_Vien { get; set; } = null!;

    public string? Ten_Nhan_Vien { get; set; }

    public string? CCCD { get; set; }

    public string? Chuc_Vu { get; set; }

    public string? So_Dien_Thoai_Nhan_Vien { get; set; }

    public string? Gioi_Tinh_Nhan_Vien { get; set; }

    public string? Trang_Thai { get; set; }

    public string? Tai_Khoan { get; set; }

    public string? Mat_Khau { get; set; }

    public virtual ICollection<Hoa_Don> Hoa_Dons { get; set; } = new List<Hoa_Don>();

    public virtual ICollection<Phieu_Dat_Phong> Phieu_Dat_Phongs { get; set; } = new List<Phieu_Dat_Phong>();

    public virtual ICollection<Phieu_Lap_Dat> Phieu_Lap_Dats { get; set; } = new List<Phieu_Lap_Dat>();

    public virtual ICollection<Phieu_Su_Dung_Dich_Vu> Phieu_Su_Dung_Dich_Vus { get; set; } = new List<Phieu_Su_Dung_Dich_Vu>();
}
