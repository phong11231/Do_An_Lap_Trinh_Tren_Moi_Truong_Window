using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    public partial class Form_Quan_Ly_Nhan_Vien : Form {
        public Form_Quan_Ly_Nhan_Vien() {
            InitializeComponent();
        }



        private void Form_Quan_Ly_Nhan_Vien_Load(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var combo_chuc_vu = db.Nhan_Viens.Select(s => s.Chuc_Vu).Distinct().ToList();
                combo_chuc_vu.Insert(0, "Tat ca");
                Combo_Box_Chuc_Vu.DataSource = combo_chuc_vu;
            }
        }

        private void Hien_View(Quan_Ly_Khach_SanContext db) {
            IQueryable<Nhan_Vien> q = db.Nhan_Viens;
            if (!string.IsNullOrWhiteSpace(Text_Box_Ma_Nhan_Vien.Text.Trim())) {
                q = q.Where(s => s.Ma_Nhan_Vien == Text_Box_Ma_Nhan_Vien.Text.Trim());
            }
            if (!string.IsNullOrWhiteSpace(Text_Box_Ten_Nhan_Vien.Text.Trim())) {
                q = q.Where(s => s.Ten_Nhan_Vien
                .Contains(Text_Box_Ten_Nhan_Vien.Text.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(Text_Box_CCCD.Text.Trim())) {
                q = q.Where(s => s.CCCD == Text_Box_CCCD.Text.Trim());
            }
            if (!string.IsNullOrWhiteSpace(Text_Box_So_Dien_Thoai.Text.Trim())) {
                q = q.Where(s => s.So_Dien_Thoai_Nhan_Vien == Text_Box_So_Dien_Thoai.Text.Trim());
            }
            if (Radio_Nu.Checked || Radio_Nam.Checked) {
                string gt = Radio_Nam.Checked ? "Nam" : "Nữ";
                q = q.Where(s => s.Gioi_Tinh_Nhan_Vien == gt);
            }
            if (Combo_Box_Chuc_Vu.SelectedIndex > 0) {
                q = q.Where(s => s.Chuc_Vu == Combo_Box_Chuc_Vu.SelectedItem.ToString());
            }
        }
    }
}
