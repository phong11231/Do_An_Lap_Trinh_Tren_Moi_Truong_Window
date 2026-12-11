namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Hoa_Don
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
            CCCD = new Label();
            Text_Box_CCCD = new TextBox();
            Data_Grid_View = new DataGridView();
            Btt_Search = new Button();
            Btt_Submit = new Button();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(493, 15);
            Title.Name = "Title";
            Title.Size = new Size(103, 20);
            Title.TabIndex = 0;
            Title.Text = "Xuất Hóa Đơn";
            // 
            // CCCD
            // 
            CCCD.AutoSize = true;
            CCCD.Location = new Point(47, 115);
            CCCD.Name = "CCCD";
            CCCD.Size = new Size(90, 20);
            CCCD.TabIndex = 1;
            CCCD.Text = "Nhập CCCD:";
            // 
            // Text_Box_CCCD
            // 
            Text_Box_CCCD.Location = new Point(154, 112);
            Text_Box_CCCD.Name = "Text_Box_CCCD";
            Text_Box_CCCD.Size = new Size(125, 27);
            Text_Box_CCCD.TabIndex = 2;
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(526, 51);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.Size = new Size(552, 284);
            Data_Grid_View.TabIndex = 3;
            // 
            // Btt_Search
            // 
            Btt_Search.Location = new Point(302, 112);
            Btt_Search.Name = "Btt_Search";
            Btt_Search.Size = new Size(94, 29);
            Btt_Search.TabIndex = 4;
            Btt_Search.Text = "Search";
            Btt_Search.UseVisualStyleBackColor = true;
            Btt_Search.Click += Btt_Search_Click;
            // 
            // Btt_Submit
            // 
            Btt_Submit.Location = new Point(783, 518);
            Btt_Submit.Name = "Btt_Submit";
            Btt_Submit.Size = new Size(139, 29);
            Btt_Submit.TabIndex = 5;
            Btt_Submit.Text = "Xuất Hóa Đơn";
            Btt_Submit.UseVisualStyleBackColor = true;
            Btt_Submit.Click += Btt_Submit_Click;
            // 
            // Form_Hoa_Don
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1139, 686);
            Controls.Add(Btt_Submit);
            Controls.Add(Btt_Search);
            Controls.Add(Data_Grid_View);
            Controls.Add(Text_Box_CCCD);
            Controls.Add(CCCD);
            Controls.Add(Title);
            Name = "Form_Hoa_Don";
            Text = "Form_Hoa_Don";
            Load += Form_Hoa_Don_Load;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Label CCCD;
        private TextBox Text_Box_CCCD;
        private DataGridView Data_Grid_View;
        private Button Btt_Search;
        private Button Btt_Submit;
    }
}