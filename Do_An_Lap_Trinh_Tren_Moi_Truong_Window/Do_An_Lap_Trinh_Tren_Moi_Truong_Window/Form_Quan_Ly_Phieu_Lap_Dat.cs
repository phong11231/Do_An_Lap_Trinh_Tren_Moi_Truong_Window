using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    public partial class Form_Quan_Ly_Phieu_Lap_Dat : Form {
        public Form_Quan_Ly_Phieu_Lap_Dat() {
            InitializeComponent();
        }

        private void Hien_Bang(Quan_Ly_Khach_SanContext db, string dieu_kien) {
            var l = db.Phieu_Lap_Dats
                .Include(s => s.Chi_Tiet_Phieu_Lap_Dats)
                .ThenInclude(ct => ct.Ma_Tien_NghiNavigation)
                .ToList();
            if (dieu_kien == "0") {
                Data_Grid_View.DataSource = l
                .Select(s => new {
                    Ma_Phieu_Lap_Dat = s.Ma_Phieu_Lap_Dat,
                    Ngay_Lap_Dat = s.Ngay_Lap_Dat,
                    Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                    Ma_Phong = s.Ma_Phong,
                    Hanh_Dong = s.Hanh_Dong,
                    Tien_Nghi = string.Join(", ",
                    s.Chi_Tiet_Phieu_Lap_Dats
                    .GroupBy(ct => ct.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                    .Select(n => n.Key + " [x" + n.Count() + "]"))

                }).ToList();
            } else if (dieu_kien == "Ma_Phong") {
                Data_Grid_View.DataSource = l.Where(s => s.Ma_Phong == Text_Box_Ma_Phong.Text.Trim())
                .Select(s => new {
                    Ma_Phieu_Lap_Dat = s.Ma_Phieu_Lap_Dat,
                    Ngay_Lap_Dat = s.Ngay_Lap_Dat,
                    Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                    Ma_Phong = s.Ma_Phong,
                    Hanh_Dong = s.Hanh_Dong,
                    Tien_Nghi = string.Join(", ",
                    s.Chi_Tiet_Phieu_Lap_Dats
                    .GroupBy(ct => ct.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                    .Select(n => n.Key + " [x" + n.Count() + "]"))

                }).ToList();
            } else if (dieu_kien == "Ma_Nhan_Vien") {
                Data_Grid_View.DataSource = l.Where(s => s.Ma_Nhan_Vien == Text_Box_Ma_Nhan_Vien.Text.Trim())
                .Select(s => new {
                    Ma_Phieu_Lap_Dat = s.Ma_Phieu_Lap_Dat,
                    Ngay_Lap_Dat = s.Ngay_Lap_Dat,
                    Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                    Ma_Phong = s.Ma_Phong,
                    Hanh_Dong = s.Hanh_Dong,
                    Tien_Nghi = string.Join(", ",
                    s.Chi_Tiet_Phieu_Lap_Dats
                    .GroupBy(ct => ct.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                    .Select(n => n.Key + " [x" + n.Count() + "]"))

                }).ToList();
            } else if (dieu_kien == "Ma_Phieu") {
                Data_Grid_View.DataSource = l.Where(s => s.Ma_Phieu_Lap_Dat == Text_Box_Ma_Phieu.Text.Trim())
                .Select(s => new {
                    Ma_Phieu_Lap_Dat = s.Ma_Phieu_Lap_Dat,
                    Ngay_Lap_Dat = s.Ngay_Lap_Dat,
                    Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                    Ma_Phong = s.Ma_Phong,
                    Hanh_Dong = s.Hanh_Dong,
                    Tien_Nghi = string.Join(", ",
                    s.Chi_Tiet_Phieu_Lap_Dats
                    .GroupBy(ct => ct.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                    .Select(n => n.Key + " [x" + n.Count() + "]"))

                }).ToList();
            } else {
                Data_Grid_View.DataSource = l.Where(s => s.Ngay_Lap_Dat == DateOnly.FromDateTime(Date_Time_Lap_Dat.Value))
                .Select(s => new {
                    Ma_Phieu_Lap_Dat = s.Ma_Phieu_Lap_Dat,
                    Ngay_Lap_Dat = s.Ngay_Lap_Dat,
                    Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                    Ma_Phong = s.Ma_Phong,
                    Hanh_Dong = s.Hanh_Dong,
                    Tien_Nghi = string.Join(", ",
                    s.Chi_Tiet_Phieu_Lap_Dats
                    .GroupBy(ct => ct.Ma_Tien_NghiNavigation.Ten_Tien_Nghi)
                    .Select(n => n.Key + " [x" + n.Count() + "]"))

                }).ToList();
            }
        }
        private void Form_Quan_Ly_Phieu_Lap_Dat_Load(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_Bang(db, "0");
                Giao_Dien.Ap_Dung(this);
            }
        }

        private void Btt_Sear_Ma_Phong_Click(object sender, EventArgs e) {

        }

        private void Search(object sender, EventArgs e) {
            Button btt = (Button)sender;
            string detail = btt.Name.Replace("Btt_Search_", "");
            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Null(detail, db))
                    return;
                Hien_Bang(db, detail);
            }

        }

        private bool Check_Null(string detail, Quan_Ly_Khach_SanContext db) {
            var list = db.Phieu_Lap_Dats.ToList();
            if (detail != "Date_Time") {
                TextBox tb = (TextBox)this.Controls.Find("Text_Box_" + detail, true)[0];
                if (string.IsNullOrWhiteSpace(tb.Text)) {
                    MessageBox.Show($"Vui long nhap {detail}", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                switch (detail) {
                    case "Ma_Phong":
                        var f = list.FirstOrDefault(s => s.Ma_Phong == Text_Box_Ma_Phong.Text.Trim());
                        if (f == null) {
                            MessageBox.Show("Khong co Ma Phong nay", "Thong bao",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        break;
                    case "Ma_Nhan_Vien":
                        var df = list.FirstOrDefault(s => s.Ma_Nhan_Vien == Text_Box_Ma_Nhan_Vien.Text.Trim());
                        if (df == null) {
                            MessageBox.Show("Nhan Vien nay chua tao phieu lap dat nao", "Thong bao",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        break;
                    case "Ma_Phieu":
                        var dlf = list.FirstOrDefault(s => s.Ma_Phieu_Lap_Dat == Text_Box_Ma_Phieu.Text.Trim());
                        if (dlf == null) {
                            MessageBox.Show("Khong co ma phieu nay", "Thong bao",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        break;
                }
            } else {
                DateOnly ngay = DateOnly.FromDateTime(Date_Time_Lap_Dat.Value);
                var n = list.FirstOrDefault(s => s.Ngay_Lap_Dat == ngay);
                if (n == null) {
                    MessageBox.Show("Ngay nay khong co phieu nao duoc tao", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;

        }

        private void Btt_Xoa_Click(object sender, EventArgs e) {
            if (Data_Grid_View.SelectedRows.Count == 0) {
                MessageBox.Show("Vui long chon cac phieu muon xoa", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<string> list_ma_phieu = new List<string>();
            foreach (DataGridViewRow i in Data_Grid_View.SelectedRows) {
                list_ma_phieu.Add(i.Cells["Ma_Phieu_Lap_Dat"].Value.ToString());
            }
            if (MessageBox.Show($"Chac chan muon xoa {list_ma_phieu.Count} phiue: {string.Join(", ", list_ma_phieu)}", "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            using (var db = new Quan_Ly_Khach_SanContext()) {
                foreach (var i in list_ma_phieu) {
                    var chi_tiet = db.Chi_Tiet_Phieu_Lap_Dats.Include(s => s.Ma_Tien_NghiNavigation).Where(s => s.Ma_Phieu_Lap_Dat == i).ToList();
                    var phieu_lap_dat = db.Phieu_Lap_Dats.First(s => s.Ma_Phieu_Lap_Dat == i);
                    foreach (var j in chi_tiet) {
                        j.Ma_Tien_NghiNavigation.Tinh_Trang_Lap_Dat = "Chưa lắp đặt";
                    }
                    db.RemoveRange(chi_tiet);
                    db.Remove(phieu_lap_dat);
                }
                db.SaveChanges();
                MessageBox.Show("Xoa thanh cong", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Hien_Bang(db, "0");
            }
        }

        private void Btt_Tao_Phieu_Click(object sender, EventArgs e) {
            Form_Phieu_Lap_Dat f = new Form_Phieu_Lap_Dat();
            f.Show();


        }
    }
}
