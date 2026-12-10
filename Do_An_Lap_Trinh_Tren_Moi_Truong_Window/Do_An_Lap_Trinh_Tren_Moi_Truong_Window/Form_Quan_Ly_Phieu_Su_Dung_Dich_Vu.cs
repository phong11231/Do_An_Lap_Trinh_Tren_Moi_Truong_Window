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
    public partial class Form_Quan_Ly_Phieu_Su_Dung_Dich_Vu : Form {
        public Form_Quan_Ly_Phieu_Su_Dung_Dich_Vu() {
            InitializeComponent();
        }


        private void Hien_Bang(List<Phieu_Su_Dung_Dich_Vu> list_phieu_su_dung_dich_vu) {

            Data_Grid_View.DataSource = list_phieu_su_dung_dich_vu.Select((s, i) => new {
                STT = i + 1,
                Ma_Phieu_Su_Dung_Dich_Vu = s.Ma_Phieu_Su_Dung_Dich_Vu,
                Ma_Phieu_Dat_Phong = s.Ma_Phieu_Dat_Phong,
                Ma_Khach_Hang = s.Ma_Phieu_Dat_PhongNavigation?.Ma_Khach_Hang,
                Ten_Khach_Hang = s.Ma_Phieu_Dat_PhongNavigation?.Ma_Khach_HangNavigation?.Ten_Khach_Hang,
                CCCD = s.Ma_Phieu_Dat_PhongNavigation?.Ma_Khach_HangNavigation?.CCCD,
                Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                So_Dich_Vu = s.Chi_Tiet_Phieu_Su_Dung_Dich_Vus.Count
            }).ToList();
        }
        private void Form_Quan_Ly_Phieu_Su_Dung_Dich_Vu_Load(object sender, EventArgs e) {
            Giao_Dien.Ap_Dung(this);   // tô theme navy-gold + sắp xếp layout
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var list_phieu_dich_vu = db.Phieu_Su_Dung_Dich_Vus
                    .Include(p => p.Ma_Phieu_Dat_PhongNavigation)
                    .ThenInclude(p => p.Ma_Khach_HangNavigation)
                    .Include(p => p.Chi_Tiet_Phieu_Su_Dung_Dich_Vus)
                    .ToList();
                Hien_Bang(list_phieu_dich_vu);
            }
        }

        private bool Support_Search(string detail, Quan_Ly_Khach_SanContext db) {
            TextBox tb = (TextBox)this.Controls.Find("Text_Box_Tim_Theo_" + detail, true)[0];
            if (string.IsNullOrWhiteSpace(tb.Text)) {

                MessageBox.Show("Vui long nhap " + detail, "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb.Focus();
                return false;
            }
            string key = tb.Text.Trim();
            var asqueryable = db.Phieu_Su_Dung_Dich_Vus
                .Include(p => p.Ma_Phieu_Dat_PhongNavigation)
                .ThenInclude(p => p.Ma_Khach_HangNavigation)
                .Include(p => p.Chi_Tiet_Phieu_Su_Dung_Dich_Vus)
                .AsQueryable();
            switch (detail) {
                case "Phieu_Dat_Phong":
                    asqueryable = asqueryable.Where(p => p.Ma_Phieu_Dat_Phong == key);
                    break;
                case "Ma_Phong":
                    asqueryable = asqueryable.Where(p => p.Ma_Phieu_Dat_PhongNavigation.Chi_Tiet_Dat_Phongs.Any(s => s.Ma_Phong == key));
                    break;
                case "Ma_Nhan_Vien":
                    asqueryable = asqueryable.Where(p => p.Ma_Nhan_Vien == key);
                    break;
                case "Ma_Khach_Hang":
                    asqueryable = asqueryable.Where(p => p.Ma_Phieu_Dat_PhongNavigation.Ma_Khach_Hang == key);
                    break;
                case "CCCD":
                    asqueryable = asqueryable.Where(p => p.Ma_Phieu_Dat_PhongNavigation.Ma_Khach_HangNavigation.CCCD == key);
                    break;
            }
            var list = asqueryable.ToList();
            if (list.Count == 0) {
                MessageBox.Show("Không tìm thấy phiếu dịch vụ nào", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb.Focus();
                return false;
            }
            Hien_Bang(list);
            MessageBox.Show($"Tìm thấy {list.Count} phiếu", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        private void Search(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Button btt = (Button)sender;
                string detail = btt.Name.Substring(16);
                if (!Support_Search(detail, db))
                    return;
            }
        }

        private void Btt_Lam_Moi_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var list_phieu_dich_vu = db.Phieu_Su_Dung_Dich_Vus
                    .Include(p => p.Ma_Phieu_Dat_PhongNavigation)
                    .ThenInclude(p => p.Ma_Khach_HangNavigation)
                    .Include(p => p.Chi_Tiet_Phieu_Su_Dung_Dich_Vus)
                    .ToList();
                Hien_Bang(list_phieu_dich_vu);
            }
        }

        private void Xoa_Phieu_Click(object sender, EventArgs e) {
            if (Data_Grid_View.SelectedRows.Count == 0) {
                MessageBox.Show("Vui long chon it nhat 1 phieu", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var list_ma = new List<string>();
            foreach (DataGridViewRow row in Data_Grid_View.SelectedRows)
                list_ma.Add(row.Cells["Ma_Phieu_Su_Dung_Dich_Vu"].Value.ToString());

            if (MessageBox.Show($"Chac chan muon xoa {list_ma.Count} phieu: {string.Join(", ", list_ma)} ?", "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Hoa_Don(db, list_ma))
                    return;
                Btt_Lam_Moi_Click(sender, e);
            }
        }

        private bool Check_Hoa_Don(Quan_Ly_Khach_SanContext db, List<string> list_ma_phieu) {
            foreach (string ma in list_ma_phieu) {
                var phieu = db.Phieu_Su_Dung_Dich_Vus.FirstOrDefault(p => p.Ma_Phieu_Su_Dung_Dich_Vu == ma);
                if (phieu == null)
                    continue;
                if (phieu.Ma_Phieu_Dat_Phong != null && db.Hoa_Dons.Any(s => s.Ma_Phieu_Dat_Phong == phieu.Ma_Phieu_Dat_Phong)) {
                    MessageBox.Show($"Phiếu {ma} thuộc phiếu đặt phòng đã có hóa đơn - bỏ qua.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                var chi_tiet = db.Chi_Tiet_Phieu_Su_Dung_Dich_Vus.Where(p => p.Ma_Phieu_Su_Dung_Dich_Vu == ma).ToList();
                db.Chi_Tiet_Phieu_Su_Dung_Dich_Vus.RemoveRange(chi_tiet);
                db.Phieu_Su_Dung_Dich_Vus.Remove(phieu);
            }
            db.SaveChanges();
            MessageBox.Show("Xóa xong", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
    }
}
