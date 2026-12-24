"""HD export for pixelize.py: the same cut-outs, at the full size and colours of the Google Flow originals.

pixelize.py decides everything at 384 px (which pixels are background, where each prop is, the guide
line, the lantern split, the seamless crop). This module scales those masks back up by SCALE (3.5) and
cuts the original image with them, with a soft alpha from the green screen or the paper colour, so the
result keeps the hand-drawn look. Same world size as the pixel set: pixel art at PPU 16 = HD at PPU 56.

Output: Design_v2/art_ref/map/hd/  (same file names and folders as pixel/).
"""
import json
import os

import numpy as np
from PIL import Image
from scipy import ndimage

SCALE = 3.5
PPU = 56  # 16 * 3.5: an HD sprite has exactly the world size of its pixel twin

# green screen: key = bright green well above red and blue. Leaf green of the palette (5E7A3A) is
# only ~28 above red, so it stays opaque.
KEY_SOFT, KEY_HARD = 45.0, 100.0
# paper background (EFE6D2): Lab distance below PAPER_SOFT = background, above PAPER_HARD = ink
PAPER_SOFT, PAPER_HARD = 6.0, 16.0
# Flow's faint 4-point star (white, ~30 %), always at the same place in a 1344 x 756 image; template made from
# the 10 green-screen sheets where it sits on plain green (Tools/pixel/flow_star.png, 0-255 = 0-100 % white)
STAR_PNG = os.path.join(os.path.dirname(os.path.abspath(__file__)), "flow_star.png")
STAR_AT = (604, 1192)
STAR_SOURCE = (756, 1344)
SCREEN_G = 250.0  # green of the screen; a pure-hue green darker than this is screen shaded into ink


class Frame:
    """A full-size image being cut: float RGB 0-255 and alpha 0-1."""

    def __init__(self, rgb, alpha):
        self.rgb = rgb
        self.alpha = alpha


def up(mask, h, w):
    """Nearest-neighbour upscale of a low-res mask to h x w."""
    ys = np.minimum((np.arange(h) / SCALE).astype(int), mask.shape[0] - 1)
    xs = np.minimum((np.arange(w) / SCALE).astype(int), mask.shape[1] - 1)
    return mask[ys][:, xs]


def hd(v):
    return int(round(v * SCALE))


def seamless(rgb, seam_low, blend=True):
    """Same blend as pixelize.make_seamless, at full size. blend=False: same crop, no wrap blend (joints)."""
    seam = hd(seam_low)
    w = rgb.shape[1]
    core = rgb[:, :w - seam].copy()
    if not blend:
        return core
    t = (np.arange(seam) / seam)[None, :, None]
    core[:, :seam] = rgb[:, :seam] * t + rgb[:, w - seam:] * (1 - t)
    return core


def unstar(rgb):
    """Undo the Flow star (a white layer at a known place and strength) so the drawing under it comes back."""
    if rgb.shape[:2] != STAR_SOURCE or not os.path.exists(STAR_PNG):
        return rgb
    k = np.asarray(Image.open(STAR_PNG).convert("L")).astype(np.float32)[..., None] / 255.0
    y, x = STAR_AT
    h, w = k.shape[:2]
    patch = rgb[y:y + h, x:x + w]
    rgb[y:y + h, x:x + w] = np.clip((patch - 255.0 * k) / (1.0 - k), 0, 255)
    return rgb


def green_frame(rgb):
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    gness = g - np.maximum(r, b)
    alpha = np.clip(1.0 - (gness - KEY_SOFT) / (KEY_HARD - KEY_SOFT), 0.0, 1.0)
    alpha[g < 110] = 1.0
    # Screen shaded towards the ink lines (pure hue: almost no red or blue, e.g. 0,40,0 under a ground stroke):
    # treat as black ink over the screen, so no green rim is left under the props.
    shade = (r < 0.3 * g) & (b < 0.3 * g) & (g > 15)
    alpha = np.where(shade, np.minimum(alpha, np.clip(1.0 - g / SCREEN_G, 0.0, 1.0)), alpha)
    out = rgb.copy()
    edge = (alpha < 1.0) | shade
    out[..., 1] = np.where(edge, np.minimum(g, np.maximum(r, b)), g)  # despill the soft edge
    return Frame(out, alpha)


def paper_frame(rgb, bg_low, paper_lab, to_lab):
    """Soft alpha where pixelize found paper background (grown by 1 low-res pixel), opaque elsewhere."""
    h, w = rgb.shape[:2]
    d = np.sqrt(((to_lab(rgb) - paper_lab) ** 2).sum(-1))
    soft = np.clip((d - PAPER_SOFT) / (PAPER_HARD - PAPER_SOFT), 0.0, 1.0)
    bg = up(ndimage.binary_dilation(bg_low, iterations=1), h, w)
    return Frame(rgb, np.where(bg, soft, 1.0))


def bluish(rgb):
    """Indigo mountain paint: blue clearly above red and green (tree greens, roofs, ink are not)."""
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    return (b > r + 18) & (b > g + 6) & (b > 60)


def inpaint(rgb, hole, seed=7):
    """Fill hole pixels from the known ones, then put back the paper grain of the known ones."""
    import cv2
    src = np.clip(rgb, 0, 255).astype(np.uint8)
    out = cv2.inpaint(src, hole.astype(np.uint8) * 255, 9, cv2.INPAINT_TELEA).astype(np.float32)
    grain = rgb - cv2.GaussianBlur(rgb, (0, 0), 2.0)
    known = np.argwhere(~hole)
    pick = known[np.random.default_rng(seed).integers(0, len(known), int(hole.sum()))]
    out[hole] += grain[pick[:, 0], pick[:, 1]]
    return out


def cut(frame, y0, x0, mask):
    """RGB + alpha of the low-res box (y0, x0, mask.shape) at full size, alpha limited to the mask."""
    h, w = hd(mask.shape[0]), hd(mask.shape[1])
    Y0, X0 = hd(y0), hd(x0)
    rgb = frame.rgb[Y0:Y0 + h, X0:X0 + w]
    a = frame.alpha[Y0:Y0 + h, X0:X0 + w]
    m = up(ndimage.binary_dilation(mask, iterations=1), rgb.shape[0], rgb.shape[1])
    return rgb, a * m


def pad_to_4(rgba, hanging):
    """Transparent padding to a multiple of 4 on both sides (block compression BC/DXT/ASTC 4x4 needs it).
    Width: split left/right so the centre moves at most half a pixel. Height: on the side away from the
    pivot (top for Bottom Center sprites, bottom for hanging Top Center ones)."""
    h, w = rgba.shape[:2]
    dw, dh = (-w) % 4, (-h) % 4
    if not dw and not dh:
        return rgba
    top, bottom = (0, dh) if hanging else (dh, 0)
    return np.pad(rgba, ((top, bottom), (dw // 2, dw - dw // 2), (0, 0)))


def save(rgb, alpha, path, pad_bottom=None):
    rgba = np.dstack([np.clip(rgb, 0, 255), np.clip(alpha, 0, 1) * 255.0]).astype(np.uint8)
    rgba[rgba[..., 3] == 0, :3] = 0
    rgba = pad_to_4(rgba, "_treo" in os.path.basename(path) if pad_bottom is None else pad_bottom)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    Image.fromarray(rgba, "RGBA").save(path)


def emit(out_root, frame, y0, x0, mask, rel):
    rgb, a = cut(frame, y0, x0, mask)
    save(rgb, a, os.path.join(out_root, rel))
    return rgb, a


def emit_small(out_root, rgb, alpha, factor, rel):
    """Downscaled copy (premultiplied, Lanczos) of an HD cut, same factor as pixelize.SMALL."""
    h, w = alpha.shape
    size = (max(1, int(round(w * factor))), max(1, int(round(h * factor))))
    pre = np.dstack([rgb * alpha[..., None], alpha * 255.0]).astype(np.float32)
    chans = [np.asarray(Image.fromarray(pre[..., i]).resize(size, Image.LANCZOS)) for i in range(4)]
    a = np.clip(chans[3] / 255.0, 0, 1)
    rgb_s = np.dstack(chans[:3]) / np.maximum(a[..., None], 1e-4)
    save(rgb_s, a, os.path.join(out_root, rel))


def write_hook(out_root, rel, parent, hook_low):
    path = os.path.join(out_root, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8") as f:
        json.dump({"parent": parent, "hook_px": [float(hook_low[0] * SCALE), float(hook_low[1] * SCALE)],
                   "ppu": PPU}, f)


def ground(out_root, frame, top_low, height_low, width_low, rel, feather_px=0):
    """Ground strip: rows from the low-res crop top, padded below by repeating the last soil row.
    The walk line stays exactly hd(TUFT_ROWS) below the top (block padding goes below).
    feather_px > 0 (joint strips): alpha fades in/out over that many pixels at both ends, so the joint
    blends into the area strips laid under it instead of meeting them at a hard seam."""
    H, W = hd(height_low), hd(width_low)
    T = hd(top_low)
    rgb, a = frame.rgb, frame.alpha
    if T < 0:
        rgb = np.vstack([np.zeros((-T, rgb.shape[1], 3), rgb.dtype), rgb])
        a = np.vstack([np.zeros((-T, a.shape[1]), a.dtype), a])
        T = 0
    rgb, a = rgb[T:T + H, :W], a[T:T + H, :W]
    if rgb.shape[0] < H:
        pad = H - rgb.shape[0]
        rgb = np.vstack([rgb, np.repeat(rgb[-1:], pad, 0)])
        a = np.vstack([a, np.repeat(a[-1:], pad, 0)])
    if feather_px > 0:
        t = np.clip(np.minimum(np.arange(W), W - 1 - np.arange(W)) / float(feather_px), 0.0, 1.0)
        a = a * (t * t * (3.0 - 2.0 * t))[None, :]
    save(rgb, a, os.path.join(out_root, rel), pad_bottom=True)
