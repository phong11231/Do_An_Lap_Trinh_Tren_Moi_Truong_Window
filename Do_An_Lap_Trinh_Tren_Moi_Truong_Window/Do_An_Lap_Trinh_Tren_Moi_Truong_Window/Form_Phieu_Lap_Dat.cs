using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    public partial class Form_Phieu_Lap_Dat : Form {

        private bool dang_sua_ma_phong = false;
        private Dictionary<string, string> list_tien_nghi = new Dictionary<string, string>();
        public Form_Phieu_Lap_Dat() {
            InitializeComponent();
        }

        private void Truyen_Db(Quan_Ly_Khach_SanContext db) {

            Combo_Box_Tien_Nghi.DataSource = db.Tien_Nghis
                .Select(s => s.Ten_Tien_Nghi)
                .Distinct()
                .ToList();      
            //=================
            foreach (var i in db.Phongs.ToList()) {
                if (!Combo_Box_Loai_Phong.Items.Contains(i.Loai_Phong))
                    Combo_Box_Loai_Phong.Items.Add(i.Loai_Phong);
                Combo_Box_Ma_Phong.Items.Add(i.Ma_Phong);
            }
        }
        private void Form_Phieu_Lap_Dat_Load(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Truyen_Db(db);
                Giao_Dien.Ap_Dung(this);
                Radio_Lap.Checked = true;
                

            }
        }

        private bool Check_Null(Quan_Ly_Khach_SanContext db) {
            if (Combo_Box_Ma_Phong.SelectedIndex == -1) {
                MessageBox.Show("Vui lòng chọn phòng để lắp đặt", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(Text_Box_So_Luong.Text, out int so_luong)) {
                MessageBox.Show("Vui long nhap so luong", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (Date_Time_Ngay_Lap_Dat.Value.Date < DateTime.Today) {
                MessageBox.Show("Ngày lắp đặt phải từ hôm nay trở đi", "Thông báo",
                     MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Btt_Submit_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                string hanh_dong = Radio_Lap.Checked ? "Lắp" : "Gỡ";
                Btt_Them_Tien_Nghi_Click(sender, e);
                if (list_tien_nghi.Count == 0) {
                    return;
                }
                int max_pld = db.Phieu_Lap_Dats.Select(p => p.Ma_Phieu_Lap_Dat).ToList()
                    .Select(m => int.Parse(m.Substring(3))).DefaultIfEmpty(0).Max();
                string ma_phieu = "PLD" + (max_pld + 1).ToString("D2");
                foreach (var i in list_tien_nghi) {
                    db.Chi_Tiet_Phieu_Lap_Dats.Add(new Chi_Tiet_Phieu_Lap_Dat {
                        Ma_Phieu_Lap_Dat = ma_phieu,
                        Ma_Tien_Nghi = i.Key,
                        Tinh_Trang = hanh_dong == "Lắp" ? "Tốt" :
                                        db.Chi_Tiet_Phieu_Lap_Dats
                                            .Where(s => s.Ma_Tien_Nghi == i.Key
                                                            && s.Ma_Phieu_Lap_DatNavigation.Hanh_Dong == "Lắp")
                                            .OrderByDescending(s => s.Ma_Phieu_Lap_DatNavigation.Ngay_Lap_Dat)
                                            .ThenByDescending(s => s.Ma_Phieu_Lap_Dat)
                                            .Select(s => s.Tinh_Trang)
                                            .FirstOrDefault() ?? "Tốt"

                    });
                    var tn = db.Tien_Nghis.First(s => s.Ma_Tien_Nghi == i.Key);
                    tn.Tinh_Trang_Lap_Dat = hanh_dong == "Lắp" ? "Đã lắp đặt" : "Chưa lắp đặt";
                }
                db.Phieu_Lap_Dats.Add(new Phieu_Lap_Dat {
                    Ma_Phieu_Lap_Dat = ma_phieu,
                    Ngay_Lap_Dat = DateOnly.FromDateTime(Date_Time_Ngay_Lap_Dat.Value),
                    Ma_Nhan_Vien = "NV01",
                    Hanh_Dong = hanh_dong,
                    Ma_Phong = Combo_Box_Ma_Phong.SelectedItem.ToString()
                });
                db.SaveChanges();
                list_tien_nghi.Clear();
                Combo_Box_Ma_Phong.SelectedIndex = -1;
                Text_Box_Tien_Nghi_Da_Chon.Text = "";
                MessageBox.Show("Tao thanh cong phieu lap dat", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Combo_Box_Loai_Phong_SelectedIndexChanged(object sender, EventArgs e) {
            if (dang_sua_ma_phong)
                return;
            string loai = Combo_Box_Loai_Phong.Text;
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Combo_Box_Ma_Phong.Items.Clear();
                Combo_Box_Ma_Phong.Text = "";
                foreach (var ma in db.Phongs.Where(s => s.Loai_Phong == loai)
                                            .Select(s => s.Ma_Phong).Distinct().ToList())
                    Combo_Box_Ma_Phong.Items.Add(ma);
            }
        }

        private void Combo_Box_Ma_Phong_SelectedIndexChanged(object sender, EventArgs e) {
            if (Combo_Box_Ma_Phong.SelectedIndex == -1)
                return;
            string ma = Combo_Box_Ma_Phong.Text;
            using (var db = new Quan_Ly_Khach_SanContext()) {
                dang_sua_ma_phong = true;
                Combo_Box_Loai_Phong.Text = db.Phongs.First(s => s.Ma_Phong == ma).Loai_Phong;
                dang_sua_ma_phong = false;
            }
        }

        private void Btt_Them_Tien_Nghi_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Null(db))
                    return;
                string ten_tn = Combo_Box_Tien_Nghi.SelectedItem.ToString();
                int so_luong = int.Parse(Text_Box_So_Luong.Text.Trim());
                //var list_tn = db.Tien_Nghis.Where(s => 
                //s.Ten_Tien_Nghi == ten_tn && s.Tinh_Trang_Lap_Dat != "Đã lắp đặt").ToList()
                //    .Where(s => !list_tien_nghi.ContainsKey(s.Ma_Tien_Nghi)).ToList();

                List<Tien_Nghi> list_tn;
                if(Radio_Lap.Checked) {
                    list_tn = db.Tien_Nghis
                        .Where(s => s.Ten_Tien_Nghi == ten_tn && s.Tinh_Trang_Lap_Dat != "Đã lắp đặt")
                        .ToList()
                        .Where(s => !list_tien_nghi.ContainsKey(s.Ma_Tien_Nghi))
                        .ToList();
                }   else {
                    string phong = Combo_Box_Ma_Phong.Text.Trim();
                    list_tn = db.Chi_Tiet_Phieu_Lap_Dats
                        .Where(s => s.Ma_Phieu_Lap_DatNavigation.Ma_Phong == phong
                            && s.Ma_Phieu_Lap_DatNavigation.Hanh_Dong == "Lắp"
                            && s.Ma_Tien_NghiNavigation.Tinh_Trang_Lap_Dat == "Đã lắp đặt"
                            && s.Ma_Tien_NghiNavigation.Ten_Tien_Nghi == ten_tn)
                        .Select(s => s.Ma_Tien_NghiNavigation)
                        .ToList()
                        .Where(s => !list_tien_nghi.ContainsKey(s.Ma_Tien_Nghi))
                        .ToList();            
                }

                if (list_tn.Count < so_luong) {
                    string thong_bao = Radio_Lap.Checked ? 
                        "Không đủ số lượng trong kho" : "Phòng không đủ tiện nghi này";
                    MessageBox.Show($"{thong_bao}", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                for (int i = 0; i < so_luong; i++) {
                    list_tien_nghi[list_tn[i].Ma_Tien_Nghi] = ten_tn;
                }
                Text_Box_Tien_Nghi_Da_Chon.Clear();
                var str_b = new StringBuilder();
                foreach (var i in list_tien_nghi) {
                    str_b.AppendLine($"Ma tien nghi: {i.Key} | Ten tien nghi: {i.Value}");
                }
                Text_Box_Tien_Nghi_Da_Chon.Text = str_b.ToString();
                
            }
        }

        private void Xoa_Tien_Nghi_Da_Chon_Click(object sender, EventArgs e) {
            list_tien_nghi.Clear();
            Text_Box_Tien_Nghi_Da_Chon.Text = "";
           
        }
    }
}
