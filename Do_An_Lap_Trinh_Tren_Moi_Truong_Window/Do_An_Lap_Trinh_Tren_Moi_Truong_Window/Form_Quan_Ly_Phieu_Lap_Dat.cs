using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    public partial class Form_Quan_Ly_Phieu_Lap_Dat : Form {
        public Form_Quan_Ly_Phieu_Lap_Dat() {
            InitializeComponent();
        }

        private void Hien_Bang(Quan_Ly_Khach_SanContext db) {
            var list = db.Phieu_Lap_Dats
                .Include(s => s.Chi_Tiet_Phieu_Lap_Dats)
                .ThenInclude(s => s.Ma_Tien_NghiNavigation)
                .ToList();
            Data_Grid_View.DataSource = list.Select(s => new {
                Ma_Phieu_Lap_Dat = s.Ma_Phieu_Lap_Dat,
                Ngay_Lap_Dat = s.Ngay_Lap_Dat,
                Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                Ma_Phong = s.Ma_Phong,
              
            });
        }
        private void Form_Quan_Ly_Phieu_Lap_Dat_Load(object sender, EventArgs e) {
        }

        private void Btt_Sear_Ma_Phong_Click(object sender, EventArgs e) {

        }
    }
}
