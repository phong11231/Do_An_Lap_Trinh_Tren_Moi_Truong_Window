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
    public partial class Form_Hoa_Don : Form {
        public Form_Hoa_Don() {
            InitializeComponent();
          
        }

        private void Form_Hoa_Don_Load(object sender, EventArgs e) {
            Giao_Dien.Ap_Dung(this);                 // decord + bố trí
            using (var db = new Quan_Ly_Khach_SanContext()) {

                Hien_Bang(db, "");
            }
        }

        private bool Check_Null(Quan_Ly_Khach_SanContext db) {
            if (string.IsNullOrWhiteSpace(Text_Box_CCCD.Text.Trim())) {
                MessageBox.Show("Vui long nhap CCCD", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            bool co = db.Phieu_Dat_Phongs.Any(s => s.Ma_Khach_HangNavigation.CCCD == Text_Box_CCCD.Text.Trim() && !s.Hoa_Dons.Any());

            if (!co) {
                MessageBox.Show("Khong tim thay khach hang hoac khach hang hien khoong thue phong", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void Hien_Bang(Quan_Ly_Khach_SanContext db, string cccd) {
            var list = db.Phieu_Dat_Phongs
                .Where(s => s.Ma_Khach_HangNavigation.CCCD == cccd && !s.Hoa_Dons.Any())
                .Select(s => new {
                    Ma_Phieu_Dat_Phong = s.Ma_Phieu_Dat_Phong,
                    Ngay_Lap_Phieu = s.Ngay_Lap_Phieu_Dat_Phong,
                    Ngay_Nhan_Phong = s.Ngay_Nhan_Phong,
                    Tien_Coc = s.Tien_Coc,
                    Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                    Khach = s.Ma_Khach_HangNavigation.Ten_Khach_Hang,
                    Phong = string.Join(", ", s.Chi_Tiet_Dat_Phongs.Select(s => s.Ma_Phong).ToList())
                }).ToList();
            Data_Grid_View.DataSource = list;
        }

        private void Btt_Submit_Click(object sender, EventArgs e) {
            if (Data_Grid_View.SelectedRows.Count == 0) {
                MessageBox.Show("Vui long chon Phieu dat phong muon xuat hoa don", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<string> list_ma_phieu_dat_phong = new List<string>();
            foreach (DataGridViewRow r in Data_Grid_View.SelectedRows) {
                list_ma_phieu_dat_phong.Add(r.Cells["Ma_Phieu_Dat_Phong"].Value.ToString());
            }
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Tao_Hoa_Don(list_ma_phieu_dat_phong, db);
                MessageBox.Show("Da xuat hoa don!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hien_Bang(db, Text_Box_CCCD.Text.Trim());
            }
        }

        private void Tao_Hoa_Don(List<string> list_ma_phieu_dat_phong, Quan_Ly_Khach_SanContext db) {
            int max = db.Hoa_Dons
                    .Select(s => s.Ma_Hoa_Don)
                    .ToList()
                    .Select(s => int.Parse(s.Substring(2)))
                    .DefaultIfEmpty(0)
                    .Max();
            int dem = 1;
            foreach (var ma_phieu in list_ma_phieu_dat_phong) {

                string ma_hoa_don = "HD" + (max + dem).ToString("D2");
                DateOnly ngay_lap_hoa_don = DateOnly.FromDateTime(DateTime.Now);
                string ma_nhan_vien = "NV02";
                string ma_phieu_dat_phong = ma_phieu;
                double tong_tien = Tien_Dich_Vu(ma_phieu, db) + Tien_Den_Bu(ma_phieu, db) + Tien_Phong(ma_phieu, db, DateOnly.FromDateTime(DateTime.Now));
                db.Hoa_Dons.Add(new Hoa_Don {
                    Ma_Hoa_Don = ma_hoa_don,
                    Ngay_Lap_Hoa_Don = ngay_lap_hoa_don,
                    Ma_Nhan_Vien = ma_nhan_vien,
                    Ma_Phieu_Dat_Phong = ma_phieu_dat_phong,
                    Tong_Tien = tong_tien
                });
                var ma_phongs = db.Chi_Tiet_Dat_Phongs
                            .Where(c => c.Ma_Phieu_Dat_Phong == ma_phieu)
                            .Select(c => c.Ma_Phong).ToList();
                var phongs = db.Phongs.Where(p => ma_phongs.Contains(p.Ma_Phong)).ToList();
                foreach (var ph in phongs)
                    ph.Trang_Thai = "Trống";
            }
            db.SaveChanges();
        }

        private double Tien_Dich_Vu(string ma_phieu_dat_phong, Quan_Ly_Khach_SanContext db) {
            var list = db.Chi_Tiet_Phieu_Su_Dung_Dich_Vus
                .Where(s => s.Ma_Phieu_Su_Dung_Dich_VuNavigation.Ma_Phieu_Dat_Phong == ma_phieu_dat_phong)
                .Select(s => new {
                    So_Luong = s.So_Luong,
                    Don_Gia_Rieng = s.Don_Gia_Rieng
                })
                .ToList();
            double tong_tien = 0;
            foreach (var i in list) {
                tong_tien += (i.So_Luong ?? 0) * (i.Don_Gia_Rieng ?? 0);
            }
            return tong_tien;
        }
        private double Tien_Den_Bu(string ma_phieu_dat_phong, Quan_Ly_Khach_SanContext db) {
            return db.Phieu_Den_Bus
                .Where(s => s.Ma_Phieu_Dat_Phong == ma_phieu_dat_phong)
                .Sum(s => s.Tong_Tien_Den_Bu) ?? 0;
        }

        private double Tien_Phong(string ma_phieu_dat_phong, Quan_Ly_Khach_SanContext db, DateOnly ngay_tra_phong) {
            var phieu = db.Phieu_Dat_Phongs.FirstOrDefault(s => s.Ma_Phieu_Dat_Phong == ma_phieu_dat_phong);
            double tien_coc = phieu.Tien_Coc ?? 0;
            DateOnly ngay_np = phieu.Ngay_Nhan_Phong.Value;
            int so_dem = Math.Max(1, ngay_tra_phong.DayNumber - ngay_np.DayNumber);
            var list = db.Chi_Tiet_Dat_Phongs
                .Where(s => s.Ma_Phieu_Dat_Phong == ma_phieu_dat_phong)
                .Select(s => new {
                    Gia_Phong = s.Gia_Phong
                }).ToList();
            double tong = 0;
            foreach (var i in list) {
                tong += (i.Gia_Phong ?? 0) * so_dem;
            }

            return tong - tien_coc;
        }
        private void Btt_Search_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                if (!Check_Null(db))
                    return;
                Hien_Bang(db, Text_Box_CCCD.Text.Trim());
            }
        }
    }
}
