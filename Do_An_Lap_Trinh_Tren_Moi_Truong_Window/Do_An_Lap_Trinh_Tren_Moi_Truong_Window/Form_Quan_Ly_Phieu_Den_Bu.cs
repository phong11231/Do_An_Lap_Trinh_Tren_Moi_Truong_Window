using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    public partial class Form_Quan_Ly_Phieu_Den_Bu : Form {
        public Form_Quan_Ly_Phieu_Den_Bu() {
            InitializeComponent();
        }

        private void Search(object sender, EventArgs e) {
            Button btt = (Button)sender;
            string detail = btt.Name.Replace("Btt_Search_", "");
            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Null(db, detail))
                    return;
                Hien_Bang(db, detail);

            }
        }

        private bool Check_Null(Quan_Ly_Khach_SanContext db, string detail) {
            if (detail != "Date_Time") {
                TextBox tb = (TextBox)this.Controls.Find("Text_Box_" + detail, true)[0];
                if (string.IsNullOrWhiteSpace(tb.Text)) {
                    MessageBox.Show($"Vui long nhap {detail}", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                switch (detail) {
                    case "Ma_Phieu_Den_Bu":
                        if (db.Phieu_Den_Bus.Where(s => s.Ma_Phieu_Den_Bu == tb.Text.Trim()).ToList().Count == 0) {
                            MessageBox.Show("Khong co ma phieu den bu nay", "Thong bao",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            tb.Focus();
                            return false;
                        }
                        break;
                    case "Ma_Nhan_Vien":
                        if (db.Phieu_Den_Bus.FirstOrDefault(s => s.Ma_Nhan_Vien == tb.Text.Trim()) == null) {
                            MessageBox.Show("Nhan vien nay chua lap phieu den bu nao", "Thong bao",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        break;
                    case "Ma_Phieu_Dat_Phong":
                        if (db.Phieu_Den_Bus.FirstOrDefault(s => s.Ma_Phieu_Dat_Phong == tb.Text.Trim()) == null) {
                            MessageBox.Show("Khong co phieu den bu cho ma phieu dat phong nay", "Thong bao",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        break;

                }
            } else {
                var date = DateOnly.FromDateTime(Date_Time_Ngay_Tao.Value);
                if (db.Phieu_Den_Bus.Where(s => s.Ngay_Lap__Phieu == date).ToList().Count == 0) {
                    MessageBox.Show("Ngay nay khong co phieu nao duoc tao", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        private void Hien_Bang(Quan_Ly_Khach_SanContext db, string detail) {
            switch (detail) {
                case "0":
                    Data_Grid_View.DataSource = db.Phieu_Den_Bus.Select(s => new {
                        Ma_Phieu_Den_Bu = s.Ma_Phieu_Den_Bu,
                        Ngay_Lap_Phieu = s.Ngay_Lap__Phieu,
                        Tong_Tien_Den_Bu = s.Tong_Tien_Den_Bu,
                        Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                        Ma_Phieu_Dat_Phong = s.Ma_Phieu_Dat_Phong,
                        Cac_Tien_Nghi_Hong = string.Join(" ,", s.Chi_Tiet_Phieu_Den_Bus
                                    .GroupBy(s => s.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                                    .Select(s => s.Key + "[X" + s.Count() + "]"))
                    }).ToList();
                    break;
                case "Ma_Phieu_Den_Bu":
                    Data_Grid_View.DataSource = db.Phieu_Den_Bus.Where(s => s.Ma_Phieu_Den_Bu == Text_Box_Ma_Phieu_Den_Bu.Text.Trim())
                        .Select(s => new {
                            Ma_Phieu_Den_Bu = s.Ma_Phieu_Den_Bu,
                            Ngay_Lap_Phieu = s.Ngay_Lap__Phieu,
                            Tong_Tien_Den_Bu = s.Tong_Tien_Den_Bu,
                            Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                            Ma_Phieu_Dat_Phong = s.Ma_Phieu_Dat_Phong,
                            Cac_Tien_Nghi_Hong = string.Join(" ,", s.Chi_Tiet_Phieu_Den_Bus
                        .GroupBy(s => s.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                        .Select(s => s.Key + "[X" + s.Count() + "]"))
                        }).ToList();
                    break;
                case "Ma_Nhan_Vien":
                    Data_Grid_View.DataSource = db.Phieu_Den_Bus.Where(s => s.Ma_Nhan_Vien == Text_Box_Ma_Nhan_Vien.Text.Trim())
                        .Select(s => new {
                            Ma_Phieu_Den_Bu = s.Ma_Phieu_Den_Bu,
                            Ngay_Lap_Phieu = s.Ngay_Lap__Phieu,
                            Tong_Tien_Den_Bu = s.Tong_Tien_Den_Bu,
                            Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                            Ma_Phieu_Dat_Phong = s.Ma_Phieu_Dat_Phong,
                            Cac_Tien_Nghi_Hong = string.Join(" ,", s.Chi_Tiet_Phieu_Den_Bus
                        .GroupBy(s => s.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                        .Select(s => s.Key + "[X" + s.Count() + "]"))
                        }).ToList();
                    break;
                case "Ma_Phieu_Dat_Phong":
                    Data_Grid_View.DataSource = db.Phieu_Den_Bus.Where(s => s.Ma_Phieu_Dat_Phong == Text_Box_Ma_Phieu_Dat_Phong.Text.Trim())
                        .Select(s => new {
                            Ma_Phieu_Den_Bu = s.Ma_Phieu_Den_Bu,
                            Ngay_Lap_Phieu = s.Ngay_Lap__Phieu,
                            Tong_Tien_Den_Bu = s.Tong_Tien_Den_Bu,
                            Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                            Ma_Phieu_Dat_Phong = s.Ma_Phieu_Dat_Phong,
                            Cac_Tien_Nghi_Hong = string.Join(" ,", s.Chi_Tiet_Phieu_Den_Bus
                        .GroupBy(s => s.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                        .Select(s => s.Key + "[X" + s.Count() + "]"))
                        }).ToList();
                    break;
                case "Date_Time":
                    Data_Grid_View.DataSource = db.Phieu_Den_Bus.Where(s => s.Ngay_Lap__Phieu == DateOnly.FromDateTime(Date_Time_Ngay_Tao.Value))
                        .Select(s => new {
                            Ma_Phieu_Den_Bu = s.Ma_Phieu_Den_Bu,
                            Ngay_Lap_Phieu = s.Ngay_Lap__Phieu,
                            Tong_Tien_Den_Bu = s.Tong_Tien_Den_Bu,
                            Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                            Ma_Phieu_Dat_Phong = s.Ma_Phieu_Dat_Phong,
                            Cac_Tien_Nghi_Hong = string.Join(", ", s.Chi_Tiet_Phieu_Den_Bus
                        .GroupBy(s => s.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                        .Select(s => s.Key + " [x" + s.Count() + "]"))
                        }).ToList();
                    break;
            }
        }

        private void Form_Quan_Ly_Phieu_Den_Bu_Load(object sender, EventArgs e) {
            Giao_Dien.Ap_Dung(this);                 // decord + bố trí (phải chạy TRƯỚC khi bind grid)
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_Bang(db, "0");
            }
        }

        private void Btt_Xoa_Click(object sender, EventArgs e) {
            if (Data_Grid_View.SelectedRows.Count == 0) {
                MessageBox.Show("Vui long chon dong muon xoa", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<string> list_phieu_den_bu = new List<string>();
            foreach (DataGridViewRow r in Data_Grid_View.SelectedRows) {
                list_phieu_den_bu.Add(r.Cells["Ma_Phieu_Den_Bu"].Value.ToString());
            }
            if (MessageBox.Show($"Chac chan muon xoa {list_phieu_den_bu.Count} phieu: {string.Join(", ", list_phieu_den_bu)}", "Thong bao",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            Check_Hoa_Don_Va_Xoa(list_phieu_den_bu);

        }

        private void Check_Hoa_Don_Va_Xoa(List<string> list_phieu_den_bu) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var list_ma_phieu_hop_le = db.Phieu_Den_Bus.Where(s => list_phieu_den_bu.Contains(s.Ma_Phieu_Den_Bu) && !s.Ma_Phieu_Dat_PhongNavigation.Hoa_Dons.Any())
                    .Select(s => s.Ma_Phieu_Den_Bu).ToList();
                if (list_ma_phieu_hop_le.Count == 0) {
                    MessageBox.Show("Tat ca phieu da co Hoa Don", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var list_chi_tiet = db.Chi_Tiet_Phieu_Den_Bus.Where(s => list_ma_phieu_hop_le.Contains(s.Ma_Phieu_Den_Bu)).ToList();
                var phieu_den_bu = db.Phieu_Den_Bus.Where(s => list_ma_phieu_hop_le.Contains(s.Ma_Phieu_Den_Bu)).ToList();
                db.RemoveRange(list_chi_tiet);
                db.RemoveRange(phieu_den_bu);
                db.SaveChanges();
                MessageBox.Show($"Da xoa {list_ma_phieu_hop_le.Count} phieu: {string.Join(", ", list_ma_phieu_hop_le)}", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hien_Bang(db, "0");

            }
        }

        private void Btt_Tao_Phieu_Moi_Click(object sender, EventArgs e) {
            Form_Phieu_Den_Bu f = new Form_Phieu_Den_Bu();
            f.Show();
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_Bang(db, "0");
            }
        }

        private void Btt_Lam_Moi_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_Bang(db, "0");
            }
        }
    }
}
