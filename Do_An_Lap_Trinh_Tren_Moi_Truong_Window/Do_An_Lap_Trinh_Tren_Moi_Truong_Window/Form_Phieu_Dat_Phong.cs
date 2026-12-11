using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    public partial class Form_Phieu_Dat_Phong : Form
    {
        List<string> list_phong_da_dat = new List<string>();
        List<string> list_ma_phong = new List<string>();
        private bool dang_tu_dong_set_text = false;
        private string ma_khach_cu = "";
        public Form_Phieu_Dat_Phong()
        {
            InitializeComponent();
        }

        private void Form_Phieu_Dat_Phong_Load(object sender, EventArgs e)
        {
            Giao_Dien.Ap_Dung(this);
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                foreach (var loai_phong in db.Phongs.Select(s => s.Loai_Phong).Distinct().ToList())
                    combo_box_Loai_Phong.Items.Add( loai_phong);
                foreach (var so_phong in db.Phongs.Select(s => s.Ma_Phong).Distinct().ToList())
                    combo_box_So_Phong.Items.Add(so_phong);
            }
        }

        public bool support_check_null_textbox()
        {
            //=================================== Check null các nút text
            var list_check_null_text = new (TextBox text_box, string error_message)[] {
                    (Text_Nhap_Ten_Khach_Hang, "Vui lòng nhập tên khách hàng"),
                    (Text_CCCD, "Vui lòng nhập số CCCD"),
                    (Text_Quoc_Tich, "Vui lòng nhập quốc tịch"),
                    (Text_So_Dien_Thoai, "Vui lòng nhập số điện thoại"),
            };
            var check_null_text = list_check_null_text.FirstOrDefault(s => string.IsNullOrWhiteSpace(s.text_box.Text));
            if (check_null_text.text_box != null)
            {
                MessageBox.Show(check_null_text.error_message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                check_null_text.text_box.Focus();
                return false;
            }
            //=================================== check null radio giới tính
            if (!Radio_Nam.Checked && !Radio_Nu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            //=================================== check null chọn loại phòng
            if (combo_box_Loai_Phong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn loại phòng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            //===================================
            if (combo_box_So_Phong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn số phòng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            //=================================== checkk hợp lệ date
            if (date_time_Ngay_Nhan_Phong.Value.Date > date_time_Ngay_Tra_Du_Kien.Value.Date ||
                date_time_Ngay_Nhan_Phong.Value.Date < DateTime.Today ||
                date_time_Ngay_Tra_Du_Kien.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Vui lòng chọn ngày hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            //===================================
            return true;
        }
        private void btt_Them_Phong_Click(object sender, EventArgs e)
        {
            if (!support_check_null_textbox())
                return;
            string phong_dat = "[" + combo_box_So_Phong.Text + "-" + combo_box_Loai_Phong.Text + "]";
            list_phong_da_dat.Add(phong_dat);
            list_ma_phong.Add(combo_box_So_Phong.Text);
            Text_So_Phong_Da_Dat.Text = string.Join(", ", list_phong_da_dat);
            combo_box_So_Phong.Items.Remove(combo_box_So_Phong.SelectedItem);


        }

        private void combo_box_Loai_Phong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dang_tu_dong_set_text)
                return;
            string text_loai_phong = combo_box_Loai_Phong.Text;
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                combo_box_So_Phong.Items.Clear();
                foreach (var so_phong in db.Phongs.Where(s => s.Loai_Phong == text_loai_phong).Select(s => s.Ma_Phong).Distinct().ToList())
                {
                    combo_box_So_Phong.Items.Add(so_phong);
                }
            }
        }

        private void combo_box_So_Phong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combo_box_So_Phong.SelectedIndex == -1)
                return;
            string text_so_phong = combo_box_So_Phong.Text;
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                double gia_phong = db.Phongs.FirstOrDefault(s => s.Ma_Phong == text_so_phong).Don_Gia_Theo_Ngay ?? 0;
                Text_Tien_Coc.Text = (gia_phong * 0.5).ToString("N0") + " VNĐ";
                dang_tu_dong_set_text = true;
                combo_box_Loai_Phong.Text = db.Phongs.FirstOrDefault(s => s.Ma_Phong == text_so_phong).Loai_Phong;
                dang_tu_dong_set_text = false;
            }
        }

        private void Text_CCCD_Leave(object sender, EventArgs e)
        {
            string cccd = Text_CCCD.Text.Trim();
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                var khach_hang = db.Khach_Hangs.FirstOrDefault(s => s.CCCD == cccd);
                if (khach_hang == null)
                {
                    MessageBox.Show("Khách Hàng Mới", "Thông báo", MessageBoxButtons.OK);
                    return;
                }
                else
                {
                    Text_Nhap_Ten_Khach_Hang.Text = khach_hang.Ten_Khach_Hang;
                    Text_Quoc_Tich.Text = khach_hang.Quoc_Tich;
                    Text_So_Dien_Thoai.Text = khach_hang.So_Dien_Thoai_Khach_Hang;
                    if (khach_hang.Gioi_Tinh_Khach_Hang == "Nam")
                    {
                        Radio_Nam.Checked = true;
                    }
                    else if (khach_hang.Gioi_Tinh_Khach_Hang == "Nữ")
                        Radio_Nu.Checked = true;
                    Radio_Khach_Cu.Checked = true;
                    ma_khach_cu = khach_hang.Ma_Khach_Hang;
                }
            }
        }

        private void Submit_Tao_Phieu_Dat_Phong_Click(object sender, EventArgs e)
        {
            if (!support_check_null_textbox())
                return;

            if (combo_box_So_Phong.SelectedIndex != -1 && !list_ma_phong.Contains(combo_box_So_Phong.Text))
            {
                list_ma_phong.Add(combo_box_So_Phong.Text);
                string phong_dat = "[" + combo_box_So_Phong.Text + "-" + combo_box_Loai_Phong.Text + "]";
                list_phong_da_dat.Add(phong_dat);
            }

           
            if (list_ma_phong.Count == 0)
            {
                MessageBox.Show("Chưa chọn phòng nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new Quan_Ly_Khach_SanContext())
            {
                string ma_khach_hang;
                if (ma_khach_cu == "")
                {
                    int max_kh = db.Khach_Hangs.Select(k => k.Ma_Khach_Hang).ToList()
                        .Select(m => int.Parse(m.Substring(2))).DefaultIfEmpty(0).Max();
                    ma_khach_hang = "KH" + (max_kh + 1).ToString("D2");
                    string gioi_tinh = Radio_Nam.Checked ? "Nam" : "Nữ";                   
                    db.Khach_Hangs.Add(new Khach_Hang
                    {
                        Ma_Khach_Hang = ma_khach_hang,
                        Ten_Khach_Hang = Text_Nhap_Ten_Khach_Hang.Text,
                        Gioi_Tinh_Khach_Hang = gioi_tinh,
                        CCCD = Text_CCCD.Text,
                        So_Dien_Thoai_Khach_Hang = Text_So_Dien_Thoai.Text,
                        Quoc_Tich = Text_Quoc_Tich.Text.Trim()
                    });
                }
                else 
                    ma_khach_hang = ma_khach_cu;
                //==================================================
                int max_pdp = db.Phieu_Dat_Phongs.Select(p => p.Ma_Phieu_Dat_Phong).ToList()
                    .Select(m => int.Parse(m.Substring(3))).DefaultIfEmpty(0).Max();
                string ma_phieu_dat = "PDP" + (max_pdp + 1).ToString("D2");
                double tong_coc = 0;
                foreach(var ma_phong in list_ma_phong) {
                    var p = db.Phongs.FirstOrDefault(s => s.Ma_Phong == ma_phong);
                    tong_coc += (p.Don_Gia_Theo_Ngay ?? 0) * 0.5;
                }

                db.Phieu_Dat_Phongs.Add(new Phieu_Dat_Phong
                {
                    Ma_Phieu_Dat_Phong  = ma_phieu_dat,
                    Ngay_Lap_Phieu_Dat_Phong = DateTime.Now.ToString("yyyy-MM-dd"),
                    Ngay_Nhan_Phong = DateOnly.FromDateTime(date_time_Ngay_Nhan_Phong.Value),
                    Ngay_Tra_Du_Kien = DateOnly.FromDateTime(date_time_Ngay_Tra_Du_Kien.Value),
                    Tien_Coc = tong_coc,
                    Ma_Nhan_Vien = "NV01",
                    Ma_Khach_Hang = ma_khach_hang

                });
                //==================================================
                foreach(var ma_phong in list_ma_phong) { 
                    var p = db.Phongs.FirstOrDefault(s => s.Ma_Phong == ma_phong);
                    db.Chi_Tiet_Dat_Phongs.Add(new Chi_Tiet_Dat_Phong
                    {
                        Ma_Phieu_Dat_Phong = ma_phieu_dat,
                        Ma_Phong = ma_phong,
                        Gia_Phong = p.Don_Gia_Theo_Ngay ?? 0
                    });
                    p.Trang_Thai = "Đã đặt";
                    //==================================================
                    

                }
                
                db.SaveChanges();
            }
            MessageBox.Show("Đặt phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            list_ma_phong.Clear();
            list_phong_da_dat.Clear();
            ma_khach_cu = "";
            Text_So_Phong_Da_Dat.Text = "";
        }


    }
}
