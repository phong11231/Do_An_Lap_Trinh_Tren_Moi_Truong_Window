namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    partial class Form_Tao_Phong {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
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
            Text_Box_So_Nguoi_Toi_Da = new TextBox();
            Text_Box_Don_Gia_Theo_Ngay = new TextBox();
            Ma_Khu_Vuc = new Label();
            Don_Gia_Theo_Ngay = new Label();
            So_Nguoi_Toi_Da = new Label();
            Title = new Label();
            Combo_Box_Ma_Khu_Vuc = new ComboBox();
            Btt_Tao = new Button();
            SuspendLayout();
            // 
            // Text_Box_So_Nguoi_Toi_Da
            // 
            Text_Box_So_Nguoi_Toi_Da.Location = new Point(523, 170);
            Text_Box_So_Nguoi_Toi_Da.Name = "Text_Box_So_Nguoi_Toi_Da";
            Text_Box_So_Nguoi_Toi_Da.Size = new Size(125, 27);
            Text_Box_So_Nguoi_Toi_Da.TabIndex = 20;
            // 
            // Text_Box_Don_Gia_Theo_Ngay
            // 
            Text_Box_Don_Gia_Theo_Ngay.Location = new Point(243, 174);
            Text_Box_Don_Gia_Theo_Ngay.Name = "Text_Box_Don_Gia_Theo_Ngay";
            Text_Box_Don_Gia_Theo_Ngay.Size = new Size(125, 27);
            Text_Box_Don_Gia_Theo_Ngay.TabIndex = 19;
            // 
            // Ma_Khu_Vuc
            // 
            Ma_Khu_Vuc.AutoSize = true;
            Ma_Khu_Vuc.Location = new Point(149, 128);
            Ma_Khu_Vuc.Name = "Ma_Khu_Vuc";
            Ma_Khu_Vuc.Size = new Size(88, 20);
            Ma_Khu_Vuc.TabIndex = 16;
            Ma_Khu_Vuc.Text = "Mã Khu Vực";
            // 
            // Don_Gia_Theo_Ngay
            // 
            Don_Gia_Theo_Ngay.AutoSize = true;
            Don_Gia_Theo_Ngay.Location = new Point(94, 181);
            Don_Gia_Theo_Ngay.Name = "Don_Gia_Theo_Ngay";
            Don_Gia_Theo_Ngay.Size = new Size(143, 20);
            Don_Gia_Theo_Ngay.TabIndex = 15;
            Don_Gia_Theo_Ngay.Text = "Đơn Giá Theo Ngày ";
            // 
            // So_Nguoi_Toi_Da
            // 
            So_Nguoi_Toi_Da.AutoSize = true;
            So_Nguoi_Toi_Da.Location = new Point(397, 177);
            So_Nguoi_Toi_Da.Name = "So_Nguoi_Toi_Da";
            So_Nguoi_Toi_Da.Size = new Size(120, 20);
            So_Nguoi_Toi_Da.TabIndex = 13;
            So_Nguoi_Toi_Da.Text = "Số Người Tối Đa";
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(388, 17);
            Title.Name = "Title";
            Title.Size = new Size(110, 20);
            Title.TabIndex = 22;
            Title.Text = "Tạo Phòng Mới";
            // 
            // Combo_Box_Ma_Khu_Vuc
            // 
            Combo_Box_Ma_Khu_Vuc.FormattingEnabled = true;
            Combo_Box_Ma_Khu_Vuc.Location = new Point(243, 120);
            Combo_Box_Ma_Khu_Vuc.Name = "Combo_Box_Ma_Khu_Vuc";
            Combo_Box_Ma_Khu_Vuc.Size = new Size(151, 28);
            Combo_Box_Ma_Khu_Vuc.TabIndex = 23;
            // 
            // Btt_Tao
            // 
            Btt_Tao.Location = new Point(329, 328);
            Btt_Tao.Name = "Btt_Tao";
            Btt_Tao.Size = new Size(94, 29);
            Btt_Tao.TabIndex = 24;
            Btt_Tao.Text = "Tạo phòng mới";
            Btt_Tao.UseVisualStyleBackColor = true;
            Btt_Tao.Click += Btt_Tao_Click;
            // 
            // Tao_Phong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Btt_Tao);
            Controls.Add(Combo_Box_Ma_Khu_Vuc);
            Controls.Add(Title);
            Controls.Add(Text_Box_So_Nguoi_Toi_Da);
            Controls.Add(Text_Box_Don_Gia_Theo_Ngay);
            Controls.Add(Ma_Khu_Vuc);
            Controls.Add(Don_Gia_Theo_Ngay);
            Controls.Add(So_Nguoi_Toi_Da);
            Name = "Tao_Phong";
            Text = "Tao_Phong";
            Load += Tao_Phong_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Text_Box_So_Nguoi_Toi_Da;
        private TextBox Text_Box_Don_Gia_Theo_Ngay;
        private Label Ma_Khu_Vuc;
        private Label Don_Gia_Theo_Ngay;
        private Label So_Nguoi_Toi_Da;
        private Label Title;
        private ComboBox Combo_Box_Ma_Khu_Vuc;
        private Button Btt_Tao;
    }
}