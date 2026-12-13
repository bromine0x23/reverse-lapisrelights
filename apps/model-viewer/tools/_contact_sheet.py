from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

SHOTS = Path(r"D:\workspace\reverse\lapisrelights\apps\model-viewer\.shots")
files = sorted(SHOTS.glob("sweep_*.jpg"))
print("files", len(files))

COLS, ROWS = 5, 5
TW, TH = 320, 240
PAD = 6
LABEL_H = 18

font = None
for candidate in (r"C:\Windows\Fonts\consola.ttf", r"C:\Windows\Fonts\msyh.ttc"):
    if Path(candidate).exists():
        font = ImageFont.truetype(candidate, 11)
        break
if font is None:
    font = ImageFont.load_default()

for si in range(0, len(files), COLS * ROWS):
    chunk = files[si : si + COLS * ROWS]
    W = COLS * (TW + PAD) + PAD
    H = ROWS * (TH + LABEL_H + PAD) + PAD
    sheet = Image.new("RGB", (W, H), (18, 20, 32))
    draw = ImageDraw.Draw(sheet)
    for i, f in enumerate(chunk):
        row, col = divmod(i, COLS)
        x = PAD + col * (TW + PAD)
        y = PAD + row * (TH + LABEL_H + PAD)
        img = Image.open(f).convert("RGB")
        img.thumbnail((TW, TH))
        sheet.paste(img, (x + (TW - img.width) // 2, y))
        label = f.stem.replace("sweep_", "")
        draw.text((x + 2, y + TH + 3), label[:44], fill=(210, 214, 240), font=font)
    out = SHOTS / f"sweep-sheet-{si // (COLS * ROWS) + 1}.jpg"
    sheet.save(out, quality=90)
    print("wrote", out, sheet.size)
