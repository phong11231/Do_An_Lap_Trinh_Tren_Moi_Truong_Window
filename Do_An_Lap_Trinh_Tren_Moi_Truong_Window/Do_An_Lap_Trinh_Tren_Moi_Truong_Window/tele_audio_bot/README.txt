===========================================================
  BOT TELEGRAM TAI + CAT AUDIO  (bam nut tren web la chay)
===========================================================

Bam nut ✈ tren web MUSIC-CHILL -> bot nay (chay tren may) TAI file nhac,
cat tu START den END, roi DAY FILE AUDIO thang vao Telegram cua ban.
Khong share link. File tam bi xoa sau khi gui.

(Web va bot phai chay tren CUNG 1 MAY vi web goi vao cong localhost cua bot.
 Bam tren dien thoai se khong goi duoc - hay bam tren may tinh co bot dang chay.)

-----------------------------------------------------------
1) CAI DAT (lam 1 lan)
-----------------------------------------------------------

a) Cai thu vien Python:
      pip install -r requirements.txt

b) Cai ffmpeg (BAT BUOC):
      winget install Gyan.FFmpeg
   Roi DONG va MO LAI terminal. Kiem tra:  ffmpeg -version
   (Khong co PATH thi dat bien FFMPEG_LOCATION = thu muc chua ffmpeg.exe)

c) Token bot:
   - Chat voi @BotFather -> /newbot -> lay token.
   - Tao file  token.txt  (cung thu muc bot.py), dan token vao.
     *** DUNG chia se / push token.txt len GitHub ***
   - Neu token tung bi lo: /revoke de lay token moi.

-----------------------------------------------------------
2) CHAY BOT
-----------------------------------------------------------
      python bot.py

   Thay "Bot dang chay..." + dong "Cong web: http://localhost:8799" la OK.
   De yen cua so do.

-----------------------------------------------------------
3) DUNG
-----------------------------------------------------------
   a) MOT LAN DAU: vao Telegram, bam /start cho bot (de bot biet gui file
      ve dau). Bot luu lai trong chat_id.txt.

   b) Vao web MUSIC-CHILL, o moi bai bam nut ✈:
         …  = dang xu ly
         ✓  = bot da gui file nhac ve Telegram
         ✗  = bot chua chay (mo python bot.py roi bam lai)

   c) Mo Telegram -> file nhac da cat s: khoa may, Bluetooth, tu chuyen bai
      deu ngon (Telegram lo phan nay).

   * Ngoai ra van co the nhan tin truc tiep cho bot:  <link> <start> <end>

-----------------------------------------------------------
LUU Y
-----------------------------------------------------------
- Bot Telegram chi gui file <= 50MB (1 bai mp3 thuong vai MB nen OK).
- CHI tai nhac ban co quyen: nhac free / Creative Commons / bai co nut
  Download tren SoundCloud / nhac cua chinh ban. Dung tai lau.
- File audio tam bi xoa sau moi lan gui, khong ton dung luong.
- Cong localhost mac dinh 8799 - phai khop voi web (BOT_LOCAL trong index.html).
