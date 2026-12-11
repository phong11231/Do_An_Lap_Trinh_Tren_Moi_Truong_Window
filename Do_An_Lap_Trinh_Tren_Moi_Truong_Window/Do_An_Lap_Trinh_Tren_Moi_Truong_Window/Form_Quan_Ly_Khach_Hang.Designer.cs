namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Quan_Ly_Khach_Hang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent() {
            Title = new Label();
            Data_Grid_View = new DataGridView();
            MaKH_CCCD_TenKH = new Label();
            Text_Box_Input = new TextBox();
            Btt_Search = new Button();
            CCCD = new Label();
            Ten_Khach_Hang = new Label();
            So_Dien_Thoai = new Label();
            Gioi_Tinh = new Label();
            Quoc_Tich = new Label();
            Text_Box_Ten_Khach_Hang = new TextBox();
            Text_Box_CCCD = new TextBox();
            Text_Box_So_Dien_Thoai = new TextBox();
            Text_Box_Quoc_Tich = new TextBox();
            Radio_Nam = new RadioButton();
            Radio_Nu = new RadioButton();
            Btt_Sua = new Button();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(498, 23);
            Title.Name = "Title";
            Title.Size = new Size(145, 20);
            Title.TabIndex = 0;
            Title.Text = "Quản Lý Khách Hàng";
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(29, 84);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.Size = new Size(1023, 188);
            Data_Grid_View.TabIndex = 1;
            Data_Grid_View.CellContentClick += Data_Grid_View_CellContentClick;
            // 
            // MaKH_CCCD_TenKH
            // 
            MaKH_CCCD_TenKH.AutoSize = true;
            MaKH_CCCD_TenKH.Location = new Point(51, 332);
            MaKH_CCCD_TenKH.Name = "MaKH_CCCD_TenKH";
            MaKH_CCCD_TenKH.Size = new Size(321, 20);
            MaKH_CCCD_TenKH.TabIndex = 2;
            MaKH_CCCD_TenKH.Text = "Nhập (Mã Khách Hàng/Tên Khách Hàng/CCCD)";
            // 
            // Text_Box_Input
            // 
            Text_Box_Input.Location = new Point(411, 325);
            Text_Box_Input.Name = "Text_Box_Input";
            Text_Box_Input.Size = new Size(125, 27);
            Text_Box_Input.TabIndex = 3;
            // 
            // Btt_Search
            // 
            Btt_Search.Location = new Point(603, 328);
            Btt_Search.Name = "Btt_Search";
            Btt_Search.Size = new Size(94, 29);
            Btt_Search.TabIndex = 4;
            Btt_Search.Text = "Search";
            Btt_Search.UseVisualStyleBackColor = true;
            Btt_Search.Click += Btt_Search_Click;
            // 
            // CCCD
            // 
            CCCD.AutoSize = true;
            CCCD.Location = new Point(51, 527);
            CCCD.Name = "CCCD";
            CCCD.Size = new Size(47, 20);
            CCCD.TabIndex = 5;
            CCCD.Text = "CCCD";
            // 
            // Ten_Khach_Hang
            // 
            Ten_Khach_Hang.AutoSize = true;
            Ten_Khach_Hang.Location = new Point(51, 479);
            Ten_Khach_Hang.Name = "Ten_Khach_Hang";
            Ten_Khach_Hang.Size = new Size(116, 20);
            Ten_Khach_Hang.TabIndex = 6;
            Ten_Khach_Hang.Text = "Tên Khách Hàng";
            Ten_Khach_Hang.TextAlign = ContentAlignment.TopCenter;
            // 
            // So_Dien_Thoai
            // 
            So_Dien_Thoai.AutoSize = true;
            So_Dien_Thoai.Location = new Point(51, 575);
            So_Dien_Thoai.Name = "So_Dien_Thoai";
            So_Dien_Thoai.Size = new Size(102, 20);
            So_Dien_Thoai.TabIndex = 7;
            So_Dien_Thoai.Text = "Số Điện Thoại";
            // 
            // Gioi_Tinh
            // 
            Gioi_Tinh.AutoSize = true;
            Gioi_Tinh.Location = new Point(51, 626);
            Gioi_Tinh.Name = "Gioi_Tinh";
            Gioi_Tinh.Size = new Size(68, 20);
            Gioi_Tinh.TabIndex = 8;
            Gioi_Tinh.Text = "Giới Tính";
            // 
            // Quoc_Tich
            // 
            Quoc_Tich.AutoSize = true;
            Quoc_Tich.Location = new Point(51, 672);
            Quoc_Tich.Name = "Quoc_Tich";
            Quoc_Tich.Size = new Size(78, 20);
            Quoc_Tich.TabIndex = 9;
            Quoc_Tich.Text = "Quốc Tịch;";
            // 
            // Text_Box_Ten_Khach_Hang
            // 
            Text_Box_Ten_Khach_Hang.Location = new Point(230, 478);
            Text_Box_Ten_Khach_Hang.Name = "Text_Box_Ten_Khach_Hang";
            Text_Box_Ten_Khach_Hang.Size = new Size(125, 27);
            Text_Box_Ten_Khach_Hang.TabIndex = 10;
            // 
            // Text_Box_CCCD
            // 
            Text_Box_CCCD.Location = new Point(241, 534);
            Text_Box_CCCD.Name = "Text_Box_CCCD";
            Text_Box_CCCD.Size = new Size(125, 27);
            Text_Box_CCCD.TabIndex = 11;
            // 
            // Text_Box_So_Dien_Thoai
            // 
            Text_Box_So_Dien_Thoai.Location = new Point(249, 574);
            Text_Box_So_Dien_Thoai.Name = "Text_Box_So_Dien_Thoai";
            Text_Box_So_Dien_Thoai.Size = new Size(125, 27);
            Text_Box_So_Dien_Thoai.TabIndex = 12;
            // 
            // Text_Box_Quoc_Tich
            // 
            Text_Box_Quoc_Tich.Location = new Point(249, 666);
            Text_Box_Quoc_Tich.Name = "Text_Box_Quoc_Tich";
            Text_Box_Quoc_Tich.Size = new Size(125, 27);
            Text_Box_Quoc_Tich.TabIndex = 13;
            // 
            // Radio_Nam
            // 
            Radio_Nam.AutoSize = true;
            Radio_Nam.Location = new Point(243, 620);
            Radio_Nam.Name = "Radio_Nam";
            Radio_Nam.Size = new Size(62, 24);
            Radio_Nam.TabIndex = 14;
            Radio_Nam.TabStop = true;
            Radio_Nam.Text = "Nam";
            Radio_Nam.UseVisualStyleBackColor = true;
            // 
            // Radio_Nu
            // 
            Radio_Nu.AutoSize = true;
            Radio_Nu.Location = new Point(408, 621);
            Radio_Nu.Name = "Radio_Nu";
            Radio_Nu.Size = new Size(50, 24);
            Radio_Nu.TabIndex = 15;
            Radio_Nu.TabStop = true;
            Radio_Nu.Text = "Nữ";
            Radio_Nu.UseVisualStyleBackColor = true;
            // 
            // Btt_Sua
            // 
            Btt_Sua.Location = new Point(572, 547);
            Btt_Sua.Name = "Btt_Sua";
            Btt_Sua.Size = new Size(125, 29);
            Btt_Sua.TabIndex = 16;
            Btt_Sua.Text = "Sửa thông tin";
            Btt_Sua.UseVisualStyleBackColor = true;
            Btt_Sua.Click += Btt_Sua_Click;
            // 
            // Form_Quan_Ly_Khach_Hang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1094, 795);
            Controls.Add(Btt_Sua);
            Controls.Add(Radio_Nu);
            Controls.Add(Radio_Nam);
            Controls.Add(Text_Box_Quoc_Tich);
            Controls.Add(Text_Box_So_Dien_Thoai);
            Controls.Add(Text_Box_CCCD);
            Controls.Add(Text_Box_Ten_Khach_Hang);
            Controls.Add(Quoc_Tich);
            Controls.Add(Gioi_Tinh);
            Controls.Add(So_Dien_Thoai);
            Controls.Add(Ten_Khach_Hang);
            Controls.Add(CCCD);
            Controls.Add(Btt_Search);
            Controls.Add(Text_Box_Input);
            Controls.Add(MaKH_CCCD_TenKH);
            Controls.Add(Data_Grid_View);
            Controls.Add(Title);
            Name = "Form_Quan_Ly_Khach_Hang";
            Text = "Form_Quan_Ly_Khach_Hang";
            Load += Form_Quan_Ly_Khach_Hang_Load;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private DataGridView Data_Grid_View;
        private Label MaKH_CCCD_TenKH;
        private TextBox Text_Box_Input;
        private Button Btt_Search;
        private Label CCCD;
        private Label Ten_Khach_Hang;
        private Label So_Dien_Thoai;
        private Label Gioi_Tinh;
        private Label Quoc_Tich;
        private TextBox Text_Box_Ten_Khach_Hang;
        private TextBox Text_Box_CCCD;
        private TextBox Text_Box_So_Dien_Thoai;
        private TextBox Text_Box_Quoc_Tich;
        private RadioButton Radio_Nam;
        private RadioButton Radio_Nu;
        private Button Btt_Sua;
    }
}
