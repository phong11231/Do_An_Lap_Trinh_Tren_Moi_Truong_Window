using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    public partial class Form_Quan_Ly_Khu_Vuc : Form {
        public Form_Quan_Ly_Khu_Vuc() {
            InitializeComponent();
        }

        private void Form_Quan_Ly_Khu_Vuc_Load(object sender, EventArgs e) {
            using(var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db);
                Giao_Dien.Ap_Dung(this);
            }
        }

        private void Hien_View(Quan_Ly_Khach_SanContext db) {
            Data_Grid_View.DataSource =
                 db.Khu_Vucs.Select(k => new {
                     Ma_Khu_Vuc = k.Ma_Khu_Vuc,
                     Ten_Khu_Vuc = k.Ten_Khu_Vuc,
                     So_Phong = k.Phongs.Count,
                     So_Phong_Trong = k.Phongs.Count(p => p.Trang_Thai == "Trống")
                 }).ToList();
        }
        private void Btt_Them_Khu_Vuc_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                string ma = Text_Box_Ma_Khu_Vuc.Text.Trim();
                string ten = Text_Box_Ten_Khu_Vuc.Text.Trim();
                if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten)) {
                    MessageBox.Show("Vui long nhap du thong tin", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (db.Khu_Vucs.Any(k => k.Ma_Khu_Vuc == ma)) {
                    MessageBox.Show("Ma khu vuc da ton tai", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                db.Khu_Vucs.Add(new Khu_Vuc {
                    Ma_Khu_Vuc = ma,
                    Ten_Khu_Vuc = ten
                });
                db.SaveChanges();
                Hien_View(db);
            }
        }
    }
}
