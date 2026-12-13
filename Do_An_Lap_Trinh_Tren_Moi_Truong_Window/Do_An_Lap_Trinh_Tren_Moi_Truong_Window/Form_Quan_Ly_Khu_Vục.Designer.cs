namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Quan_Ly_Khu_Vuc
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
            this.Text_Box_Ten_Khu_Vuc = new TextBox();
            Text_Box_Ma_Khu_Vuc = new TextBox();
            Ten_Khu_Vuc = new Label();
            Ma_Khu_Vuc = new Label();
            Btt_Them_Khu_Vuc = new Button();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(339, 15);
            Title.Name = "Title";
            Title.Size = new Size(119, 20);
            Title.TabIndex = 0;
            Title.Text = "Quản Lý Khu Vực";
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(81, 56);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.Size = new Size(700, 188);
            Data_Grid_View.TabIndex = 1;
            // 
            // Text_Box_Ten_Khu_Vuc
            // 
            this.Text_Box_Ten_Khu_Vuc.Location = new Point(222, 298);
            this.Text_Box_Ten_Khu_Vuc.Name = "Text_Box_Ten_Khu_Vuc";
            this.Text_Box_Ten_Khu_Vuc.Size = new Size(125, 27);
            this.Text_Box_Ten_Khu_Vuc.TabIndex = 2;
            // 
            // Text_Box_Ma_Khu_Vuc
            // 
            Text_Box_Ma_Khu_Vuc.Location = new Point(214, 331);
            Text_Box_Ma_Khu_Vuc.Name = "Text_Box_Ma_Khu_Vuc";
            Text_Box_Ma_Khu_Vuc.Size = new Size(125, 27);
            Text_Box_Ma_Khu_Vuc.TabIndex = 3;
            // 
            // Ten_Khu_Vuc
            // 
            Ten_Khu_Vuc.AutoSize = true;
            Ten_Khu_Vuc.Location = new Point(103, 295);
            Ten_Khu_Vuc.Name = "Ten_Khu_Vuc";
            Ten_Khu_Vuc.Size = new Size(86, 20);
            Ten_Khu_Vuc.TabIndex = 4;
            Ten_Khu_Vuc.Text = "Tên khu vực";
            // 
            // Ma_Khu_Vuc
            // 
            Ma_Khu_Vuc.AutoSize = true;
            Ma_Khu_Vuc.Location = new Point(103, 338);
            Ma_Khu_Vuc.Name = "Ma_Khu_Vuc";
            Ma_Khu_Vuc.Size = new Size(88, 20);
            Ma_Khu_Vuc.TabIndex = 5;
            Ma_Khu_Vuc.Text = "Mã Khu Vực";
            // 
            // Btt_Them_Khu_Vuc
            // 
            Btt_Them_Khu_Vuc.Location = new Point(498, 301);
            Btt_Them_Khu_Vuc.Name = "Btt_Them_Khu_Vuc";
            Btt_Them_Khu_Vuc.Size = new Size(94, 29);
            Btt_Them_Khu_Vuc.TabIndex = 6;
            Btt_Them_Khu_Vuc.Text = "Thêm Khu Vực";
            Btt_Them_Khu_Vuc.UseVisualStyleBackColor = true;
            Btt_Them_Khu_Vuc.Click += Btt_Them_Khu_Vuc_Click;
            // 
            // Form_Quan_Ly_Khu_Vuc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Btt_Them_Khu_Vuc);
            Controls.Add(Ma_Khu_Vuc);
            Controls.Add(Ten_Khu_Vuc);
            Controls.Add(Text_Box_Ma_Khu_Vuc);
            Controls.Add(this.Text_Box_Ten_Khu_Vuc);
            Controls.Add(Data_Grid_View);
            Controls.Add(Title);
            Name = "Form_Quan_Ly_Khu_Vuc";
            Text = "Form_Quan_Ly_Khu_Vục";
            Load += Form_Quan_Ly_Khu_Vuc_Load;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private DataGridView Data_Grid_View;
        private TextBox Text_Box_Ten_Khu_Vuc;
        private TextBox Text_Box_Ma_Khu_Vuc;
        private Label Ten_Khu_Vuc;
        private Label Ma_Khu_Vuc;
        private Button Btt_Them_Khu_Vuc;
    }
}