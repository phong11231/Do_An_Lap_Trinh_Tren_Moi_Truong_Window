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
    public partial class Form_Quan_Ly_Khach_Hang : Form {
        public Form_Quan_Ly_Khach_Hang() {
            InitializeComponent();
        }

        private void Form_Quan_Ly_Khach_Hang_Load(object sender, EventArgs e) {
            Giao_Dien.Ap_Dung(this);                 // decord + bố trí
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db, "");
            }
        }

        private void Hien_View(Quan_Ly_Khach_SanContext db, string detail) {
            var list = db.Khach_Hangs
                .Where(s => (s.Ten_Khach_Hang ?? "").Contains(detail)
                || (s.Ma_Khach_Hang ?? "").Contains(detail)
                || (s.CCCD ?? "").Contains(detail))
                .Select(s => new {
                    Ma_Khach_Hang = s.Ma_Khach_Hang,
                    Ten_Khach_Hang = s.Ten_Khach_Hang,
                    CCCD = s.CCCD,
                    So_Dien_Thoai = s.So_Dien_Thoai_Khach_Hang,
                    Gioi_Tinh = s.Gioi_Tinh_Khach_Hang,
                    Quoc_Tich = s.Quoc_Tich,
                    Trang_Thai = s.Phieu_Dat_Phongs.Any(p => !p.Hoa_Dons.Any())
                            ? "Đang thuê" : "Không"
                }).ToList();
            Data_Grid_View.DataSource = list;
        }

        private void Btt_Search_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(Text_Box_Input.Text.Trim())) {
                MessageBox.Show("Vui long nhap 1 trong 3 gia tri", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Input.Focus();
                return;
            }
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db, Text_Box_Input.Text.Trim());
            }
        }



        private void Btt_Sua_Click(object sender, EventArgs e) {
            if (Data_Grid_View.CurrentRow == null) {
                MessageBox.Show("Vui long chon 1 khach hang tren Table ban muon sua", "Thong tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Check_Null())
                return;
            string ma_khach_hang = Data_Grid_View.CurrentRow.Cells["Ma_Khach_Hang"].Value.ToString();
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var khach_hang = db.Khach_Hangs.FirstOrDefault(s => s.Ma_Khach_Hang == ma_khach_hang);
                if (khach_hang == null)
                    return;
                khach_hang.Ten_Khach_Hang = Text_Box_Ten_Khach_Hang.Text.Trim();
                khach_hang.CCCD = Text_Box_CCCD.Text.Trim();
                khach_hang.So_Dien_Thoai_Khach_Hang = Text_Box_So_Dien_Thoai.Text.Trim();
                khach_hang.Quoc_Tich = Text_Box_Quoc_Tich.Text.Trim();
                khach_hang.Gioi_Tinh_Khach_Hang = Radio_Nam.Checked ? "Nam" : "Nữ";
                db.SaveChanges();
                Hien_View(db, "");
            }
        }

        private bool Check_Null() {
            if (string.IsNullOrWhiteSpace(Text_Box_Ten_Khach_Hang.Text.Trim())) {
                MessageBox.Show("Vui long nhap ten khach hang truoc khi sua", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Ten_Khach_Hang.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(Text_Box_So_Dien_Thoai.Text.Trim())) {
                MessageBox.Show("Vui long nhap so dien thoai truoc khi sua", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_So_Dien_Thoai.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(Text_Box_CCCD.Text.Trim())) {
                MessageBox.Show("Vui long nhap CCCD truoc khi sua", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_CCCD.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(Text_Box_Quoc_Tich.Text.Trim())) {
                MessageBox.Show("Vui long nhap quoc tich truoc khi sua", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Quoc_Tich.Focus();
                return false;
            }
            if (!Radio_Nam.Checked && !Radio_Nu.Checked) {
                MessageBox.Show("Vui long chon gioi tinh truoc khi sua", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;

            }
            return true;

        }

        private void Data_Grid_View_CellContentClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex < 0) return;
            var r = Data_Grid_View.Rows[e.RowIndex];
            Text_Box_Ten_Khach_Hang.Text = r.Cells["Ten_Khach_Hang"].Value?.ToString();
            Text_Box_CCCD.Text = r.Cells["CCCD"].Value?.ToString();
            Text_Box_So_Dien_Thoai.Text = r.Cells["So_Dien_Thoai"].Value?.ToString();
            Text_Box_Quoc_Tich.Text = r.Cells["Quoc_Tich"].Value?.ToString();
            if (r.Cells["Gioi_Tinh"].Value?.ToString() == "Nam") 
                Radio_Nam.Checked = true;
            else 
                Radio_Nu.Checked = true;
        }
    }
}
