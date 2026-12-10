namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Quan_Ly_Phieu_Lap_Dat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            Title = new Label();
            Data_Grid_View = new DataGridView();
            Ma_Phong = new Label();
            Ma_Nhan_Vien = new Label();
            Ma_Phieu_Lap_Dat = new Label();
            Ngay_Lap_Dat = new Label();
            this.Date_Time_Lap_Dat = new DateTimePicker();
            this.Text_Box_Ma_Phieu = new TextBox();
            this.Text_Box_Ma_Nhan_Vien = new TextBox();
            Text_Box_Ma_Phong = new TextBox();
            Btt_Sear_Ma_Phong = new Button();
            Btt_Search_Ma_Nhan_Vien = new Button();
            Btt_Search_Ma_Phieu = new Button();
            Btt_Search_Date_Time = new Button();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(514, 19);
            Title.Name = "Title";
            Title.Size = new Size(157, 20);
            Title.TabIndex = 0;
            Title.Text = "Quản Lý Phiếu Lắp Đặt";
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(12, 61);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.Size = new Size(1327, 264);
            Data_Grid_View.TabIndex = 1;
            // 
            // Ma_Phong
            // 
            Ma_Phong.AutoSize = true;
            Ma_Phong.Location = new Point(70, 421);
            Ma_Phong.Name = "Ma_Phong";
            Ma_Phong.Size = new Size(79, 20);
            Ma_Phong.TabIndex = 2;
            Ma_Phong.Text = "Mã Phòng:";
            // 
            // Ma_Nhan_Vien
            // 
            Ma_Nhan_Vien.AutoSize = true;
            Ma_Nhan_Vien.Location = new Point(70, 470);
            Ma_Nhan_Vien.Name = "Ma_Nhan_Vien";
            Ma_Nhan_Vien.Size = new Size(105, 20);
            Ma_Nhan_Vien.TabIndex = 3;
            Ma_Nhan_Vien.Text = "Mã Nhân Viên:";
            // 
            // Ma_Phieu_Lap_Dat
            // 
            Ma_Phieu_Lap_Dat.AutoSize = true;
            Ma_Phieu_Lap_Dat.Location = new Point(70, 513);
            Ma_Phieu_Lap_Dat.Name = "Ma_Phieu_Lap_Dat";
            Ma_Phieu_Lap_Dat.Size = new Size(129, 20);
            Ma_Phieu_Lap_Dat.TabIndex = 4;
            Ma_Phieu_Lap_Dat.Text = "Mã Phiếu Lắp Đặt:";
            // 
            // Ngay_Lap_Dat
            // 
            Ngay_Lap_Dat.AutoSize = true;
            Ngay_Lap_Dat.Location = new Point(70, 563);
            Ngay_Lap_Dat.Name = "Ngay_Lap_Dat";
            Ngay_Lap_Dat.Size = new Size(103, 20);
            Ngay_Lap_Dat.TabIndex = 5;
            Ngay_Lap_Dat.Text = "Ngày Lắp Đặt:";
            // 
            // Date_Time_Lap_Dat
            // 
            this.Date_Time_Lap_Dat.Location = new Point(208, 556);
            this.Date_Time_Lap_Dat.Name = "Date_Time_Lap_Dat";
            this.Date_Time_Lap_Dat.Size = new Size(250, 27);
            this.Date_Time_Lap_Dat.TabIndex = 6;
            // 
            // Text_Box_Ma_Phieu
            // 
            this.Text_Box_Ma_Phieu.Location = new Point(208, 510);
            this.Text_Box_Ma_Phieu.Name = "Text_Box_Ma_Phieu";
            this.Text_Box_Ma_Phieu.Size = new Size(125, 27);
            this.Text_Box_Ma_Phieu.TabIndex = 7;
            // 
            // Text_Box_Ma_Nhan_Vien
            // 
            this.Text_Box_Ma_Nhan_Vien.Location = new Point(208, 463);
            this.Text_Box_Ma_Nhan_Vien.Name = "Text_Box_Ma_Nhan_Vien";
            this.Text_Box_Ma_Nhan_Vien.Size = new Size(125, 27);
            this.Text_Box_Ma_Nhan_Vien.TabIndex = 8;
            // 
            // Text_Box_Ma_Phong
            // 
            Text_Box_Ma_Phong.Location = new Point(208, 418);
            Text_Box_Ma_Phong.Name = "Text_Box_Ma_Phong";
            Text_Box_Ma_Phong.Size = new Size(125, 27);
            Text_Box_Ma_Phong.TabIndex = 9;
            // 
            // Btt_Sear_Ma_Phong
            // 
            Btt_Sear_Ma_Phong.Location = new Point(428, 420);
            Btt_Sear_Ma_Phong.Name = "Btt_Sear_Ma_Phong";
            Btt_Sear_Ma_Phong.Size = new Size(94, 29);
            Btt_Sear_Ma_Phong.TabIndex = 10;
            Btt_Sear_Ma_Phong.Text = "Search";
            Btt_Sear_Ma_Phong.UseVisualStyleBackColor = true;
            Btt_Sear_Ma_Phong.Click += Btt_Sear_Ma_Phong_Click;
            // 
            // Btt_Search_Ma_Nhan_Vien
            // 
            Btt_Search_Ma_Nhan_Vien.Location = new Point(428, 461);
            Btt_Search_Ma_Nhan_Vien.Name = "Btt_Search_Ma_Nhan_Vien";
            Btt_Search_Ma_Nhan_Vien.Size = new Size(94, 29);
            Btt_Search_Ma_Nhan_Vien.TabIndex = 11;
            Btt_Search_Ma_Nhan_Vien.Text = "Search";
            Btt_Search_Ma_Nhan_Vien.UseVisualStyleBackColor = true;
            // 
            // Btt_Search_Ma_Phieu
            // 
            Btt_Search_Ma_Phieu.Location = new Point(428, 508);
            Btt_Search_Ma_Phieu.Name = "Btt_Search_Ma_Phieu";
            Btt_Search_Ma_Phieu.Size = new Size(94, 29);
            Btt_Search_Ma_Phieu.TabIndex = 12;
            Btt_Search_Ma_Phieu.Text = "Search";
            Btt_Search_Ma_Phieu.UseVisualStyleBackColor = true;
            // 
            // Btt_Search_Date_Time
            // 
            Btt_Search_Date_Time.Location = new Point(493, 556);
            Btt_Search_Date_Time.Name = "Btt_Search_Date_Time";
            Btt_Search_Date_Time.Size = new Size(94, 29);
            Btt_Search_Date_Time.TabIndex = 13;
            Btt_Search_Date_Time.Text = "Search";
            Btt_Search_Date_Time.UseVisualStyleBackColor = true;
            // 
            // Form_Quan_Ly_Phieu_Lap_Dat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1367, 683);
            Controls.Add(Btt_Search_Date_Time);
            Controls.Add(Btt_Search_Ma_Phieu);
            Controls.Add(Btt_Search_Ma_Nhan_Vien);
            Controls.Add(Btt_Sear_Ma_Phong);
            Controls.Add(Text_Box_Ma_Phong);
            Controls.Add(this.Text_Box_Ma_Nhan_Vien);
            Controls.Add(this.Text_Box_Ma_Phieu);
            Controls.Add(this.Date_Time_Lap_Dat);
            Controls.Add(Ngay_Lap_Dat);
            Controls.Add(Ma_Phieu_Lap_Dat);
            Controls.Add(Ma_Nhan_Vien);
            Controls.Add(Ma_Phong);
            Controls.Add(Data_Grid_View);
            Controls.Add(Title);
            Name = "Form_Quan_Ly_Phieu_Lap_Dat";
            Text = "Form_Quan_Ly_Phieu_Lap_Dat";
            Load += Form_Quan_Ly_Phieu_Lap_Dat_Load;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private DataGridView Data_Grid_View;
        private Label Ma_Phong;
        private Label Ma_Nhan_Vien;
        private Label Ma_Phieu_Lap_Dat;
        private Label Ngay_Lap_Dat;
        private DateTimePicker Date_Time_Lap_Dat;
        private TextBox Text_Box_Ma_Phieu;
        private TextBox Text_Box_Ma_Nhan_Vien;
        private TextBox Text_Box_Ma_Phong;
        private Button Btt_Sear_Ma_Phong;
        private Button Btt_Search_Ma_Nhan_Vien;
        private Button Btt_Search_Ma_Phieu;
        private Button Btt_Search_Date_Time;
    }
}