"""Temporary HD art for the jump platforms of màn 1 (bậc nhảy), cut from the HD ground strip.

The real art is still to come from Flow (Design_v2/PROMPT_ANH.md, "Bậc nhảy màn 1"). Until then each
platform width gets a dirt ledge made of the ground strip's top: its black walk-line contour and the
brown soil band, closed by a rounded bottom with the same woodcut outline.

Output: Assets/_Project/Art/MapHD/Man1/Props/man1_bac_nhay/man1_bac_nhay_<w*10>.png (PPU 56, pivot
Bottom Center via ArtImportPostprocessor). The walk line sits WALK_FROM_TOP px under the image top.

    python Tools/pixel/make_ledge.py
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

PPU = 56
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
STRIP = os.path.join(ROOT, "Assets/_Project/Art/MapHD/Man1/Ground/man1_soi_vat_dat.png")
OUT_DIR = os.path.join(ROOT, "Assets/_Project/Art/MapHD/Man1/Props/man1_bac_nhay")

STRIP_WALK_ROW = 56    # walk line row in the ground strip
CROP_TOP = 50          # keep a few rows above the contour
HEIGHT = 80            # image height (multiple of 4 for block compression)
WALK_FROM_TOP = STRIP_WALK_ROW - CROP_TOP
OUTLINE_PX = 5
INK = np.array([25, 22, 17], dtype=np.float32)
WIDTHS = (4.5, 5.0, 6.0)  # platform widths in Man1_HaDe (M0SceneBuilder)


def ledge(strip, width_units, x0, seed):
    w = int(round(width_units * PPU))
    crop = strip[CROP_TOP:CROP_TOP + HEIGHT, x0:x0 + w].astype(np.float32)
    h = crop.shape[0]

    # Bottom edge: 0.6..0.9 units under the walk line, gently wavy, deterministic per width.
    rng = np.random.default_rng(seed)
    xs = np.arange(w)
    phase = rng.uniform(0, 2 * np.pi, 3)
    wave = (np.sin(xs / w * 2 * np.pi * 1.3 + phase[0]) * 4 + np.sin(xs / w * 2 * np.pi * 3.1 + phase[1]) * 2.5)
    bottom = WALK_FROM_TOP + int(0.75 * PPU) + wave
    radius = 22.0
    mask = np.zeros((h, w), np.uint8)
    for x in range(w):
        # Round the two lower corners: the bottom rises towards the ends.
        d = min(x, w - 1 - x)
        lift = radius - np.sqrt(max(0.0, radius * radius - (radius - d) ** 2)) if d < radius else 0.0
        y_bot = int(min(h - 2, bottom[x] - lift))
        mask[WALK_FROM_TOP - 2:y_bot + 1, x] = 255
    mask[:, :2] = 0
    mask[:, -2:] = 0

    alpha = np.minimum(crop[..., 3], mask.astype(np.float32))
    inside = (alpha > 127).astype(np.uint8)
    dist = cv2.distanceTransform(inside, cv2.DIST_L2, 3)
    ink = (inside > 0) & (dist <= OUTLINE_PX)
    rgb = crop[..., :3]
    rgb[ink] = INK
    # Soft 1 px anti-aliased edge.
    alpha = np.where(inside > 0, 255.0, 0.0)
    alpha = cv2.GaussianBlur(alpha, (3, 3), 0.6)
    out = np.dstack([rgb, alpha]).clip(0, 255).astype(np.uint8)
    return out


def main():
    if not os.path.exists(STRIP):
        sys.exit(f"missing {STRIP}")
    strip = np.array(Image.open(STRIP).convert("RGBA"))
    os.makedirs(OUT_DIR, exist_ok=True)
    for i, width in enumerate(WIDTHS):
        img = ledge(strip, width, x0=80 + 260 * i, seed=7 + i)
        path = os.path.join(OUT_DIR, f"man1_bac_nhay_{int(round(width * 10))}.png")
        Image.fromarray(img, "RGBA").save(path)
        print(path, img.shape[1], "x", img.shape[0])


if __name__ == "__main__":
    main()
