using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    public partial class Form_Quan_Ly_Phieu_Dat_Phong : Form
    {

        public Form_Quan_Ly_Phieu_Dat_Phong()
        {
            InitializeComponent();
        }

        private void Form_Quan_Ly_Phieu_Dat_Phong_Load(object sender, EventArgs e)
        {
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                Hien_Bang(db.Phieu_Dat_Phongs.Include(p => p.Ma_Khach_HangNavigation).ToList());

            }

        }

        private void Hien_Bang(List<Phieu_Dat_Phong> list_phieu_dat_phong)
        {
            data_grid_view_quan_ly_phieu_dat_phong.DataSource = list_phieu_dat_phong.Select((s, i) => new
            {
                STT = i + 1,
                Ma_Phieu = s.Ma_Phieu_Dat_Phong,
                Ngay_Lap = s.Ngay_Lap_Phieu_Dat_Phong,
                Ngay_Nhan_Phong = s.Ngay_Nhan_Phong,
                Ngay_Tra_Du_Kien = s.Ngay_Tra_Du_Kien,
                Tien_Coc = s.Tien_Coc,
                Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                Ma_Khach_Hang = s.Ma_Khach_Hang,
                Ten_Khach_Hang = s.Ma_Khach_HangNavigation?.Ten_Khach_Hang
            }).ToList();

        }

        private bool Support_Search(TextBox x, string error_message)
        {
            if (string.IsNullOrWhiteSpace(x.Text.Trim()))
            {
                MessageBox.Show($"Vui lòng nhập {error_message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                x.Focus();
                return false;
            }
            return true;
        }

        private void data_grid_view_quan_ly_phieu_dat_phong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Btt_Lam_Moi_Click(object sender, EventArgs e)
        {
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                Hien_Bang(db.Phieu_Dat_Phongs.Include(p => p.Ma_Khach_HangNavigation).ToList());
            }
        }

        private void Btt_Search_Theo_CCCD_Click(object sender, EventArgs e)
        {
            if (!Support_Search(Text_Box_Search_Theo_CCCD, "CCCD"))
                return;

            string cccd_da_nhap = Text_Box_Search_Theo_CCCD.Text.Trim();
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                var khach = db.Khach_Hangs.FirstOrDefault(s => s.CCCD == cccd_da_nhap);
                if (khach == null)
                {
                    MessageBox.Show("Không có khách hàng này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Text_Box_Search_Theo_CCCD.Text = "";
                    Text_Box_Search_Theo_CCCD.Focus();
                    return;
                }
                var list = db.Phieu_Dat_Phongs.Include(p => p.Ma_Khach_HangNavigation).Where(p => p.Ma_Khach_Hang == khach.Ma_Khach_Hang).ToList();
                Hien_Bang(list);
                MessageBox.Show($"Tìm thấy {list.Count} phiếu của {khach.Ten_Khach_Hang}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Btt_Search_Theo_Ma_Khach_Hang_Click(object sender, EventArgs e)
        {
            if (!Support_Search(Text_Box_Search_Theo_Ma_Khach_Hang, "Mã Khách Hàng"))
                return;
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                string ma_khach_hang_da_nhap = Text_Box_Search_Theo_Ma_Khach_Hang.Text.Trim();
                var list_khach_hang_default = db.Khach_Hangs;
                var khach_hang = list_khach_hang_default.FirstOrDefault(s => s.Ma_Khach_Hang == ma_khach_hang_da_nhap);
                if (khach_hang == null)
                {
                    MessageBox.Show("Không có khách hàng này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Text_Box_Search_Theo_Ma_Khach_Hang.Text = "";
                    Text_Box_Search_Theo_Ma_Khach_Hang.Focus();
                    return;
                }
                var list_ok = db.Phieu_Dat_Phongs.Include(p => p.Ma_Khach_HangNavigation).Where(p => p.Ma_Khach_Hang == khach_hang.Ma_Khach_Hang).ToList();
                Hien_Bang(list_ok);
                MessageBox.Show($"Tìm thấy {list_ok.Count} phiếu của {khach_hang.Ten_Khach_Hang}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void Btt_Tim_Theo_Ma_Phieu_Click(object sender, EventArgs e)
        {
            if (!Support_Search(Text_Box_Tim_Theo_Ma_Phieu, "Mã Phiếu"))
                return;
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                string ma_phieu_da_nhap = Text_Box_Tim_Theo_Ma_Phieu.Text.Trim();
                var list_phieu = db.Phieu_Dat_Phongs.Include(p => p.Ma_Khach_HangNavigation).FirstOrDefault(s => s.Ma_Phieu_Dat_Phong == ma_phieu_da_nhap);
                if (list_phieu == null)
                {
                    MessageBox.Show("Không có Mã Phiếu Này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Text_Box_Tim_Theo_Ma_Phieu.Text = "";
                    Text_Box_Tim_Theo_Ma_Phieu.Focus();
                    return;
                }
                Hien_Bang(new List<Phieu_Dat_Phong> { list_phieu });
                MessageBox.Show($"Tìm thấy phiếu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Btt_Search_Theo_Ma_Nhan_Vien_Click(object sender, EventArgs e)
        {
            if (!Support_Search(Text_Box_Search_Theo_Ma_Nhan_Vien, "Mã nhân viên"))
                return;
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                string ma_nhan_vien_da_nhap = Text_Box_Search_Theo_Ma_Nhan_Vien.Text.Trim();
                if (db.Phieu_Dat_Phongs.FirstOrDefault(s => s.Ma_Nhan_Vien == ma_nhan_vien_da_nhap) == null)
                {
                    MessageBox.Show("Không có mã nhân viên này - Vui lòng nhập lại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Text_Box_Search_Theo_Ma_Nhan_Vien.Text = "";
                    Text_Box_Search_Theo_Ma_Nhan_Vien.Focus();
                    return;
                }
                var list = db.Phieu_Dat_Phongs.Include(s => s.Ma_Khach_HangNavigation).Where(s => s.Ma_Nhan_Vien == ma_nhan_vien_da_nhap).ToList();
                Hien_Bang(list);
                MessageBox.Show($"Đã tìm thấy {list.Count} phiếu do {ma_nhan_vien_da_nhap} tạo", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Text_Box_Tim_Theo_Ma_Phieu_TextChanged(object sender, EventArgs e)
        {

        }

        private void Text_Box_Tim_Theo_Ma_Phieu_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Btt_Xoa_Phieu_Dang_Chon_Click(object sender, EventArgs e)
        {
            if (data_grid_view_quan_ly_phieu_dat_phong.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng trên phiếu bạn muốn xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var list_ma_phieu = new List<string>();
            foreach (DataGridViewRow row in data_grid_view_quan_ly_phieu_dat_phong.SelectedRows)
            {
                list_ma_phieu.Add(row.Cells["Ma_Phieu"].Value.ToString());
            }
            string danh_sach = string.Join(", ", list_ma_phieu);
            var xac_nhan = MessageBox.Show($"Bạn chắc chắn muốn xóa phiếu: {danh_sach} ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xac_nhan == DialogResult.No)
                return;
            //======================================
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                foreach (var ma_phieu in list_ma_phieu)
                {
                    bool co_hoa_don = db.Hoa_Dons.Any(s => s.Ma_Phieu_Dat_Phong == ma_phieu);
                    if (co_hoa_don)
                    {
                        MessageBox.Show($"Phiếu {ma_phieu} đã có hóa đơn - Không thể xóa phiếu này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    //==========================================
                    var list_ma_phong = db.Chi_Tiet_Dat_Phongs.Where(s => s.Ma_Phieu_Dat_Phong == ma_phieu).ToList();
                    foreach (var ct in list_ma_phong)
                    {
                        var phong = db.Phongs.FirstOrDefault(s => s.Ma_Phong == ct.Ma_Phong);
                        if (phong != null)
                            phong.Trang_Thai = "Trống";
                    }
                    db.Chi_Tiet_Dat_Phongs.RemoveRange(list_ma_phong);
                    Remove_Phieu_Dich_Vu_Va_Phieu_Den_Bu(ma_phieu, db);
                    var phieu = db.Phieu_Dat_Phongs.FirstOrDefault(s => s.Ma_Phieu_Dat_Phong == ma_phieu);
                    if (phieu != null)
                        db.Phieu_Dat_Phongs.Remove(phieu);
                }
                db.SaveChanges();
                MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hien_Bang(db.Phieu_Dat_Phongs.Include(p => p.Ma_Khach_HangNavigation).ToList());
            }



        }


        private void Remove_Phieu_Dich_Vu_Va_Phieu_Den_Bu(string ma_phieu_dat_phong, Quan_Ly_Khach_SanContext db)
        {
            var list_ma_dich_vu = db.Phieu_Su_Dung_Dich_Vus.Where(s => s.Ma_Phieu_Dat_Phong == ma_phieu_dat_phong).Select(s => s.Ma_Phieu_Su_Dung_Dich_Vu).ToList();
            var list_chi_tiet_dich_vu = db.Chi_Tiet_Phieu_Su_Dung_Dich_Vus.Where(s => list_ma_dich_vu.Contains(s.Ma_Phieu_Su_Dung_Dich_Vu)).ToList();
            db.Chi_Tiet_Phieu_Su_Dung_Dich_Vus.RemoveRange(list_chi_tiet_dich_vu);
            db.Phieu_Su_Dung_Dich_Vus.RemoveRange(db.Phieu_Su_Dung_Dich_Vus.Where(s => s.Ma_Phieu_Dat_Phong == ma_phieu_dat_phong).ToList());
            //=========================================
            var list_ma_phieu_den_bu = db.Phieu_Den_Bus.Where(s => s.Ma_Phieu_Dat_Phong == ma_phieu_dat_phong).Select(s => s.Ma_Phieu_Den_Bu).ToList();
            var list_chi_tiet_phieu_den_bu = db.Chi_Tiet_Phieu_Den_Bus.Where(s => list_ma_phieu_den_bu.Contains(s.Ma_Phieu_Den_Bu)).ToList();
            db.Chi_Tiet_Phieu_Den_Bus.RemoveRange(list_chi_tiet_phieu_den_bu);
            db.Phieu_Den_Bus.RemoveRange(db.Phieu_Den_Bus.Where(s => s.Ma_Phieu_Dat_Phong == ma_phieu_dat_phong).ToList());

        }

        private void Btt_Tao_Phieu_Click(object sender, EventArgs e)
        {
            Form_Phieu_Dat_Phong form_phieu_dat_phong = new Form_Phieu_Dat_Phong();
            form_phieu_dat_phong.Show();
        }
    }
}
