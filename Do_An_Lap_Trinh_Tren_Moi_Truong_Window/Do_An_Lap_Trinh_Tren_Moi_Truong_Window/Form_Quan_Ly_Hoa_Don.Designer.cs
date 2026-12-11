namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Quan_Ly_Hoa_Don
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
            Ma_Khach_Hang = new Label();
            CCCD = new Label();
            Ma_Hoa_Don = new Label();
            Ma_Nhan_Vien = new Label();
            Text_Box_Ma_Khach_Hang = new TextBox();
            Text_Box_CCCD = new TextBox();
            Text_Box_Ma_Hoa_Don = new TextBox();
            Text_Box_Ma_Nhan_Vien = new TextBox();
            Btt_Search_Ma_Khach_Hang = new Button();
            Btt_Search_CCCD = new Button();
            Btt_Search_Ma_Hoa_Don = new Button();
            Btt_Search_Ma_Nhan_Vien = new Button();
            Tao_Hoa_Don = new Button();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(514, 17);
            Title.Name = "Title";
            Title.Size = new Size(125, 20);
            Title.TabIndex = 0;
            Title.Text = "Quản Lý Hóa Đơn";
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(97, 109);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.Size = new Size(928, 188);
            Data_Grid_View.TabIndex = 1;
            // 
            // Ma_Khach_Hang
            // 
            Ma_Khach_Hang.AutoSize = true;
            Ma_Khach_Hang.Location = new Point(69, 370);
            Ma_Khach_Hang.Name = "Ma_Khach_Hang";
            Ma_Khach_Hang.Size = new Size(114, 20);
            Ma_Khach_Hang.TabIndex = 2;
            Ma_Khach_Hang.Text = "Mã Khách Hàng";
            // 
            // CCCD
            // 
            CCCD.AutoSize = true;
            CCCD.Location = new Point(69, 433);
            CCCD.Name = "CCCD";
            CCCD.Size = new Size(50, 20);
            CCCD.TabIndex = 3;
            CCCD.Text = "CCCD:";
            // 
            // Ma_Hoa_Don
            // 
            Ma_Hoa_Don.AutoSize = true;
            Ma_Hoa_Don.Location = new Point(69, 487);
            Ma_Hoa_Don.Name = "Ma_Hoa_Don";
            Ma_Hoa_Don.Size = new Size(97, 20);
            Ma_Hoa_Don.TabIndex = 4;
            Ma_Hoa_Don.Text = "Mã Hóa Đơn:";
            // 
            // Ma_Nhan_Vien
            // 
            Ma_Nhan_Vien.AutoSize = true;
            Ma_Nhan_Vien.Location = new Point(69, 549);
            Ma_Nhan_Vien.Name = "Ma_Nhan_Vien";
            Ma_Nhan_Vien.Size = new Size(102, 20);
            Ma_Nhan_Vien.TabIndex = 5;
            Ma_Nhan_Vien.Text = "Mã Nhân Viên";
            // 
            // Text_Box_Ma_Khach_Hang
            // 
            Text_Box_Ma_Khach_Hang.Location = new Point(200, 363);
            Text_Box_Ma_Khach_Hang.Name = "Text_Box_Ma_Khach_Hang";
            Text_Box_Ma_Khach_Hang.Size = new Size(125, 27);
            Text_Box_Ma_Khach_Hang.TabIndex = 6;
            // 
            // Text_Box_CCCD
            // 
            Text_Box_CCCD.Location = new Point(200, 426);
            Text_Box_CCCD.Name = "Text_Box_CCCD";
            Text_Box_CCCD.Size = new Size(125, 27);
            Text_Box_CCCD.TabIndex = 7;
            // 
            // Text_Box_Ma_Hoa_Don
            // 
            Text_Box_Ma_Hoa_Don.Location = new Point(200, 480);
            Text_Box_Ma_Hoa_Don.Name = "Text_Box_Ma_Hoa_Don";
            Text_Box_Ma_Hoa_Don.Size = new Size(125, 27);
            Text_Box_Ma_Hoa_Don.TabIndex = 8;
            // 
            // Text_Box_Ma_Nhan_Vien
            // 
            Text_Box_Ma_Nhan_Vien.Location = new Point(200, 542);
            Text_Box_Ma_Nhan_Vien.Name = "Text_Box_Ma_Nhan_Vien";
            Text_Box_Ma_Nhan_Vien.Size = new Size(125, 27);
            Text_Box_Ma_Nhan_Vien.TabIndex = 9;
            // 
            // Btt_Search_Ma_Khach_Hang
            // 
            Btt_Search_Ma_Khach_Hang.Location = new Point(381, 361);
            Btt_Search_Ma_Khach_Hang.Name = "Btt_Search_Ma_Khach_Hang";
            Btt_Search_Ma_Khach_Hang.Size = new Size(94, 29);
            Btt_Search_Ma_Khach_Hang.TabIndex = 10;
            Btt_Search_Ma_Khach_Hang.Text = "Search";
            Btt_Search_Ma_Khach_Hang.UseVisualStyleBackColor = true;
            Btt_Search_Ma_Khach_Hang.Click += Search;
            // 
            // Btt_Search_CCCD
            // 
            Btt_Search_CCCD.Location = new Point(381, 424);
            Btt_Search_CCCD.Name = "Btt_Search_CCCD";
            Btt_Search_CCCD.Size = new Size(94, 29);
            Btt_Search_CCCD.TabIndex = 11;
            Btt_Search_CCCD.Text = "Search";
            Btt_Search_CCCD.UseVisualStyleBackColor = true;
            Btt_Search_CCCD.Click += Search;
            // 
            // Btt_Search_Ma_Hoa_Don
            // 
            Btt_Search_Ma_Hoa_Don.Location = new Point(381, 478);
            Btt_Search_Ma_Hoa_Don.Name = "Btt_Search_Ma_Hoa_Don";
            Btt_Search_Ma_Hoa_Don.Size = new Size(94, 29);
            Btt_Search_Ma_Hoa_Don.TabIndex = 12;
            Btt_Search_Ma_Hoa_Don.Text = "Search";
            Btt_Search_Ma_Hoa_Don.UseVisualStyleBackColor = true;
            Btt_Search_Ma_Hoa_Don.Click += Search;
            // 
            // Btt_Search_Ma_Nhan_Vien
            // 
            Btt_Search_Ma_Nhan_Vien.Location = new Point(381, 540);
            Btt_Search_Ma_Nhan_Vien.Name = "Btt_Search_Ma_Nhan_Vien";
            Btt_Search_Ma_Nhan_Vien.Size = new Size(94, 29);
            Btt_Search_Ma_Nhan_Vien.TabIndex = 13;
            Btt_Search_Ma_Nhan_Vien.Text = "Search";
            Btt_Search_Ma_Nhan_Vien.UseVisualStyleBackColor = true;
            Btt_Search_Ma_Nhan_Vien.Click += Search;
            // 
            // Tao_Hoa_Don
            // 
            Tao_Hoa_Don.Location = new Point(749, 433);
            Tao_Hoa_Don.Name = "Tao_Hoa_Don";
            Tao_Hoa_Don.Size = new Size(94, 29);
            Tao_Hoa_Don.TabIndex = 14;
            Tao_Hoa_Don.Text = "Tạo Hóa Đơn Mới";
            Tao_Hoa_Don.UseVisualStyleBackColor = true;
            Tao_Hoa_Don.Click += Tao_Hoa_Don_Click;
            // 
            // Form_Quan_Ly_Hoa_Don
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1076, 670);
            Controls.Add(Tao_Hoa_Don);
            Controls.Add(Btt_Search_Ma_Nhan_Vien);
            Controls.Add(Btt_Search_Ma_Hoa_Don);
            Controls.Add(Btt_Search_CCCD);
            Controls.Add(Btt_Search_Ma_Khach_Hang);
            Controls.Add(Text_Box_Ma_Nhan_Vien);
            Controls.Add(Text_Box_Ma_Hoa_Don);
            Controls.Add(Text_Box_CCCD);
            Controls.Add(Text_Box_Ma_Khach_Hang);
            Controls.Add(Ma_Nhan_Vien);
            Controls.Add(Ma_Hoa_Don);
            Controls.Add(CCCD);
            Controls.Add(Ma_Khach_Hang);
            Controls.Add(Data_Grid_View);
            Controls.Add(Title);
            Name = "Form_Quan_Ly_Hoa_Don";
            Text = "Form_Quan_Ly_Hoa_Don";
            Load += Form_Quan_Ly_Hoa_Don_Load;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private DataGridView Data_Grid_View;
        private Label Ma_Khach_Hang;
        private Label CCCD;
        private Label Ma_Hoa_Don;
        private Label Ma_Nhan_Vien;
        private TextBox Text_Box_Ma_Khach_Hang;
        private TextBox Text_Box_CCCD;
        private TextBox Text_Box_Ma_Hoa_Don;
        private TextBox Text_Box_Ma_Nhan_Vien;
        private Button Btt_Search_Ma_Khach_Hang;
        private Button Btt_Search_CCCD;
        private Button Btt_Search_Ma_Hoa_Don;
        private Button Btt_Search_Ma_Nhan_Vien;
        private Button Tao_Hoa_Don;
    }
}