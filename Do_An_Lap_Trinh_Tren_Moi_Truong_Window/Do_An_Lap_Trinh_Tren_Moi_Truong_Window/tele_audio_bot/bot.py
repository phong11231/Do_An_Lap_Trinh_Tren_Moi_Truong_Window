# -*- coding: utf-8 -*-
"""
Bot Telegram: tai audio tu 1 link, cat tu START den END (neu co), gui file
nhac ve Telegram, roi XOA file tam.

CO 2 CACH GUI LENH:
  1) Nut ✈ tren web MUSIC-CHILL bam phat la chay luon (web goi thang vao
     cong HTTP localhost cua bot nay). Chi chay khi web + bot cung 1 may.
  2) Nhan tin truc tiep cho bot:  <link> <start> <end>   (vd: link 0:30 2:45)

Chay:
    pip install -r requirements.txt
    (cai ffmpeg va cho vao PATH - xem README.txt)
    tao file token.txt chua token bot
    python bot.py

LUU Y PHAP LY: chi tai nhac BAN CO QUYEN (nhac free / Creative Commons /
bai co nut Download tren SoundCloud / nhac cua chinh ban). Dung tai lau.
"""

import os
import re
import glob
import json
import shutil
import tempfile
import threading
import mimetypes
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

import telebot
import yt_dlp


# ---------- Cau hinh ----------
HTTP_PORT = 8799                   # cong web goi vao (phai khop voi web)
WEB_DIR = os.path.dirname(os.path.abspath(__file__))   # thu muc chua index.html
CHAT_FILE = "chat_id.txt"          # nho chat_id de gui file ve
MAX_TG = 50 * 1024 * 1024          # Bot Telegram gui toi da ~50MB

URL_RE = re.compile(r"https?://\S+")
# "start-end" (vd 0:30-2:45 / 30-165 / 0:30- ) - chi khop token rieng
RANGE_RE = re.compile(r"(?:^|\s)(\d+(?::\d+)*)-(\d+(?::\d+)*)?(?=\s|$)")


# ---------- Token ----------
def get_token():
    t = os.environ.get("BOT_TOKEN")
    if t:
        return t.strip()
    if os.path.exists("token.txt"):
        with open("token.txt", encoding="utf-8") as f:
            return f.read().strip()
    return None


BOT_TOKEN = get_token()
if not BOT_TOKEN:
    raise SystemExit(
        "Chua co token bot. Tao file token.txt (dan token vao) "
        "hoac dat bien moi truong BOT_TOKEN, roi chay lai."
    )

bot = telebot.TeleBot(BOT_TOKEN)


# ---------- Nho chat_id ----------
last_chat_id = None


def load_chat_id():
    global last_chat_id
    if os.path.exists(CHAT_FILE):
        try:
            last_chat_id = int(open(CHAT_FILE, encoding="utf-8").read().strip())
        except Exception:
            pass


def save_chat_id(cid):
    global last_chat_id
    last_chat_id = cid
    try:
        with open(CHAT_FILE, "w", encoding="utf-8") as f:
            f.write(str(cid))
    except Exception:
        pass


# ---------- Tien ich ----------
def parse_time(s):
    """ '90' -> 90 ; '1:30' -> 90 ; '1:02:03' -> 3723 ; loi -> None """
    s = (s or "").strip()
    if not s:
        return None
    try:
        parts = [float(p) for p in s.split(":")]
    except ValueError:
        return None
    sec = 0.0
    for p in parts:
        sec = sec * 60 + p
    return sec


def process(url, start, end, chat_id):
    """ Tai + cat + gui file nhac ve chat_id. Tra ve (ok, title_hoac_loi). """
    url = (url or "").split("#")[0]
    if not url:
        return False, "thieu link"
    if start is not None and end is not None and end <= start:
        return False, "end phai lon hon start"

    workdir = tempfile.mkdtemp(prefix="tldl_")
    try:
        opts = {
            "format": "bestaudio/best",
            "outtmpl": os.path.join(workdir, "audio.%(ext)s"),
            "quiet": True,
            "no_warnings": True,
            "postprocessors": [
                {"key": "FFmpegExtractAudio", "preferredcodec": "mp3",
                 "preferredquality": "192"}
            ],
        }
        ff = os.environ.get("FFMPEG_LOCATION")
        if ff:
            opts["ffmpeg_location"] = ff

        # cat start -> end ngay khi tai
        if (start is not None and start > 0) or (end is not None):
            s = start or 0
            e = end if end is not None else 10 ** 9
            opts["download_ranges"] = yt_dlp.utils.download_range_func(None, [(s, e)])
            opts["force_keyframes_at_cuts"] = True

        with yt_dlp.YoutubeDL(opts) as ydl:
            info = ydl.extract_info(url, download=True)

        mp3s = glob.glob(os.path.join(workdir, "*.mp3"))
        if not mp3s:
            return False, "khong tao duoc mp3 (thieu ffmpeg?)"
        path = mp3s[0]

        if os.path.getsize(path) > MAX_TG:
            return False, "file > 50MB, cat ngan lai"

        title = info.get("title") or "audio"
        performer = info.get("uploader") or ""
        with open(path, "rb") as f:
            bot.send_audio(chat_id, f, title=title, performer=performer, timeout=180)
        return True, title

    except Exception as e:
        import traceback
        traceback.print_exc()
        return False, str(e)
    finally:
        shutil.rmtree(workdir, ignore_errors=True)   # xoa file tam


# ---------- Telegram: /start, /help ----------
@bot.message_handler(commands=["start", "help"])
def cmd_help(m):
    save_chat_id(m.chat.id)
    bot.reply_to(
        m,
        "San sang! Giờ bạn có thể:\n"
        "- Bấm nút ✈ trên web MUSIC-CHILL (khi bot đang chạy trên cùng máy).\n"
        "- Hoặc gửi tao: <link> [start] [end]\n"
        "  VD: https://soundcloud.com/abc/xyz 0:30 2:45\n"
        "  Bỏ start/end = tải full. Thời gian: 90 / 1:30 / 1:02:03.\n\n"
        "Chỉ tải nhạc bạn có quyền nhé.",
    )


# ---------- Telegram: nhan link ----------
@bot.message_handler(func=lambda m: True, content_types=["text"])
def handle(m):
    save_chat_id(m.chat.id)
    text = (m.text or "").strip()

    urls = URL_RE.findall(text)
    if not urls:
        bot.reply_to(m, "Gui tao 1 cai link nhe. Go /help de xem cach dung.")
        return
    url = urls[0]

    start = end = None
    rng = RANGE_RE.search(text)
    if rng:
        start = parse_time(rng.group(1))
        end = parse_time(rng.group(2)) if rng.group(2) else None
    else:
        toks = text.split()
        j = next((k for k, t in enumerate(toks) if URL_RE.match(t)), None)
        after = toks[j + 1:] if j is not None else []
        if len(after) >= 1:
            start = parse_time(after[0])
            if start is None:
                bot.reply_to(m, "Start khong hop le. Dung 90 / 1:30 / 1:02:03.")
                return
        if len(after) >= 2:
            end = parse_time(after[1])
            if end is None:
                bot.reply_to(m, "End khong hop le. Dung 90 / 1:30 / 1:02:03.")
                return

    status = bot.reply_to(m, "Dang tai...")
    ok, info = process(url, start, end, m.chat.id)
    bot.edit_message_text(("Xong: " if ok else "Loi: ") + info, m.chat.id, status.message_id)


# ---------- Cong HTTP cho web goi vao ----------
class Handler(BaseHTTPRequestHandler):
    def _cors(self):
        self.send_header("Access-Control-Allow-Origin", "*")
        self.send_header("Access-Control-Allow-Methods", "POST, OPTIONS")
        self.send_header("Access-Control-Allow-Headers", "Content-Type")
        self.send_header("Access-Control-Allow-Private-Network", "true")

    def do_OPTIONS(self):
        self.send_response(204)
        self._cors()
        self.end_headers()

    def do_GET(self):
        # Phuc vu trang web (index.html...) tu chinh bot -> web chay o
        # http://localhost:8799 , CUNG origin voi /dl nen Chrome khong chan.
        rel = self.path.split("?")[0].lstrip("/")
        if rel == "":
            rel = "index.html"
        fp = os.path.normpath(os.path.join(WEB_DIR, rel))
        if not fp.startswith(os.path.normpath(WEB_DIR)) or not os.path.isfile(fp):
            self.send_response(404)
            self.end_headers()
            return
        ctype = mimetypes.guess_type(fp)[0] or "application/octet-stream"
        with open(fp, "rb") as f:
            data = f.read()
        self.send_response(200)
        self.send_header("Content-Type", ctype)
        self.end_headers()
        self.wfile.write(data)

    def _json(self, code, obj):
        body = json.dumps(obj).encode("utf-8")
        self.send_response(code)
        self._cors()
        self.send_header("Content-Type", "application/json")
        self.end_headers()
        self.wfile.write(body)

    def do_POST(self):
        try:
            n = int(self.headers.get("Content-Length", 0))
            data = json.loads(self.rfile.read(n) or b"{}")
        except Exception:
            return self._json(400, {"ok": False, "err": "du lieu loi"})

        if last_chat_id is None:
            return self._json(400, {"ok": False, "err": "chua /start bot tren Telegram"})

        url = data.get("url")
        start = data.get("start")
        end = data.get("end")
        start = float(start) if start not in (None, "", 0, "0") else None
        end = float(end) if end not in (None, "") else None

        ok, info = process(url, start, end, last_chat_id)
        if not ok:
            print("[LOI] " + str(info))
        self._json(200 if ok else 500, {"ok": ok, "info": info})

    def log_message(self, *a):
        pass   # khong in log rac


def start_http():
    ThreadingHTTPServer(("127.0.0.1", HTTP_PORT), Handler).serve_forever()


if __name__ == "__main__":
    load_chat_id()
    threading.Thread(target=start_http, daemon=True).start()
    print("Bot dang chay... (Ctrl+C de dung)")
    print(">>> MO WEB NHAC TAI DAY: http://localhost:%d" % HTTP_PORT)
    print("    (Nho /start cho bot 1 lan tren Telegram)")
    bot.infinity_polling(skip_pending=True, timeout=60)
