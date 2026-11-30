"""Вырезает магента-фон из PNG.

После JPEG чистый #FF00FF становится розовым (R высокий, G~0, B средний).
Красный, золото, белый и цельные фоны не трогает.

    python Tools/cut_magenta.py
    python Tools/cut_magenta.py Assets/2_Sprites
"""

import sys
from pathlib import Path

from PIL import Image

def background_mix(r, g, b):
    # JPEG-магента уехала в розовый: R высокий, G почти 0, B средний.
    # Чистый #FF00FF тоже попадает. Красный, золото и белый — нет.
    if g > 60 or r < 140 or b < 80:
        return 0.0
    if b < g + 40 or r < g + 80:
        return 0.0
    score = (r - g) * 0.45 + (b - g) * 0.55
    if score >= 140:
        return 1.0
    if score <= 90:
        return 0.0
    return (score - 90) / 50.0


def cut(path: Path) -> str:
    im = Image.open(path).convert("RGBA")
    src = list(im.getdata())
    out = []
    keyed = 0
    for r, g, b, a in src:
        k = background_mix(r, g, b)
        if k <= 0.0 or a == 0:
            out.append((r, g, b, a))
            continue
        keyed += 1
        if k >= 0.98:
            out.append((0, 0, 0, 0))
            continue
        keep = 1.0 - k
        na = int(a * keep)
        if na < 8:
            out.append((0, 0, 0, 0))
            continue
        nr = int(max(0, min(255, r - (r - g) * k * 0.5)))
        nb = int(max(0, min(255, b - (b - g) * k)))
        out.append((nr, g, nb, na))

    if keyed == 0:
        im.close()
        return "skip"
    im.putdata(out)
    # файл ещё открыт на чтение — на Windows save в тот же путь падает
    tmp = path.with_name(path.name + ".tmp")
    im.save(tmp, format="PNG")
    im.close()
    tmp.replace(path)
    return f"cut {keyed * 100 // len(src)}%"


def main():
    root = Path(sys.argv[1]) if len(sys.argv) > 1 else Path("Assets/2_Sprites")
    if not root.is_dir():
        sys.exit(f"нет папки: {root}")
    for path in sorted(root.rglob("*.png")):
        print(f"{path.relative_to(root)}: {cut(path)}")


if __name__ == "__main__":
    main()
