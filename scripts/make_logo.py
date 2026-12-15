"""Render the FPen logo to assets/FPen.ico (multi-size) and assets/FPen.png.

Design: rounded-square tile with a blue -> violet diagonal gradient, a white
fountain-pen nib pointing to the lower left, and a cyan ink swoosh flowing out
of the tip. Small sizes (<= 24 px) use a simplified, bolder drawing so the
mark stays legible in the tray and title bars.

    python scripts/make_logo.py
"""
import io
import math
import os
import struct

from PIL import Image, ImageDraw, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SS = 1024  # master canvas size

TOP = (41, 151, 255)     # #2997FF
BOTTOM = (106, 61, 240)  # #6A3DF0
INK = (94, 234, 255)     # #5EEAFF


def gradient_tile(size, radius_ratio=0.235, inset_ratio=0.04):
    inset = int(size * inset_ratio)
    grad = Image.new("RGBA", (size, size))
    px = grad.load()
    for y in range(size):
        for x in range(size):
            t = (x * 0.35 + y * 0.65) / size
            px[x, y] = tuple(int(TOP[i] + (BOTTOM[i] - TOP[i]) * t) for i in range(3)) + (255,)
    mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(mask).rounded_rectangle(
        [inset, inset, size - inset - 1, size - inset - 1], radius=int(size * radius_ratio), fill=255)
    tile = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    tile.paste(grad, (0, 0), mask)
    # soft top highlight for depth
    hl = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    ImageDraw.Draw(hl).ellipse([-size * 0.3, -size * 0.75, size * 1.3, size * 0.42], fill=(255, 255, 255, 30))
    hl = hl.filter(ImageFilter.GaussianBlur(size * 0.04))
    hl_masked = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    hl_masked.paste(hl, (0, 0), mask)
    return Image.alpha_composite(tile, hl_masked), mask


def rot(points, cx, cy, deg):
    a = math.radians(deg)
    c, s = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * c - (y - cy) * s, cy + (x - cx) * s + (y - cy) * c) for x, y in points]


def nib_polygon(size, simple=False):
    """Pen nib drawn pointing straight down, then rotated 45 deg (tip to lower-left)."""
    s = size / 1024.0
    cx, cy = 512 * s, 512 * s
    w = (150 if simple else 128) * s   # half width of the barrel
    top, shoulder, tip = 170 * s, 520 * s, 820 * s
    pts = [
        (cx - w, top), (cx + w, top),          # barrel cap
        (cx + w, shoulder),                    # right shoulder
        (cx, tip),                             # nib point
        (cx - w, shoulder),                    # left shoulder
    ]
    return rot(pts, cx, cy, 45), (cx, cy, s)


def render(size):
    simple = size <= 24
    tile, mask = gradient_tile(SS)
    d = ImageDraw.Draw(tile)
    s = 1.0

    poly, (cx, cy, _) = nib_polygon(SS, simple)
    poly = [(x - 40, y + 10) for x, y in poly]  # nudge so nib + swoosh sit centred
    tip = poly[3]

    # ink swoosh flowing from the nib tip (stamped circles = smooth round stroke)
    if not simple:
        sw = Image.new("RGBA", (SS, SS), (0, 0, 0, 0))
        sd = ImageDraw.Draw(sw)
        r = 30
        x0, y0, x1 = tip[0] + 8, tip[1] + 6, 836
        for i in range(0, 801):
            t = i / 800.0
            x = x0 + t * (x1 - x0)
            y = y0 + 40 * t + 64 * math.sin(t * math.pi * 1.6) * (t ** 0.6)
            rr = r * (0.55 + 0.45 * min(1.0, t * 4))
            sd.ellipse([x - rr, y - rr, x + rr, y + rr], fill=INK + (255,))
        clipped = Image.new("RGBA", (SS, SS), (0, 0, 0, 0))
        clipped.paste(sw, (0, 0), mask)
        tile = Image.alpha_composite(tile, clipped)
        d = ImageDraw.Draw(tile)

    # nib shadow
    shadow = Image.new("RGBA", (SS, SS), (0, 0, 0, 0))
    ImageDraw.Draw(shadow).polygon([(x + 18, y + 26) for x, y in poly], fill=(20, 10, 70, 110))
    shadow = shadow.filter(ImageFilter.GaussianBlur(22))
    tile = Image.alpha_composite(tile, shadow)
    d = ImageDraw.Draw(tile)

    # nib body
    d.polygon(poly, fill=(255, 255, 255, 255))
    # barrel band (cap ring) and the slit + breather hole cut in gradient colour
    band = rot([(cx - 128, 330), (cx + 128, 330), (cx + 128, 372), (cx - 128, 372)], cx, cy, 45)
    band = [(x - 40, y + 10) for x, y in band]
    if not simple:
        d.polygon(band, fill=(201, 214, 255, 255))
        hole_c = rot([(cx, 560)], cx, cy, 45)[0]
        hole_c = (hole_c[0] - 40, hole_c[1] + 10)
        r = 34
        d.ellipse([hole_c[0] - r, hole_c[1] - r, hole_c[0] + r, hole_c[1] + r], fill=(84, 92, 236, 255))
        slit = rot([(cx - 9, 560), (cx + 9, 560), (cx + 9, 790), (cx - 9, 790)], cx, cy, 45)
        slit = [(x - 40, y + 10) for x, y in slit]
        d.polygon(slit, fill=(84, 92, 236, 255))
    else:
        slit = rot([(cx - 22, 500), (cx + 22, 500), (cx + 22, 790), (cx - 22, 790)], cx, cy, 45)
        slit = [(x - 40, y + 10) for x, y in slit]
        d.polygon(slit, fill=(84, 92, 236, 255))
        # bold ink dot at the tip for small sizes
        r = 70
        d.ellipse([tip[0] - r - 20, tip[1] - r + 20, tip[0] + r - 20, tip[1] + r + 20], fill=INK + (255,))

    return tile.resize((size, size), Image.LANCZOS)


def bmp_entry(img):
    """Classic 32-bpp BMP icon frame (BITMAPINFOHEADER + BGRA rows bottom-up + AND mask)."""
    w, h = img.size
    header = struct.pack("<IiiHHIIiiII", 40, w, h * 2, 1, 32, 0, 0, 0, 0, 0, 0)
    px = img.load()
    rows = []
    for y in range(h - 1, -1, -1):
        rows.append(b"".join(struct.pack("BBBB", px[x, y][2], px[x, y][1], px[x, y][0], px[x, y][3]) for x in range(w)))
    mask_stride = ((w + 31) // 32) * 4
    mask = b"\x00" * (mask_stride * h)  # alpha channel carries transparency
    return header + b"".join(rows) + mask


def write_ico(path, images):
    entries = []
    for img in images:
        if img.size[0] <= 48:
            data = bmp_entry(img)
        else:
            buf = io.BytesIO()
            img.save(buf, format="PNG", optimize=True)
            data = buf.getvalue()
        entries.append((img.size[0], data))
    out = struct.pack("<HHH", 0, 1, len(entries))
    offset = 6 + 16 * len(entries)
    for size, data in entries:
        dim = 0 if size >= 256 else size
        out += struct.pack("<BBBBHHII", dim, dim, 0, 0, 1, 32, len(data), offset)
        offset += len(data)
    out += b"".join(data for _, data in entries)
    with open(path, "wb") as f:
        f.write(out)


def main():
    sizes = [16, 20, 24, 32, 40, 48, 64, 256]
    images = [render(sz) for sz in sizes]
    os.makedirs(os.path.join(ROOT, "assets"), exist_ok=True)
    write_ico(os.path.join(ROOT, "assets", "FPen.ico"), images)
    render(512).save(os.path.join(ROOT, "assets", "FPen.png"))
    print("Wrote assets/FPen.ico and assets/FPen.png")


if __name__ == "__main__":
    main()
