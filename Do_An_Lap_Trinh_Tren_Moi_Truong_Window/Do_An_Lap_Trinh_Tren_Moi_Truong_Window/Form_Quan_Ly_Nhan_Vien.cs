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
    public partial class Form_Quan_Ly_Nhan_Vien : Form {
        public Form_Quan_Ly_Nhan_Vien() {
            InitializeComponent();
        }



        private void Form_Quan_Ly_Nhan_Vien_Load(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                var combo_chuc_vu = db.Nhan_Viens.Select(s => s.Chuc_Vu).Distinct().ToList();
                combo_chuc_vu.Insert(0, "Tat ca");
                var combo_trang_thai = db.Nhan_Viens.Select(s => s.Trang_Thai).Distinct().ToList();
                combo_trang_thai.Insert(0, "Tat ca");
                Combo_Box_Chuc_Vu.DataSource = combo_chuc_vu;
                Combo_Box_Trang_Thai.DataSource = combo_trang_thai;
                Hien_View(db);
            }
        }

        private void Hien_View(Quan_Ly_Khach_SanContext db) {
            IQueryable<Nhan_Vien> q = db.Nhan_Viens;
            if (!string.IsNullOrWhiteSpace(Text_Box_Ma_Nhan_Vien.Text.Trim())) {
                q = q.Where(s => s.Ma_Nhan_Vien == Text_Box_Ma_Nhan_Vien.Text.Trim());
            }
            if (!string.IsNullOrWhiteSpace(Text_Box_Ten_Nhan_Vien.Text.Trim())) {
                q = q.Where(s => s.Ten_Nhan_Vien
                .Contains(Text_Box_Ten_Nhan_Vien.Text.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(Text_Box_CCCD.Text.Trim())) {
                q = q.Where(s => s.CCCD == Text_Box_CCCD.Text.Trim());
            }
            if (!string.IsNullOrWhiteSpace(Text_Box_So_Dien_Thoai.Text.Trim())) {
                q = q.Where(s => s.So_Dien_Thoai_Nhan_Vien == Text_Box_So_Dien_Thoai.Text.Trim());
            }
            if (Radio_Nu.Checked || Radio_Nam.Checked) {
                string gt = Radio_Nam.Checked ? "Nam" : "Nữ";
                q = q.Where(s => s.Gioi_Tinh_Nhan_Vien == gt);
            }
            if (Combo_Box_Chuc_Vu.SelectedIndex > 0) {
                q = q.Where(s => s.Chuc_Vu == Combo_Box_Chuc_Vu.SelectedItem.ToString());
            }
            if(Combo_Box_Trang_Thai.SelectedIndex > 0) {
                q = q.Where(s => s.Trang_Thai == Combo_Box_Trang_Thai.SelectedItem.ToString());
            }
            //===========
            var list = q.Select(s => new {
                Ma_Nhan_Vien = s.Ma_Nhan_Vien,
                Ten_Nhan_Vien = s.Ten_Nhan_Vien,
                CCCD = s.CCCD,
                So_Dien_Thoai_Nhan_Vien = s.So_Dien_Thoai_Nhan_Vien,
                Gioi_Tinh_Nhan_Vien = s.Gioi_Tinh_Nhan_Vien,
                Chuc_Vu = s.Chuc_Vu,
                Trang_Thai = s.Trang_Thai,
                Tai_Khoan = "********",
                Mat_Khau = "*********"
            }).ToList();
            Data_Grid_View.DataSource = list;


        }

        private void Btt_Search_Click(object sender, EventArgs e) {
            using (var db = new Quan_Ly_Khach_SanContext()) {
                Hien_View(db);
            }
        }

        private void Data_Grid_ViewCellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex < 0) 
                return;
            string ten_nhan_vien = Data_Grid_View.CurrentRow.Cells["Ten_Nhan_Vien"].Value.ToString();
            string cccd = Data_Grid_View.CurrentRow.Cells["CCCD"].Value.ToString();
            string sdt = Data_Grid_View.CurrentRow.Cells["So_Dien_Thoai_Nhan_Vien"].Value.ToString();
            string gioi_tinh = Data_Grid_View.CurrentRow.Cells["Gioi_Tinh_Nhan_Vien"].Value.ToString();
            string chuc_vu = Data_Grid_View.CurrentRow.Cells["Chuc_Vu"].Value.ToString();
            string trang_thai = Data_Grid_View.CurrentRow.Cells["Trang_Thai"].Value.ToString();
            //============
            Text_Box_Ten_Nhan_Vien.Text = ten_nhan_vien;
            Text_Box_CCCD.Text = cccd;
            Text_Box_So_Dien_Thoai.Text = sdt;
            Combo_Box_Chuc_Vu.SelectedItem = chuc_vu;
            Combo_Box_Trang_Thai.SelectedItem = trang_thai;
            if (gioi_tinh == "Nam")
                Radio_Nam.Checked = true;
            else
                Radio_Nu.Checked = true;
        }

        private void Btt_Doi_Thong_Tin_Click(object sender, EventArgs e) {
            if(Data_Grid_View.CurrentRow == null) {
                MessageBox.Show("Vui long chon 1 nhan vien", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using(var db = new Quan_Ly_Khach_SanContext()) {
                var nv = db.Nhan_Viens.FirstOrDefault(s => s.CCCD == Data_Grid_View.CurrentRow.Cells["CCCD"].Value.ToString());
                if (nv == null) {
                    MessageBox.Show("Khong co nhan vien nay", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                nv.Ten_Nhan_Vien = Text_Box_Ten_Nhan_Vien.Text.Trim();
                nv.CCCD = Text_Box_CCCD.Text.Trim();
                nv.So_Dien_Thoai_Nhan_Vien = Text_Box_So_Dien_Thoai.Text.Trim();
                nv.Gioi_Tinh_Nhan_Vien = Radio_Nam.Checked ? "Nam" : "Nữ";
                if (Combo_Box_Chuc_Vu.SelectedIndex > 0)
                    nv.Chuc_Vu = Combo_Box_Chuc_Vu.SelectedItem.ToString();
                if (Combo_Box_Trang_Thai.SelectedIndex > 0)
                    nv.Trang_Thai = Combo_Box_Trang_Thai.SelectedItem.ToString();
                if (!string.IsNullOrWhiteSpace(Text_Box_Mat_Khau.Text.Trim())) {
                    nv.Mat_Khau = Text_Box_Mat_Khau.Text.Trim();
                }
                db.SaveChanges();
                Hien_View(db);


            }
        }

        
    }
}
