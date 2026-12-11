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
        List<Chi_Tiet_Phieu_Su_Dung_Dich_Vu> list_dich_vu = new List<Chi_Tiet_Phieu_Su_Dung_Dich_Vu>();
        public Form_Phieu_Su_Dung_Dich_Vu() {
            InitializeComponent();
        }



        private void Form_Phieu_Su_Dung_Dich_Vu_Load(object sender, EventArgs e) {
            Giao_Dien.Ap_Dung(this);
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Combo_Box_Chon_Dich_Vu.DisplayMember = "Ten_Dich_Vu";
                Combo_Box_Chon_Dich_Vu.ValueMember = "Ma_Dich_Vu";
                Combo_Box_Chon_Dich_Vu.DataSource = db.Dich_Vus.ToList();
            }
        }

        private bool Check_Rong_Thong_Tin(Quan_Ly_Khach_SanContext db) {
            if (string.IsNullOrWhiteSpace(Text_Box_Thong_Tin.Text)) {
                MessageBox.Show("Mã phiếu tạo phòng/Mã phòng", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Thong_Tin.Focus();
                return false;
            }
            if (Combo_Box_Chon_Dich_Vu.SelectedIndex == -1) {
                MessageBox.Show("Vui lòng chọn Dịch Vụ muốn sử dụng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(Text_Box_So_Luong.Text)) {
                MessageBox.Show("Vui lòng nhập số lượng", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_So_Luong.Focus();
                return false;
            }
            if (!int.TryParse(Text_Box_So_Luong.Text, out int so_luong) || so_luong <= 0) {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_So_Luong.Focus();
                return false;
            }
            bool hop_le = db.Phieu_Dat_Phongs.Any(s => s.Ma_Phieu_Dat_Phong == Text_Box_Thong_Tin.Text) ||
                db.Phongs.Any(s => s.Ma_Phong == Text_Box_Thong_Tin.Text && s.Trang_Thai != "Trống");
            if (!hop_le) {
                MessageBox.Show("Không có phiếu đặt phòng này hoặc mã phòng đã trống", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Thong_Tin.Focus();
                return false;
            }
            if (!Check_Date(db))
                return false;
            return true;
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



        private void Hien_List_Dich_Vu() {
            var str_b = new StringBuilder();
            foreach(var i in list_dich_vu) 
                str_b.AppendLine(
                    $"{i.Ma_Dich_Vu}   | SL: {i.So_Luong}   | Giá: {i.Don_Gia_Rieng}   |   Ngày: {i.Ngay_Su_Dung_Dich_Vu}"
                    );
            Text_Box_So_Dich_Vu_Da_Chon.Text = str_b.ToString();
        }

        private void Btt_Them_Dich_Vu_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Rong_Thong_Tin(db))
                    return;
                if(Combo_Box_Chon_Dich_Vu.SelectedItem is Dich_Vu dv) {
                    list_dich_vu.Add(new Chi_Tiet_Phieu_Su_Dung_Dich_Vu {
                        Ma_Dich_Vu = dv.Ma_Dich_Vu,
                        So_Luong = int.Parse(Text_Box_So_Luong.Text),
                        Don_Gia_Rieng = double.Parse(Text_Box_Don_Gia_Rieng.Text),
                        Ngay_Su_Dung_Dich_Vu = DateOnly.FromDateTime(date_time_ngay_su_dung.Value)
                    });
                }
                Hien_List_Dich_Vu();
                Text_Box_So_Luong.Text = "";

            }

        }

        private void Btt_Submit_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {

               
                if (!string.IsNullOrWhiteSpace(Text_Box_So_Luong.Text)) {
                    if (!Check_Rong_Thong_Tin(db))
                        return;       
                    if (Combo_Box_Chon_Dich_Vu.SelectedItem is Dich_Vu dv) {
                        list_dich_vu.Add(new Chi_Tiet_Phieu_Su_Dung_Dich_Vu {
                            Ma_Dich_Vu = dv.Ma_Dich_Vu,
                            So_Luong = int.Parse(Text_Box_So_Luong.Text),
                            Don_Gia_Rieng = double.Parse(Text_Box_Don_Gia_Rieng.Text),
                            Ngay_Su_Dung_Dich_Vu = DateOnly.FromDateTime(date_time_ngay_su_dung.Value)
                        });
                    }
                }

              
                if (list_dich_vu.Count == 0) {
                    MessageBox.Show("Chưa chọn dịch vụ nào!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

              
                int max_psddv = db.Phieu_Su_Dung_Dich_Vus.Select(p => p.Ma_Phieu_Su_Dung_Dich_Vu).ToList()
                    .Select(m => int.Parse(m.Substring(5))).DefaultIfEmpty(0).Max();
                string ma_phieu = "PSDDV" + (max_psddv + 1).ToString("D2");
                string input = Text_Box_Thong_Tin.Text.Trim();
                string? ma_pdp = db.Phieu_Dat_Phongs.Any(s => s.Ma_Phieu_Dat_Phong == input)
                    ? input
                    : db.Chi_Tiet_Dat_Phongs.FirstOrDefault(s => s.Ma_Phong == input)?.Ma_Phieu_Dat_Phong;

                db.Phieu_Su_Dung_Dich_Vus.Add(new Phieu_Su_Dung_Dich_Vu {
                    Ma_Phieu_Su_Dung_Dich_Vu = ma_phieu,
                    Ma_Nhan_Vien = "NV01",
                    Ma_Phieu_Dat_Phong = ma_pdp
                });
                foreach (var i in list_dich_vu) {
                    i.Ma_Phieu_Su_Dung_Dich_Vu = ma_phieu;
                    db.Chi_Tiet_Phieu_Su_Dung_Dich_Vus.Add(i);
                }
                db.SaveChanges();
            }

            MessageBox.Show("Lưu phiếu thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            list_dich_vu.Clear();
            Text_Box_So_Dich_Vu_Da_Chon.Text = "";
            Text_Box_So_Luong.Text = "";
        }


        private void Combo_Box_Chon_Dich_Vu_SelectedIndexChanged(object sender, EventArgs e) {
            if(Combo_Box_Chon_Dich_Vu.SelectedItem is Dich_Vu dv) {
                Text_Box_Don_Gia_Rieng.Text = dv.Don_Gia_Rieng?.ToString() ?? "0";
            }
        }
    }
}
