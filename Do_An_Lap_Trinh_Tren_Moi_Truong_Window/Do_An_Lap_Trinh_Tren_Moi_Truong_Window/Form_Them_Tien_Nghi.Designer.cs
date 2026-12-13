namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    partial class Form_Them_Tien_Nghi {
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
            Title = new Label();
            Ten_Tien_Nghi = new Label();
            Don_Gia_Den_Bu = new Label();
            Text_Box_Ten_Tien_Nghi = new TextBox();
            Text_Box_Don_Gia_Den_Bu = new TextBox();
            Btt_Submit = new Button();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(378, 26);
            Title.Name = "Title";
            Title.Size = new Size(108, 20);
            Title.TabIndex = 0;
            Title.Text = "Thêm tiện nghi";
            // 
            // Ten_Tien_Nghi
            // 
            Ten_Tien_Nghi.AutoSize = true;
            Ten_Tien_Nghi.Location = new Point(91, 131);
            Ten_Tien_Nghi.Name = "Ten_Tien_Nghi";
            Ten_Tien_Nghi.Size = new Size(94, 20);
            Ten_Tien_Nghi.TabIndex = 1;
            Ten_Tien_Nghi.Text = "Tên tiện nghi";
            // 
            // Don_Gia_Den_Bu
            // 
            Don_Gia_Den_Bu.AutoSize = true;
            Don_Gia_Den_Bu.Location = new Point(91, 180);
            Don_Gia_Den_Bu.Name = "Don_Gia_Den_Bu";
            Don_Gia_Den_Bu.Size = new Size(115, 20);
            Don_Gia_Den_Bu.TabIndex = 2;
            Don_Gia_Den_Bu.Text = "Đơn Giá Đền Bù";
            // 
            // Text_Box_Ten_Tien_Nghi
            // 
            Text_Box_Ten_Tien_Nghi.Location = new Point(210, 124);
            Text_Box_Ten_Tien_Nghi.Name = "Text_Box_Ten_Tien_Nghi";
            Text_Box_Ten_Tien_Nghi.Size = new Size(125, 27);
            Text_Box_Ten_Tien_Nghi.TabIndex = 3;
            // 
            // Text_Box_Don_Gia_Den_Bu
            // 
            Text_Box_Don_Gia_Den_Bu.Location = new Point(210, 173);
            Text_Box_Don_Gia_Den_Bu.Name = "Text_Box_Don_Gia_Den_Bu";
            Text_Box_Don_Gia_Den_Bu.Size = new Size(125, 27);
            Text_Box_Don_Gia_Den_Bu.TabIndex = 4;
            // 
            // Btt_Submit
            // 
            Btt_Submit.Location = new Point(437, 141);
            Btt_Submit.Name = "Btt_Submit";
            Btt_Submit.Size = new Size(94, 29);
            Btt_Submit.TabIndex = 5;
            Btt_Submit.Text = "Submit";
            Btt_Submit.UseVisualStyleBackColor = true;
            Btt_Submit.Click += Btt_Submit_Click;
            // 
            // Form_Them_Tien_Nghi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 471);
            Controls.Add(Btt_Submit);
            Controls.Add(Text_Box_Don_Gia_Den_Bu);
            Controls.Add(Text_Box_Ten_Tien_Nghi);
            Controls.Add(Don_Gia_Den_Bu);
            Controls.Add(Ten_Tien_Nghi);
            Controls.Add(Title);
            Name = "Form_Them_Tien_Nghi";
            Text = "Form_Them_Tien_Nghi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Label Ten_Tien_Nghi;
        private Label Don_Gia_Den_Bu;
        private TextBox Text_Box_Ten_Tien_Nghi;
        private TextBox Text_Box_Don_Gia_Den_Bu;
        private Button Btt_Submit;
    }
}