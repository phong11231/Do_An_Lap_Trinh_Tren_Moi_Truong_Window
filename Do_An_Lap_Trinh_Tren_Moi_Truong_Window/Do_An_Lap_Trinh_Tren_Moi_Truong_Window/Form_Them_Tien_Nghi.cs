using Do_An_Lap_Trinh_Tren_Moi_Truong_Window.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    public partial class Form_Them_Tien_Nghi : Form {
        public Form_Them_Tien_Nghi() {
            InitializeComponent();
            this.Load += (s, e) => Giao_Dien.Ap_Dung(this);
        }

        private void Btt_Submit_Click(object sender, EventArgs e) {
            if (!Check_Null())
                return;
            using(var db = new Quan_Ly_Khach_SanContext()) {
                int max = db.Tien_Nghis
                    .Select(s => s.Ma_Tien_Nghi)
                    .ToList()
                    .Select(s => int.Parse(s.Replace("TN", "")))
                    .DefaultIfEmpty(0)
                    .Max();
                db.Tien_Nghis.Add(new Tien_Nghi {
                    Ma_Tien_Nghi = "TN" + (max + 1).ToString("D2"),
                    Ten_Tien_Nghi = Text_Box_Ten_Tien_Nghi.Text.Trim(),
                    Tinh_Trang_Lap_Dat = "Chưa lắp đặt",
                    Don_Gia_Den_Bu = double.Parse(Text_Box_Don_Gia_Den_Bu.Text.Trim())
                });
                db.SaveChanges();

            }
        }

        private bool Check_Null() {
            if (string.IsNullOrWhiteSpace(Text_Box_Ten_Tien_Nghi.Text.Trim())) {
                MessageBox.Show("Vui long nhap Ten Tien Nghi", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if(!double.TryParse(Text_Box_Don_Gia_Den_Bu.Text.Trim(), out double xa)) { 
                MessageBox.Show("Vui long nhap Don Gia Den Bu hop le!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
