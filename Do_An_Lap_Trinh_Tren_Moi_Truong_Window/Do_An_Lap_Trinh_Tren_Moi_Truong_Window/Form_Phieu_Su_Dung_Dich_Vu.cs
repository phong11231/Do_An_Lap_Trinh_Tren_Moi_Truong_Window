using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    public partial class Form_Phieu_Su_Dung_Dich_Vu : Form {
        public Form_Phieu_Su_Dung_Dich_Vu() {
            InitializeComponent();
        }



        private void Form_Phieu_Su_Dung_Dich_Vu_Load(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                foreach (var s in db.Dich_Vus.ToList()) {
                    Combo_Box_Chon_Dich_Vu.Items.Add(s.Ten_Dich_Vu);
                }
            }
        }

        private void Check_Rong_Thong_Tin(Quan_Ly_Khach_SanContext db) {
            if (string.IsNullOrWhiteSpace(Text_Box_Thong_Tin.Text)) {
                MessageBox.Show("Mã phiếu tạo phòng/Mã phòng", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Thong_Tin.Focus();
                return;
            }
            if (Combo_Box_Chon_Dich_Vu.SelectedIndex == -1) {
                MessageBox.Show("Vui lòng chọn Dịch Vụ muốn sử dụng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(Text_Box_So_Luong.Text)) {
                MessageBox.Show("Vui lòng nhập số lượng", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_So_Luong.Focus();
                return;
            }
            if (!int.TryParse(Text_Box_So_Luong.Text, out int so_luong) || so_luong <= 0) {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_So_Luong.Focus();
                return;
            }
            bool hop_le = db.Phieu_Dat_Phongs.Any(s => s.Ma_Phieu_Dat_Phong == Text_Box_Thong_Tin.Text) ||
                db.Phongs.Any(s => s.Ma_Phong == Text_Box_Thong_Tin.Text && s.Trang_Thai != "Trống");
            if (!hop_le) {
                MessageBox.Show("Không có phiếu đặt phòng này hoặc mã phòng đã trống", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Thong_Tin.Focus();
                return;
            }
            if (!Check_Date(db))
                return;
        }
        private bool Check_Date(Quan_Ly_Khach_SanContext db) {
                if (date_time_ngay_su_dung.Value.Date < DateTime.Today) {
                    MessageBox.Show("Ngày này ở quá khứ rồi - Vui lòng nhập ngày hợp lệ", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                DateOnly ngay_su_dung = DateOnly.FromDateTime(date_time_ngay_su_dung.Value);
                if (db.Chi_Tiet_Dat_Phongs.Any(s => s.Ma_Phong == Text_Box_Thong_Tin.Text.Trim())) {
                    var list_chi_tiet_phong = db.Chi_Tiet_Dat_Phongs.FirstOrDefault(s => s.Ma_Phong == Text_Box_Thong_Tin.Text.Trim());
                    var list_phieu_dat_phong = db.Phieu_Dat_Phongs.FirstOrDefault(s => s.Ma_Phieu_Dat_Phong.Trim() == list_chi_tiet_phong.Ma_Phieu_Dat_Phong);
                    if (ngay_su_dung > list_phieu_dat_phong.Ngay_Tra_Du_Kien) {
                        MessageBox.Show("Ngày này đã quá này trả phòng dự kiến", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                } else {
                    var list_phieu_dat_phong = db.Phieu_Dat_Phongs.FirstOrDefault(s => s.Ma_Phieu_Dat_Phong == Text_Box_Thong_Tin.Text.Trim());
                    if (list_phieu_dat_phong.Ngay_Tra_Du_Kien < ngay_su_dung) {
                        MessageBox.Show("Không được quá ngày trả dự kiến", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                return true;
        }





        private void Btt_Them_Dich_Vu_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Check_Rong_Thong_Tin(db);
            }

        }

        private void Btt_Submit_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Check_Rong_Thong_Tin(db);
            }
        }
    }
}
