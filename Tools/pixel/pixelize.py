"""Turn Google Flow woodblock images into 8-colour pixel art for Hau Due Hac Ho.

Usage (from the project root):
    python -I Tools/pixel/pixelize.py            # process every map image in Design_v2/art_ref/map
    python -I Tools/pixel/pixelize.py --only man1_soi_vat_xa.png

Output goes to Design_v2/art_ref/map/pixel/ for review. Nothing is written into Assets/.

Kinds (decided from the file name):
  far   (*_xa.png)            paper background -> transparent, seamless horizontal tile
  ground(*_dat.png)           paper above the ground line -> transparent, seamless tile, cropped to the ground band
  props (*_do_vat*.png, dong/*) green-screen sheet -> one transparent PNG per object
  water (dong/dong_song.png)  like ground
The mountains of man1_soi_vat_xa.png are also split into man1_nui_chung.png (shared mountain layer).

--hd also writes the same cut-outs at full size and colour to Design_v2/art_ref/map/hd/ (see hd.py;
user chose the original look over 8-colour pixel art on 23/12/2026).
"""
import argparse
import os
import sys

import numpy as np
from PIL import Image
from scipy import ndimage

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "Design_v2", "art_ref", "map")
OUT = os.path.join(SRC, "pixel")
HD_OUT = os.path.join(SRC, "hd")
HD = None  # the hd module when --hd is given
JOINT_FEATHER_UNITS = 2  # HD joint ground strips fade over 2 world units at each end (ArtMan1Builder overlaps them)


def hd_rgb(src):
    """Full-size RGB of a source image (watermark removed), for the HD export."""
    rgb = remove_watermark(np.asarray(Image.open(src).convert("RGB")).copy()).astype(np.float32)
    return HD.unstar(rgb)

# Dong Ho palette (data/bang_mau.gpl): black, vermilion, earth, sophora yellow, indigo, leaf green, wood brown, paper.
PALETTE = np.array([
    (0x1E, 0x1B, 0x18), (0xB5, 0x45, 0x2A), (0xA4, 0x55, 0x3A), (0xD9, 0xA4, 0x41),
    (0x2F, 0x4A, 0x6B), (0x5E, 0x7A, 0x3A), (0x7A, 0x52, 0x36), (0xEF, 0xE6, 0xD2),
], dtype=np.float32)
PAPER, INDIGO = 7, 4

SCALE = 3.5          # 1344x756 -> 384x216 (game reference resolution, PPU 16)
SEAM = 24            # px blended to make horizontal tiles seamless
MIN_PROP_PX = 40     # smaller connected blobs are dust, not props
TILE = 16            # ground strips are cut into 16 px tiles (1 unit at PPU 16)
GROUND_SEAM = 32     # 384 - 32 = 352 px = 22 tiles, so a strip repeats on the tile grid
TUFT_ROWS = TILE     # ground strips get one tile row above the walk line (grass tufts, no collider)

# Sheets whose props are drawn with thin lines (woven fence, rope, lantern strings): skip the
# morphological opening that would erase 1-2 px lines, and keep pixels that are at least 35% covered.
THIN_LINES = {"man1_soi_vat_do_vat.png", "dong_co_hoi.png"}
THIN_ALPHA = 0.35


def to_lab(rgb):
    """sRGB (0-255) -> CIE Lab, so the nearest palette colour matches what the eye sees."""
    c = rgb / 255.0
    c = np.where(c > 0.04045, ((c + 0.055) / 1.055) ** 2.4, c / 12.92)
    m = np.array([[0.4124, 0.3576, 0.1805], [0.2126, 0.7152, 0.0722], [0.0193, 0.1192, 0.9505]])
    xyz = c @ m.T / np.array([0.95047, 1.0, 1.08883])
    f = np.where(xyz > 0.008856, np.cbrt(xyz), 7.787 * xyz + 16 / 116)
    return np.stack([116 * f[..., 1] - 16, 500 * (f[..., 0] - f[..., 1]), 200 * (f[..., 1] - f[..., 2])], -1)


PAL_LAB = to_lab(PALETTE)


def quantize(rgb):
    """Map every pixel to the nearest of the 8 palette colours (no dithering). Returns index map."""
    lab = to_lab(rgb.astype(np.float32))
    d = ((lab[..., None, :] - PAL_LAB[None, None]) ** 2).sum(-1)
    return d.argmin(-1).astype(np.uint8)


def clean(idx, alpha=None, passes=2):
    """Replace lonely pixels (fewer than 2 equal neighbours) with the most common neighbour colour."""
    h, w = idx.shape
    for _ in range(passes):
        pad = np.pad(idx, 1, mode="edge")
        neigh = np.stack([pad[1 + dy:h + 1 + dy, 1 + dx:w + 1 + dx]
                          for dy in (-1, 0, 1) for dx in (-1, 0, 1) if dy or dx], 0)
        same = (neigh == idx[None]).sum(0)
        counts = np.stack([(neigh == k).sum(0) for k in range(len(PALETTE))], 0)
        major = counts.argmax(0).astype(np.uint8)
        lonely = same < 2
        if alpha is not None:
            lonely &= alpha
        idx = np.where(lonely, major, idx)
    return idx


def remove_watermark(rgb):
    """Flow stamps a faint 4-point star at the bottom-right corner: paint it with the surrounding colour."""
    h, w, _ = rgb.shape
    y0, x0 = int(h * 0.90), int(w * 0.94)
    patch = rgb[y0:, x0:]
    ref = np.median(rgb[y0 - 20:y0, x0:].reshape(-1, 3), 0)
    diff = np.abs(patch.astype(np.int16) - ref).sum(-1)
    patch[diff < 60] = ref
    return rgb


def downscale(img_rgba, alpha_cut=0.5):
    w, h = img_rgba.size
    size = (round(w / SCALE), round(h / SCALE))
    # premultiplied alpha so transparent green never bleeds into edges
    a = np.asarray(img_rgba).astype(np.float32)
    a[..., :3] *= a[..., 3:4] / 255.0
    small = Image.fromarray(a.astype(np.uint8), "RGBA").resize(size, Image.BOX)
    s = np.asarray(small).astype(np.float32)
    alpha = s[..., 3]
    rgb = np.where(alpha[..., None] > 0, s[..., :3] * 255.0 / np.maximum(alpha[..., None], 1), 0)
    return np.clip(rgb, 0, 255), alpha > 255 * alpha_cut


def make_seamless(rgb, alpha, seam=SEAM):
    w = rgb.shape[1]
    core_rgb, core_a = rgb[:, :w - seam].copy(), alpha[:, :w - seam].copy()
    t = (np.arange(seam) / seam)[None, :, None]
    core_rgb[:, :seam] = rgb[:, :seam] * t + rgb[:, w - seam:] * (1 - t)
    core_a[:, :seam] = alpha[:, :seam] | alpha[:, w - seam:]
    return core_rgb, core_a


def paper_background(idx, bottom=False):
    """Paper-coloured region connected to the top edge (and the bottom edge for far layers, whose haze
    below the horizon is background too) = background, not the paper colour used inside objects."""
    lab, _ = ndimage.label(idx == PAPER)
    seeds = set(np.unique(lab[0]))
    if bottom:
        seeds |= set(np.unique(lab[-1]))
    return np.isin(lab, list(seeds - {0}))


def despeckle(mask, min_px=4):
    """Remove tiny floating specks left in the sky."""
    lab, n = ndimage.label(mask, structure=np.ones((3, 3)))
    if not n:
        return mask
    sizes = ndimage.sum(mask, lab, range(1, n + 1))
    return np.isin(lab, [i + 1 for i, s in enumerate(sizes) if s >= min_px])


def mountain_body(idx, bg):
    """Solid silhouette of the big indigo mountain range: from each column's ridge down to the horizon,
    so bamboo or roofs that hid its foot do not leave holes."""
    mount = idx == INDIGO
    lab, n = ndimage.label(mount)
    if not n:
        return np.zeros_like(mount)
    sizes = ndimage.sum(mount, lab, range(1, n + 1))
    keep = np.isin(lab, [i + 1 for i, s in enumerate(sizes) if s > 400])
    if not keep.any():
        return keep
    fg = ~bg
    # horizon = typical lowest row of foreground per column
    bottoms = [np.where(fg[:, x])[0].max() for x in range(fg.shape[1]) if fg[:, x].any()]
    horizon = int(np.percentile(bottoms, 60))
    body = np.zeros_like(keep)
    for x in range(keep.shape[1]):
        ys = np.where(keep[:, x])[0]
        if len(ys):
            body[ys.min():horizon + 1, x] = True
    # ridge outline (black) sitting just above the indigo also belongs to the mountain
    ridge = ndimage.binary_dilation(body, iterations=2) & fg & (idx == 0)
    return (body | ridge) & fg


def save(idx, alpha, path):
    rgba = np.zeros(idx.shape + (4,), np.uint8)
    rgba[..., :3] = PALETTE[idx].astype(np.uint8)
    rgba[..., 3] = np.where(alpha, 255, 0)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    Image.fromarray(rgba, "RGBA").save(path)


def load(path, green=False):
    im = Image.open(path).convert("RGB")
    rgb = remove_watermark(np.asarray(im).copy())
    a = np.full(rgb.shape[:2], 255, np.uint8)
    if green:
        r, g, b = [rgb[..., i].astype(np.int16) for i in range(3)]
        key = (g > 140) & (g - r > 60) & (g - b > 60)
        key = ndimage.binary_dilation(key, iterations=1)  # eat the 1 px green fringe
        a[key] = 0
    return Image.fromarray(np.dstack([rgb, a]), "RGBA")


STRIP_MOUNTAINS = {"man1_ruong_bun_xa.png"}  # generated before the no-mountain prompt


def do_far(src, name):
    rgb, alpha = downscale(load(src))
    rgb, alpha = make_seamless(rgb, alpha)
    idx = clean(quantize(rgb))
    bg = paper_background(idx, bottom=True)
    base = os.path.splitext(name)[0]
    frame = HD.paper_frame(HD.seamless(hd_rgb(src), SEAM), bg, PAL_LAB[PAPER], to_lab) if HD else None
    if name == "man1_soi_vat_xa.png":
        body = mountain_body(idx, bg)
        # mountain layer: one flat indigo silhouette, black only on the ridge line
        nui = np.full_like(idx, INDIGO)
        top = np.zeros_like(body)
        for x in range(body.shape[1]):
            ys = np.where(body[:, x])[0]
            if len(ys):
                top[ys.min():ys.min() + 1, x] = True
        nui[top] = 0
        save(nui, body, os.path.join(OUT, "man1_nui_chung.png"))
        if HD:
            # keep the painted mountain, but where trees/roofs overlap it paint the mountain's own colour,
            # so the shared layer carries no trees (they live in the far layer in front of it)
            h, w = frame.rgb.shape[:2]
            ridge_low = ndimage.binary_dilation(top, iterations=1, structure=np.ones((3, 1), bool)) & body
            own = (HD.up(body, h, w) & HD.bluish(frame.rgb)) | HD.up(ridge_low, h, w)
            hill = HD.inpaint(frame.rgb, ~own)  # only mountain indigo is a source
            HD.emit(HD_OUT, HD.Frame(hill, frame.alpha), 0, 0, body, "man1_nui_chung.png")
        # far layer: everything that is not mountain (it is drawn in front of the mountain layer)
        rest = despeckle(~bg & ~(body & np.isin(idx, (INDIGO, 0))))
        save(idx, rest, os.path.join(OUT, base + ".png"))
        if HD:
            HD.emit(HD_OUT, frame, 0, 0, rest, base + ".png")
        save(idx, ~bg, os.path.join(OUT, "_xem", base + "_ca_nui.png"))
        return
    if name in STRIP_MOUNTAINS:
        body = mountain_body(idx, bg)
        fg = ~bg
        bottoms = [np.where(fg[:, x])[0].max() for x in range(fg.shape[1]) if fg[:, x].any()]
        horizon = int(np.percentile(bottoms, 60))
        above = np.arange(idx.shape[0])[:, None] <= horizon
        # keep trees standing in front of the mountains: only the indigo/black of the range goes
        drop = (body | (above & (idx == INDIGO))) & np.isin(idx, (INDIGO, 0))
        save(idx, despeckle(fg & ~drop), os.path.join(OUT, base + ".png"))
        if HD:
            HD.emit(HD_OUT, frame, 0, 0, despeckle(fg & ~drop), base + ".png")
        save(idx, fg, os.path.join(OUT, "_xem", base + "_ca_nui.png"))
        return
    save(idx, despeckle(~bg), os.path.join(OUT, base + ".png"))
    if HD:
        HD.emit(HD_OUT, frame, 0, 0, despeckle(~bg), base + ".png")


def do_ground(src, name):
    """Ground strip cut to the 16 px tile grid: 352 px wide (22 tiles, seamless), the walk line exactly
    at the top of tile row 1, row 0 = grass tufts above the line, height padded to whole tiles by
    repeating the bottom row of soil."""
    rgb, alpha = downscale(load(src))
    rgb, alpha = make_seamless(rgb, alpha, GROUND_SEAM)
    idx = clean(quantize(rgb))
    bg = paper_background(idx)
    keep = ~bg
    width_low = idx.shape[1]
    joint = name.startswith("man1_noi_")  # transition strip between two areas: not a repeating tile
    frame = HD.paper_frame(HD.seamless(hd_rgb(src), GROUND_SEAM, blend=not joint), bg, PAL_LAB[PAPER], to_lab) if HD else None
    rows = np.where(keep.mean(1) > 0.5)[0]
    line = int(rows.min()) if len(rows) else 0
    top = line - TUFT_ROWS
    if top < 0:  # not enough room above the line: pad with transparent rows
        idx = np.vstack([np.zeros((-top, idx.shape[1]), idx.dtype), idx])
        keep = np.vstack([np.zeros((-top, keep.shape[1]), bool), keep])
        top = 0
    idx, keep = idx[top:], keep[top:]
    h = idx.shape[0]
    pad = (-h) % TILE
    if pad:
        idx = np.vstack([idx, np.repeat(idx[-1:], pad, 0)])
        keep = np.vstack([keep, np.repeat(keep[-1:], pad, 0)])
    assert idx.shape[1] % TILE == 0 and idx.shape[0] % TILE == 0, idx.shape
    save(idx, keep, os.path.join(OUT, os.path.splitext(name)[0] + ".png"))
    if HD:
        HD.ground(HD_OUT, frame, line - TUFT_ROWS, idx.shape[0], width_low, os.path.splitext(name)[0] + ".png",
                  feather_px=HD.hd(JOINT_FEATHER_UNITS * 16) if joint else 0)


def do_props(src, name, sub=""):
    thin = name in THIN_LINES
    rgb, alpha = downscale(load(src, green=True), THIN_ALPHA if thin else 0.5)
    idx = clean(quantize(rgb), alpha)
    if not thin:
        alpha = ndimage.binary_opening(alpha, iterations=1)
    # the layout guide's ground line runs across the whole sheet and glues every prop together: cut it
    # (only where nothing stands on it, i.e. in the gaps between props, so props keep their feet)
    h = alpha.shape[0]
    lower = np.arange(h) >= int(h * 0.6)
    cover = alpha.mean(1)
    # the guide line = the lowest run of nearly full rows (>= 70% of the width, 1-3 px thick), plus
    # one half-full anti-aliased row on each side. Props standing side by side (drum, bench, haystack)
    # or a wide field strip also fill half the width, so "half full" alone is not a line.
    band = np.where(lower & (cover >= 0.7))[0]
    if len(band):
        band = np.arange(*runs(np.isin(np.arange(h), band), 1)[-1])
        if band[0] > 0 and cover[band[0] - 1] >= 0.5:
            band = np.r_[band[0] - 1, band]
        if band[-1] < h - 1 and cover[band[-1] + 1] >= 0.5:
            band = np.r_[band, band[-1] + 1]
        if len(band) > 5:  # too thick for a drawn line: it is the props themselves
            band = band[:0]
    ground_y = int(band.min()) if len(band) else h
    if len(band):
        y0, y1 = band.min(), band.max() + 1
        probe = alpha[max(y0 - 3, 0)]
        # the line's anti-aliased edge rows are thinner than half the width: cut 2 more rows each side
        # (still only in columns where nothing stands, so props keep their feet)
        alpha[max(y0 - 2, 0):min(y1 + 2, h), ~probe] = False
    # drop dust specks so they cannot bridge the gaps between props
    lab, n = ndimage.label(alpha)
    if n:
        sizes = ndimage.sum(alpha, lab, range(1, n + 1))
        alpha &= np.isin(lab, [i + 1 for i, s in enumerate(sizes) if s >= 8])
    base = os.path.splitext(name)[0]
    # connected blobs, then merge blobs whose box mostly sits inside another's (loose leaves, flowers,
    # a cut-off canopy) while neighbours whose boxes only touch stay separate
    lab, n = ndimage.label(ndimage.binary_dilation(alpha, iterations=1), structure=np.ones((3, 3)))
    groups = []
    for k, sl in enumerate(ndimage.find_objects(lab), 1):
        if sl is not None:
            groups.append([sl[0].start, sl[1].start, sl[0].stop, sl[1].stop, {k}])
    merged = True
    while merged:
        merged = False
        for i in range(len(groups)):
            for j in range(i + 1, len(groups)):
                a, b = groups[i], groups[j]
                iy = min(a[2], b[2]) - max(a[0], b[0])
                ix = min(a[3], b[3]) - max(a[1], b[1])
                if iy <= 0 or ix <= 0:
                    continue
                area = lambda g: (g[2] - g[0]) * (g[3] - g[1])
                grounded = lambda g: g[2] >= ground_y - 2
                mass = lambda g: int(np.isin(lab, list(g[4])).sum())
                # two big things that both stand on the ground line are separate props (two flag poles
                # whose banners overlap); a small chip at a prop's foot still merges into it
                if grounded(a) and grounded(b) and min(mass(a), mass(b)) >= 0.25 * max(mass(a), mass(b)):
                    continue
                if iy * ix > 0.5 * min(area(a), area(b)):
                    groups[i] = [min(a[0], b[0]), min(a[1], b[1]), max(a[2], b[2]), max(a[3], b[3]), a[4] | b[4]]
                    del groups[j]
                    merged = True
                    break
            if merged:
                break
    objs = []
    for y0, x0, y1, x1, ks in groups:
        sl = (slice(y0, y1), slice(x0, x1))
        m = np.isin(lab[sl], list(ks)) & alpha[sl]
        if m.sum() >= MIN_PROP_PX:
            objs.append((sl, m))
    if objs:  # drop loose fragments (stray leaves, seed tips) far smaller than the real props
        biggest = max(int(m.sum()) for _, m in objs)
        objs = [o for o in objs if o[1].sum() >= 0.04 * biggest]
    objs.sort(key=lambda o: ((o[0][0].start + o[0][0].stop) // 120, o[0][1].start))  # rows, then left->right
    src_img = None
    frame = HD.green_frame(hd_rgb(src)) if HD else None
    for i, (sl, m) in enumerate(objs, 1):
        hang = HANGING.get((base, i))
        if hang:
            m, hang_mask, (hy0, hy1, hx0, hx1), hook = split_hanging(idx[sl], m, sub, hang, f"{base}_{i:02d}")
            if HD:
                group = hang.rsplit("_", 1)[0]
                HD.emit(HD_OUT, frame, sl[0].start + hy0, sl[1].start + hx0, hang_mask[hy0:hy1, hx0:hx1],
                        os.path.join(sub, group, hang + ".png"))
                HD.write_hook(HD_OUT, os.path.join(sub, group, hang + ".json"), f"{base}_{i:02d}", hook)
        save(idx[sl], m, os.path.join(OUT, sub, base, f"{base}_{i:02d}.png"))
        hd_cut = HD.emit(HD_OUT, frame, sl[0].start, sl[1].start, m, os.path.join(sub, base, f"{base}_{i:02d}.png")) if HD else None
        factor = SMALL.get((base, i))
        if factor:
            if src_img is None:
                src_img = load(src, green=True)
            small_idx, small_alpha = shrink(src_img, sl, m, factor)
            save(small_idx, small_alpha, os.path.join(OUT, sub, base, f"{base}_{i:02d}_nho.png"))
            if HD:
                HD.emit_small(HD_OUT, hd_cut[0], hd_cut[1], factor, os.path.join(sub, base, f"{base}_{i:02d}_nho.png"))
    save(idx, alpha, os.path.join(OUT, "_xem", base + "_sheet.png"))
    return len(objs)


# Hanging things cut off their support so they can swing (PendulumSway, pivot Top Center = hook).
# (sheet, object number) -> output name. Check the number in _xem/<sheet>_sheet.png after regenerating.
HANGING = {("dong_co_hoi", 4): "dong_den_long_treo_01"}

# Objects drawn far too big for Truong (48 px tall): also written as <name>_nho.png at this scale of
# their normal size, resampled from the full-size source (not from the 3.5x result) so they stay
# readable. Frames of one animation must share one factor. Bird ~24 px wide (half of Truong), petal ~8 px.
SMALL = {("dong_hat", 6): 0.42, ("dong_hat", 7): 0.42, ("dong_hat", 3): 0.19}


def shrink(src_img, sl, m, factor):
    """Re-sample one prop from the full-size keyed source at `factor` x its 3.5x size. Each target pixel
    takes the palette colour seen most in its source block, with the darkest colour (the outline)
    counted 1.4x so the silhouette survives. Returns (index map, alpha)."""
    y0, y1, x0, x1 = sl[0].start, sl[0].stop, sl[1].start, sl[1].stop
    X0, Y0 = int(round(x0 * SCALE)), int(round(y0 * SCALE))
    X1, Y1 = int(round(x1 * SCALE)), int(round(y1 * SCALE))
    crop = np.asarray(src_img)[Y0:Y1, X0:X1]
    ch, cw = crop.shape[:2]
    # keep only this object's pixels: the low-res mask, grown 1 px and scaled up
    grown = ndimage.binary_dilation(m, iterations=1)
    ys = np.minimum((np.arange(ch) / SCALE).astype(int), m.shape[0] - 1)
    xs = np.minimum((np.arange(cw) / SCALE).astype(int), m.shape[1] - 1)
    opaque = (crop[..., 3] > 127) & grown[ys][:, xs]

    th = max(1, int(round(m.shape[0] * factor)))
    tw = max(1, int(round(m.shape[1] * factor)))
    idx_full = quantize(crop[..., :3].astype(np.float32))
    ty = np.minimum((np.arange(ch) * th) // ch, th - 1)
    tx = np.minimum((np.arange(cw) * tw) // cw, tw - 1)
    cell = (ty[:, None] * tw + tx[None, :])

    outline = int(np.argmin(PAL_LAB[:, 0]))
    weight = np.where(idx_full == outline, 1.4, 1.0)
    votes = np.zeros((th * tw, len(PALETTE)))
    np.add.at(votes, (cell[opaque], idx_full[opaque]), weight[opaque])
    covered = np.bincount(cell[opaque], minlength=th * tw)
    total = np.bincount(cell.ravel(), minlength=th * tw)
    alpha = (covered >= 0.4 * total).reshape(th, tw)
    idx = votes.argmax(1).astype(np.uint8).reshape(th, tw)
    return idx, alpha


def split_hanging(idx, m, sub, name, parent):
    """Everything below the top beam that does not reach the ground (string, lantern, tassel) becomes
    <name>.png; returns the support's mask. Writes <name>.json with the hook position relative to the
    parent's bottom centre, in pixels (+x right, +y up), for the scene builder."""
    h, w = m.shape
    widths = m.sum(1)
    top = np.arange(h) < h // 3
    wide = top & (widths >= 0.5 * widths[top].max())
    beam = np.arange(runs(wide, 1)[0][0], runs(wide, 1)[0][1])  # first wide run from the top only
    below = m.copy()
    below[:beam.max() + 1] = False
    lab, n = ndimage.label(below, structure=np.ones((3, 3)))
    hang = np.zeros_like(m)
    for k in range(1, n + 1):
        comp = lab == k
        if not comp[-3:].any():  # the post stands on the bottom rows; the lantern does not
            hang |= comp
    ys, xs = np.where(hang)
    y0, y1, x0, x1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
    save(idx[y0:y1, x0:x1], hang[y0:y1, x0:x1], os.path.join(OUT, sub, name.rsplit("_", 1)[0], name + ".png"))
    hook = ((x0 + x1) / 2 - w / 2, h - y0)
    import json
    with open(os.path.join(OUT, sub, name.rsplit("_", 1)[0], name + ".json"), "w", encoding="utf-8") as f:
        json.dump({"parent": parent, "hook_px": [float(hook[0]), float(hook[1])]}, f)
    return m & ~hang, hang, (y0, y1, x0, x1), hook


def runs(filled, gap):
    """[start, end) spans of True, merging spans separated by fewer than `gap` empty cells."""
    idx = np.flatnonzero(filled)
    if not len(idx):
        return []
    out, s, prev = [], idx[0], idx[0]
    for i in idx[1:]:
        if i - prev > gap:
            out.append((s, prev + 1))
            s = i
        prev = i
    out.append((s, prev + 1))
    return out


def kind(rel):
    n = os.path.basename(rel)
    if n == "dong_song.png":
        return "ground"
    if rel.startswith("dong") or "_do_vat" in n:
        return "props"
    if n.endswith("_xa.png"):
        return "far"
    if n.endswith("_dat.png"):
        return "ground"
    return None  # toan canh / noi = layout reference only


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--only", help="process just this file name")
    ap.add_argument("--hd", action="store_true", help="also write full-size cut-outs to map/hd/")
    args = ap.parse_args()
    if args.hd:
        global HD
        sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
        import hd as hd_module
        HD = hd_module
    jobs = []
    for d in ("", "dong"):
        folder = os.path.join(SRC, d)
        for n in sorted(os.listdir(folder)):
            rel = os.path.join(d, n) if d else n
            if n.endswith(".png") and kind(rel) and (not args.only or n == args.only):
                jobs.append((rel, kind(rel)))
    for rel, k in jobs:
        src = os.path.join(SRC, rel)
        if k == "far":
            do_far(src, os.path.basename(rel))
            print(f"far    {rel}")
        elif k == "ground":
            do_ground(src, os.path.basename(rel))
            print(f"ground {rel}")
        else:
            cnt = do_props(src, os.path.basename(rel), "dong" if rel.startswith("dong") else "")
            print(f"props  {rel}: {cnt} objects")
    if not jobs:
        sys.exit("no matching map images")


if __name__ == "__main__":
    main()
