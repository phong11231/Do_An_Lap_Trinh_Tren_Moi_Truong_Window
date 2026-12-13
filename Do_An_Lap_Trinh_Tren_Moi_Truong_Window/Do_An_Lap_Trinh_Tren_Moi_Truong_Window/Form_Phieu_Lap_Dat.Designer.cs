namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Phieu_Lap_Dat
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
            Combo_Box_Tien_Nghi = new ComboBox();
            Combo_Box_Ma_Phong = new ComboBox();
            Tien_Nghi = new Label();
            Ma_Phong = new Label();
            Loai_Phong = new Label();
            Combo_Box_Loai_Phong = new ComboBox();
            Date_Time_Ngay_Lap_Dat = new DateTimePicker();
            Ngay_Lap_Dat = new Label();
            Btt_Submit = new Button();
            Btt_Them_Tien_Nghi = new Button();
            So_Luong = new Label();
            Text_Box_So_Luong = new TextBox();
            Text_Box_Tien_Nghi_Da_Chon = new TextBox();
            Xoa_Tien_Nghi_Da_Chon = new Button();
            Hanh_Dong_T = new Label();
            Radio_Lap = new RadioButton();
            Radio_Go = new RadioButton();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(474, 34);
            Title.Name = "Title";
            Title.Size = new Size(130, 20);
            Title.TabIndex = 0;
            Title.Text = "Tạo Phiếu Lắp Đặt";
            // 
            // Combo_Box_Tien_Nghi
            // 
            Combo_Box_Tien_Nghi.FormattingEnabled = true;
            Combo_Box_Tien_Nghi.Location = new Point(254, 154);
            Combo_Box_Tien_Nghi.Name = "Combo_Box_Tien_Nghi";
            Combo_Box_Tien_Nghi.Size = new Size(151, 28);
            Combo_Box_Tien_Nghi.TabIndex = 1;
            // 
            // Combo_Box_Ma_Phong
            // 
            Combo_Box_Ma_Phong.FormattingEnabled = true;
            Combo_Box_Ma_Phong.Location = new Point(254, 236);
            Combo_Box_Ma_Phong.Name = "Combo_Box_Ma_Phong";
            Combo_Box_Ma_Phong.Size = new Size(151, 28);
            Combo_Box_Ma_Phong.TabIndex = 2;
            Combo_Box_Ma_Phong.SelectedIndexChanged += Combo_Box_Ma_Phong_SelectedIndexChanged;
            // 
            // Tien_Nghi
            // 
            Tien_Nghi.AutoSize = true;
            Tien_Nghi.Location = new Point(81, 154);
            Tien_Nghi.Name = "Tien_Nghi";
            Tien_Nghi.Size = new Size(73, 20);
            Tien_Nghi.TabIndex = 4;
            Tien_Nghi.Text = "Tiện nghi:";
            // 
            // Ma_Phong
            // 
            Ma_Phong.AutoSize = true;
            Ma_Phong.Location = new Point(81, 244);
            Ma_Phong.Name = "Ma_Phong";
            Ma_Phong.Size = new Size(79, 20);
            Ma_Phong.TabIndex = 5;
            Ma_Phong.Text = "Mã Phòng:";
            // 
            // Loai_Phong
            // 
            Loai_Phong.AutoSize = true;
            Loai_Phong.Location = new Point(81, 320);
            Loai_Phong.Name = "Loai_Phong";
            Loai_Phong.Size = new Size(86, 20);
            Loai_Phong.TabIndex = 6;
            Loai_Phong.Text = "Loại Phòng:";
            // 
            // Combo_Box_Loai_Phong
            // 
            Combo_Box_Loai_Phong.FormattingEnabled = true;
            Combo_Box_Loai_Phong.Location = new Point(254, 317);
            Combo_Box_Loai_Phong.Name = "Combo_Box_Loai_Phong";
            Combo_Box_Loai_Phong.Size = new Size(151, 28);
            Combo_Box_Loai_Phong.TabIndex = 7;
            Combo_Box_Loai_Phong.SelectedIndexChanged += Combo_Box_Loai_Phong_SelectedIndexChanged;
            // 
            // Date_Time_Ngay_Lap_Dat
            // 
            Date_Time_Ngay_Lap_Dat.Location = new Point(254, 422);
            Date_Time_Ngay_Lap_Dat.Name = "Date_Time_Ngay_Lap_Dat";
            Date_Time_Ngay_Lap_Dat.Size = new Size(250, 27);
            Date_Time_Ngay_Lap_Dat.TabIndex = 8;
            // 
            // Ngay_Lap_Dat
            // 
            Ngay_Lap_Dat.AutoSize = true;
            Ngay_Lap_Dat.Location = new Point(81, 429);
            Ngay_Lap_Dat.Name = "Ngay_Lap_Dat";
            Ngay_Lap_Dat.Size = new Size(100, 20);
            Ngay_Lap_Dat.TabIndex = 9;
            Ngay_Lap_Dat.Text = "Ngày Lắp Đặt";
            // 
            // Btt_Submit
            // 
            Btt_Submit.Location = new Point(773, 425);
            Btt_Submit.Name = "Btt_Submit";
            Btt_Submit.Size = new Size(94, 29);
            Btt_Submit.TabIndex = 10;
            Btt_Submit.Text = "Submit";
            Btt_Submit.UseVisualStyleBackColor = true;
            Btt_Submit.Click += Btt_Submit_Click;
            // 
            // Btt_Them_Tien_Nghi
            // 
            Btt_Them_Tien_Nghi.Location = new Point(773, 374);
            Btt_Them_Tien_Nghi.Name = "Btt_Them_Tien_Nghi";
            Btt_Them_Tien_Nghi.Size = new Size(94, 29);
            Btt_Them_Tien_Nghi.TabIndex = 11;
            Btt_Them_Tien_Nghi.Text = "Thêm Tiện Nghi";
            Btt_Them_Tien_Nghi.UseVisualStyleBackColor = true;
            Btt_Them_Tien_Nghi.Click += Btt_Them_Tien_Nghi_Click;
            // 
            // So_Luong
            // 
            So_Luong.AutoSize = true;
            So_Luong.Location = new Point(81, 203);
            So_Luong.Name = "So_Luong";
            So_Luong.Size = new Size(75, 20);
            So_Luong.TabIndex = 12;
            So_Luong.Text = "Số Lượng:";
            // 
            // Text_Box_So_Luong
            // 
            Text_Box_So_Luong.Location = new Point(254, 196);
            Text_Box_So_Luong.Name = "Text_Box_So_Luong";
            Text_Box_So_Luong.Size = new Size(151, 27);
            Text_Box_So_Luong.TabIndex = 13;
            // 
            // Text_Box_Tien_Nghi_Da_Chon
            // 
            Text_Box_Tien_Nghi_Da_Chon.Location = new Point(560, 115);
            Text_Box_Tien_Nghi_Da_Chon.Multiline = true;
            Text_Box_Tien_Nghi_Da_Chon.Name = "Text_Box_Tien_Nghi_Da_Chon";
            Text_Box_Tien_Nghi_Da_Chon.Size = new Size(518, 225);
            Text_Box_Tien_Nghi_Da_Chon.TabIndex = 14;
            // 
            // Xoa_Tien_Nghi_Da_Chon
            // 
            Xoa_Tien_Nghi_Da_Chon.Location = new Point(921, 386);
            Xoa_Tien_Nghi_Da_Chon.Name = "Xoa_Tien_Nghi_Da_Chon";
            Xoa_Tien_Nghi_Da_Chon.Size = new Size(94, 29);
            Xoa_Tien_Nghi_Da_Chon.TabIndex = 15;
            Xoa_Tien_Nghi_Da_Chon.Text = "Xóa tất cả tiện nghi đã chọn";
            Xoa_Tien_Nghi_Da_Chon.UseVisualStyleBackColor = true;
            Xoa_Tien_Nghi_Da_Chon.Click += Xoa_Tien_Nghi_Da_Chon_Click;
            // 
            // Hanh_Dong_T
            // 
            Hanh_Dong_T.AutoSize = true;
            Hanh_Dong_T.Location = new Point(81, 489);
            Hanh_Dong_T.Name = "Hanh_Dong_T";
            Hanh_Dong_T.Size = new Size(101, 20);
            Hanh_Dong_T.TabIndex = 16;
            Hanh_Dong_T.Text = "Hanh_Dong_T";
            // 
            // Radio_Lap
            // 
            Radio_Lap.AutoSize = true;
            Radio_Lap.Location = new Point(249, 485);
            Radio_Lap.Name = "Radio_Lap";
            Radio_Lap.Size = new Size(54, 24);
            Radio_Lap.TabIndex = 17;
            Radio_Lap.TabStop = true;
            Radio_Lap.Text = "Lắp";
            Radio_Lap.UseVisualStyleBackColor = true;
            // 
            // Radio_Go
            // 
            Radio_Go.AutoSize = true;
            Radio_Go.Location = new Point(397, 485);
            Radio_Go.Name = "Radio_Go";
            Radio_Go.Size = new Size(49, 24);
            Radio_Go.TabIndex = 18;
            Radio_Go.TabStop = true;
            Radio_Go.Text = "Gỡ";
            Radio_Go.UseVisualStyleBackColor = true;
            // 
            // Form_Phieu_Lap_Dat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1132, 626);
            Controls.Add(Radio_Go);
            Controls.Add(Radio_Lap);
            Controls.Add(Hanh_Dong_T);
            Controls.Add(Xoa_Tien_Nghi_Da_Chon);
            Controls.Add(Text_Box_Tien_Nghi_Da_Chon);
            Controls.Add(Text_Box_So_Luong);
            Controls.Add(So_Luong);
            Controls.Add(Btt_Them_Tien_Nghi);
            Controls.Add(Btt_Submit);
            Controls.Add(Ngay_Lap_Dat);
            Controls.Add(Date_Time_Ngay_Lap_Dat);
            Controls.Add(Combo_Box_Loai_Phong);
            Controls.Add(Loai_Phong);
            Controls.Add(Ma_Phong);
            Controls.Add(Tien_Nghi);
            Controls.Add(Combo_Box_Ma_Phong);
            Controls.Add(Combo_Box_Tien_Nghi);
            Controls.Add(Title);
            Name = "Form_Phieu_Lap_Dat";
            Text = "Form_Phieu_Lap_Dat";
            Load += Form_Phieu_Lap_Dat_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private ComboBox Combo_Box_Tien_Nghi;
        private ComboBox Combo_Box_Ma_Phong;
        private Label Tien_Nghi;
        private Label Ma_Phong;
        private Label Loai_Phong;
        private ComboBox Combo_Box_Loai_Phong;
        private DateTimePicker Date_Time_Ngay_Lap_Dat;
        private Label Ngay_Lap_Dat;
        private Button Btt_Submit;
        private Button Btt_Them_Tien_Nghi;
        private Label So_Luong;
        private TextBox Text_Box_So_Luong;
        private TextBox Text_Box_Tien_Nghi_Da_Chon;
        private Button Xoa_Tien_Nghi_Da_Chon;
        private Label Hanh_Dong_T;
        private RadioButton Radio_Lap;
        private RadioButton Radio_Go;
    }
}