using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    public partial class Form_Tao_Phong : Form {
        public Form_Tao_Phong() {
            InitializeComponent();
        }

        private void Tao_Phong_Load(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var list_khu_vuc = db.Khu_Vucs.Select(s => s.Ma_Khu_Vuc).ToList();
                foreach (var i in list_khu_vuc) {
                    Combo_Box_Ma_Khu_Vuc.Items.Add(i);
                }
            }
            Giao_Dien.Ap_Dung(this);
        }

        private bool Check_Null(Quan_Ly_Khach_SanContext db) {
            if (Combo_Box_Ma_Khu_Vuc.SelectedItem == null) {
                MessageBox.Show("Vui long chon Ma Khu Vuc", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!double.TryParse(Text_Box_Don_Gia_Theo_Ngay.Text.Trim(), out double x)) {
                MessageBox.Show("Vui long nhap Don Gia Theo Ngay hop le!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(Text_Box_So_Nguoi_Toi_Da.Text.Trim(), out int s)) {
                MessageBox.Show("Vui long nhap So Nguoi Toi Da hop le!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Btt_Tao_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Null(db))
                    return;
                string ma_khu_vuc = Combo_Box_Ma_Khu_Vuc.SelectedItem.ToString();
                string loai = "Phòng " + db.Khu_Vucs.FirstOrDefault(s => s.Ma_Khu_Vuc == ma_khu_vuc)
                    .Ten_Khu_Vuc.Split('-')[1].Trim();

                db.Phongs.Add(new Phong {
                    Ma_Phong = Lay_Ma_Phong(db, ma_khu_vuc),
                    So_Nguoi_Toi_Da = int.Parse(Text_Box_So_Nguoi_Toi_Da.Text.Trim()),
                    Don_Gia_Theo_Ngay = double.Parse(Text_Box_Don_Gia_Theo_Ngay.Text.Trim()),
                    Loai_Phong = loai,
                    Trang_Thai = "Trống",
                    Ma_Khu_Vuc = ma_khu_vuc
                });
                db.SaveChanges();
                this.Close();
            }
        }

        private string Lay_Ma_Phong(Quan_Ly_Khach_SanContext db, string ma_khu_vuc) {
            var list_phong = db.Phongs.Where(s => s.Ma_Khu_Vuc == ma_khu_vuc).Select(s => s.Ma_Phong).ToList();
            int max = list_phong.Select(s => int.Parse(s.Substring(1))).DefaultIfEmpty(1 * 100).Max();
            return ma_khu_vuc.Split('-')[0] + (max + 1).ToString();
        }
    }
}
