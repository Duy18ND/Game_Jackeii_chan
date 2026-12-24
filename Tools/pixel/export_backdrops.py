"""Full-scene Flow paintings of màn 1 as HD backdrops (user 23/12/2026: "tranh toàn cảnh làm phông").

Each area and each joint has one painting (1344x756 = one 24 x 13.5 unit screen at PPU 56). They go to
Assets/_Project/Art/MapHD/Man1/Far/ unchanged except for the Flow watermark and star (pixelize.hd_rgb),
imported as Strip sprites (Full Rect, Bottom Center). ArtMan1Builder places them as slow parallax backdrops
that cross-fade from one to the next, with the gameplay ground strip in front.

    python Tools/pixel/export_backdrops.py
"""
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import hd  # noqa: E402
import pixelize  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(HERE))
SRC = os.path.join(ROOT, "Design_v2/art_ref/map")
OUT = os.path.join(ROOT, "Assets/_Project/Art/MapHD/Man1/Far")
PAINTINGS = {
    "man1_noi_1_2": "man1_noi_1_2_toan_canh",
    "man1_ruong_bun_toan_canh": "man1_ruong_bun_toan_canh",
    "man1_noi_2_3": "man1_noi_2_3_toan_canh",
    "man1_duong_lang_toan_canh": "man1_duong_lang_toan_canh",
    "man1_noi_3_4": "man1_noi_3_4_toan_canh",
    "man1_duong_de_toan_canh": "man1_duong_de_toan_canh",
    "man1_noi_4_5": "man1_noi_4_5_toan_canh",
    "man1_dau_de_toan_canh": "man1_dau_de_toan_canh",
}


def main():
    pixelize.HD = hd
    os.makedirs(OUT, exist_ok=True)
    for src_name, out_name in PAINTINGS.items():
        rgb = pixelize.hd_rgb(os.path.join(SRC, src_name + ".png"))
        img = Image.fromarray(np.clip(rgb, 0, 255).astype(np.uint8), "RGB")
        assert img.width % 4 == 0 and img.height % 4 == 0, img.size
        path = os.path.join(OUT, out_name + ".png")
        img.save(path)
        print(path, img.size)


if __name__ == "__main__":
    main()
