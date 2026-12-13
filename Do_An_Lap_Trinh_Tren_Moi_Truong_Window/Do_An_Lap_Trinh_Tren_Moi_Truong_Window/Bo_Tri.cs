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
                case "Form_Quan_Ly_Phong":           Quan_Ly_Phong(form);     return true;
                case "Tao_Phong":                    Tao_Phong(form);         return true;
                case "Form_Quan_Ly_Tien_Nghi":       Quan_Ly_Tien_Nghi(form); return true;
                case "Form_Them_Tien_Nghi":          Them_Tien_Nghi(form);    return true;
                case "Form_Quan_Ly_Khu_Vuc":         Quan_Ly_Khu_Vuc(form);   return true;
                case "Form_Thong_Ke":                Thong_Ke(form);          return true;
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
            form.ClientSize = new Size(1200, 900);     // phóng to: 2 cột (thêm hàng Hành Động)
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

            // --- Cột trái: hàng Hành Động (radio) + 5 ô nhập + nút Thêm ---
            int lix = lX + 36, iw = cardW - 72;
            int top = topY + 80;
            double step = (cardH - 80 - 90) / 6.0;     // 6 hàng (thêm Hành Động), chừa chỗ nút Thêm cuối card

            // Hàng 0: Hành Động — tái dùng label "Hanh_Dong_T" có sẵn trong Designer + 2 radio ngang
            int y = top + (int)(0 * step);
            if (Tim(form, "Hanh_Dong_T") is Label lblHD) {
                lblHD.Text = "Hành động:";
                lblHD.AutoSize = true;
                lblHD.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                lblHD.ForeColor = Giao_Dien.Navy;
                lblHD.BackColor = Giao_Dien.Trang;
                lblHD.Location = new Point(lix, y + 6);
                lblHD.Tag = SKIP;
                lblHD.BringToFront();
            }
            if (Tim(form, "Radio_Lap") is RadioButton rLap) { rLap.AutoSize = true; rLap.Font = new Font("Segoe UI", 14F); rLap.BackColor = Giao_Dien.Trang; rLap.Location = new Point(lix + 180, y + 4); }
            if (Tim(form, "Radio_Go")  is RadioButton rGo)  { rGo.AutoSize = true;  rGo.Font = new Font("Segoe UI", 14F);  rGo.BackColor = Giao_Dien.Trang;  rGo.Location = new Point(lix + 310, y + 4); }

            y = top + (int)(1 * step); O(form, "Loai_Phong",   "Combo_Box_Loai_Phong",   lix, y, iw);
            y = top + (int)(2 * step); O(form, "Ma_Phong",     "Combo_Box_Ma_Phong",     lix, y, iw);
            y = top + (int)(3 * step); O(form, "Tien_Nghi",    "Combo_Box_Tien_Nghi",    lix, y, iw);
            y = top + (int)(4 * step); O(form, "So_Luong",     "Text_Box_So_Luong",      lix, y, iw);
            y = top + (int)(5 * step); O(form, "Ngay_Lap_Dat", "Date_Time_Ngay_Lap_Dat", lix, y, iw);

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

        // Co chiều cao grid về ĐÚNG bội số hàng (đo chiều cao hàng + header THẬT lúc Shown,
        // sau khi To_Mau đã chạy) -> hàng cuối không bị cắt nửa. Có thể hở 1 chút ở đáy (chấp nhận).
        private static void Snap_Grid(Form form, DataGridView g) {
            form.Shown += (s, e) => {
                if (g.IsDisposed) return;
                int rH = 46, hH = 56, stride = rH + 1;   // 1px cho đường kẻ ngang giữa hàng
                // ép cứng chiều cao hàng + header để tính chính xác (chạy sau To_Mau)
                g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                g.ColumnHeadersHeight = hH;
                g.RowTemplate.Height = rH;
                foreach (DataGridViewRow r in g.Rows) r.Height = rH;
                int rows = Math.Max(1, (g.Height - hH) / stride);   // số hàng vừa khít
                g.Height = hH + rows * stride;                       // co grid -> không ló hàng kế
            };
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

        // ================= FORM QUẢN LÝ PHÒNG (Lọc + Xem + Thêm + Sửa giá/số người) =================
        private static void Quan_Ly_Phong(Form form) {
            form.Text = "Quản Lý Phòng";
            form.WindowState = FormWindowState.Maximized;
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            int filterH = 310, editH = 150;
            int botH = filterH + M + editH;
            int gridH = Math.Max(200, H - topY - botH - M * 2);

            // Bảng phòng ở trên, cột trải đều kín ngang
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.ReadOnly = true;
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);
            }

            // ===== Thẻ LỌC (6 điều kiện: 3 cột x 2 hàng) =====
            int fTop = topY + gridH + M;
            The_Add(form, M, fTop, W - 2 * M, filterH);
            Muc_Add(form, "🔍   LỌC PHÒNG", M, fTop, W - 2 * M);

            int innerL = M + 40, innerR = W - M - 40, gap = 40;
            int colW = (innerR - innerL - 2 * gap) / 3;
            int c1 = innerL, c2 = c1 + colW + gap, c3 = c2 + colW + gap;
            int r1 = fTop + 62, r2 = r1 + 96;

            O(form, "Ma_Phong",          "Text_Box_Ma_Phong",          c1, r1, colW);
            O(form, "Ma_Khu_Vuc",        "Text_Box_Ma_Khu_Vuc",        c2, r1, colW);
            O(form, "Loai_Phong",        "Combo_Box_Loai_Phong",       c3, r1, colW);
            O(form, "Don_Gia_Theo_Ngay", "Text_Box_Don_Gia_Theo_Ngay", c1, r2, colW);
            O(form, "So_Nguoi_Toi_Da",   "Text_Box_So_Nguoi_Toi_Da",   c2, r2, colW);
            // Trạng thái: nhãn + 2 radio nằm ngang
            Nhan(form, "Trang_Thai", c3, r2);
            if (Tim(form, "Radio_Da_Dat") is RadioButton rDat) { rDat.AutoSize = true; rDat.Font = new Font("Segoe UI", 14F); rDat.Location = new Point(c3, r2 + 46); }
            if (Tim(form, "Radio_Trong") is RadioButton rTro) { rTro.AutoSize = true; rTro.Font = new Font("Segoe UI", 14F); rTro.Location = new Point(c3 + 150, r2 + 46); }

            // Ô nhập + nhãn TO lên cho dễ nhìn, lấp chỗ trống
            foreach (var n in new[] { "Text_Box_Ma_Phong", "Text_Box_Ma_Khu_Vuc", "Combo_Box_Loai_Phong", "Text_Box_Don_Gia_Theo_Ngay", "Text_Box_So_Nguoi_Toi_Da" }) {
                var ctl = Tim(form, n); if (ctl != null) ctl.Font = new Font("Segoe UI", 15F);
            }
            foreach (var n in new[] { "Ma_Phong", "Ma_Khu_Vuc", "Loai_Phong", "Don_Gia_Theo_Ngay", "So_Nguoi_Toi_Da", "Trang_Thai" }) {
                if (Tim(form, n) is Label lb) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 13F, FontStyle.Bold); }
            }

            // Nút Lọc + Tạo Phòng (góc phải dưới card)
            int btnY = r2 + 96;
            if (Tim(form, "Btt_Tao_Phong") is Button btTao) { btTao.Size = new Size(250, 58); btTao.Location = new Point(innerR - 250, btnY); }
            if (Tim(form, "Btt_Search") is Button btSea) { btSea.Text = "🔍  Lọc"; btSea.Size = new Size(250, 58); btSea.Location = new Point(innerR - 250 - 270, btnY); }

            // ===== Thẻ SỬA (chọn dòng rồi sửa giá / số người) =====
            int eTop = fTop + filterH + M;
            The_Add(form, M, eTop, W - 2 * M, editH);
            Muc_Add(form, "✏️   SỬA GIÁ / SỐ NGƯỜI  (chọn dòng trên bảng rồi sửa)", M, eTop, W - 2 * M);

            int ey = eTop + 82;                       // hàng ô nhập (chừa header)
            int btnW2 = 300;
            int btnX = W - M - 60 - btnW2;            // nút Sửa bên phải
            int fieldL = M + 50, fieldR = btnX - 50;
            int halfW = (fieldR - fieldL) / 2;
            int lblGap = 250;                         // chừa đủ cho nhãn dài "Đơn giá theo ngày"
            int boxW = Math.Max(200, halfW - lblGap - 20);
            // Cặp 1: Đơn giá
            if (Tim(form, "Sua_Gia_Theo_Ngay") is Label lg) { lg.AutoSize = true; lg.Font = new Font("Segoe UI", 13F, FontStyle.Bold); lg.Location = new Point(fieldL, ey + 8); }
            if (Tim(form, "Text_Box_Sua_Don_Gia_Theo_Ngay") is TextBox tg) { tg.Font = new Font("Segoe UI", 16F); tg.Location = new Point(fieldL + lblGap, ey); tg.Width = boxW; }
            // Cặp 2: Số người
            if (Tim(form, "Sua_So_Nguoi") is Label ls) { ls.AutoSize = true; ls.Font = new Font("Segoe UI", 13F, FontStyle.Bold); ls.Location = new Point(fieldL + halfW, ey + 8); }
            if (Tim(form, "Text_Box_Sua_So_Nguoi_Toi_Da") is TextBox ts) { ts.Font = new Font("Segoe UI", 16F); ts.Location = new Point(fieldL + halfW + lblGap, ey); ts.Width = boxW; }
            // Nút Sửa: thẳng hàng với ô nhập (căn giữa theo chiều dọc)
            if (Tim(form, "Btt_Sua") is Button btSua) {
                btSua.Size = new Size(btnW2, 64);
                btSua.Location = new Point(btnX, ey - 16);
                btSua.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            }
        }

        // ================= FORM TẠO PHÒNG (dialog nhỏ: chọn khu vực + nhập + Tạo) =================
        private static void Tao_Phong(Form form) {
            form.Text = "Tạo Phòng Mới";
            form.ClientSize = new Size(760, 560);     // cao hơn -> 3 hàng giãn, nhãn không bị đè
            Can_Giua(form);
            int M = 28, W = form.ClientSize.Width, H = form.ClientSize.Height;

            Tieu_De_Bang(form, "Title", 64);
            int topY = 64 + M;

            int cardH = H - topY - M - 92;     // chừa chỗ nút Tạo
            The_Add(form, M, topY, W - 2 * M, cardH);
            Muc_Add(form, "🏨   TẠO PHÒNG MỚI", M, topY, W - 2 * M);

            int lix = M + 48, iw = W - 2 * M - 96;
            int top = topY + 84;
            double step = (cardH - 84 - 30) / 3.0;    // 3 hàng dàn đều, cách xa
            int y = top + (int)(0 * step); O(form, "Ma_Khu_Vuc",        "Combo_Box_Ma_Khu_Vuc",       lix, y, iw);
            y = top + (int)(1 * step);     O(form, "Don_Gia_Theo_Ngay", "Text_Box_Don_Gia_Theo_Ngay", lix, y, iw);
            y = top + (int)(2 * step);     O(form, "So_Nguoi_Toi_Da",   "Text_Box_So_Nguoi_Toi_Da",   lix, y, iw);

            // Font to lên cho dễ nhìn
            foreach (var n in new[] { "Combo_Box_Ma_Khu_Vuc", "Text_Box_Don_Gia_Theo_Ngay", "Text_Box_So_Nguoi_Toi_Da" }) {
                var ctl = Tim(form, n); if (ctl != null) ctl.Font = new Font("Segoe UI", 15F);
            }
            foreach (var n in new[] { "Ma_Khu_Vuc", "Don_Gia_Theo_Ngay", "So_Nguoi_Toi_Da" }) {
                if (Tim(form, n) is Label lb) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 13F, FontStyle.Bold); }
            }

            if (Tim(form, "Btt_Tao") is Button tao) {
                tao.Size = new Size(360, 58);
                tao.Location = new Point((W - 360) / 2, topY + cardH + 18);
            }
        }

        // ================= FORM THÊM TIỆN NGHI (dialog nhỏ: Tên + Đơn giá + Lưu) =================
        private static void Them_Tien_Nghi(Form form) {
            form.Text = "Thêm Tiện Nghi";
            form.ClientSize = new Size(720, 440);
            Can_Giua(form);
            int M = 28, W = form.ClientSize.Width, H = form.ClientSize.Height;

            Tieu_De_Bang(form, "Title", 64);
            int topY = 64 + M;

            int cardH = H - topY - M - 92;     // chừa chỗ nút Lưu
            The_Add(form, M, topY, W - 2 * M, cardH);
            Muc_Add(form, "🧾   THÊM TIỆN NGHI MỚI", M, topY, W - 2 * M);

            int lix = M + 48, iw = W - 2 * M - 96;
            int top = topY + 84;
            double step = (cardH - 84 - 30) / 2.0;    // 2 hàng dàn đều
            int y = top + (int)(0 * step); O(form, "Ten_Tien_Nghi",  "Text_Box_Ten_Tien_Nghi",  lix, y, iw);
            y = top + (int)(1 * step);     O(form, "Don_Gia_Den_Bu", "Text_Box_Don_Gia_Den_Bu", lix, y, iw);

            foreach (var n in new[] { "Text_Box_Ten_Tien_Nghi", "Text_Box_Don_Gia_Den_Bu" }) {
                var ctl = Tim(form, n); if (ctl != null) ctl.Font = new Font("Segoe UI", 15F);
            }
            foreach (var n in new[] { "Ten_Tien_Nghi", "Don_Gia_Den_Bu" }) {
                if (Tim(form, n) is Label lb) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 13F, FontStyle.Bold); }
            }

            if (Tim(form, "Btt_Submit") is Button sub) {
                sub.Text = "Lưu tiện nghi";
                sub.Size = new Size(360, 58);
                sub.Location = new Point((W - 360) / 2, topY + cardH + 18);
            }
        }

        // ================= FORM QUẢN LÝ TIỆN NGHI (Lọc + Đánh dấu Tốt/Hỏng + Sửa + Xóa) =================
        private static void Quan_Ly_Tien_Nghi(Form form) {
            form.Text = "Quản Lý Tiện Nghi";
            form.WindowState = FormWindowState.Maximized;
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            int filterH = 300, editH = 150;
            int botH = filterH + M + editH;
            int gridH = Math.Max(200, H - topY - botH - M * 2);

            // ===== Bảng tiện nghi ở trên =====
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.MultiSelect = true;                 // chọn nhiều dòng cho nút Tốt/Hỏng/Xóa
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);
                Snap_Grid(form, grid);   // co về bội số hàng khi hiện -> khỏi cụt hàng cuối
            }

            // ===== Thẻ LỌC (trái) + THAO TÁC (cột nút phải) =====
            int fTop = topY + gridH + M;
            The_Add(form, M, fTop, W - 2 * M, filterH);

            int colButW = 360;
            int bx = W - M - 28 - colButW;               // cột nút bên phải

            Muc_Add(form, "🔍   LỌC TIỆN NGHI", M, fTop, bx - M - 40);
            Muc_Add(form, "⚙   THAO TÁC", bx, fTop, colButW);

            // Lọc: 2 cột x 3 hàng (Mã | Tên / Đơn giá | Mã phòng / Trạng thái lắp đặt | Tìm)
            int innerL = M + 40, gap = 40;
            int colW = (bx - 56 - innerL - gap) / 2;
            int c1 = innerL, c2 = c1 + colW + gap;
            int r1 = fTop + 64, r2 = r1 + 80, r3 = r2 + 80;

            O(form, "Ma_Tien_Nghi",          "Text_Box_Ma_Tien_Nghi",   c1, r1, colW);
            O(form, "Ten_Tien_Nghi",         "Text_Box_Ten_Tien_Nghi",  c2, r1, colW);
            O(form, "Don_Gia_Den_Bu_Toi_Da", "Text_Box_Don_Gia_Den_Bu", c1, r2, colW);
            O(form, "Ma_Phong",              "Text_Box_Ma_Phong",       c2, r2, colW);

            // Trạng thái lắp đặt: nhãn + 2 radio nằm ngang
            Nhan(form, "Tinh_Trang_Lap_Dat", c1, r3 + 6);
            if (Tim(form, "Tinh_Trang_Lap_Dat") is Label lTT) { lTT.Font = new Font("Segoe UI", 13F, FontStyle.Bold); }
            if (Tim(form, "Radio_Da_Lap_Dat")   is RadioButton rD) { rD.AutoSize = true; rD.Font = new Font("Segoe UI", 13F); rD.Location = new Point(c1 + 220, r3 + 4); }
            if (Tim(form, "Radio_Chua_Lap_Dat") is RadioButton rC) { rC.AutoSize = true; rC.Font = new Font("Segoe UI", 13F); rC.Location = new Point(c1 + 380, r3 + 4); }
            // Nút Tìm (ô phải hàng 3)
            if (Tim(form, "Btt_Search") is Button btS) { btS.Size = new Size(colW, 52); btS.Location = new Point(c2, r3); }

            // Cột nút phải: Đánh dấu Tốt / Hỏng / Xóa / Tạo phiếu lắp đặt
            int bH = 52, bgap = 12, byy = fTop + 64;
            string[] actBtns = { "Btt_Danh_Dau_Tot", "Btt_Danh_Dau_Hong", "Btt_Xoa", "Btt_Tao_Phieu_Lap_Dat" };
            for (int i = 0; i < actBtns.Length; i++) {
                if (Tim(form, actBtns[i]) is Button b) {
                    b.Location = new Point(bx, byy + i * (bH + bgap));
                    b.Size = new Size(colButW, bH);
                }
            }

            // ===== Thẻ SỬA (chọn dòng rồi sửa Tên / Đơn giá đền bù) =====
            int eTop = fTop + filterH + M;
            The_Add(form, M, eTop, W - 2 * M, editH);
            Muc_Add(form, "✏️   SỬA TIỆN NGHI  (chọn dòng trên bảng rồi sửa)", M, eTop, W - 2 * M);

            int btnW = 260, btnX = W - M - 60 - btnW;
            int fL = M + 50, fR = btnX - 60, gap2 = 40;
            int colW2 = (fR - fL - gap2) / 2;
            int cc1 = fL, cc2 = cc1 + colW2 + gap2;
            int ey = eTop + 56;                 // nhãn trên, O() tự đặt ô nhập ở y+40
            O(form, "Ten_Tien_Nghi_Sua",  "Text_Box_Ten_Tien_Nghi_Sua", cc1, ey, colW2);
            O(form, "Sua_Don_Gia_Den_Bu", "Text_Box_Sua",               cc2, ey, colW2);
            foreach (var n in new[] { "Ten_Tien_Nghi_Sua", "Sua_Don_Gia_Den_Bu" }) {
                if (Tim(form, n) is Label lb) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 13F, FontStyle.Bold); }
            }
            foreach (var n in new[] { "Text_Box_Ten_Tien_Nghi_Sua", "Text_Box_Sua" }) {
                var ctl = Tim(form, n); if (ctl != null) ctl.Font = new Font("Segoe UI", 15F);
            }
            if (Tim(form, "Btt_Sua") is Button bSua) { bSua.Size = new Size(btnW, 60); bSua.Location = new Point(btnX, ey + 8); bSua.Font = new Font("Segoe UI", 15F, FontStyle.Bold); }
        }

        // ================= FORM QUẢN LÝ KHU VỰC (Xem + Thêm) =================
        private static void Quan_Ly_Khu_Vuc(Form form) {
            form.Text = "Quản Lý Khu Vực";
            form.WindowState = FormWindowState.Maximized;
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            int addH = 150;
            int gridH = Math.Max(240, H - topY - addH - M * 2);

            // ===== Bảng khu vực ở trên (read-only) =====
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.ReadOnly = true;
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, topY);
                grid.Size = new Size(W - M * 2, gridH);
                Snap_Grid(form, grid);   // co về bội số hàng khi hiện -> khỏi cụt hàng cuối
            }

            // ===== Thẻ THÊM KHU VỰC (Mã + Tên + nút Thêm) =====
            int aTop = topY + gridH + M;
            The_Add(form, M, aTop, W - 2 * M, addH);
            Muc_Add(form, "➕   THÊM KHU VỰC", M, aTop, W - 2 * M);

            int btnW = 260, btnX = W - M - 60 - btnW;
            int fL = M + 50, fR = btnX - 60, gap = 40;
            int colW = (fR - fL - gap) / 2;
            int c1 = fL, c2 = c1 + colW + gap;
            int ey = aTop + 56;                 // nhãn trên, O() đặt ô ở y+40
            O(form, "Ma_Khu_Vuc",  "Text_Box_Ma_Khu_Vuc",  c1, ey, colW);
            O(form, "Ten_Khu_Vuc", "Text_Box_Ten_Khu_Vuc", c2, ey, colW);
            foreach (var n in new[] { "Ma_Khu_Vuc", "Ten_Khu_Vuc" }) {
                if (Tim(form, n) is Label lb) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 13F, FontStyle.Bold); }
            }
            foreach (var n in new[] { "Text_Box_Ma_Khu_Vuc", "Text_Box_Ten_Khu_Vuc" }) {
                var ctl = Tim(form, n); if (ctl != null) ctl.Font = new Font("Segoe UI", 15F);
            }
            if (Tim(form, "Btt_Them_Khu_Vuc") is Button bt) { bt.Size = new Size(btnW, 60); bt.Location = new Point(btnX, ey + 8); bt.Font = new Font("Segoe UI", 15F, FontStyle.Bold); }
        }

        // ================= FORM THỐNG KÊ (lọc theo ngày + 3 nút + bảng) =================
        private static void Thong_Ke(Form form) {
            form.Text = "Thống Kê Doanh Thu";
            form.WindowState = FormWindowState.Maximized;
            int M = 24, W = form.ClientSize.Width, H = form.ClientSize.Height;

            Tieu_De_Bang(form, "Title", 70);
            int topY = 70 + M;

            // ===== Thẻ lọc ngày + 3 nút =====
            int cardH = 170;
            The_Add(form, M, topY, W - 2 * M, cardH);
            Muc_Add(form, "🔎   LỌC THEO NGÀY & THỐNG KÊ", M, topY, W - 2 * M);

            int dtW = 260, ey = topY + 56;     // nhãn trên, O() đặt ô ở y+40
            if (Tim(form, "Day_Start") is Label ds) ds.Text = "Từ ngày";
            if (Tim(form, "Day_End")   is Label de) de.Text = "Đến ngày";
            O(form, "Day_Start", "Date_Time_Picker_Start", M + 50,            ey, dtW);
            O(form, "Day_End",   "Date_Time_Picker_End",   M + 50 + dtW + 40, ey, dtW);
            foreach (var n in new[] { "Day_Start", "Day_End" })
                if (Tim(form, n) is Label lb) { lb.AutoSize = true; lb.Font = new Font("Segoe UI", 13F, FontStyle.Bold); }
            foreach (var n in new[] { "Date_Time_Picker_Start", "Date_Time_Picker_End" })
                if (Tim(form, n) is Control c) { c.Font = new Font("Segoe UI", 13F); c.Width = dtW; }

            // 3 nút cùng hàng bên phải
            int btnW = 210, btnH = 60, gap = 16;
            int bx = W - M - 50 - (btnW * 3 + gap * 2), by = ey + 34;
            string[] nut = { "Btt_Nhan_Vien", "Btt_Phong", "Btt_Khu_Vuc" };
            for (int i = 0; i < nut.Length; i++)
                if (Tim(form, nut[i]) is Button b) {
                    b.Size = new Size(btnW, btnH);
                    b.Location = new Point(bx + i * (btnW + gap), by);
                    b.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                }

            // ===== Bảng kết quả =====
            int gTop = topY + cardH + M;
            int gridH = Math.Max(240, H - gTop - M);
            if (Tim(form, "Data_Grid_View") is DataGridView grid) {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.ReadOnly = true;
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                grid.Location = new Point(M, gTop);
                grid.Size = new Size(W - 2 * M, gridH);
                Snap_Grid(form, grid);
            }
        }
    }
}
