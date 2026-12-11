using System;
using System.Drawing;
using System.Windows.Forms;

namespace Do_An_Lap_Trinh_Tren_Moi_Truong_Window {
    // ============================================================
    //  SẮP XẾP LẠI LAYOUT cho đẹp + thoáng (chạy runtime, KHÔNG đụng Designer.cs)
    //  Gọi tự động trong Giao_Dien.Ap_Dung.
    // ============================================================
    public static class Bo_Tri {
        private const string SKIP = "giao_dien_bo_qua";   // tag để Giao_Dien không tô đè

        public static bool Sap_Xep(Form form) {
            switch (form.Name) {
                case "Form_Quan_Ly_Phieu_Dat_Phong": Quan_Ly_Phieu(form);     return true;
                case "Form_Phieu_Dat_Phong":         Tao_Phieu_Dat(form);     return true;
                case "Form_Phieu_Su_Dung_Dich_Vu":   Tao_Phieu_Dich_Vu(form); return true;
                case "Form_Quan_Ly_Phieu_Su_Dung_Dich_Vu": Quan_Ly_Dich_Vu(form); return true;
                case "Form_Phieu_Lap_Dat":           Tao_Phieu_Lap_Dat(form); return true;
                case "Form_Quan_Ly_Phieu_Lap_Dat":   Quan_Ly_Lap_Dat(form);   return true;
                case "Form_Phieu_Den_Bu":            Phieu_Den_Bu(form);      return true;
                case "Form_Quan_Ly_Phieu_Den_Bu":    Quan_Ly_Den_Bu(form);    return true;
                case "Form_Hoa_Don":                 Hoa_Don(form);           return true;
                case "Form_Quan_Ly_Hoa_Don":         Quan_Ly_Hoa_Don(form);   return true;
                case "Form_Quan_Ly_Khach_Hang":      Quan_Ly_Khach_Hang(form); return true;
                default: return false;
            }
        }

        // ===== Helper =====
        private static Control Tim(Form f, string name) {
            var arr = f.Controls.Find(name, true);
            return arr.Length > 0 ? arr[0] : null;
        }

        private static Label Muc(string text, int x, int y, int w) {
            return new Label {
                Text = text, Location = new Point(x, y), Size = new Size(w, 42),
                BackColor = Giao_Dien.Navy, ForeColor = Giao_Dien.Gold,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0),
                UseMnemonic = false,   // để dấu "&" hiện bình thường
                Tag = SKIP
            };
        }

        private static Panel The(int x, int y, int w, int h) {
            return new Panel { BackColor = Giao_Dien.Trang, Location = new Point(x, y), Size = new Size(w, h), Tag = SKIP };
        }

        private static void The_Add(Form form, int x, int y, int w, int h) {
            var p = The(x, y, w, h); form.Controls.Add(p); p.SendToBack();
        }
        private static void Muc_Add(Form form, string t, int x, int y, int w) {
            var m = Muc(t, x, y, w); form.Controls.Add(m); m.BringToFront();
        }
        // Đặt 1 nhãn
        private static void Nhan(Form form, string name, int x, int y) {
            var l = Tim(form, name); if (l != null) { l.AutoSize = true; l.Location = new Point(x, y); }
        }
        // 1 hàng: nhãn trên - ô nhập dưới (ô rộng = iw)
        private static void O(Form form, string lb, string input, int x, int y, int iw) {
            Nhan(form, lb, x, y);
            var inp = Tim(form, input); if (inp != null) { inp.Location = new Point(x, y + 40); inp.Width = iw; }
        }
        private static void Tieu_De_Bang(Form form, string name, int h) {
            var t = Tim(form, name); if (t != null) { t.AutoSize = false; t.Dock = DockStyle.Top; t.Height = h; }
        }
        // Phóng to form xong thì căn giữa màn hình
        private static void Can_Giua(Form form) {
            var wa = Screen.FromControl(form).WorkingArea;
            form.Location = new Point(wa.X + (wa.Width - form.Width) / 2, wa.Y + (wa.Height - form.Height) / 2);
        }

        // ================= FORM QUẢN LÝ PHIẾU ĐẶT PHÒNG =================
        private static void Quan_Ly_Phieu(Form form) {
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            var title = Tim(form, "Title_Quan_Ly_Phieu_Dat_Phong");
            if (title != null) title.Height = 64;
            int topY = 64 + M;

            int searchH = 320;
            int gridH = Math.Max(240, H - topY - searchH - M * 2);

            var grid = Tim(form, "data_grid_view_quan_ly_phieu_dat_phong");
            if (grid != null) {
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);
            }

            int areaTop = topY + gridH + M;
            The_Add(form, M, areaTop, W - M * 2, searchH);

            int colButW = 340;
            int bx = W - M - 28 - colButW;

            Muc_Add(form, "🔍   TÌM KIẾM PHIẾU", M, areaTop, bx - M - 40);
            Muc_Add(form, "⚙   THAO TÁC", bx, areaTop, colButW);

            int sx = M + 28, sy = areaTop + 64, rowH = 58;
            string[] lbls = { "Search_Theo_Ma_Phieu", "Search_Theo_Ma_Khach_Hang", "Search_CCCD", "Search_Theo_Ma_Nhan_Vien" };
            string[] txts = { "Text_Box_Tim_Theo_Ma_Phieu", "Text_Box_Search_Theo_Ma_Khach_Hang", "Text_Box_Search_Theo_CCCD", "Text_Box_Search_Theo_Ma_Nhan_Vien" };
            string[] btns = { "Btt_Tim_Theo_Ma_Phieu", "Btt_Search_Theo_Ma_Khach_Hang", "Btt_Search_Theo_CCCD", "Btt_Search_Theo_Ma_Nhan_Vien" };
            for (int i = 0; i < 4; i++) {
                int y = sy + i * rowH;
                var lb = Tim(form, lbls[i]); var tx = Tim(form, txts[i]); var bt = Tim(form, btns[i]);
                if (lb != null) { lb.AutoSize = true; lb.Location = new Point(sx, y + 8); }
                if (tx != null) { tx.Location = new Point(sx + 370, y); tx.Size = new Size(300, 34); }
                if (bt != null) { bt.Location = new Point(sx + 690, y - 2); bt.Size = new Size(120, 40); }
            }

            var lamMoi = Tim(form, "Btt_Lam_Moi"); var tao = Tim(form, "Btt_Tao_Phieu"); var xoa = Tim(form, "Btt_Xoa_Phieu_Dang_Chon");
            if (lamMoi != null) { lamMoi.Location = new Point(bx, sy);       lamMoi.Size = new Size(colButW, 54); }
            if (tao    != null) { tao.Location    = new Point(bx, sy + 66);  tao.Size    = new Size(colButW, 54); }
            if (xoa    != null) { xoa.Location    = new Point(bx, sy + 132); xoa.Size    = new Size(colButW, 54); }

            foreach (var n in new[] { "label1", "label2", "label3" }) {
                var d = Tim(form, n); if (d != null) d.Visible = false;
            }
        }

        // ================= FORM TẠO PHIẾU ĐẶT PHÒNG =================
        private static void Tao_Phieu_Dat(Form form) {
            form.ClientSize = new Size(1360, 940);   // phóng to cho thoáng
            Can_Giua(form);
            int M = 28, W = form.ClientSize.Width, H = form.ClientSize.Height;
            Tieu_De_Bang(form, "Title_Form_Phieu_Dat_Phong", 66);
            int topY = 66 + M;

            int cardW = (W - 3 * M) / 2;
            int cardH = H - topY - M - 100;     // chừa chỗ nút Submit
            int lX = M, rX = M * 2 + cardW;

            The_Add(form, lX, topY, cardW, cardH);
            The_Add(form, rX, topY, cardW, cardH);
            Muc_Add(form, "👤   KHÁCH HÀNG", lX, topY, cardW);
            Muc_Add(form, "🏨   PHÒNG & NGÀY", rX, topY, cardW);

            int lix = lX + 28, rix = rX + 28, iw = cardW - 56;
            int top = topY + 72, bot = topY + cardH - 24;
            double step = (bot - top) / 6.0;      // 6 hàng, dàn đều theo chiều dọc

            // --- Cột trái: khách hàng ---
            int y = top;
            Nhan(form, "Khach_Hang_Moi_Cu", lix, y);
            var gb = Tim(form, "check_khach_moi_");
            if (gb != null) { gb.BackColor = Giao_Dien.Trang; gb.Location = new Point(lix, y + 30); gb.Size = new Size(iw, 54); }
            // xếp 2 radio nằm ngang cho gọn (toạ độ tương đối trong groupbox)
            var rMoi = Tim(form, "Radio_Khach_Moi"); if (rMoi != null) rMoi.Location = new Point(18, 22);
            var rCu  = Tim(form, "Radio_Khach_Cu");  if (rCu  != null) rCu.Location  = new Point(190, 22);

            y = top + (int)(1 * step); O(form, "Title_Nhap_Ten_Khach_Hang", "Text_Nhap_Ten_Khach_Hang", lix, y, iw);
            y = top + (int)(2 * step); O(form, "Title_CCCD",                 "Text_CCCD",                 lix, y, iw);
            y = top + (int)(3 * step); O(form, "Title_Quoc_Tich",            "Text_Quoc_Tich",            lix, y, iw);
            y = top + (int)(4 * step); O(form, "Title_So_Dien_Thoai",        "Text_So_Dien_Thoai",        lix, y, iw);
            y = top + (int)(5 * step);
            Nhan(form, "Title_Gioi_Tinh", lix, y + 6);
            var rNam = Tim(form, "Radio_Nam"); if (rNam != null) rNam.Location = new Point(lix + 170, y + 4);
            var rNu  = Tim(form, "Radio_Nu");  if (rNu  != null) rNu.Location  = new Point(lix + 320, y + 4);

            // --- Cột phải: phòng & ngày ---
            y = top + (int)(0 * step); O(form, "Title_Loai_Phong",            "combo_box_Loai_Phong",      rix, y, iw);
            y = top + (int)(1 * step); O(form, "Title_Ma_Phong",              "combo_box_So_Phong",        rix, y, iw);
            y = top + (int)(2 * step); O(form, "Title_Ngay_Nhan_Phong",       "date_time_Ngay_Nhan_Phong", rix, y, iw);
            y = top + (int)(3 * step); O(form, "Title_Ngay_Tra_Phong_Du_Kien","date_time_Ngay_Tra_Du_Kien",rix, y, iw);
            y = top + (int)(4 * step); O(form, "Title_Tien_Coc",              "Text_Tien_Coc",             rix, y, iw);
            y = top + (int)(5 * step);
            Nhan(form, "Title_So_Phong_Da_Dat", rix, y);
            var txSP = Tim(form, "Text_So_Phong_Da_Dat"); if (txSP != null) { txSP.Location = new Point(rix, y + 34); txSP.Width = iw - 175; }
            var btAdd = Tim(form, "btt_Them_Phong"); if (btAdd != null) { btAdd.Location = new Point(rix + iw - 160, y + 30); btAdd.Size = new Size(160, 42); }

            var sub = Tim(form, "Submit_Tao_Phieu_Dat_Phong");
            if (sub != null) { sub.Size = new Size(400, 58); sub.Location = new Point((W - 400) / 2, topY + cardH + 14); }
        }

        // ================= FORM TẠO PHIẾU SỬ DỤNG DỊCH VỤ =================
        private static void Tao_Phieu_Dich_Vu(Form form) {
            form.ClientSize = new Size(1240, 920);   // phóng to cho thoáng
            Can_Giua(form);
            int M = 28, W = form.ClientSize.Width, H = form.ClientSize.Height;
            Tieu_De_Bang(form, "Tỉtle_Tao_Phieu_Su_Du_Dich_Vu", 66);
            int topY = 66 + M;

            // Card nhập thông tin (cao để các hàng giãn xa)
            int inH = 420;
            The_Add(form, M, topY, W - 2 * M, inH);
            Muc_Add(form, "📋   THÔNG TIN DỊCH VỤ", M, topY, W - 2 * M);

            int c1 = M + 32, c2 = W / 2 + 16;
            int colW = W / 2 - M - 48;             // ô rộng gần nửa form
            int top = topY + 70;
            double step = (inH - 70 - 30) / 3.0;   // 3 hàng dàn đều, giãn xa

            // Hàng A (full): mã phiếu/phòng
            int yA = top;
            Nhan(form, "Nhap_CCCD_MKH_MPTP_MP", c1, yA);
            var txTT = Tim(form, "Text_Box_Thong_Tin"); if (txTT != null) { txTT.Location = new Point(c1, yA + 40); txTT.Width = W - 2 * M - 64; }
            // Hàng B: chọn dịch vụ | đơn giá
            int yB = top + (int)step;
            O(form, "Chon_Dich_Vu",  "Combo_Box_Chon_Dich_Vu",  c1, yB, colW);
            O(form, "Don_Gia_Rieng", "Text_Box_Don_Gia_Rieng",  c2, yB, colW);
            // Hàng C: số lượng | ngày
            int yC = top + (int)(2 * step);
            O(form, "So_Luong",     "Text_Box_So_Luong",        c1, yC, 260);
            O(form, "Ngay_Su_Dung", "date_time_ngay_su_dung",   c2, yC, colW);

            // Card danh sách đã chọn
            int listTop = topY + inH + M;
            int listH = H - listTop - M - 100;
            The_Add(form, M, listTop, W - 2 * M, listH);
            Muc_Add(form, "🧾   CÁC DỊCH VỤ ĐÃ CHỌN", M, listTop, W - 2 * M);
            var lbCac = Tim(form, "Cac_Dich_Vu_Da_Chon"); if (lbCac != null) lbCac.Visible = false;
            var txList = Tim(form, "Text_Box_So_Dich_Vu_Da_Chon");
            if (txList != null) { txList.Location = new Point(M + 28, listTop + 54); txList.Size = new Size(W - 2 * M - 56, listH - 74); }

            // Nút Thêm / Submit
            int btnY = listTop + listH + M;
            var them = Tim(form, "Btt_Them_Dich_Vu"); if (them != null) { them.Size = new Size(360, 60); them.Location = new Point(W / 2 - 380, btnY); }
            var sub = Tim(form, "Btt_Submit");        if (sub != null)  { sub.Size = new Size(360, 60);  sub.Location = new Point(W / 2 + 20, btnY); }
        }

        // ================= FORM QUẢN LÝ PHIẾU SỬ DỤNG DỊCH VỤ =================
        private static void Quan_Ly_Dich_Vu(Form form) {
            form.Text = "Quản Lý Phiếu Sử Dụng Dịch Vụ";   // tên trên thanh tiêu đề cho đẹp
            form.WindowState = FormWindowState.Maximized;    // full screen
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            // Tiêu đề -> dải băng navy-gold
            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            int searchH = 470;                 // vùng tìm kiếm 5 hàng -> cao, dàn đều
            int gridH = Math.Max(240, H - topY - searchH - M * 2);

            // Bảng ở trên, cột trải đều kín ngang
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;   // cột tự chia đều hết bề ngang
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);
            }

            // Thẻ trắng chứa vùng tìm kiếm + thao tác
            int areaTop = topY + gridH + M;
            The_Add(form, M, areaTop, W - M * 2, searchH);

            int colButW = 400;
            int bx = W - M - 28 - colButW;     // cột nút thao tác bên phải

            Muc_Add(form, "🔍   TÌM KIẾM PHIẾU", M, areaTop, bx - M - 40);
            Muc_Add(form, "⚙   THAO TÁC", bx, areaTop, colButW);

            // 5 hàng tìm kiếm: nhãn | ô nhập (kéo dài) | nút — TO & dàn đều cho dễ nhìn khi thuyết trình
            int sx = M + 36;
            int sectionRight = bx - 56;                 // mép phải vùng tìm kiếm
            int btnW = 210, btnH = 62;
            int txX = sx + 340;                         // ô nhập bắt đầu sau nhãn
            int btnX = sectionRight - btnW;             // nút sát mép phải vùng tìm
            int txW = Math.Max(320, btnX - 32 - txX);   // ô nhập kéo dài lấp chỗ trống

            int rowTop = areaTop + 96, rowBot = areaTop + searchH - 56;
            double rstep = (rowBot - rowTop) / 4.0;      // 5 hàng dàn đều khắp card

            string[] lbls = { "Tim_Theo_Phieu_Dat_Phong", "Tim_Theo_Ma_Phong", "Tìm_Theo_Ma_Nhan_Vien", "Tim_Theo_Ma_Khach_Hang", "Tim_Theo_CCCD" };
            string[] txts = { "Text_Box_Tim_Theo_Phieu_Dat_Phong", "Text_Box_Tim_Theo_Ma_Phong", "Text_Box_Tim_Theo_Ma_Nhan_Vien", "Text_Box_Tim_Theo_Ma_Khach_Hang", "Text_Box_Tim_Theo_CCCD" };
            string[] btns = { "Btt_Search_Theo_Phieu_Dat_Phong", "Btt_Search_Theo_Ma_Phong", "Btt_Search_Theo_Ma_Nhan_Vien", "Btt_Search_Theo_Ma_Khach_Hang", "Btt_Search_Theo_CCCD" };
            for (int i = 0; i < 5; i++) {
                int y = rowTop + (int)(i * rstep);
                var lb = Tim(form, lbls[i]); var tx = Tim(form, txts[i]); var bt = Tim(form, btns[i]);
                if (lb != null) { lb.AutoSize = true; lb.RightToLeft = RightToLeft.No; lb.Font = new Font("Segoe UI", 15F, FontStyle.Bold); lb.Location = new Point(sx, y + 12); }
                if (tx != null) { tx.Font = new Font("Segoe UI", 17F); tx.Location = new Point(txX, y); tx.Width = txW; }
                if (bt != null) { bt.Location = new Point(btnX, y - 6); bt.Size = new Size(btnW, btnH); }
            }

            // Cột thao tác: Làm mới + Xóa (TO cho dễ bấm & nhìn)
            var lamMoi = Tim(form, "Btt_Lam_Moi"); var xoa = Tim(form, "Xoa_Phieu");
            if (lamMoi != null) { lamMoi.Location = new Point(bx, rowTop);       lamMoi.Size = new Size(colButW, 84); }
            if (xoa    != null) { xoa.Location    = new Point(bx, rowTop + 108); xoa.Size    = new Size(colButW, 84); }
        }

        // ================= FORM TẠO PHIẾU LẮP ĐẶT =================
        private static void Tao_Phieu_Lap_Dat(Form form) {
            form.Text = "Tạo Phiếu Lắp Đặt";
            form.ClientSize = new Size(1200, 840);     // phóng to: 2 cột
            Can_Giua(form);
            int M = 28, W = form.ClientSize.Width, H = form.ClientSize.Height;

            // Tiêu đề -> dải băng navy-gold
            Tieu_De_Bang(form, "Title", 66);
            int topY = 66 + M;

            // 2 thẻ: trái = nhập liệu, phải = tiện nghi đã chọn
            int cardW = (W - 3 * M) / 2;
            int cardH = H - topY - M - 100;            // chừa chỗ nút Lưu
            int lX = M, rX = 2 * M + cardW;
            The_Add(form, lX, topY, cardW, cardH);
            The_Add(form, rX, topY, cardW, cardH);
            Muc_Add(form, "📋   THÔNG TIN LẮP ĐẶT", lX, topY, cardW);
            Muc_Add(form, "🧾   TIỆN NGHI ĐÃ CHỌN", rX, topY, cardW);

            // --- Cột trái: 5 ô nhập + nút Thêm ---
            int lix = lX + 36, iw = cardW - 72;
            int top = topY + 80;
            double step = (cardH - 80 - 90) / 5.0;     // 5 hàng, chừa chỗ nút Thêm cuối card

            int y = top + (int)(0 * step); O(form, "Loai_Phong",   "Combo_Box_Loai_Phong",   lix, y, iw);
            y = top + (int)(1 * step);     O(form, "Ma_Phong",     "Combo_Box_Ma_Phong",     lix, y, iw);
            y = top + (int)(2 * step);     O(form, "Tien_Nghi",    "Combo_Box_Tien_Nghi",    lix, y, iw);
            y = top + (int)(3 * step);     O(form, "So_Luong",     "Text_Box_So_Luong",      lix, y, iw);
            y = top + (int)(4 * step);     O(form, "Ngay_Lap_Dat", "Date_Time_Ngay_Lap_Dat", lix, y, iw);

            var them = Tim(form, "Btt_Them_Tien_Nghi");
            if (them != null) { them.Size = new Size(iw, 52); them.Location = new Point(lix, topY + cardH - 68); }

            // --- Cột phải: ô hiển thị đã chọn + nút Xóa tất cả dưới cùng ---
            if (Tim(form, "Text_Box_Tien_Nghi_Da_Chon") is TextBox tb) {
                tb.Multiline = true;
                tb.ScrollBars = ScrollBars.Vertical;
                tb.Font = new Font("Segoe UI", 13F);           // chữ to dễ đọc khi thuyết trình
                tb.Location = new Point(rX + 28, topY + 64);
                tb.Size = new Size(cardW - 56, cardH - 148);   // chừa chỗ nút Xóa
                tb.Tag = "giao_dien_bo_qua";                    // giữ nền trắng, khỏi tô đè
                tb.BackColor = Giao_Dien.Trang;
                tb.BorderStyle = BorderStyle.FixedSingle;
            }
            var xoaDs = Tim(form, "Xoa_Tien_Nghi_Da_Chon");
            if (xoaDs != null) {                                // name chứa "xoa" -> tự tô ĐỎ
                xoaDs.Size = new Size(cardW - 56, 52);
                xoaDs.Location = new Point(rX + 28, topY + cardH - 68);
            }

            // --- Submit: giữa dưới cùng ---
            var sub = Tim(form, "Btt_Submit");
            if (sub != null) {
                sub.Text = "Lưu phiếu lắp đặt";
                sub.Size = new Size(400, 60);
                sub.Location = new Point((W - 400) / 2, topY + cardH + 20);
            }
        }

        // ================= FORM QUẢN LÝ PHIẾU LẮP ĐẶT =================
        private static void Quan_Ly_Lap_Dat(Form form) {
            form.Text = "Quản Lý Phiếu Lắp Đặt";
            form.WindowState = FormWindowState.Maximized;    // full screen
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            // Tiêu đề -> dải băng navy-gold
            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            int searchH = 420;                 // vùng tìm kiếm 4 hàng -> cao, dàn đều
            int gridH = Math.Max(240, H - topY - searchH - M * 2);

            // Bảng ở trên, cột trải đều kín ngang
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;   // cột chia hết ngang
                grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;        // cho chữ XUỐNG DÒNG -> khỏi cắt
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;     // hàng tự cao theo nội dung
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);

                // cột "Tien_Nghi" dài -> cho rộng hơn (gắn vào DataBindingComplete để chạy lại mỗi lần search)
                grid.DataBindingComplete -= Cot_Tien_Nghi_Rong;
                grid.DataBindingComplete += Cot_Tien_Nghi_Rong;
                Cot_Tien_Nghi_Rong(grid, null);
            }

            // Thẻ trắng chứa vùng tìm kiếm + thao tác
            int areaTop = topY + gridH + M;
            The_Add(form, M, areaTop, W - M * 2, searchH);

            int colButW = 400;
            int bx = W - M - 28 - colButW;     // cột nút thao tác bên phải

            Muc_Add(form, "🔍   TÌM KIẾM PHIẾU", M, areaTop, bx - M - 40);
            Muc_Add(form, "⚙   THAO TÁC", bx, areaTop, colButW);

            // 4 hàng tìm: nhãn | ô nhập (kéo dài) | nút — TO & dàn đều
            int sx = M + 36;
            int sectionRight = bx - 56;
            int btnW = 210, btnH = 62;
            int txX = sx + 360;
            int btnX = sectionRight - btnW;
            int txW = Math.Max(300, btnX - 32 - txX);

            int rowTop = areaTop + 96, rowBot = areaTop + searchH - 56;
            double rstep = (rowBot - rowTop) / 3.0;      // 4 hàng dàn đều khắp card

            string[] lbls = { "Ma_Phong", "Ma_Nhan_Vien", "Ma_Phieu_Lap_Dat", "Ngay_Lap_Dat" };
            string[] inps = { "Text_Box_Ma_Phong", "Text_Box_Ma_Nhan_Vien", "Text_Box_Ma_Phieu", "Date_Time_Lap_Dat" };
            string[] btns = { "Btt_Search_Ma_Phong", "Btt_Search_Ma_Nhan_Vien", "Btt_Search_Ma_Phieu", "Btt_Search_Date_Time" };
            for (int i = 0; i < 4; i++) {
                int y = rowTop + (int)(i * rstep);
                var lb = Tim(form, lbls[i]); var tx = Tim(form, inps[i]); var bt = Tim(form, btns[i]);
                if (lb != null) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 15F, FontStyle.Bold); lb.Location = new Point(sx, y + 12); }
                if (tx != null) { tx.Font = new Font("Segoe UI", 16F); tx.Location = new Point(txX, y); tx.Width = txW; }
                if (bt != null) { bt.Location = new Point(btnX, y - 6); bt.Size = new Size(btnW, btnH); }
            }

            // Cột thao tác: Tạo phiếu mới (trên) + Xóa (dưới) — TO cho dễ bấm
            var tao = Tim(form, "Btt_Tao_Phieu");
            var xoa = Tim(form, "Btt_Xoa");
            if (tao != null) { tao.Location = new Point(bx, rowTop);       tao.Size = new Size(colButW, 100); }
            if (xoa != null) { xoa.Location = new Point(bx, rowTop + 124); xoa.Size = new Size(colButW, 100); }  // tên chứa "Xoa" -> tự đỏ
        }

        // Cột chứa "Tien_Nghi" (Tien_Nghi / Cac_Tien_Nghi_Hong) nội dung dài -> cho rộng gấp ~3 cột khác
        private static void Cot_Tien_Nghi_Rong(object sender, DataGridViewBindingCompleteEventArgs e) {
            var g = (DataGridView)sender;
            foreach (DataGridViewColumn c in g.Columns)
                if (c.Name.Contains("Tien_Nghi")) c.FillWeight = 300;
        }

        // ================= FORM QUẢN LÝ PHIẾU ĐỀN BÙ =================
        private static void Quan_Ly_Den_Bu(Form form) {
            form.Text = "Quản Lý Phiếu Đền Bù";
            form.WindowState = FormWindowState.Maximized;    // full screen
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            // Tiêu đề -> dải băng navy-gold
            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            int searchH = 420;                 // vùng tìm kiếm 4 hàng
            int gridH = Math.Max(240, H - topY - searchH - M * 2);

            // Bảng ở trên, cột trải đều kín ngang
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;   // cột chia hết ngang
                grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;        // chữ xuống dòng -> khỏi cắt
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;     // hàng tự cao
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);

                // cột tiện nghi dài -> rộng hơn (gắn vào DataBindingComplete để chạy lại mỗi lần search)
                grid.DataBindingComplete -= Cot_Tien_Nghi_Rong;
                grid.DataBindingComplete += Cot_Tien_Nghi_Rong;
                Cot_Tien_Nghi_Rong(grid, null);
            }

            // Thẻ trắng chứa vùng tìm kiếm + thao tác
            int areaTop = topY + gridH + M;
            The_Add(form, M, areaTop, W - M * 2, searchH);

            int colButW = 400;
            int bx = W - M - 28 - colButW;     // cột nút thao tác bên phải

            Muc_Add(form, "🔍   TÌM KIẾM PHIẾU", M, areaTop, bx - M - 40);
            Muc_Add(form, "⚙   THAO TÁC", bx, areaTop, colButW);

            // 4 hàng tìm: nhãn | ô nhập (kéo dài) | nút — TO & dàn đều
            int sx = M + 36;
            int sectionRight = bx - 56;
            int btnW = 210, btnH = 62;
            int txX = sx + 360;
            int btnX = sectionRight - btnW;
            int txW = Math.Max(300, btnX - 32 - txX);

            int rowTop = areaTop + 96, rowBot = areaTop + searchH - 56;
            double rstep = (rowBot - rowTop) / 3.0;      // 4 hàng dàn đều khắp card

            string[] lbls = { "Ma_Phieu", "Ma_Nhan_Vien", "Ma_Phieu_Dat_Phong", "Ngay_Lap_Phieu" };
            string[] inps = { "Text_Box_Ma_Phieu_Den_Bu", "Text_Box_Ma_Nhan_Vien", "Text_Box_Ma_Phieu_Dat_Phong", "Date_Time_Ngay_Tao" };
            string[] btns = { "Btt_Search_Ma_Phieu_Den_Bu", "Btt_Search_Ma_Nhan_Vien", "Btt_Search_Ma_Phieu_Dat_Phong", "Btt_Search_Date_Time" };
            for (int i = 0; i < 4; i++) {
                int y = rowTop + (int)(i * rstep);
                var lb = Tim(form, lbls[i]); var tx = Tim(form, inps[i]); var bt = Tim(form, btns[i]);
                if (lb != null) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 15F, FontStyle.Bold); lb.Location = new Point(sx, y + 12); }
                if (tx != null) { tx.Font = new Font("Segoe UI", 16F); tx.Location = new Point(txX, y); tx.Width = txW; }
                if (bt != null) { bt.Location = new Point(btnX, y - 6); bt.Size = new Size(btnW, btnH); }
            }

            // Cột thao tác: 3 nút dọc — Làm Mới (trên) | Tạo Phiếu Mới (giữa) | Xóa (dưới, tự đỏ)
            int bH = 92, gap = 16;
            var lam_moi = Tim(form, "Btt_Lam_Moi");
            var tao     = Tim(form, "Btt_Tao_Phieu_Moi");
            var xoa     = Tim(form, "Btt_Xoa");
            if (lam_moi != null) { lam_moi.Location = new Point(bx, rowTop);                  lam_moi.Size = new Size(colButW, bH); }
            if (tao != null)     { tao.Location     = new Point(bx, rowTop + (bH + gap));     tao.Size     = new Size(colButW, bH); }
            if (xoa != null)     { xoa.Location     = new Point(bx, rowTop + 2 * (bH + gap)); xoa.Size     = new Size(colButW, bH); }  // tên chứa "Xoa" -> tự đỏ
        }

        // ================= FORM QUẢN LÝ HÓA ĐƠN (read-only, chỉ tra cứu) =================
        private static void Quan_Ly_Hoa_Don(Form form) {
            form.Text = "Quản Lý Hóa Đơn";
            form.WindowState = FormWindowState.Maximized;    // full screen
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            // Tiêu đề -> dải băng navy-gold
            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            int searchH = 420;                 // vùng tìm kiếm 4 hàng
            int gridH = Math.Max(240, H - topY - searchH - M * 2);

            // Bảng ở trên, cột trải đều kín ngang
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.ReadOnly = true;                              // chỉ xem, không sửa
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);
            }

            // Thẻ trắng chứa vùng tìm kiếm (full ngang, KHÔNG có cột thao tác vì read-only)
            int areaTop = topY + gridH + M;
            The_Add(form, M, areaTop, W - 2 * M, searchH);
            Muc_Add(form, "🔍   TÌM KIẾM HÓA ĐƠN", M, areaTop, W - 2 * M);

            // 4 hàng tìm: nhãn | ô nhập | nút — TO & dàn đều
            int sx = M + 40;
            int btnW = 200, btnH = 60;
            int txX = sx + 340;
            int txW = 380;
            int btnX = txX + txW + 40;

            int rowTop = areaTop + 96, rowBot = areaTop + searchH - 56;
            double rstep = (rowBot - rowTop) / 3.0;      // 4 hàng dàn đều

            string[] lbls = { "Ma_Hoa_Don", "Ma_Nhan_Vien", "Ma_Khach_Hang", "CCCD" };
            string[] inps = { "Text_Box_Ma_Hoa_Don", "Text_Box_Ma_Nhan_Vien", "Text_Box_Ma_Khach_Hang", "Text_Box_CCCD" };
            string[] btns = { "Btt_Search_Ma_Hoa_Don", "Btt_Search_Ma_Nhan_Vien", "Btt_Search_Ma_Khach_Hang", "Btt_Search_CCCD" };
            for (int i = 0; i < 4; i++) {
                int y = rowTop + (int)(i * rstep);
                var lb = Tim(form, lbls[i]); var tx = Tim(form, inps[i]); var bt = Tim(form, btns[i]);
                if (lb != null) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 15F, FontStyle.Bold); lb.Location = new Point(sx, y + 12); }
                if (tx != null) { tx.Font = new Font("Segoe UI", 16F); tx.Location = new Point(txX, y); tx.Width = txW; }
                if (bt != null) { bt.Location = new Point(btnX, y - 4); bt.Size = new Size(btnW, btnH); }
            }

            // Nút "Tạo Hóa Đơn Mới": bên phải vùng tìm, to & nổi bật (gold)
            var tao = Tim(form, "Tao_Hoa_Don");
            if (tao != null) {
                int taoW = 320, taoH = 92;
                tao.Size = new Size(taoW, taoH);
                tao.Location = new Point(W - M - 48 - taoW, areaTop + (searchH - taoH) / 2);
                tao.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            }
        }

        // ================= FORM QUẢN LÝ KHÁCH HÀNG (Xem + Tìm + Sửa) =================
        private static void Quan_Ly_Khach_Hang(Form form) {
            form.Text = "Quản Lý Khách Hàng";
            form.WindowState = FormWindowState.Maximized;
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            int botH = 564;                       // vùng dưới: tìm (100) + M + sửa (440)
            int gridH = Math.Max(220, H - topY - botH - M * 2);

            // Bảng khách hàng ở trên, trải kín ngang
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.ReadOnly = true;
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);
            }

            // --- Thẻ TÌM KIẾM (1 hàng) ---
            int searchTop = topY + gridH + M;
            int searchH = 100;
            The_Add(form, M, searchTop, W - 2 * M, searchH);
            Muc_Add(form, "🔍   TÌM KIẾM", M, searchTop, W - 2 * M);

            int sRow = searchTop + 50;
            if (Tim(form, "MaKH_CCCD_TenKH") is Label lbTim) {
                lbTim.AutoSize = true;
                lbTim.Text = "Tìm (Mã / Tên / CCCD):";          // rút gọn -> khỏi tràn đè ô
                lbTim.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                lbTim.Location = new Point(M + 36, sRow + 6);
            }
            var txTim = Tim(form, "Text_Box_Input");
            var btTim = Tim(form, "Btt_Search");
            if (txTim != null) { txTim.Font = new Font("Segoe UI", 15F); txTim.Location = new Point(M + 330, sRow); txTim.Width = 430; }
            if (btTim != null) { btTim.Location = new Point(M + 790, sRow - 4); btTim.Size = new Size(170, 46); }

            // --- Thẻ SỬA THÔNG TIN (cao cố định 440 -> không tràn đáy màn hình) ---
            int editTop = searchTop + searchH + M;
            int editH = 440;
            The_Add(form, M, editTop, W - 2 * M, editH);
            Muc_Add(form, "✏️   SỬA THÔNG TIN KHÁCH HÀNG", M, editTop, W - 2 * M);

            int fx = M + 60;              // nhãn
            int tx = fx + 220;           // ô nhập
            int txW = 430;
            int rowTop = editTop + 72;
            int rstep = 56;              // 5 hàng khít, không tràn

            // 5 hàng: Tên / CCCD / SĐT / Giới Tính (radio) / Quốc Tịch
            string[] lbls = { "Ten_Khach_Hang", "CCCD", "So_Dien_Thoai", "Gioi_Tinh", "Quoc_Tich" };
            string[] inps = { "Text_Box_Ten_Khach_Hang", "Text_Box_CCCD", "Text_Box_So_Dien_Thoai", null, "Text_Box_Quoc_Tich" };
            for (int i = 0; i < 5; i++) {
                int y = rowTop + i * rstep;
                var lb = Tim(form, lbls[i]);
                if (lb != null) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 13F, FontStyle.Bold); lb.Location = new Point(fx, y + 4); }
                if (inps[i] != null) {
                    var t = Tim(form, inps[i]);
                    if (t != null) { t.Font = new Font("Segoe UI", 14F); t.Location = new Point(tx, y); t.Width = txW; }
                }
            }
            // Giới tính: 2 radio ở hàng index 3
            int gy = rowTop + 3 * rstep;
            var rNam = Tim(form, "Radio_Nam");
            var rNu = Tim(form, "Radio_Nu");
            if (rNam != null) { rNam.AutoSize = true; rNam.Font = new Font("Segoe UI", 13F); rNam.Location = new Point(tx, gy + 2); }
            if (rNu != null) { rNu.AutoSize = true; rNu.Font = new Font("Segoe UI", 13F); rNu.Location = new Point(tx + 140, gy + 2); }

            // Nút Sửa: to, canh phải giữa thẻ -> lấp khoảng trống bên phải
            var btSua = Tim(form, "Btt_Sua");
            if (btSua != null) {
                btSua.Size = new Size(300, 90);
                btSua.Location = new Point(W - M - 80 - 300, editTop + editH / 2 - 45);
                btSua.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            }
        }

        // ================= FORM XUẤT HÓA ĐƠN =================
        private static void Hoa_Don(Form form) {
            form.Text = "Xuất Hóa Đơn";
            form.ClientSize = new Size(1120, 680);
            Can_Giua(form);
            int M = 28, W = form.ClientSize.Width, H = form.ClientSize.Height;

            // Tiêu đề -> dải băng navy-gold
            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            // Thẻ tìm kiếm: nhãn CCCD | ô | nút Search
            int searchCardH = 112;
            The_Add(form, M, topY, W - 2 * M, searchCardH);
            Muc_Add(form, "🔍   TÌM KHÁCH THEO CCCD", M, topY, W - 2 * M);

            int rowY = topY + 56;
            var lb = Tim(form, "CCCD");
            if (lb != null) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 14F, FontStyle.Bold); lb.Location = new Point(M + 36, rowY + 6); }
            var tx = Tim(form, "Text_Box_CCCD");
            if (tx != null) { tx.Font = new Font("Segoe UI", 15F); tx.Location = new Point(M + 200, rowY); tx.Width = 320; }
            var btS = Tim(form, "Btt_Search");
            if (btS != null) { btS.Location = new Point(M + 548, rowY - 4); btS.Size = new Size(160, 46); }

            // Grid ở giữa (lớn, trải ngang)
            int gridY = topY + searchCardH + M;
            int submitH = 68;
            int gridH = H - gridY - submitH - M * 2;
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;   // click là chọn cả dòng
                grid.MultiSelect = true;                                        // chọn nhiều phiếu
                grid.ReadOnly = true;
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, gridY);
                grid.Size = new Size(W - 2 * M, gridH);
            }

            // Nút Xuất Hóa Đơn: dưới phải, to & nổi bật (gold)
            var btSub = Tim(form, "Btt_Submit");
            if (btSub != null) {
                btSub.Size = new Size(300, submitH);
                btSub.Location = new Point(W - M - 300, gridY + gridH + M - 8);
                btSub.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            }
        }

        // ================= FORM TẠO PHIẾU ĐỀN BÙ (nhỏ gọn) =================
        private static void Phieu_Den_Bu(Form form) {
            form.Text = "Tạo Phiếu Đền Bù";
            form.ClientSize = new Size(900, 620);   // nhỏ gọn, 1 ô + 1 nút + list
            Can_Giua(form);
            int M = 28, W = form.ClientSize.Width, H = form.ClientSize.Height;

            // Tiêu đề -> dải băng navy-gold
            Tieu_De_Bang(form, "Title", 66);
            int topY = 66 + M;

            // 1 thẻ bao hết
            int cardX = M, cardY = topY, cardW = W - 2 * M, cardH = H - topY - M;
            The_Add(form, cardX, cardY, cardW, cardH);
            Muc_Add(form, "📋   TẠO PHIẾU ĐỀN BÙ", cardX, cardY, cardW);

            int inX = cardX + 28;
            int rowY = cardY + 72;

            // Hàng nhập: nhãn | ô | nút
            var lb = Tim(form, "Ma_Phieu_Tao_Phong");
            if (lb != null) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 12F, FontStyle.Bold); lb.Location = new Point(inX, rowY + 8); }

            var tx = Tim(form, "Text_Box_Ma_Phieu_Tao_Phong");
            if (tx != null) { tx.Font = new Font("Segoe UI", 13F); tx.Location = new Point(inX + 200, rowY); tx.Width = 230; }

            var bt = Tim(form, "Btt_Phieu_Tao_Phong");
            if (bt != null) { bt.Location = new Point(inX + 450, rowY - 4); bt.Size = new Size(330, 44); }

            // Ô list tiện nghi hư: lấp phần còn lại của card
            if (Tim(form, "Text_Box_List_Tien_Nghi_Hong") is TextBox list) {
                list.Multiline = true;
                list.ScrollBars = ScrollBars.Vertical;
                list.Font = new Font("Consolas", 11F);   // mono -> cột thẳng hàng
                list.Location = new Point(inX, rowY + 64);
                list.Size = new Size(cardW - 56, cardH - (rowY + 64 - cardY) - 24);
                list.Tag = SKIP;
                list.BackColor = Giao_Dien.Trang;
                list.BorderStyle = BorderStyle.FixedSingle;
            }
        }
    }
}
