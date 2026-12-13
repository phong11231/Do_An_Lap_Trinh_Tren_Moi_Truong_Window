using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    public partial class Form_Thong_Ke : Form {
        public Form_Thong_Ke() {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e) {

        }

        private void Btt_Nhan_Vien_Click(object sender, EventArgs e) {
            DateOnly tu = DateOnly.FromDateTime(Date_Time_Picker_Start.Value);
            DateOnly den = DateOnly.FromDateTime(Date_Time_Picker_End.Value);
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Data_Grid_View.DataSource = db.Hoa_Dons
                    .Where(h => h.Ngay_Lap_Hoa_Don >= tu && h.Ngay_Lap_Hoa_Don <= den)
                    .GroupBy(h => h.Ma_Nhan_Vien)
                    .Select(g => new { Ma_Nhan_Vien = g.Key, So_HD = g.Count(), Tong_Tien = g.Sum(h => h.Tong_Tien) })
                    .ToList();
            }
        }

        private void Form_Thong_Ke_Load(object sender, EventArgs e) {
            Giao_Dien.Ap_Dung(this);
            Date_Time_Picker_Start.Value = new DateTime(DateTime.Today.Year, 1, 1);
            Btt_Nhan_Vien_Click(sender, e);
        }

        private void Btt_Phong_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                DateOnly tu = DateOnly.FromDateTime(Date_Time_Picker_Start.Value);
                DateOnly den = DateOnly.FromDateTime(Date_Time_Picker_End.Value);
                Data_Grid_View.DataSource = db.Chi_Tiet_Dat_Phongs
                        .Where(c => c.Ma_Phieu_Dat_PhongNavigation.Ngay_Nhan_Phong >= tu
                                 && c.Ma_Phieu_Dat_PhongNavigation.Ngay_Nhan_Phong <= den)
                        .GroupBy(c => c.Ma_Phong)
                        .Select(g => new { Ma_Phong = g.Key, So_Luot_Dat = g.Count(), Tong_Tien = g.Sum(c => c.Gia_Phong) })
                        .ToList();
            }
        }

        private void Btt_Khu_Vuc_Click(object sender, EventArgs e) {
            using(var db = new Quan_Ly_Khach_SanContext()) {
                DateOnly tu = DateOnly.FromDateTime(Date_Time_Picker_Start.Value);
                DateOnly den = DateOnly.FromDateTime(Date_Time_Picker_End.Value);
                Data_Grid_View.DataSource = db.Chi_Tiet_Dat_Phongs
                        .Where(c => c.Ma_Phieu_Dat_PhongNavigation.Ngay_Nhan_Phong >= tu
                                 && c.Ma_Phieu_Dat_PhongNavigation.Ngay_Nhan_Phong <= den)
                        .GroupBy(c => c.Ma_PhongNavigation.Ma_Khu_Vuc)
                        .Select(g => new { Ma_Khu_Vuc = g.Key, So_Luot_Dat = g.Count(), Tong_Tien = g.Sum(c => c.Gia_Phong) })
                        .ToList();
            }
        }
    }
}
