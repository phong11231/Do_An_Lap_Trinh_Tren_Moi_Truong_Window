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
    public partial class Form_Quan_Ly_Hoa_Don : Form {
        public Form_Quan_Ly_Hoa_Don() {
            InitializeComponent();
        }

        private void Search(object sender, EventArgs e) {
            Button btt = (Button)sender;
            string detail = btt.Name.Replace("Btt_Search_", "");
            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Null(detail, db))
                    return;
                TextBox tb = (TextBox)this.Controls.Find("Text_Box_" + detail, true)[0];
                Hien_View(db, detail, tb);
            }
        }

        private bool Check_Null(string detail, Quan_Ly_Khach_SanContext db) {
            TextBox tb = (TextBox)this.Controls.Find("Text_Box_" + detail, true)[0];
            if (string.IsNullOrWhiteSpace(tb.Text)) {
                MessageBox.Show("Vui long nhap " + detail, "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb.Focus();
                return false;
            }
            string gt = tb.Text.Trim();
            bool co = true;
            switch (detail) {
                case "Ma_Hoa_Don":
                    co = db.Hoa_Dons
                        .Any(h => h.Ma_Hoa_Don == gt);
                    break;
                case "Ma_Nhan_Vien":
                    co = db.Hoa_Dons
                        .Any(h => h.Ma_Nhan_Vien == gt);
                    break;
                case "Ma_Khach_Hang":
                    co = db.Hoa_Dons
                        .Any(h => h.Ma_Phieu_Dat_PhongNavigation.Ma_Khach_Hang == gt);
                    break;
                case "CCCD":
                    co = db.Hoa_Dons
                        .Any(h => h.Ma_Phieu_Dat_PhongNavigation.Ma_Khach_HangNavigation.CCCD == gt);
                    break;
            }
            if (!co) {
                MessageBox.Show("Khong tim thay hoa don phu hop", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb.Text = "";
                tb.Focus();
                return false;
            }
            return true;
        }

        private void Hien_View(Quan_Ly_Khach_SanContext db, string detail, TextBox aas) {

            IQueryable<Hoa_Don> q = db.Hoa_Dons;
            switch (detail) {
                case "Ma_Khach_Hang":
                    q = q.Where(s => s.Ma_Phieu_Dat_PhongNavigation.Ma_Khach_Hang == aas.Text.Trim());
                    break;
                case "CCCD":
                    q = q.Where(s => s.Ma_Phieu_Dat_PhongNavigation.Ma_Khach_HangNavigation.CCCD == aas.Text.Trim());
                    break;
                case "Ma_Nhan_Vien":
                    q = q.Where(s => s.Ma_Nhan_Vien == aas.Text.Trim());
                    break;
                case "Ma_Hoa_Don":
                    q = q.Where(s => s.Ma_Hoa_Don == aas.Text.Trim());
                    break;
            }

            var list = q.Select(s => new {
                Ma_Hoa_Don = s.Ma_Hoa_Don,
                Ngay_Lap_Hoa_Don = s.Ngay_Lap_Hoa_Don,
                Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                Ma_Phieu_Dat_Phong = s.Ma_Phieu_Dat_Phong,
                Tien_Dich_Vu = db.Chi_Tiet_Phieu_Su_Dung_Dich_Vus
                                    .Where(a => a.Ma_Phieu_Su_Dung_Dich_VuNavigation.Ma_Phieu_Dat_Phong == s.Ma_Phieu_Dat_Phong)
                                    .Sum(b => (double?)((b.So_Luong ?? 0) * (b.Don_Gia_Rieng ?? 0))) ?? 0,
                Tien_Den_Bu = db.Phieu_Den_Bus
                                     .Where(a => a.Ma_Phieu_Dat_Phong == s.Ma_Phieu_Dat_Phong)
                                     .Sum(b => b.Tong_Tien_Den_Bu ?? 0),
                Tong_Tien = s.Tong_Tien,
                Khach = s.Ma_Phieu_Dat_PhongNavigation.Ma_Khach_HangNavigation.Ten_Khach_Hang
            }).ToList();
            Data_Grid_View.DataSource = list;
        }

        private void Form_Quan_Ly_Hoa_Don_Load(object sender, EventArgs e) {
            Giao_Dien.Ap_Dung(this);                 // decord + bố trí
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db, "", Text_Box_CCCD);
            }
        }

        private void Tao_Hoa_Don_Click(object sender, EventArgs e) {
            Form_Hoa_Don f = new Form_Hoa_Don();
            f.ShowDialog();
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db, "", Text_Box_CCCD);
            }
        }
    }
}
