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
    public partial class TREN_LOP : Form
    {
        public TREN_LOP()
        {
            InitializeComponent();
        }

   

        private void TREN_LOP_Load(object sender, EventArgs e)
        {
            combo_box_chuyen_nghanh.Text = "QTKD";
            using (var db = new Quan_Ly_Khach_SanContext())
            {
                var list = db.Khach_Hangs.ToList();
                date_tren_lop.DataSource = list;
            }
        }
    }
}
