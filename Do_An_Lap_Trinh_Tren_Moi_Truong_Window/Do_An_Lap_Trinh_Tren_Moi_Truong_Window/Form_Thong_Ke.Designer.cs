namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form_Thong_Ke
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
            Data_Grid_View = new DataGridView();
            Title = new Label();
            Date_Time_Picker_Start = new DateTimePicker();
            Date_Time_Picker_End = new DateTimePicker();
            Btt_Nhan_Vien = new Button();
            Btt_Phong = new Button();
            Btt_Khu_Vuc = new Button();
            Day_Start = new Label();
            Day_End = new Label();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(88, 94);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.Size = new Size(918, 188);
            Data_Grid_View.TabIndex = 0;
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(532, 21);
            Title.Name = "Title";
            Title.Size = new Size(72, 20);
            Title.TabIndex = 1;
            Title.Text = "Thống Kê";
            // 
            // Date_Time_Picker_Start
            // 
            Date_Time_Picker_Start.Location = new Point(80, 343);
            Date_Time_Picker_Start.Name = "Date_Time_Picker_Start";
            Date_Time_Picker_Start.Size = new Size(250, 27);
            Date_Time_Picker_Start.TabIndex = 2;
            // 
            // Date_Time_Picker_End
            // 
            Date_Time_Picker_End.Location = new Point(443, 343);
            Date_Time_Picker_End.Name = "Date_Time_Picker_End";
            Date_Time_Picker_End.Size = new Size(250, 27);
            Date_Time_Picker_End.TabIndex = 3;
            // 
            // Btt_Nhan_Vien
            // 
            Btt_Nhan_Vien.Location = new Point(88, 431);
            Btt_Nhan_Vien.Name = "Btt_Nhan_Vien";
            Btt_Nhan_Vien.Size = new Size(94, 29);
            Btt_Nhan_Vien.TabIndex = 4;
            Btt_Nhan_Vien.Text = "Theo Nhân Viên";
            Btt_Nhan_Vien.UseVisualStyleBackColor = true;
            Btt_Nhan_Vien.Click += Btt_Nhan_Vien_Click;
            // 
            // Btt_Phong
            // 
            Btt_Phong.Location = new Point(256, 431);
            Btt_Phong.Name = "Btt_Phong";
            Btt_Phong.Size = new Size(94, 29);
            Btt_Phong.TabIndex = 5;
            Btt_Phong.Text = "Theo Phòng";
            Btt_Phong.UseVisualStyleBackColor = true;
            Btt_Phong.Click += Btt_Phong_Click;
            // 
            // Btt_Khu_Vuc
            // 
            Btt_Khu_Vuc.Location = new Point(428, 431);
            Btt_Khu_Vuc.Name = "Btt_Khu_Vuc";
            Btt_Khu_Vuc.Size = new Size(94, 29);
            Btt_Khu_Vuc.TabIndex = 6;
            Btt_Khu_Vuc.Text = "Theo Khu Vực";
            Btt_Khu_Vuc.UseVisualStyleBackColor = true;
            Btt_Khu_Vuc.Click += Btt_Khu_Vuc_Click;
            // 
            // Day_Start
            // 
            Day_Start.AutoSize = true;
            Day_Start.Location = new Point(80, 320);
            Day_Start.Name = "Day_Start";
            Day_Start.Size = new Size(40, 20);
            Day_Start.TabIndex = 7;
            Day_Start.Text = "Start";
            // 
            // Day_End
            // 
            Day_End.AutoSize = true;
            Day_End.Location = new Point(443, 320);
            Day_End.Name = "Day_End";
            Day_End.Size = new Size(34, 20);
            Day_End.TabIndex = 8;
            Day_End.Text = "End";
            Day_End.Click += label2_Click;
            // 
            // Form_Thong_Ke
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1312, 590);
            Controls.Add(Day_End);
            Controls.Add(Day_Start);
            Controls.Add(Btt_Khu_Vuc);
            Controls.Add(Btt_Phong);
            Controls.Add(Btt_Nhan_Vien);
            Controls.Add(Date_Time_Picker_End);
            Controls.Add(Date_Time_Picker_Start);
            Controls.Add(Title);
            Controls.Add(Data_Grid_View);
            Name = "Form_Thong_Ke";
            Text = "Form_Thong_Ke";
            Load += Form_Thong_Ke_Load;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Data_Grid_View;
        private Label Title;
        private DateTimePicker Date_Time_Picker_Start;
        private DateTimePicker Date_Time_Picker_End;
        private Button Btt_Nhan_Vien;
        private Button Btt_Phong;
        private Button Btt_Khu_Vuc;
        private Label Day_Start;
        private Label Day_End;
    }
}