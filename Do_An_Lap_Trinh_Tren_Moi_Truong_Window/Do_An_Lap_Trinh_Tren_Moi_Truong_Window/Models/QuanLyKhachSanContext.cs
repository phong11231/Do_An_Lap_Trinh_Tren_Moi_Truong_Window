using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class QuanLyKhachSanContext : DbContext
{
    public QuanLyKhachSanContext()
    {
    }

    public QuanLyKhachSanContext(DbContextOptions<QuanLyKhachSanContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietDatPhong> ChiTietDatPhongs { get; set; }

    public virtual DbSet<ChiTietPhieuDenBu> ChiTietPhieuDenBus { get; set; }

    public virtual DbSet<ChiTietPhieuLapDat> ChiTietPhieuLapDats { get; set; }

    public virtual DbSet<ChiTietPhieuSuDungDichVu> ChiTietPhieuSuDungDichVus { get; set; }

    public virtual DbSet<DichVu> DichVus { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<KhuVuc> KhuVucs { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<PhieuDatPhong> PhieuDatPhongs { get; set; }

    public virtual DbSet<PhieuDenBu> PhieuDenBus { get; set; }

    public virtual DbSet<PhieuLapDat> PhieuLapDats { get; set; }

    public virtual DbSet<PhieuSuDungDichVu> PhieuSuDungDichVus { get; set; }

    public virtual DbSet<Phong> Phongs { get; set; }

    public virtual DbSet<TienNghi> TienNghis { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=Quan_Ly_Khach_San;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietDatPhong>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuDatPhong, e.MaPhong });

            entity.ToTable("Chi_Tiet_Dat_Phong");

            entity.Property(e => e.MaPhieuDatPhong)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Dat_Phong");
            entity.Property(e => e.MaPhong)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phong");
            entity.Property(e => e.GiaPhong).HasColumnName("Gia_Phong");

            entity.HasOne(d => d.MaPhieuDatPhongNavigation).WithMany(p => p.ChiTietDatPhongs)
                .HasForeignKey(d => d.MaPhieuDatPhong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Dat_Phong_Phieu_Dat_Phong");

            entity.HasOne(d => d.MaPhongNavigation).WithMany(p => p.ChiTietDatPhongs)
                .HasForeignKey(d => d.MaPhong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Dat_Phong_Phong");
        });

        modelBuilder.Entity<ChiTietPhieuDenBu>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuDenBu, e.MaTienNghi });

            entity.ToTable("Chi_Tiet_Phieu_Den_Bu");

            entity.Property(e => e.MaPhieuDenBu)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Den_Bu");
            entity.Property(e => e.MaTienNghi)
                .HasMaxLength(50)
                .HasColumnName("Ma_Tien_Nghi");
            entity.Property(e => e.DonGiaDenBu).HasColumnName("Don_Gia_Den_Bu");
            entity.Property(e => e.SoLuongDenBu).HasColumnName("So_Luong_Den_Bu");

            entity.HasOne(d => d.MaPhieuDenBuNavigation).WithMany(p => p.ChiTietPhieuDenBus)
                .HasForeignKey(d => d.MaPhieuDenBu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Den_Bu_Phieu_Den_Bu");

            entity.HasOne(d => d.MaTienNghiNavigation).WithMany(p => p.ChiTietPhieuDenBus)
                .HasForeignKey(d => d.MaTienNghi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Den_Bu_Tien_Nghi");
        });

        modelBuilder.Entity<ChiTietPhieuLapDat>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuLapDat, e.MaTienNghi });

            entity.ToTable("Chi_Tiet_Phieu_Lap_Dat");

            entity.Property(e => e.MaPhieuLapDat)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Lap_Dat");
            entity.Property(e => e.MaTienNghi)
                .HasMaxLength(50)
                .HasColumnName("Ma_Tien_Nghi");
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasColumnName("Tinh_Trang");

            entity.HasOne(d => d.MaPhieuLapDatNavigation).WithMany(p => p.ChiTietPhieuLapDats)
                .HasForeignKey(d => d.MaPhieuLapDat)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Lap_Dat_Chi_Tiet_Phieu_Lap_Dat");

            entity.HasOne(d => d.MaTienNghiNavigation).WithMany(p => p.ChiTietPhieuLapDats)
                .HasForeignKey(d => d.MaTienNghi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Lap_Dat_Tien_Nghi");
        });

        modelBuilder.Entity<ChiTietPhieuSuDungDichVu>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuSuDungDichVu, e.MaDichVu, e.NgaySuDungDichVu });

            entity.ToTable("Chi_Tiet_Phieu_Su_Dung_Dich_Vu");

            entity.Property(e => e.MaPhieuSuDungDichVu)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Su_Dung_Dich_Vu");
            entity.Property(e => e.MaDichVu)
                .HasMaxLength(50)
                .HasColumnName("Ma_Dich_Vu");
            entity.Property(e => e.NgaySuDungDichVu).HasColumnName("Ngay_Su_Dung_Dich_Vu");
            entity.Property(e => e.DonGiaRieng).HasColumnName("Don_Gia_Rieng");
            entity.Property(e => e.SoLuong).HasColumnName("So_Luong");

            entity.HasOne(d => d.MaDichVuNavigation).WithMany(p => p.ChiTietPhieuSuDungDichVus)
                .HasForeignKey(d => d.MaDichVu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Su_Dung_Dich_Vu_Dich_Vu");

            entity.HasOne(d => d.MaPhieuSuDungDichVuNavigation).WithMany(p => p.ChiTietPhieuSuDungDichVus)
                .HasForeignKey(d => d.MaPhieuSuDungDichVu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Su_Dung_Dich_Vu_Phieu_Su_Dung_Dich_Vu");
        });

        modelBuilder.Entity<DichVu>(entity =>
        {
            entity.HasKey(e => e.MaDichVu);

            entity.ToTable("Dich_Vu");

            entity.Property(e => e.MaDichVu)
                .HasMaxLength(50)
                .HasColumnName("Ma_Dich_Vu");
            entity.Property(e => e.DichVu1)
                .HasMaxLength(50)
                .HasColumnName("Dich_Vu");
            entity.Property(e => e.DonGiaRieng).HasColumnName("Don_Gia_Rieng");
            entity.Property(e => e.DonViTinh)
                .HasMaxLength(50)
                .HasColumnName("Don_Vi_Tinh");
            entity.Property(e => e.TenDichVu)
                .HasMaxLength(50)
                .HasColumnName("Ten_Dich_Vu");
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.MaHoaDon);

            entity.ToTable("Hoa_Don");

            entity.Property(e => e.MaHoaDon)
                .HasMaxLength(50)
                .HasColumnName("Ma_Hoa_Don");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(50)
                .HasColumnName("Ma_Nhan_Vien");
            entity.Property(e => e.MaPhieuDatPhong)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Dat_Phong");
            entity.Property(e => e.NgayLapHoaDon).HasColumnName("Ngay_Lap_Hoa_Don");
            entity.Property(e => e.TongTien).HasColumnName("Tong_Tien");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK_Hoa_Don_Nhan_Vien");

            entity.HasOne(d => d.MaPhieuDatPhongNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaPhieuDatPhong)
                .HasConstraintName("FK_Hoa_Don_Phieu_Dat_Phong");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKhachHang);

            entity.ToTable("Khach_Hang");

            entity.Property(e => e.MaKhachHang)
                .HasMaxLength(50)
                .HasColumnName("Ma_Khach_Hang");
            entity.Property(e => e.Cccd)
                .HasMaxLength(50)
                .HasColumnName("CCCD");
            entity.Property(e => e.QuocTich)
                .HasMaxLength(50)
                .HasColumnName("Quoc_Tich");
            entity.Property(e => e.TenKhachHang)
                .HasMaxLength(50)
                .HasColumnName("Ten_Khach_Hang");
        });

        modelBuilder.Entity<KhuVuc>(entity =>
        {
            entity.HasKey(e => e.MaKhuVuc);

            entity.ToTable("Khu_Vuc");

            entity.Property(e => e.MaKhuVuc)
                .HasMaxLength(50)
                .HasColumnName("Ma_Khu_Vuc");
            entity.Property(e => e.TenKhuVuc)
                .HasMaxLength(50)
                .HasColumnName("Ten_Khu_Vuc");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNhanVien);

            entity.ToTable("Nhan_Vien");

            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(50)
                .HasColumnName("Ma_Nhan_Vien");
            entity.Property(e => e.Cccd)
                .HasMaxLength(50)
                .HasColumnName("CCCD");
            entity.Property(e => e.ChucVu)
                .HasMaxLength(50)
                .HasColumnName("Chuc_Vu");
            entity.Property(e => e.TenNhanVien)
                .HasMaxLength(50)
                .HasColumnName("Ten_Nhan_Vien");
        });

        modelBuilder.Entity<PhieuDatPhong>(entity =>
        {
            entity.HasKey(e => e.MaPhieuDatPhong);

            entity.ToTable("Phieu_Dat_Phong");

            entity.Property(e => e.MaPhieuDatPhong)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Dat_Phong");
            entity.Property(e => e.MaKhachHang)
                .HasMaxLength(50)
                .HasColumnName("Ma_Khach_Hang");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(50)
                .HasColumnName("Ma_Nhan_Vien");
            entity.Property(e => e.NgayLapPhieuDatPhong)
                .HasMaxLength(50)
                .HasColumnName("Ngay_Lap_Phieu_Dat_Phong");
            entity.Property(e => e.NgayNhanPhong).HasColumnName("Ngay_Nhan_Phong");
            entity.Property(e => e.NgayTraDuKien).HasColumnName("Ngay_Tra_Du_Kien");
            entity.Property(e => e.TienCoc).HasColumnName("Tien_Coc");

            entity.HasOne(d => d.MaKhachHangNavigation).WithMany(p => p.PhieuDatPhongs)
                .HasForeignKey(d => d.MaKhachHang)
                .HasConstraintName("FK_Phieu_Dat_Phong_Khach_Hang1");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.PhieuDatPhongs)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK_Phieu_Dat_Phong_Nhan_Vien");
        });

        modelBuilder.Entity<PhieuDenBu>(entity =>
        {
            entity.HasKey(e => e.MaPhieuDenBu);

            entity.ToTable("Phieu_Den_Bu");

            entity.Property(e => e.MaPhieuDenBu)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Den_Bu");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(50)
                .HasColumnName("Ma_Nhan_Vien");
            entity.Property(e => e.MaPhieuDatPhong)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Dat_Phong");
            entity.Property(e => e.NgayLapPhieu).HasColumnName("Ngay_Lap_ Phieu");
            entity.Property(e => e.TongTienDenBu).HasColumnName("Tong_Tien_Den_Bu");

            entity.HasOne(d => d.MaPhieuDatPhongNavigation).WithMany(p => p.PhieuDenBus)
                .HasForeignKey(d => d.MaPhieuDatPhong)
                .HasConstraintName("FK_Phieu_Den_Bu_Phieu_Dat_Phong");
        });

        modelBuilder.Entity<PhieuLapDat>(entity =>
        {
            entity.HasKey(e => e.MaPhieuLapDat);

            entity.ToTable("Phieu_Lap_Dat");

            entity.Property(e => e.MaPhieuLapDat)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Lap_Dat");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(50)
                .HasColumnName("Ma_Nhan_Vien");
            entity.Property(e => e.MaPhong)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phong");
            entity.Property(e => e.NgayLapDat).HasColumnName("Ngay_Lap_Dat");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.PhieuLapDats)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK_Phieu_Lap_Dat_Nhan_Vien");

            entity.HasOne(d => d.MaPhongNavigation).WithMany(p => p.PhieuLapDats)
                .HasForeignKey(d => d.MaPhong)
                .HasConstraintName("FK_Phieu_Lap_Dat_Phong");
        });

        modelBuilder.Entity<PhieuSuDungDichVu>(entity =>
        {
            entity.HasKey(e => e.MaPhieuSuDungDichVu);

            entity.ToTable("Phieu_Su_Dung_Dich_Vu");

            entity.Property(e => e.MaPhieuSuDungDichVu)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Su_Dung_Dich_Vu");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(50)
                .HasColumnName("Ma_Nhan_Vien");
            entity.Property(e => e.MaPhieuDatPhong)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phieu_Dat_Phong");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.PhieuSuDungDichVus)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK_Phieu_Su_Dung_Dich_Vu_Nhan_Vien");

            entity.HasOne(d => d.MaPhieuDatPhongNavigation).WithMany(p => p.PhieuSuDungDichVus)
                .HasForeignKey(d => d.MaPhieuDatPhong)
                .HasConstraintName("FK_Phieu_Su_Dung_Dich_Vu_Phieu_Dat_Phong");
        });

        modelBuilder.Entity<Phong>(entity =>
        {
            entity.HasKey(e => e.MaPhong);

            entity.ToTable("Phong");

            entity.Property(e => e.MaPhong)
                .HasMaxLength(50)
                .HasColumnName("Ma_Phong");
            entity.Property(e => e.DonGiaTheoNgay).HasColumnName("Don_Gia_Theo_Ngay");
            entity.Property(e => e.LoaiPhong)
                .HasMaxLength(50)
                .HasColumnName("Loai_Phong");
            entity.Property(e => e.MaKhuVuc)
                .HasMaxLength(50)
                .HasColumnName("Ma_Khu_Vuc");
            entity.Property(e => e.SoNguoiToiDa).HasColumnName("So_Nguoi_Toi_Da");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasColumnName("Trang_Thai");

            entity.HasOne(d => d.MaKhuVucNavigation).WithMany(p => p.Phongs)
                .HasForeignKey(d => d.MaKhuVuc)
                .HasConstraintName("FK_Phong_Khu_Vuc");
        });

        modelBuilder.Entity<TienNghi>(entity =>
        {
            entity.HasKey(e => e.MaTienNghi);

            entity.ToTable("Tien_Nghi");

            entity.Property(e => e.MaTienNghi)
                .HasMaxLength(50)
                .HasColumnName("Ma_Tien_Nghi");
            entity.Property(e => e.TenTienNghi)
                .HasMaxLength(50)
                .HasColumnName("Ten_Tien_Nghi");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
