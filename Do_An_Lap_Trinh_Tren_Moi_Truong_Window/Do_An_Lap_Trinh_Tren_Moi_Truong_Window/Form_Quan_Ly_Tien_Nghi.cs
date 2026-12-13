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
    public partial class Form_Quan_Ly_Tien_Nghi : Form {
        public Form_Quan_Ly_Tien_Nghi() {
            InitializeComponent();
        }

        private void Btt_Search_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db);
            }
        }

        private void Hien_View(Quan_Ly_Khach_SanContext db) {
            IQueryable<Tien_Nghi> q = db.Tien_Nghis;
            if (!string.IsNullOrWhiteSpace(Text_Box_Ma_Tien_Nghi.Text.Trim())) {
                q = q.Where(s => s.Ma_Tien_Nghi == Text_Box_Ma_Tien_Nghi.Text.Trim());
            }
            if (!string.IsNullOrWhiteSpace(Text_Box_Ten_Tien_Nghi.Text.Trim())) {
                q = q.Where(s => s.Ten_Tien_Nghi == Text_Box_Ten_Tien_Nghi.Text.Trim());
            }
            if (Radio_Da_Lap_Dat.Checked || Radio_Chua_Lap_Dat.Checked) {
                string tinh_trang_lap_dat = Radio_Chua_Lap_Dat.Checked ? "Chưa lắp đặt" : "Đã lắp đặt";
                q = q.Where(s => s.Tinh_Trang_Lap_Dat == tinh_trang_lap_dat);
            }
            if (double.TryParse(Text_Box_Don_Gia_Den_Bu.Text.Trim(), out double don_gia)) {
                q = q.Where(s => s.Don_Gia_Den_Bu <= don_gia);
            }
            if (db.Phongs.FirstOrDefault(s => s.Ma_Phong == Text_Box_Ma_Phong.Text.Trim()) != null) {
                q = q.Where(s => s.Chi_Tiet_Phieu_Lap_Dats
                                .Any(a => a.Ma_Phieu_Lap_DatNavigation.Ma_Phong == Text_Box_Ma_Phong.Text.Trim())
                            );
            }

            var list = q.Select(s => new {
                Ma_Tien_Nghi = s.Ma_Tien_Nghi,
                Ten_Tien_Nghi = s.Ten_Tien_Nghi,
                Tinh_Trang_Lap_Dat = s.Tinh_Trang_Lap_Dat,
                Tinh_Trang_Trang_Thai = s.Chi_Tiet_Phieu_Lap_Dats
                    .Where(a => a.Ma_Phieu_Lap_DatNavigation.Hanh_Dong == "Lắp")
                    .OrderByDescending(a => a.Ma_Phieu_Lap_DatNavigation.Ngay_Lap_Dat)
                    .ThenByDescending(a => a.Ma_Phieu_Lap_Dat)
                    .Select(a => a.Tinh_Trang)
                    .FirstOrDefault() ?? "Tốt",
                Don_Gia_Den_Bu = s.Don_Gia_Den_Bu,
                Ma_Phong = s.Tinh_Trang_Lap_Dat == "Đã lắp đặt"
                            ? s.Chi_Tiet_Phieu_Lap_Dats
                                    .Where(a => a.Ma_Phieu_Lap_DatNavigation.Hanh_Dong == "Lắp")
                                    .OrderByDescending(a => a.Ma_Phieu_Lap_DatNavigation.Ngay_Lap_Dat)
                                    .ThenByDescending(a => a.Ma_Phieu_Lap_Dat)
                                    .Select(a => a.Ma_Phieu_Lap_DatNavigation.Ma_Phong)
                                    .FirstOrDefault()
                             : null,
                Trang_Thai_Phong = s.Tinh_Trang_Lap_Dat == "Đã lắp đặt"
                            ? s.Chi_Tiet_Phieu_Lap_Dats
                                    .Where(a => a.Ma_Phieu_Lap_DatNavigation.Hanh_Dong == "Lắp")
                                    .OrderByDescending(a => a.Ma_Phieu_Lap_DatNavigation.Ngay_Lap_Dat)
                                    .ThenByDescending(a => a.Ma_Phieu_Lap_Dat)
                                    .Select(a => a.Ma_Phieu_Lap_DatNavigation.Ma_PhongNavigation.Trang_Thai)
                                    .FirstOrDefault()
                            : null
            }).ToList();
            Data_Grid_View.DataSource = list;
        }

        private void Form_Quan_Ly_Tien_Nghi_Load(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db);
                Giao_Dien.Ap_Dung(this);
            }
        }

        private void Btt_Danh_Dau_Hong_Click(object sender, EventArgs e) {
            if (Data_Grid_View.SelectedRows.Count == 0) {
                MessageBox.Show("Vui long chon it nhat 1 tien nghi", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<string> list_ma_tn = new List<string>();
            foreach (DataGridViewRow r in Data_Grid_View.SelectedRows) {
                list_ma_tn.Add(r.Cells["Ma_Tien_Nghi"].Value.ToString());
            }
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Danh_Dau(db, "Hỏng", list_ma_tn);
                Hien_View(db);
            }
        }


        private void Danh_Dau(Quan_Ly_Khach_SanContext db, string loai_danh_dau, List<string> list_ma_tn) {
            foreach (var i in list_ma_tn) {
                var chi_tiet = db.Chi_Tiet_Phieu_Lap_Dats.FirstOrDefault(s => s.Ma_Tien_Nghi == i);
                if (chi_tiet != null)
                    chi_tiet.Tinh_Trang = loai_danh_dau;

            }
            db.SaveChanges();
        }

        private void Btt_Danh_Dau_Tot_Click(object sender, EventArgs e) {
            if (Data_Grid_View.SelectedRows.Count == 0) {
                MessageBox.Show("Vui long chon it nhat 1 tien nghi", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<string> list_ma_tn = new List<string>();
            foreach (DataGridViewRow r in Data_Grid_View.SelectedRows) {
                list_ma_tn.Add(r.Cells["Ma_Tien_Nghi"].Value.ToString());
            }
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Danh_Dau(db, "Tốt", list_ma_tn);
                Hien_View(db);
            }
        }

        private void Btt_Sua_Click(object sender, EventArgs e) {
            if (!double.TryParse(Text_Box_Sua.Text.Trim(), out double tien_sua)) {
                MessageBox.Show("Vui long nhap so tien sua hop le!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(Text_Box_Ten_Tien_Nghi_Sua.Text.Trim())) {
                MessageBox.Show("Vui long nhap ten tien nghi", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Data_Grid_View.CurrentRow == null) {
                MessageBox.Show("Chon tien nghi muon sua", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string ma_tien_nghi = Data_Grid_View.CurrentRow.Cells["Ma_Tien_Nghi"].Value.ToString();
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var tien_nghi = db.Tien_Nghis.FirstOrDefault(s => s.Ma_Tien_Nghi == ma_tien_nghi);
                if (tien_nghi == null) {
                    MessageBox.Show("Khong tim thay tien nghi", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                tien_nghi.Don_Gia_Den_Bu = tien_sua;
                tien_nghi.Ten_Tien_Nghi = Text_Box_Ten_Tien_Nghi_Sua.Text.Trim();
                StringBuilder thong_bao = new StringBuilder();
                thong_bao.AppendLine($"Ban chac chan muon sua Tien Nghi - {ma_tien_nghi}");
                thong_bao.AppendLine($"Ten tien nghi moi: {Text_Box_Ten_Tien_Nghi_Sua.Text.Trim()}");
                thong_bao.AppendLine($"Don gia den bu moi: {tien_sua}");
                if (MessageBox.Show($"{thong_bao}", "Thong bao",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;
                db.SaveChanges();
                Hien_View(db);
            }

        }

        private void Btt_Xoa_Click(object sender, EventArgs e) {
            if (Data_Grid_View.SelectedRows.Count == 0) {
                MessageBox.Show("Vui long chon tien nghi de xoa", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<string> list_ma = new List<string>();
            foreach (DataGridViewRow r in Data_Grid_View.SelectedRows) {
                list_ma.Add(r.Cells["Ma_Tien_Nghi"].Value.ToString());
            }

            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!xoa_tien_nghi(db, list_ma))
                    return;
                Hien_View(db);
            }
        }

        private bool xoa_tien_nghi(Quan_Ly_Khach_SanContext db, List<string> list_ma) {
            bool check = db.Chi_Tiet_Phieu_Lap_Dats.Any(s => list_ma.Contains(s.Ma_Tien_Nghi));
            if (check) {
                MessageBox.Show("Co tien nghi da duoc lap dat - khong the xoa", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            foreach (var i in list_ma) {
                var tn = db.Tien_Nghis.FirstOrDefault(s => s.Ma_Tien_Nghi == i);
                if (tn != null)
                    db.Remove(tn);
            }
            db.SaveChanges();
            MessageBox.Show("Xoa thanh cong", "Thong bao",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private void Btt_Tao_Phieu_Lap_Dat_Click(object sender, EventArgs e) {
            (new Form_Phieu_Lap_Dat()).ShowDialog();
        }
    }
}
