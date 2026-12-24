"""Full-scene painting of the sới vật (area 1 of màn 1), composed from the HD Flow pieces.

Flow drew a full scene for every later area and joint but not for the sới vật, so this script lays its own
pieces out the same way (paper sky, clouds, mountain band, trees, ring props, grass, ground) into one
1344 x 756 painting. ArtMan1Builder uses it like the others: a slow backdrop with the walk line at
WALK_ROW. Deterministic: same inputs, same image.

    python Tools/pixel/compose_soi_vat.py
"""
import os

import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
MAN1 = os.path.join(ROOT, "Assets/_Project/Art/MapHD/Man1")
OUT = os.path.join(MAN1, "Far/man1_soi_vat_toan_canh.png")

W, H = 1344, 756
WALK_ROW = 630           # keep in step with ArtMan1Builder.PaintingWalkRow["soi_vat"]
BACKDROP_SCALE = 1.15    # ArtMan1Builder.BackdropScale: the painting is shown 1.15x
NEAR = 1.0 / BACKDROP_SCALE   # ring props: same world size as in the game
MID = 0.7 / BACKDROP_SCALE    # trees and flags behind the ring read a bit farther
FAR_TREE = 0.5 / BACKDROP_SCALE
RING = 0.8 / BACKDROP_SCALE   # ring props: a little under game size so the ring keeps some air
GRASS = 0.6 / BACKDROP_SCALE
SINK = 10                # px the bases go under the walk row (into the grass)


def load(rel):
    return Image.open(os.path.join(MAN1, rel)).convert("RGBA")


def put(canvas, rel, x, scale, base_row=WALK_ROW + SINK, flip=False):
    """Paste a bottom-centred sprite with its base at base_row and its centre at x."""
    im = load(rel)
    if flip:
        im = im.transpose(Image.FLIP_LEFT_RIGHT)
    w, h = max(1, round(im.width * scale)), max(1, round(im.height * scale))
    im = im.resize((w, h), Image.LANCZOS)
    canvas.alpha_composite(im, (int(round(x - w / 2)), int(base_row - h)))


def paper_sky():
    """The original far painting (paper + mountain band, watermark removed), moved down so the band's base
    sits on the walk row; the rows uncovered at the top are filled with paper from its own sky."""
    import sys
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import hd
    import pixelize
    pixelize.HD = hd
    src = os.path.join(ROOT, "Design_v2/art_ref/map/man1_soi_vat_xa.png")
    rgb = np.clip(pixelize.hd_rgb(src), 0, 255).astype(np.uint8)
    # Band base = lowest row that still differs clearly from paper.
    paper = np.median(rgb[20:120].reshape(-1, 3), axis=0)
    diff = np.abs(rgb.astype(int) - paper).sum(2) > 90
    rows = np.where(diff.mean(1) > 0.2)[0]
    base = int(rows.max())
    shift = WALK_ROW + 4 - base
    out = np.empty_like(rgb)
    if shift >= 0:
        out[shift:] = rgb[:H - shift]
        out[:shift] = rgb[20:20 + shift] if shift <= H - 20 else paper
    else:
        out[:H + shift] = rgb[-shift:]
        out[H + shift:] = rgb[H + shift - 1]
    return Image.fromarray(out, "RGB").convert("RGBA")


def main():
    canvas = paper_sky()

    # Clouds high in the sky, as in the other paintings.
    put(canvas, "Dong/dong_may/dong_may_04.png", 230, 0.6, base_row=140)
    put(canvas, "Dong/dong_may/dong_may_02.png", 760, 0.5, base_row=100)
    put(canvas, "Dong/dong_may/dong_may_01.png", 1150, 0.55, base_row=165)

    # Far tree line, then the mid trees framing the ring.
    for x, f, flip in ((40, "dong_cay_01", False), (330, "dong_cay_04", False), (600, "dong_cay_01", True),
                       (930, "dong_cay_04", True), (1260, "dong_cay_01", False)):
        put(canvas, f"Dong/dong_cay/{f}.png", x, FAR_TREE, base_row=WALK_ROW - 4, flip=flip)
    put(canvas, "Dong/dong_cay/dong_cay_01.png", 60, MID)
    put(canvas, "Dong/dong_cay/dong_cay_04.png", 190, MID)
    put(canvas, "Dong/dong_cay/dong_cay_03.png", 1000, MID)
    put(canvas, "Dong/dong_cay/dong_cay_05.png", 1150, MID, flip=True)
    put(canvas, "Dong/dong_cay/dong_cay_01.png", 1310, MID, flip=True)

    # Festival dressing behind the ring: big flags at both ends, lantern string over the middle.
    put(canvas, "Dong/dong_co_hoi/dong_co_hoi_01.png", 105, MID)
    put(canvas, "Dong/dong_co_hoi/dong_co_hoi_02.png", 1250, MID)
    put(canvas, "Dong/dong_co_hoi/dong_co_hoi_05.png", 672, RING)

    # Ring props, spread out so the ring in the middle stays open.
    props = "Props/man1_soi_vat_do_vat/man1_soi_vat_do_vat_"
    put(canvas, props + "01.png", 345, RING)              # pennant pole at the ring entry
    put(canvas, props + "02.png", 255, RING)              # fence, left
    put(canvas, props + "02.png", 1085, RING, flip=True)  # fence, right
    put(canvas, props + "03.png", 450, RING)              # drum
    put(canvas, props + "04.png", 895, RING)              # bench
    put(canvas, props + "05.png", 1205, RING)             # haystack

    # Low grass along the base.
    for x, f, flip in ((25, "13", False), (150, "10", True), (390, "11", False), (560, "10", False),
                       (790, "13", True), (990, "11", False), (1135, "10", True), (1320, "13", True)):
        put(canvas, f"Dong/dong_co/dong_co_{f}.png", x, GRASS, flip=flip)

    # Ground under the walk row (hidden by the gameplay ground strip, painted for completeness).
    ground = load("Ground/man1_soi_vat_dat.png")
    g = ground.resize((round(ground.width * NEAR), round(ground.height * NEAR)), Image.LANCZOS)
    top = WALK_ROW - round(56 * NEAR)  # strip walk line is 56 px under its top
    for x in range(0, W, g.width):
        canvas.alpha_composite(g, (x, top))

    canvas.convert("RGB").save(OUT)
    print(OUT, canvas.size)


if __name__ == "__main__":
    main()
