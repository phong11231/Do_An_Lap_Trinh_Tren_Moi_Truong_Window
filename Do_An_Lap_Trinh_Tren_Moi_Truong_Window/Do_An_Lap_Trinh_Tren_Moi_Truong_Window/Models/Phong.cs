using System;
using System.Collections.Generic;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Phong
{
    public string MaPhong { get; set; } = null!;

    public int? SoNguoiToiDa { get; set; }

    public double? DonGiaTheoNgay { get; set; }

    public string? LoaiPhong { get; set; }

    public string? TrangThai { get; set; }

    public string? MaKhuVuc { get; set; }

    public virtual ICollection<ChiTietDatPhong> ChiTietDatPhongs { get; set; } = new List<ChiTietDatPhong>();

    public virtual KhuVuc? MaKhuVucNavigation { get; set; }

    public virtual ICollection<PhieuLapDat> PhieuLapDats { get; set; } = new List<PhieuLapDat>();
}
