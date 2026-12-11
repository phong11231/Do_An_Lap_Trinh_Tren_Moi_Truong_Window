using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    public partial class Form_Phieu_Den_Bu : Form {

        public Form_Phieu_Den_Bu() {
            InitializeComponent();
            Giao_Dien.Ap_Dung(this);
        }

        private void Btt_Phieu_Tao_Phong_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(Text_Box_Ma_Phieu_Tao_Phong.Text)) {
                MessageBox.Show("Vui long nhap Ma phieu tao phong", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var db = new Quan_Ly_Khach_SanContext()) {
                string ma_phieu = Text_Box_Ma_Phieu_Tao_Phong.Text.Trim();
                var phieu = db.Phieu_Dat_Phongs.FirstOrDefault(s => s.Ma_Phieu_Dat_Phong == ma_phieu && !s.Hoa_Dons.Any());
                if (phieu == null) {
                    MessageBox.Show("Khong co phieu tao phong nay hoac phieu nay da co hoa don", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var list_chi_tiet = db.Chi_Tiet_Dat_Phongs.Where(s => s.Ma_Phieu_Dat_Phong == ma_phieu).ToList();
                List<string> list_ma_phong = new List<string>();
                foreach (var i in list_chi_tiet) {
                    list_ma_phong.Add(i.Ma_Phong);
                }
                var list_tien_nghi_hu = db.Chi_Tiet_Phieu_Lap_Dats
                    .Include(s => s.Ma_Phieu_Lap_DatNavigation)
                    .Include(s => s.Ma_Tien_NghiNavigation)
                    .Where(s => list_ma_phong.Contains(s.Ma_Phieu_Lap_DatNavigation.Ma_Phong) && s.Tinh_Trang == "Hỏng")
                    .Select(s => new {
                        Ma_Phong = s.Ma_Phieu_Lap_DatNavigation.Ma_Phong,
                        Ma_Tien_Nghi = s.Ma_Tien_Nghi,
                        Ten_Tien_Nghi = s.Ma_Tien_NghiNavigation.Ten_Tien_Nghi,
                        Don_Gia = s.Ma_Tien_NghiNavigation.Don_Gia_Den_Bu
                    }).ToList();
                if (list_tien_nghi_hu.Count == 0) {
                    MessageBox.Show("Booking nay khong co tien khi nao hong", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var str_b = new StringBuilder();
                double tong_gia = 0;
                int max = db.Phieu_Den_Bus
                    .Select(p => p.Ma_Phieu_Den_Bu)
                    .ToList()
                    .Select(m => int.Parse(m.Substring(3)))
                    .DefaultIfEmpty(0)
                    .Max();
                string ma_phieu_den_bu = "PDB" + (max + 1).ToString("D2");
                foreach (var i in list_tien_nghi_hu) {
                    str_b.AppendLine($"Ma phong: {i.Ma_Phong} | Ma tien nghi: {i.Ma_Tien_Nghi} | Ten tien nghi: {i.Ten_Tien_Nghi} | Don gia: {i.Don_Gia}");
                    tong_gia += i.Don_Gia ?? 0;
                    db.Chi_Tiet_Phieu_Den_Bus.Add(new Chi_Tiet_Phieu_Den_Bu {
                        Ma_Phieu_Den_Bu = ma_phieu_den_bu,
                        Ma_Tien_Nghi = i.Ma_Tien_Nghi,
                        Don_Gia_Den_Bu = i.Don_Gia
                    });
                }
                Text_Box_List_Tien_Nghi_Hong.Text = str_b.ToString();
                db.Phieu_Den_Bus.Add(new Phieu_Den_Bu {
                    Ma_Phieu_Den_Bu = ma_phieu_den_bu,
                    Ngay_Lap__Phieu = DateOnly.FromDateTime(DateTime.Now),
                    Tong_Tien_Den_Bu = tong_gia,
                    Ma_Nhan_Vien = "NV01",
                    Ma_Phieu_Dat_Phong = ma_phieu
                });

                db.SaveChanges();
                MessageBox.Show("Tao phieu den bu thanh cong", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
        }

        private void Form_Phieu_Den_Bu_Load(object sender, EventArgs e) {

        }
    }
}
