namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Tile_View = new Label();
            SuspendLayout();
            // 
            // Tile_View
            // 
            Tile_View.AutoSize = true;
            Tile_View.Font = new Font("Engravers MT", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Tile_View.Location = new Point(28, 9);
            Tile_View.Name = "Tile_View";
            Tile_View.Size = new Size(845, 70);
            Tile_View.TabIndex = 0;
            Tile_View.Text = "Quản Lý Khách Sạn";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 588);
            Controls.Add(Tile_View);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Tile_View;
    }
}
