using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    // ============================================================
    //  BỘ GIAO DIỆN DÙNG CHUNG  —  Tông NAVY + GOLD (khách sạn)
    //  Cách dùng: trong Form_Load gọi 1 dòng:  Giao_Dien.Ap_Dung(this);
    // ============================================================
    public static class Giao_Dien {
        // ===== Bảng màu chủ đạo =====
        public static readonly Color Navy         = Color.FromArgb(27, 42, 74);    // #1B2A4A
        public static readonly Color Navy_Dam     = Color.FromArgb(18, 30, 52);
        public static readonly Color Gold         = Color.FromArgb(201, 162, 39);  // #C9A227
        public static readonly Color Gold_Sang    = Color.FromArgb(222, 184, 66);
        public static readonly Color Nen          = Color.FromArgb(234, 237, 242); // nền xám
        public static readonly Color Trang        = Color.White;
        public static readonly Color Chu_Dam      = Color.FromArgb(31, 41, 55);    // #1F2937
        public static readonly Color Vien         = Color.FromArgb(206, 212, 222);
        public static readonly Color Do_Xoa       = Color.FromArgb(185, 60, 60);
        public static readonly Color Do_Xoa_Hover = Color.FromArgb(205, 76, 76);
        public static readonly Color Dong_Xen_Ke  = Color.FromArgb(246, 248, 250);

        private const string FONT = "Segoe UI";

        // Gọi trong Form_Load:  Giao_Dien.Ap_Dung(this);
        public static void Ap_Dung(Form form) {
            form.BackColor = Nen;
            bool daBoTri = Bo_Tri.Sap_Xep(form);   // sắp xếp layout riêng (nếu form có)
            To_Mau(form.Controls);
            if (!daBoTri) Them_The_Nen(form);       // chưa có layout riêng -> thẻ nền chung
        }

        // Đệ quy tô màu toàn bộ control (kể cả trong panel/groupbox)
        private static void To_Mau(Control.ControlCollection controls) {
            foreach (Control c in controls) {
                if (c.Tag as string == "giao_dien_bo_qua") continue;
                switch (c) {
                    case Button b:          To_Mau_Nut(b);     break;
                    case Label l:           To_Mau_Label(l);   break;
                    case TextBox t:         To_Mau_TextBox(t); break;
                    case ComboBox cb:       To_Mau_Combo(cb);  break;
                    case DataGridView g:    To_Mau_Bang(g);    break;
                    case DateTimePicker d:  To_Mau_Date(d);    break;
                    case RadioButton r:     r.Font = Doi(r.Font); r.ForeColor = Chu_Dam; break;
                    case CheckBox ck:       ck.Font = Doi(ck.Font); ck.ForeColor = Chu_Dam; break;
                }
                if (c.HasChildren)
                    To_Mau(c.Controls);
            }
        }

        private static Font Doi(Font f, float? size = null, FontStyle? style = null)
            => new Font(FONT, size ?? f.Size, style ?? f.Style);

        // Bo góc tròn cho 1 control
        private static void Bo_Goc(Control c, int r) {
            if (c.Width <= 2 || c.Height <= 2) return;
            r = Math.Min(r, Math.Min(c.Width, c.Height) / 2);
            using (var path = new GraphicsPath()) {
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(c.Width - r - 1, 0, r, r, 270, 90);
                path.AddArc(c.Width - r - 1, c.Height - r - 1, r, r, 0, 90);
                path.AddArc(0, c.Height - r - 1, r, r, 90, 90);
                path.CloseFigure();
                c.Region = new Region(path);
            }
        }

        // ---- NÚT ----
        private static void To_Mau_Nut(Button b) {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
            b.ForeColor = Trang;

            string ten = (b.Name ?? "").ToLower();
            string chu = (b.Text ?? "").ToLower();

            if (ten.Contains("xoa") || chu.Contains("xóa")) {               // nút xóa -> đỏ
                b.BackColor = Do_Xoa;
                b.FlatAppearance.MouseOverBackColor = Do_Xoa_Hover;
            } else if (ten.Contains("submit") || ten.Contains("tao") ||     // nút chính -> vàng gold
                       chu.Contains("tạo") || chu.Contains("lưu") || chu.Contains("submit")) {
                b.BackColor = Gold;
                b.ForeColor = Navy;
                b.FlatAppearance.MouseOverBackColor = Gold_Sang;
            } else {                                                        // nút phụ -> navy
                b.BackColor = Navy;
                b.FlatAppearance.MouseOverBackColor = Navy_Dam;
            }
            Fit_Font_Nut(b); // co chữ vừa khít bề ngang nút (khỏi bị cắt)
            Bo_Goc(b, 16);   // bo góc tròn kiểu pill
        }

        // Giảm cỡ chữ dần tới khi vừa CẢ bề ngang LẪN bề cao nút
        // -> không cắt ký tự cuối, cũng không cắt dấu nặng (ị, ụ...) ở đáy
        private static void Fit_Font_Nut(Button b) {
            float size = (b.Font.Size > 0) ? b.Font.Size : 10F;
            while (size > 7F) {
                using (var f = new Font(FONT, size, FontStyle.Bold)) {
                    Size sz = TextRenderer.MeasureText(b.Text ?? "", f);
                    if (sz.Width <= b.Width - 24 && sz.Height <= b.Height - 18) break;  // chừa lề ngang + chỗ cho dấu
                }
                size -= 0.5F;
            }
            b.Font = new Font(FONT, size, FontStyle.Bold);
        }

        // ---- LABEL ----
        private static void To_Mau_Label(Label l) {
            // Label mảnh, không chữ -> đường kẻ phân cách VÀNG MẢNH
            if (string.IsNullOrWhiteSpace(l.Text) && (l.Width <= 15 || l.Height <= 15)) {
                l.BackColor = Gold;
                if (l.Width  <= 15) l.Width  = 2;   // kẻ dọc mảnh
                if (l.Height <= 15) l.Height = 2;   // kẻ ngang mảnh
                return;
            }
            // Tiêu đề dải ngang (Dock Top) -> băng navy + chữ vàng + gạch vàng dưới
            // (KHÔNG đổi Height để tránh bảng đè lên)
            if (l.Dock == DockStyle.Top) {
                l.BackColor = Navy;
                l.ForeColor = Gold;
                l.Font = Doi(l.Font, 22F, FontStyle.Bold);
                l.TextAlign = ContentAlignment.MiddleCenter;
                l.Paint += (s, e) => {
                    using (var p = new Pen(Gold, 3))
                        e.Graphics.DrawLine(p, 0, l.Height - 2, l.Width, l.Height - 2);
                };
                return;
            }
            // Tiêu đề to khác -> chữ navy đậm
            if (l.Font.Size >= 20) {
                l.Font = Doi(l.Font, null, FontStyle.Bold);
                l.ForeColor = Navy;
                return;
            }
            // Label thường
            l.Font = Doi(l.Font);
            l.ForeColor = (l.Font.Size >= 14) ? Navy : Chu_Dam;
        }

        // ---- TEXTBOX ----
        private static void To_Mau_TextBox(TextBox t) {
            t.Font = Doi(t.Font);
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Trang;
            t.ForeColor = Chu_Dam;
        }

        // ---- COMBOBOX ----
        private static void To_Mau_Combo(ComboBox cb) {
            cb.Font = Doi(cb.Font);
            cb.FlatStyle = FlatStyle.System;   // có viền rõ, khỏi tàng hình trên nền trắng
            cb.BackColor = Trang;
            cb.ForeColor = Chu_Dam;
        }

        // ---- DATETIMEPICKER ----
        private static void To_Mau_Date(DateTimePicker d) {
            d.Font = Doi(d.Font);
            d.CalendarForeColor = Chu_Dam;
            d.CalendarTitleBackColor = Navy;
            d.CalendarTitleForeColor = Trang;
        }

        // ---- DATAGRIDVIEW ----
        private static void To_Mau_Bang(DataGridView g) {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Trang;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Vien;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;   // click 1 ô = chọn cả hàng
            g.MultiSelect = true;                                        // vẫn chọn nhiều hàng (Ctrl/Shift)
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.AllowUserToResizeRows = false;

            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;   // tự cao theo nội dung
            g.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Trang;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(FONT, 12.5F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;   // tên cột dài -> xuống dòng, khỏi bị cắt

            g.DefaultCellStyle.Font = new Font(FONT, 12F);       // chữ to, dễ nhìn khi thuyết trình
            g.DefaultCellStyle.ForeColor = Chu_Dam;
            g.DefaultCellStyle.BackColor = Trang;
            g.DefaultCellStyle.SelectionBackColor = Gold;
            g.DefaultCellStyle.SelectionForeColor = Navy;
            g.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            g.AlternatingRowsDefaultCellStyle.BackColor = Dong_Xen_Ke;
            g.RowTemplate.Height = 46;
        }

        // ---- THẺ NỀN TRẮNG (card) đặt phía sau các control cho đỡ trống ----
        private static void Them_The_Nen(Form form) {
            int left = int.MaxValue, top = int.MaxValue, right = 0, bottom = 0;
            bool co = false;
            foreach (Control c in form.Controls) {
                if (c is Label lb && lb.Dock == DockStyle.Top) continue; // bỏ tiêu đề
                if (!c.Visible) continue;
                co = true;
                left   = Math.Min(left, c.Left);
                top    = Math.Min(top, c.Top);
                right  = Math.Max(right, c.Right);
                bottom = Math.Max(bottom, c.Bottom);
            }
            if (!co) return;

            const int pad = 16;
            int x = Math.Max(0, left - pad);
            int y = Math.Max(0, top - pad);
            int w = Math.Min(form.ClientSize.Width,  right  + pad) - x;
            int h = Math.Min(form.ClientSize.Height, bottom + pad) - y;
            if (w <= 0 || h <= 0) return;

            var the = new Panel {
                BackColor = Trang,
                Location = new Point(x, y),
                Size = new Size(w, h)
            };
            form.Controls.Add(the);
            the.SendToBack();      // nằm sau tất cả control khác
            Bo_Goc(the, 20);
        }
    }
}
