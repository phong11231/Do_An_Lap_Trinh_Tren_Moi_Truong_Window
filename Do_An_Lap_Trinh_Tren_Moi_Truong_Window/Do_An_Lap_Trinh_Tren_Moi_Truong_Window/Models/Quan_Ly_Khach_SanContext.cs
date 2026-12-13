using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;

public partial class Quan_Ly_Khach_SanContext : DbContext
{
    public Quan_Ly_Khach_SanContext()
    {
    }

    public Quan_Ly_Khach_SanContext(DbContextOptions<Quan_Ly_Khach_SanContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Chi_Tiet_Dat_Phong> Chi_Tiet_Dat_Phongs { get; set; }

    public virtual DbSet<Chi_Tiet_Phieu_Den_Bu> Chi_Tiet_Phieu_Den_Bus { get; set; }

    public virtual DbSet<Chi_Tiet_Phieu_Lap_Dat> Chi_Tiet_Phieu_Lap_Dats { get; set; }

    public virtual DbSet<Chi_Tiet_Phieu_Su_Dung_Dich_Vu> Chi_Tiet_Phieu_Su_Dung_Dich_Vus { get; set; }

    public virtual DbSet<Dich_Vu> Dich_Vus { get; set; }

    public virtual DbSet<Hoa_Don> Hoa_Dons { get; set; }

    public virtual DbSet<Khach_Hang> Khach_Hangs { get; set; }

    public virtual DbSet<Khu_Vuc> Khu_Vucs { get; set; }

    public virtual DbSet<Nhan_Vien> Nhan_Viens { get; set; }

    public virtual DbSet<Phieu_Dat_Phong> Phieu_Dat_Phongs { get; set; }

    public virtual DbSet<Phieu_Den_Bu> Phieu_Den_Bus { get; set; }

    public virtual DbSet<Phieu_Lap_Dat> Phieu_Lap_Dats { get; set; }

    public virtual DbSet<Phieu_Su_Dung_Dich_Vu> Phieu_Su_Dung_Dich_Vus { get; set; }

    public virtual DbSet<Phong> Phongs { get; set; }

    public virtual DbSet<Tien_Nghi> Tien_Nghis { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=Quan_Ly_Khach_San;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chi_Tiet_Dat_Phong>(entity =>
        {
            entity.HasKey(e => new { e.Ma_Phieu_Dat_Phong, e.Ma_Phong });

            entity.ToTable("Chi_Tiet_Dat_Phong");

            entity.Property(e => e.Ma_Phieu_Dat_Phong).HasMaxLength(50);
            entity.Property(e => e.Ma_Phong).HasMaxLength(50);

            entity.HasOne(d => d.Ma_Phieu_Dat_PhongNavigation).WithMany(p => p.Chi_Tiet_Dat_Phongs)
                .HasForeignKey(d => d.Ma_Phieu_Dat_Phong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Dat_Phong_Phieu_Dat_Phong");

            entity.HasOne(d => d.Ma_PhongNavigation).WithMany(p => p.Chi_Tiet_Dat_Phongs)
                .HasForeignKey(d => d.Ma_Phong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Dat_Phong_Phong");
        });

        modelBuilder.Entity<Chi_Tiet_Phieu_Den_Bu>(entity =>
        {
            entity.HasKey(e => new { e.Ma_Phieu_Den_Bu, e.Ma_Tien_Nghi });

            entity.ToTable("Chi_Tiet_Phieu_Den_Bu");

            entity.Property(e => e.Ma_Phieu_Den_Bu).HasMaxLength(50);
            entity.Property(e => e.Ma_Tien_Nghi).HasMaxLength(50);

            entity.HasOne(d => d.Ma_Phieu_Den_BuNavigation).WithMany(p => p.Chi_Tiet_Phieu_Den_Bus)
                .HasForeignKey(d => d.Ma_Phieu_Den_Bu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Den_Bu_Phieu_Den_Bu");

            entity.HasOne(d => d.Ma_Tien_NghiNavigation).WithMany(p => p.Chi_Tiet_Phieu_Den_Bus)
                .HasForeignKey(d => d.Ma_Tien_Nghi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Den_Bu_Tien_Nghi");
        });

        modelBuilder.Entity<Chi_Tiet_Phieu_Lap_Dat>(entity =>
        {
            entity.HasKey(e => new { e.Ma_Phieu_Lap_Dat, e.Ma_Tien_Nghi });

            entity.ToTable("Chi_Tiet_Phieu_Lap_Dat");

            entity.Property(e => e.Ma_Phieu_Lap_Dat).HasMaxLength(50);
            entity.Property(e => e.Ma_Tien_Nghi).HasMaxLength(50);
            entity.Property(e => e.Tinh_Trang).HasMaxLength(50);

            entity.HasOne(d => d.Ma_Phieu_Lap_DatNavigation).WithMany(p => p.Chi_Tiet_Phieu_Lap_Dats)
                .HasForeignKey(d => d.Ma_Phieu_Lap_Dat)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Lap_Dat_Chi_Tiet_Phieu_Lap_Dat");

            entity.HasOne(d => d.Ma_Tien_NghiNavigation).WithMany(p => p.Chi_Tiet_Phieu_Lap_Dats)
                .HasForeignKey(d => d.Ma_Tien_Nghi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Lap_Dat_Tien_Nghi");
        });

        modelBuilder.Entity<Chi_Tiet_Phieu_Su_Dung_Dich_Vu>(entity =>
        {
            entity.HasKey(e => new { e.Ma_Phieu_Su_Dung_Dich_Vu, e.Ma_Dich_Vu, e.Ngay_Su_Dung_Dich_Vu });

            entity.ToTable("Chi_Tiet_Phieu_Su_Dung_Dich_Vu");

            entity.Property(e => e.Ma_Phieu_Su_Dung_Dich_Vu).HasMaxLength(50);
            entity.Property(e => e.Ma_Dich_Vu).HasMaxLength(50);

            entity.HasOne(d => d.Ma_Dich_VuNavigation).WithMany(p => p.Chi_Tiet_Phieu_Su_Dung_Dich_Vus)
                .HasForeignKey(d => d.Ma_Dich_Vu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Su_Dung_Dich_Vu_Dich_Vu");

            entity.HasOne(d => d.Ma_Phieu_Su_Dung_Dich_VuNavigation).WithMany(p => p.Chi_Tiet_Phieu_Su_Dung_Dich_Vus)
                .HasForeignKey(d => d.Ma_Phieu_Su_Dung_Dich_Vu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chi_Tiet_Phieu_Su_Dung_Dich_Vu_Phieu_Su_Dung_Dich_Vu");
        });

        modelBuilder.Entity<Dich_Vu>(entity =>
        {
            entity.HasKey(e => e.Ma_Dich_Vu);

            entity.ToTable("Dich_Vu");

            entity.Property(e => e.Ma_Dich_Vu).HasMaxLength(50);
            entity.Property(e => e.Dich_Vu1)
                .HasMaxLength(50)
                .HasColumnName("Dich_Vu");
            entity.Property(e => e.Don_Vi_Tinh).HasMaxLength(50);
            entity.Property(e => e.Ten_Dich_Vu).HasMaxLength(50);
        });

        modelBuilder.Entity<Hoa_Don>(entity =>
        {
            entity.HasKey(e => e.Ma_Hoa_Don);

            entity.ToTable("Hoa_Don");

            entity.Property(e => e.Ma_Hoa_Don).HasMaxLength(50);
            entity.Property(e => e.Ma_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.Ma_Phieu_Dat_Phong).HasMaxLength(50);

            entity.HasOne(d => d.Ma_Nhan_VienNavigation).WithMany(p => p.Hoa_Dons)
                .HasForeignKey(d => d.Ma_Nhan_Vien)
                .HasConstraintName("FK_Hoa_Don_Nhan_Vien");

            entity.HasOne(d => d.Ma_Phieu_Dat_PhongNavigation).WithMany(p => p.Hoa_Dons)
                .HasForeignKey(d => d.Ma_Phieu_Dat_Phong)
                .HasConstraintName("FK_Hoa_Don_Phieu_Dat_Phong");
        });

        modelBuilder.Entity<Khach_Hang>(entity =>
        {
            entity.HasKey(e => e.Ma_Khach_Hang);

            entity.ToTable("Khach_Hang");

            entity.Property(e => e.Ma_Khach_Hang).HasMaxLength(50);
            entity.Property(e => e.CCCD).HasMaxLength(50);
            entity.Property(e => e.Quoc_Tich).HasMaxLength(50);
            entity.Property(e => e.Ten_Khach_Hang).HasMaxLength(50);
            entity.Property(e => e.So_Dien_Thoai_Khach_Hang).HasMaxLength(50);
            entity.Property(e => e.Gioi_Tinh_Khach_Hang).HasMaxLength(50);
        });

        modelBuilder.Entity<Khu_Vuc>(entity =>
        {
            entity.HasKey(e => e.Ma_Khu_Vuc);

            entity.ToTable("Khu_Vuc");

            entity.Property(e => e.Ma_Khu_Vuc).HasMaxLength(50);
            entity.Property(e => e.Ten_Khu_Vuc).HasMaxLength(50);
        });

        modelBuilder.Entity<Nhan_Vien>(entity =>
        {
            entity.HasKey(e => e.Ma_Nhan_Vien);

            entity.ToTable("Nhan_Vien");

            entity.Property(e => e.Ma_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.CCCD).HasMaxLength(50);
            entity.Property(e => e.Chuc_Vu).HasMaxLength(50);
            entity.Property(e => e.Ten_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.So_Dien_Thoai_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.Gioi_Tinh_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.Trang_Thai).HasMaxLength(20);
            entity.Property(e => e.Tai_Khoan).HasMaxLength(50);
            entity.Property(e => e.Mat_Khau).HasMaxLength(50);
        });

        modelBuilder.Entity<Phieu_Dat_Phong>(entity =>
        {
            entity.HasKey(e => e.Ma_Phieu_Dat_Phong);

            entity.ToTable("Phieu_Dat_Phong");

            entity.Property(e => e.Ma_Phieu_Dat_Phong).HasMaxLength(50);
            entity.Property(e => e.Ma_Khach_Hang).HasMaxLength(50);
            entity.Property(e => e.Ma_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.Ngay_Lap_Phieu_Dat_Phong).HasMaxLength(50);

            entity.HasOne(d => d.Ma_Khach_HangNavigation).WithMany(p => p.Phieu_Dat_Phongs)
                .HasForeignKey(d => d.Ma_Khach_Hang)
                .HasConstraintName("FK_Phieu_Dat_Phong_Khach_Hang1");

            entity.HasOne(d => d.Ma_Nhan_VienNavigation).WithMany(p => p.Phieu_Dat_Phongs)
                .HasForeignKey(d => d.Ma_Nhan_Vien)
                .HasConstraintName("FK_Phieu_Dat_Phong_Nhan_Vien");
        });

        modelBuilder.Entity<Phieu_Den_Bu>(entity =>
        {
            entity.HasKey(e => e.Ma_Phieu_Den_Bu);

            entity.ToTable("Phieu_Den_Bu");

            entity.Property(e => e.Ma_Phieu_Den_Bu).HasMaxLength(50);
            entity.Property(e => e.Ma_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.Ma_Phieu_Dat_Phong).HasMaxLength(50);
            entity.Property(e => e.Ngay_Lap__Phieu).HasColumnName("Ngay_Lap_ Phieu");

            entity.HasOne(d => d.Ma_Phieu_Dat_PhongNavigation).WithMany(p => p.Phieu_Den_Bus)
                .HasForeignKey(d => d.Ma_Phieu_Dat_Phong)
                .HasConstraintName("FK_Phieu_Den_Bu_Phieu_Dat_Phong");
        });

        modelBuilder.Entity<Phieu_Lap_Dat>(entity =>
        {
            entity.HasKey(e => e.Ma_Phieu_Lap_Dat);

            entity.ToTable("Phieu_Lap_Dat");

            entity.Property(e => e.Ma_Phieu_Lap_Dat).HasMaxLength(50);
            entity.Property(e => e.Ma_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.Ma_Phong).HasMaxLength(50);
            entity.Property(e => e.Hanh_Dong).HasMaxLength(10);

            entity.HasOne(d => d.Ma_Nhan_VienNavigation).WithMany(p => p.Phieu_Lap_Dats)
                .HasForeignKey(d => d.Ma_Nhan_Vien)
                .HasConstraintName("FK_Phieu_Lap_Dat_Nhan_Vien");

            entity.HasOne(d => d.Ma_PhongNavigation).WithMany(p => p.Phieu_Lap_Dats)
                .HasForeignKey(d => d.Ma_Phong)
                .HasConstraintName("FK_Phieu_Lap_Dat_Phong");
        });

        modelBuilder.Entity<Phieu_Su_Dung_Dich_Vu>(entity =>
        {
            entity.HasKey(e => e.Ma_Phieu_Su_Dung_Dich_Vu);

            entity.ToTable("Phieu_Su_Dung_Dich_Vu");

            entity.Property(e => e.Ma_Phieu_Su_Dung_Dich_Vu).HasMaxLength(50);
            entity.Property(e => e.Ma_Nhan_Vien).HasMaxLength(50);
            entity.Property(e => e.Ma_Phieu_Dat_Phong).HasMaxLength(50);

            entity.HasOne(d => d.Ma_Nhan_VienNavigation).WithMany(p => p.Phieu_Su_Dung_Dich_Vus)
                .HasForeignKey(d => d.Ma_Nhan_Vien)
                .HasConstraintName("FK_Phieu_Su_Dung_Dich_Vu_Nhan_Vien");

            entity.HasOne(d => d.Ma_Phieu_Dat_PhongNavigation).WithMany(p => p.Phieu_Su_Dung_Dich_Vus)
                .HasForeignKey(d => d.Ma_Phieu_Dat_Phong)
                .HasConstraintName("FK_Phieu_Su_Dung_Dich_Vu_Phieu_Dat_Phong");
        });

        modelBuilder.Entity<Phong>(entity =>
        {
            entity.HasKey(e => e.Ma_Phong);

            entity.ToTable("Phong");

            entity.Property(e => e.Ma_Phong).HasMaxLength(50);
            entity.Property(e => e.Loai_Phong).HasMaxLength(50);
            entity.Property(e => e.Ma_Khu_Vuc).HasMaxLength(50);
            entity.Property(e => e.Trang_Thai).HasMaxLength(50);

            entity.HasOne(d => d.Ma_Khu_VucNavigation).WithMany(p => p.Phongs)
                .HasForeignKey(d => d.Ma_Khu_Vuc)
                .HasConstraintName("FK_Phong_Khu_Vuc");
        });

        modelBuilder.Entity<Tien_Nghi>(entity =>
        {
            entity.HasKey(e => e.Ma_Tien_Nghi);

            entity.ToTable("Tien_Nghi");

            entity.Property(e => e.Ma_Tien_Nghi).HasMaxLength(50);
            entity.Property(e => e.Ten_Tien_Nghi).HasMaxLength(50);
            entity.Property(e => e.Tinh_Trang_Lap_Dat).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
