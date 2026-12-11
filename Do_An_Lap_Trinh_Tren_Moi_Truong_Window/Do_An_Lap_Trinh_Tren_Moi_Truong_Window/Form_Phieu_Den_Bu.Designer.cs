namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Phieu_Den_Bu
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
            Ma_Phieu_Tao_Phong = new Label();
            Text_Box_Ma_Phieu_Tao_Phong = new TextBox();
            Text_Box_List_Tien_Nghi_Hong = new TextBox();
            Btt_Phieu_Tao_Phong = new Button();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(446, 26);
            Title.Name = "Title";
            Title.Size = new Size(126, 20);
            Title.TabIndex = 0;
            Title.Text = "Tạo Phiếu Đền Bù";
            // 
            // Ma_Phieu_Tao_Phong
            // 
            Ma_Phieu_Tao_Phong.AutoSize = true;
            Ma_Phieu_Tao_Phong.Location = new Point(89, 181);
            Ma_Phieu_Tao_Phong.Name = "Ma_Phieu_Tao_Phong";
            Ma_Phieu_Tao_Phong.Size = new Size(145, 20);
            Ma_Phieu_Tao_Phong.TabIndex = 2;
            Ma_Phieu_Tao_Phong.Text = "Mã Phiếu Tạo Phòng";
            // 
            // Text_Box_Ma_Phieu_Tao_Phong
            // 
            Text_Box_Ma_Phieu_Tao_Phong.Location = new Point(259, 174);
            Text_Box_Ma_Phieu_Tao_Phong.Name = "Text_Box_Ma_Phieu_Tao_Phong";
            Text_Box_Ma_Phieu_Tao_Phong.Size = new Size(125, 27);
            Text_Box_Ma_Phieu_Tao_Phong.TabIndex = 4;
            // 
            // Text_Box_List_Tien_Nghi_Hong
            // 
            Text_Box_List_Tien_Nghi_Hong.Location = new Point(185, 273);
            Text_Box_List_Tien_Nghi_Hong.Multiline = true;
            Text_Box_List_Tien_Nghi_Hong.Name = "Text_Box_List_Tien_Nghi_Hong";
            Text_Box_List_Tien_Nghi_Hong.Size = new Size(266, 177);
            Text_Box_List_Tien_Nghi_Hong.TabIndex = 5;
            // 
            // Btt_Phieu_Tao_Phong
            // 
            Btt_Phieu_Tao_Phong.Location = new Point(430, 172);
            Btt_Phieu_Tao_Phong.Name = "Btt_Phieu_Tao_Phong";
            Btt_Phieu_Tao_Phong.Size = new Size(322, 29);
            Btt_Phieu_Tao_Phong.TabIndex = 7;
            Btt_Phieu_Tao_Phong.Text = "Tạo phiều đền bù cho phiếu tạo phòng này";
            Btt_Phieu_Tao_Phong.UseVisualStyleBackColor = true;
            Btt_Phieu_Tao_Phong.Click += Btt_Phieu_Tao_Phong_Click;
            // 
            // Form_Phieu_Den_Bu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(979, 661);
            Controls.Add(Btt_Phieu_Tao_Phong);
            Controls.Add(Text_Box_List_Tien_Nghi_Hong);
            Controls.Add(Text_Box_Ma_Phieu_Tao_Phong);
            Controls.Add(Ma_Phieu_Tao_Phong);
            Controls.Add(Title);
            Name = "Form_Phieu_Den_Bu";
            Text = "Form_Phieu_Den_Bu";
            Load += Form_Phieu_Den_Bu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Label Ma_Phieu_Tao_Phong;
        private TextBox Text_Box_Ma_Phieu_Tao_Phong;
        private TextBox Text_Box_List_Tien_Nghi_Hong;
        private Button Btt_Phieu_Tao_Phong;
    }
}
