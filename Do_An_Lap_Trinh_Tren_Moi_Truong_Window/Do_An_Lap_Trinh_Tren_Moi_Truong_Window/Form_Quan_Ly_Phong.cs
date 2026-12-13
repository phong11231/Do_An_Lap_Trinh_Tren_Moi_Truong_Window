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
    public partial class Form_Quan_Ly_Phong : Form {
        public Form_Quan_Ly_Phong() {
            InitializeComponent();
        }

        private void Btt_Search_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db);
            }
        }


        private void Hien_View(Quan_Ly_Khach_SanContext db) {
            IQueryable<Phong> q = db.Phongs;
            if (!string.IsNullOrWhiteSpace(Text_Box_Ma_Phong.Text.Trim())) {
                q = q.Where(s => s.Ma_Phong == Text_Box_Ma_Phong.Text.Trim());
            }
            if (!string.IsNullOrWhiteSpace(Text_Box_Ma_Khu_Vuc.Text.Trim())) {
                q = q.Where(s => s.Ma_Khu_Vuc == Text_Box_Ma_Khu_Vuc.Text.Trim());
            }
            if (double.TryParse(Text_Box_Don_Gia_Theo_Ngay.Text.Trim(), out double dk)) {
                q = q.Where(s => s.Don_Gia_Theo_Ngay <= dk);
            }
            if (Combo_Box_Loai_Phong.SelectedIndex > 0) {
                q = q.Where(s => s.Loai_Phong == Combo_Box_Loai_Phong.SelectedItem.ToString());
            }
            if (Radio_Da_Dat.Checked || Radio_Trong.Checked) {
                string trang_thai = Radio_Trong.Checked ? "Trống" : "Đã đặt";
                q = q.Where(s => s.Trang_Thai == trang_thai);
            }
            if (int.TryParse(Text_Box_So_Nguoi_Toi_Da.Text.Trim(), out int so_n)) {
                q = q.Where(s => s.So_Nguoi_Toi_Da >= so_n);
            }

            var list = q.Select(s => new {
                Ma_Phong = s.Ma_Phong,
                Ma_Khu_Vuc = s.Ma_Khu_Vuc,
                Loai_Phong = s.Loai_Phong,
                Don_Gia_Theo_Ngay = s.Don_Gia_Theo_Ngay,
                Trang_Thai = s.Trang_Thai,
                So_Nguoi_Toi_Da = s.So_Nguoi_Toi_Da
            }).ToList();
            Data_Grid_View.DataSource = list;

        }

        private void Form_Quan_Ly_Phong_Load(object sender, EventArgs e) {
            Giao_Dien.Ap_Dung(this);          // tô + set RowTemplate.Height TRƯỚC
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var list_loai_phong = db.Phongs.Select(s => s.Loai_Phong).Distinct().ToList();
                list_loai_phong.Insert(0, "Tất cả");
                Combo_Box_Loai_Phong.DataSource = list_loai_phong;
                Hien_View(db);                // bind SAU -> hàng cao 46px, không cắt chữ
            }
        }

        private void Btt_Tao_Phong_Click(object sender, EventArgs e) {
            (new Form_Tao_Phong()).ShowDialog();
            using (var db = new Quan_Ly_Khach_SanContext())
                Hien_View(db);
        }

        private void Data_Grid_View_CellContentClick(object sender, DataGridViewCellEventArgs e) {
            Text_Box_Sua_So_Nguoi_Toi_Da.Text =
                Data_Grid_View.CurrentRow.Cells["So_Nguoi_Toi_Da"].Value.ToString();
            Text_Box_Sua_Don_Gia_Theo_Ngay.Text =
                Data_Grid_View.CurrentRow.Cells["Don_Gia_Theo_Ngay"].Value.ToString();

        }

        private void Btt_Sua_Click(object sender, EventArgs e) {
            using(var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Null_Sua(db))
                    return;
                string so_n = Text_Box_Sua_So_Nguoi_Toi_Da.Text;
                string don_gia = Text_Box_Sua_Don_Gia_Theo_Ngay.Text;
                StringBuilder thong_bao = new StringBuilder();
                thong_bao.AppendLine($"Ban dong y sua thong tin phong {Data_Grid_View.CurrentRow.Cells["Ma_Phong"].Value.ToString()} thanh: ");
                thong_bao.AppendLine($"Don gia theo ngay: {Text_Box_Sua_Don_Gia_Theo_Ngay.Text.Trim()}");
                thong_bao.AppendLine($"So nguoi toi da: {Text_Box_Sua_So_Nguoi_Toi_Da.Text.Trim()}");
                if(MessageBox.Show($"{thong_bao}", "Xac nhan",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) {
                    return;
                }
                var phong = db.Phongs.FirstOrDefault(s => s.Ma_Phong == Data_Grid_View.CurrentRow.Cells["Ma_Phong"].Value.ToString());
                phong.Don_Gia_Theo_Ngay = double.Parse(Text_Box_Sua_Don_Gia_Theo_Ngay.Text.Trim());
                phong.So_Nguoi_Toi_Da = int.Parse(Text_Box_Sua_So_Nguoi_Toi_Da.Text.Trim());
                db.SaveChanges();
            }
        }

        private bool Check_Null_Sua(Quan_Ly_Khach_SanContext db) {
            if(Data_Grid_View.CurrentRow == null) {
                MessageBox.Show("Vui long chon phong de sua", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if(!double.TryParse(Text_Box_Sua_Don_Gia_Theo_Ngay.Text.Trim(), out double dg)) {
                MessageBox.Show("Vui long nhap don gia hop le", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Sua_Don_Gia_Theo_Ngay.Focus();
                return false;
            }
            if(!int.TryParse(Text_Box_Sua_So_Nguoi_Toi_Da.Text.Trim(), out int sn)) {
                MessageBox.Show("Vui long nhap so nguoi hop le", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Sua_So_Nguoi_Toi_Da.Focus();
                return false;
            }
            return true;
        }
    }
}
