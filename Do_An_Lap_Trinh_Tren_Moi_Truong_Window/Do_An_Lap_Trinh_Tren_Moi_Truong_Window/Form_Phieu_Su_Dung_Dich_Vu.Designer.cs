namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Phieu_Su_Dung_Dich_Vu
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
            Tỉtle_Tao_Phieu_Su_Du_Dich_Vu = new Label();
            Nhap_CCCD_MKH_MPTP_MP = new Label();
            Text_Box_Thong_Tin = new TextBox();
            Chon_Dich_Vu = new Label();
            Combo_Box_Chon_Dich_Vu = new ComboBox();
            Ngay_Su_Dung = new Label();
            date_time_ngay_su_dung = new DateTimePicker();
            Don_Gia_Rieng = new Label();
            Text_Box_Don_Gia_Rieng = new TextBox();
            Btt_Them_Dich_Vu = new Button();
            Btt_Submit = new Button();
            Text_Box_So_Dich_Vu_Da_Chon = new TextBox();
            Cac_Dich_Vu_Da_Chon = new Label();
            So_Luong = new Label();
            Text_Box_So_Luong = new TextBox();
            SuspendLayout();
            // 
            // Tỉtle_Tao_Phieu_Su_Du_Dich_Vu
            // 
            Tỉtle_Tao_Phieu_Su_Du_Dich_Vu.AutoSize = true;
            Tỉtle_Tao_Phieu_Su_Du_Dich_Vu.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Tỉtle_Tao_Phieu_Su_Du_Dich_Vu.Location = new Point(270, 9);
            Tỉtle_Tao_Phieu_Su_Du_Dich_Vu.Name = "Tỉtle_Tao_Phieu_Su_Du_Dich_Vu";
            Tỉtle_Tao_Phieu_Su_Du_Dich_Vu.Size = new Size(557, 53);
            Tỉtle_Tao_Phieu_Su_Du_Dich_Vu.TabIndex = 0;
            Tỉtle_Tao_Phieu_Su_Du_Dich_Vu.Text = "Tạo phiếu sử dụng dịch vụ";
            // 
            // Nhap_CCCD_MKH_MPTP_MP
            // 
            Nhap_CCCD_MKH_MPTP_MP.AutoSize = true;
            Nhap_CCCD_MKH_MPTP_MP.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Nhap_CCCD_MKH_MPTP_MP.Location = new Point(12, 92);
            Nhap_CCCD_MKH_MPTP_MP.Name = "Nhap_CCCD_MKH_MPTP_MP";
            Nhap_CCCD_MKH_MPTP_MP.Size = new Size(516, 32);
            Nhap_CCCD_MKH_MPTP_MP.TabIndex = 2;
            Nhap_CCCD_MKH_MPTP_MP.Text = "Mã PHIẾU TẠO PHÒNG - MÃ PHÒNG:";
            // 
            // Text_Box_Thong_Tin
            // 
            Text_Box_Thong_Tin.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Text_Box_Thong_Tin.Location = new Point(12, 137);
            Text_Box_Thong_Tin.Name = "Text_Box_Thong_Tin";
            Text_Box_Thong_Tin.Size = new Size(483, 39);
            Text_Box_Thong_Tin.TabIndex = 3;
            // 
            // Chon_Dich_Vu
            // 
            Chon_Dich_Vu.AutoSize = true;
            Chon_Dich_Vu.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Chon_Dich_Vu.Location = new Point(12, 224);
            Chon_Dich_Vu.Name = "Chon_Dich_Vu";
            Chon_Dich_Vu.Size = new Size(194, 32);
            Chon_Dich_Vu.TabIndex = 4;
            Chon_Dich_Vu.Text = "Chọn Dịch Vụ:";
            // 
            // Combo_Box_Chon_Dich_Vu
            // 
            Combo_Box_Chon_Dich_Vu.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Combo_Box_Chon_Dich_Vu.FormattingEnabled = true;
            Combo_Box_Chon_Dich_Vu.Location = new Point(210, 221);
            Combo_Box_Chon_Dich_Vu.Name = "Combo_Box_Chon_Dich_Vu";
            Combo_Box_Chon_Dich_Vu.Size = new Size(285, 39);
            Combo_Box_Chon_Dich_Vu.TabIndex = 5;
            Combo_Box_Chon_Dich_Vu.SelectedIndexChanged += Combo_Box_Chon_Dich_Vu_SelectedIndexChanged;
            // 
            // Ngay_Su_Dung
            // 
            Ngay_Su_Dung.AutoSize = true;
            Ngay_Su_Dung.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Ngay_Su_Dung.Location = new Point(12, 363);
            Ngay_Su_Dung.Name = "Ngay_Su_Dung";
            Ngay_Su_Dung.Size = new Size(198, 32);
            Ngay_Su_Dung.TabIndex = 6;
            Ngay_Su_Dung.Text = "Ngày Sử Dụng:";
            // 
            // date_time_ngay_su_dung
            // 
            date_time_ngay_su_dung.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            date_time_ngay_su_dung.Location = new Point(210, 365);
            date_time_ngay_su_dung.Name = "date_time_ngay_su_dung";
            date_time_ngay_su_dung.Size = new Size(299, 30);
            date_time_ngay_su_dung.TabIndex = 8;
            // 
            // Don_Gia_Rieng
            // 
            Don_Gia_Rieng.AutoSize = true;
            Don_Gia_Rieng.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Don_Gia_Rieng.Location = new Point(533, 224);
            Don_Gia_Rieng.Name = "Don_Gia_Rieng";
            Don_Gia_Rieng.Size = new Size(203, 32);
            Don_Gia_Rieng.TabIndex = 10;
            Don_Gia_Rieng.Text = "Đơn Giá Riêng:";
            // 
            // Text_Box_Don_Gia_Rieng
            // 
            Text_Box_Don_Gia_Rieng.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Text_Box_Don_Gia_Rieng.Location = new Point(729, 226);
            Text_Box_Don_Gia_Rieng.Name = "Text_Box_Don_Gia_Rieng";
            Text_Box_Don_Gia_Rieng.ReadOnly = true;
            Text_Box_Don_Gia_Rieng.Size = new Size(332, 30);
            Text_Box_Don_Gia_Rieng.TabIndex = 11;
            // 
            // Btt_Them_Dich_Vu
            // 
            Btt_Them_Dich_Vu.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btt_Them_Dich_Vu.Location = new Point(12, 717);
            Btt_Them_Dich_Vu.Name = "Btt_Them_Dich_Vu";
            Btt_Them_Dich_Vu.Size = new Size(331, 68);
            Btt_Them_Dich_Vu.TabIndex = 12;
            Btt_Them_Dich_Vu.Text = "Thêm dịch vụ";
            Btt_Them_Dich_Vu.UseVisualStyleBackColor = true;
            Btt_Them_Dich_Vu.Click += Btt_Them_Dich_Vu_Click;
            // 
            // Btt_Submit
            // 
            Btt_Submit.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btt_Submit.Location = new Point(729, 717);
            Btt_Submit.Name = "Btt_Submit";
            Btt_Submit.Size = new Size(331, 68);
            Btt_Submit.TabIndex = 13;
            Btt_Submit.Text = "Submit";
            Btt_Submit.UseVisualStyleBackColor = true;
            Btt_Submit.Click += Btt_Submit_Click;
            // 
            // Text_Box_So_Dich_Vu_Da_Chon
            // 
            Text_Box_So_Dich_Vu_Da_Chon.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Text_Box_So_Dich_Vu_Da_Chon.Location = new Point(31, 467);
            Text_Box_So_Dich_Vu_Da_Chon.Multiline = true;
            Text_Box_So_Dich_Vu_Da_Chon.Name = "Text_Box_So_Dich_Vu_Da_Chon";
            Text_Box_So_Dich_Vu_Da_Chon.Size = new Size(1012, 215);
            Text_Box_So_Dich_Vu_Da_Chon.TabIndex = 14;
            // 
            // Cac_Dich_Vu_Da_Chon
            // 
            Cac_Dich_Vu_Da_Chon.AutoSize = true;
            Cac_Dich_Vu_Da_Chon.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Cac_Dich_Vu_Da_Chon.Location = new Point(31, 432);
            Cac_Dich_Vu_Da_Chon.Name = "Cac_Dich_Vu_Da_Chon";
            Cac_Dich_Vu_Da_Chon.Size = new Size(258, 32);
            Cac_Dich_Vu_Da_Chon.TabIndex = 15;
            Cac_Dich_Vu_Da_Chon.Text = "Các dịch vụ đã chọn";
            // 
            // So_Luong
            // 
            So_Luong.AutoSize = true;
            So_Luong.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            So_Luong.Location = new Point(16, 296);
            So_Luong.Name = "So_Luong";
            So_Luong.Size = new Size(133, 32);
            So_Luong.TabIndex = 16;
            So_Luong.Text = "Số Lượng";
            // 
            // Text_Box_So_Luong
            // 
            Text_Box_So_Luong.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Text_Box_So_Luong.Location = new Point(210, 289);
            Text_Box_So_Luong.Name = "Text_Box_So_Luong";
            Text_Box_So_Luong.Size = new Size(79, 39);
            Text_Box_So_Luong.TabIndex = 17;
            // 
            // Form_Phieu_Su_Dung_Dich_Vu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1073, 797);
            Controls.Add(Text_Box_So_Luong);
            Controls.Add(So_Luong);
            Controls.Add(Cac_Dich_Vu_Da_Chon);
            Controls.Add(Text_Box_So_Dich_Vu_Da_Chon);
            Controls.Add(Btt_Submit);
            Controls.Add(Btt_Them_Dich_Vu);
            Controls.Add(Text_Box_Don_Gia_Rieng);
            Controls.Add(Don_Gia_Rieng);
            Controls.Add(date_time_ngay_su_dung);
            Controls.Add(Ngay_Su_Dung);
            Controls.Add(Combo_Box_Chon_Dich_Vu);
            Controls.Add(Chon_Dich_Vu);
            Controls.Add(Text_Box_Thong_Tin);
            Controls.Add(Nhap_CCCD_MKH_MPTP_MP);
            Controls.Add(Tỉtle_Tao_Phieu_Su_Du_Dich_Vu);
            Name = "Form_Phieu_Su_Dung_Dich_Vu";
            Text = "Form_Phieu_Su_Dung_Dich_Vu";
            Load += Form_Phieu_Su_Dung_Dich_Vu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Tỉtle_Tao_Phieu_Su_Du_Dich_Vu;
        private Label Nhap_CCCD_MKH_MPTP_MP;
        private TextBox Text_Box_Thong_Tin;
        private Label Chon_Dich_Vu;
        private ComboBox Combo_Box_Chon_Dich_Vu;
        private Label Ngay_Su_Dung;
        private DateTimePicker date_time_ngay_su_dung;
        private Label Don_Gia_Rieng;
        private TextBox Text_Box_Don_Gia_Rieng;
        private Button Btt_Them_Dich_Vu;
        private Button Btt_Submit;
        private TextBox Text_Box_So_Dich_Vu_Da_Chon;
        private Label Cac_Dich_Vu_Da_Chon;
        private Label So_Luong;
        private TextBox Text_Box_So_Luong;
    }
}