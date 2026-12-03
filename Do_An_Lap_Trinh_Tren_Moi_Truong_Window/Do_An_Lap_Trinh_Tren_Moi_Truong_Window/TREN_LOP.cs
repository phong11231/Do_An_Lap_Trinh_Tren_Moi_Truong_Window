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

        private void button1_Click(object sender, EventArgs e)
        {
            double so = double.Parse(textBox1.Text);   
            double ketqua = so * so;                   
            label1.Text = ketqua.ToString();           
        }
    }
}
