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
            Ma_Tien_Nghi = new Label();
            Tien_Nghi = new Label();
            Ma_Phong = new Label();
            Loai_Phong = new Label();
            Combo_Box_Loai_Phong = new ComboBox();
            Date_Time_Ngay_Lap_Dat = new DateTimePicker();
            Ngay_Lap_Dat = new Label();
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
            // 
            // Ma_Tien_Nghi
            // 
            Ma_Tien_Nghi.AutoSize = true;
            Ma_Tien_Nghi.Location = new Point(81, 102);
            Ma_Tien_Nghi.Name = "Ma_Tien_Nghi";
            Ma_Tien_Nghi.Size = new Size(98, 20);
            Ma_Tien_Nghi.TabIndex = 3;
            Ma_Tien_Nghi.Text = "Mã Tiện Nghi";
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
            // Form_Phieu_Lap_Dat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1132, 626);
            Controls.Add(Ngay_Lap_Dat);
            Controls.Add(Date_Time_Ngay_Lap_Dat);
            Controls.Add(Combo_Box_Loai_Phong);
            Controls.Add(Loai_Phong);
            Controls.Add(Ma_Phong);
            Controls.Add(Tien_Nghi);
            Controls.Add(Ma_Tien_Nghi);
            Controls.Add(Combo_Box_Ma_Phong);
            Controls.Add(Combo_Box_Tien_Nghi);
            Controls.Add(Title);
            Name = "Form_Phieu_Lap_Dat";
            Text = "Form_Phieu_Lap_Dat";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private ComboBox Combo_Box_Tien_Nghi;
        private ComboBox Combo_Box_Ma_Phong;
        private Label Ma_Tien_Nghi;
        private Label Tien_Nghi;
        private Label Ma_Phong;
        private Label Loai_Phong;
        private ComboBox Combo_Box_Loai_Phong;
        private DateTimePicker Date_Time_Ngay_Lap_Dat;
        private Label Ngay_Lap_Dat;
    }
}