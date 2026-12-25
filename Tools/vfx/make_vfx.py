#!/usr/bin/env python3
"""Generates the Dong Ho woodcut VFX sprites into Assets/_Project/Art/VFX/ (deterministic).

Strips are named <name>_<N>f.png (N equal cells, left to right); the Unity import rule slices them.
Flat palette colours (Design/data/bang_mau.json), thick dark outline, torn brush edges, HD at PPU 56.
Usage: python3 Tools/vfx/make_vfx.py [--preview DIR]
"""
import json
import math
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Assets/_Project/Art/VFX"
SS = 3  # supersampling

INK = (0x1E, 0x1B, 0x18)
RED = (0xB5, 0x45, 0x2A)
CLAY = (0xA4, 0x55, 0x3A)
YELLOW = (0xD9, 0xA4, 0x41)
INDIGO = (0x2F, 0x4A, 0x6B)
MUD = (0x7A, 0x52, 0x36)
PAPER = (0xEF, 0xE6, 0xD2)
DUST = (0xC9, 0xB3, 0x92)  # paper mixed with mud, for dust only


# ---------------------------------------------------------------- helpers
def noise(w, h, cell, seed):
    """Smooth value noise in [-1, 1]."""
    r = np.random.default_rng(seed)
    small = r.random((max(2, h // cell + 2), max(2, w // cell + 2))).astype(np.float32)
    img = Image.fromarray((small * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
    return np.asarray(img, np.float32) / 127.5 - 1.0


class Cell:
    """One animation frame, drawn in final pixels, rendered supersampled."""

    def __init__(self, w, h, seed, tear=3.0):
        self.w, self.h = w, h
        self.W, self.H = w * SS, h * SS
        y, x = np.mgrid[0:self.H, 0:self.W].astype(np.float32)
        x, y = (x + 0.5) / SS, (y + 0.5) / SS
        # Torn brush edge: warp the sampling coordinates with two octaves of noise.
        self.x = x + tear * (noise(self.W, self.H, 9 * SS, seed) * 0.8 + noise(self.W, self.H, 3 * SS, seed + 1) * 0.6)
        self.y = y + tear * (noise(self.W, self.H, 9 * SS, seed + 2) * 0.8 + noise(self.W, self.H, 3 * SS, seed + 3) * 0.6)
        self.grain = noise(self.W, self.H, 2 * SS, seed + 4)
        self.layers = []

    def empty(self):
        return np.zeros((self.H, self.W), bool)

    def circle(self, cx, cy, r):
        return (self.x - cx) ** 2 + (self.y - cy) ** 2 <= r * r

    def ellipse(self, cx, cy, rx, ry, ang=0.0):
        c, s = math.cos(ang), math.sin(ang)
        dx, dy = self.x - cx, self.y - cy
        u, v = dx * c + dy * s, -dx * s + dy * c
        return (u / max(rx, 0.1)) ** 2 + (v / max(ry, 0.1)) ** 2 <= 1

    def stroke(self, pts, widths):
        """Brush stroke through points with a width per point."""
        m = self.empty()
        for (x0, y0), (x1, y1), w0, w1 in zip(pts, pts[1:], widths, widths[1:]):
            dx, dy = x1 - x0, y1 - y0
            d2 = dx * dx + dy * dy + 1e-6
            t = np.clip(((self.x - x0) * dx + (self.y - y0) * dy) / d2, 0, 1)
            dist = np.hypot(self.x - x0 - t * dx, self.y - y0 - t * dy)
            m |= dist <= (w0 + (w1 - w0) * t) / 2
        return m

    def poly(self, pts):
        inside = np.zeros((self.H, self.W), bool)
        for (x0, y0), (x1, y1) in zip(pts, pts[1:] + pts[:1]):
            if y0 == y1:
                continue
            cond = (self.y >= min(y0, y1)) & (self.y < max(y0, y1))
            inside ^= cond & (self.x < x0 + (self.y - y0) * (x1 - x0) / (y1 - y0))
        return inside

    def arc(self, cx, cy, r, a0, a1, width, taper=(0.15, 1.0, 0.0), n=28, sy=1.0):
        """Crescent brush arc; taper = widths at start, middle, end (fractions of width)."""
        pts, ws = [], []
        for i in range(n + 1):
            t = i / n
            a = math.radians(a0 + (a1 - a0) * t)
            pts.append((cx + r * math.cos(a), cy + r * math.sin(a) * sy))
            ws.append(width * np.interp(t, [0, 0.55, 1], taper))
        return self.stroke(pts, ws)

    def add(self, mask, color, outline=0.0):
        """Layer; outline > 0 draws an ink border of that many pixels under the fill."""
        if outline > 0 and mask.any():
            self.layers.append((dilate(mask, outline), INK))
        self.layers.append((mask, color))

    def dry(self, mask, amount):
        """Dry-brush holes: remove grain above a threshold (amount 0..1)."""
        return mask & (self.grain < 1.0 - amount * 1.6)

    def bristle(self, mask, coord, amount, seed=3):
        """Dry-brush streaks: cut long bristle lines, constant along the stroke (coord runs across it)."""
        if amount <= 0:
            return mask
        r = np.random.default_rng(seed)
        line = 2.6  # bristle thickness in px
        table = r.random(1024)
        idx = np.floor(coord / line).astype(int) % 1024
        return mask & (table[idx] > amount * 0.8)

    def render(self):
        rgb = np.zeros((self.H, self.W, 3), np.float32)
        a = np.zeros((self.H, self.W), np.float32)
        for m, c in self.layers:
            rgb[m] = c
            a[m] = 1
        prem = Image.fromarray(np.dstack([rgb * a[..., None], a * 255]).astype(np.uint8), "RGBA")
        small = np.asarray(prem.resize((self.w, self.h), Image.BOX), np.float32)
        al = small[..., 3:4]
        col = np.where(al > 0, small[..., :3] * 255.0 / np.maximum(al, 1), 0)
        al = np.where(al < 12, 0, al)
        # Keep a 2 px clear border so neighbouring cells never bleed.
        al[:2] = al[-2:] = 0
        al[:, :2] = al[:, -2:] = 0
        return Image.fromarray(np.dstack([np.clip(col, 0, 255), al]).astype(np.uint8), "RGBA")


def dilate(mask, px):
    img = Image.fromarray(mask.astype(np.uint8) * 255)
    r = int(round(px * SS))
    while r > 0:
        step = min(r, 3)
        img = img.filter(ImageFilter.MaxFilter(step * 2 + 1))
        r -= step
    return np.asarray(img) > 127


def strip(name, frames):
    w, h = frames[0].size
    assert w % 4 == 0 and h % 4 == 0, name
    sheet = Image.new("RGBA", (w * len(frames), h))
    for i, f in enumerate(frames):
        sheet.paste(f, (i * w, 0))
    sheet.save(OUT / f"{name}_{len(frames)}f.png", optimize=True)


def drops(c, seed, cx, cy, n, dist, size, a0=0, a1=360, gravity=0.0, sx=1.0, sy=1.0):
    """Spatter: teardrops flung from (cx, cy)."""
    r = np.random.default_rng(seed)
    m = c.empty()
    for i in range(n):
        a = math.radians(a0 + (a1 - a0) * (i + r.random() * 0.8) / n)
        d = dist * (0.7 + 0.5 * r.random())
        s = size * (0.6 + 0.8 * r.random())
        x, y = cx + math.cos(a) * d * sx, cy + math.sin(a) * d * sy + gravity
        tx, ty = x - math.cos(a) * s * 2.6 * sx, y - math.sin(a) * s * 2.6 * sy
        m |= c.stroke([(tx, ty), (x, y)], [0.3, s * 2])
    return m


# ---------------------------------------------------------------- effects
def slash(name, size, n, heavy):
    frames = []
    k = size / 112.0
    for i in range(n):
        t = i / (n - 1)
        c = Cell(size, size, 100 + (50 if heavy else 0) + i, tear=2.2 * k)
        cx, cy = size * 0.40, size * 0.50
        sweep = [0.75, 1.0, 1.0, 1.0, 1.0][i]
        start = -105 + 70 * max(0, t - 0.25)
        end = -105 + 200 * sweep
        width = (34 if heavy else 30) * k * (1.0 - 0.42 * t)
        rad = np.hypot(c.x - cx, c.y - cy)
        arc = c.arc(cx, cy, 34 * k, start, end, width, (0.1, 1.0, 0.12))
        arc = c.bristle(arc, rad, max(0, t - 0.2) * 0.8)
        if heavy:
            arc2 = c.bristle(c.arc(cx - 6 * k, cy, 21 * k, start + 20, end - 10, width * 0.42, (0.1, 1.0, 0.1)), rad, t * 0.7, 5)
            c.add(arc2, RED, 2.5)
        c.add(arc, INK)
        # pale rim so ink reads on night and indigo backgrounds
        c.layers.insert(0, (dilate(arc, 2.0), PAPER))
        core = c.arc(cx, cy, 36.5 * k, start + 30, end - 12, width * 0.30, (0.0, 1.0, 0.0))
        c.add(c.bristle(core, rad, t * 0.6, 7), PAPER)
        if i >= 1:
            sp = drops(c, 7 + heavy, cx, cy, 11 if heavy else 7, (36 + 12 * t) * k, (3.6 if heavy else 2.8) * k * (1 - 0.55 * t), -70, 80)
            c.add(sp, RED if heavy else INK, 1.0 if heavy else 0)
        if i == 0:  # impact burst
            hit = (cx + 30 * k, cy)
            pts = []
            for j in range(16):
                a = j / 16 * math.tau
                rr = (22 if j % 2 == 0 else 8) * k * (1.25 if heavy and j % 4 == 0 else 1)
                pts.append((hit[0] + rr * math.cos(a), hit[1] + rr * math.sin(a)))
            burst = c.poly(pts)
            c.add(burst, RED if heavy else YELLOW, 3.0)
            c.add(c.circle(hit[0], hit[1], 6 * k), PAPER)
        frames.append(c.render())
    strip(name, frames)


def charge():
    """Ink rolling around the body while charging (loops): woodcut cloud curls orbiting upwards."""
    frames = []
    n, w, h = 6, 168, 196

    def wisp(c, cy, rx, ry, start, span, wd, col):
        """A flame-like brush stroke orbiting the body, ending in a cloud hook (woodcut may cuon)."""
        pts, ws = [], []
        for k in range(20):  # body of the stroke along the orbit, rising slightly
            u = k / 19
            a = start + span * u
            pts.append((w / 2 + rx * math.cos(a), cy + ry * math.sin(a) - 14 * u))
            ws.append(wd * np.interp(u, [0, 0.7, 1], [0.04, 0.85, 1.0]))
        hx, hy = pts[-1]
        dx, dy = hx - pts[-2][0], hy - pts[-2][1]
        d = math.atan2(dy, dx)
        r0 = wd * 0.75
        ox, oy = hx + r0 * math.sin(d), hy - r0 * math.cos(d)  # hook curls upwards
        a0 = math.atan2(hy - oy, hx - ox)
        hook = []
        for k in range(1, 15):
            u = k / 14
            rr = r0 * (1 - 0.62 * u)
            hook.append((ox + rr * math.cos(a0 - u * 4.6), oy + rr * math.sin(a0 - u * 4.6)))
        m = c.stroke(pts + hook, ws + [wd * (0.8 - 0.45 * k / 13) for k in range(14)])
        c.add(m, col, 2.2)
        c.add(c.stroke(pts[9:] + hook[:9], [0.4] + [2.6] * (len(pts[9:] + hook[:9]) - 2) + [0.8]), PAPER)

    for i in range(n):
        ph = i / n
        c = Cell(w, h, 200 + i, tear=1.8)
        for level, (cy, rx, wd, count, col) in enumerate([(164, 56, 19, 3, INK), (118, 48, 14, 2, INDIGO), (78, 36, 11, 2, INK)]):
            for j in range(count):
                a = math.tau * (j + ph) / count + level * 1.3
                wisp(c, cy, rx, rx * 0.24, a, 2.0 if count == 3 else 2.5, wd, col)
        r = np.random.default_rng(5)
        for j in range(8):  # rising ink flicks
            x = 30 + r.random() * 108
            y = 150 - ((r.random() + ph) % 1.0) * 130
            c.add(c.stroke([(x, y + 15), (x + 3 * math.sin(y / 9), y)], [0.5, 6.5]), RED if j % 3 == 0 else INK, 1.2)
        frames.append(c.render())
    strip("charge_roll", frames)


def seal():
    """Square vermilion stamp (dau son) with carved tiger-claw strokes."""
    frames = []
    S = 128
    for i, (scale, dry) in enumerate([(1.18, 0.0), (1.0, 0.0), (1.02, 0.12), (1.04, 0.45)]):
        c = Cell(S, S, 300, tear=1.8)
        h = S / 2

        def p(x, y):
            a = math.radians(-8)
            return (h + (x * math.cos(a) - y * math.sin(a)) * scale, h + (x * math.sin(a) + y * math.cos(a)) * scale)

        def sq(r):
            return c.poly([p(-r, -r), p(r, -r), p(r, r), p(-r, r)])

        c.add(c.dry(sq(46), dry), RED, 4.0)
        c.add(c.dry(sq(38) & ~sq(32), dry), PAPER)
        for off in (-15, 1, 17):  # three claw marks
            m = c.stroke([p(off + 10, -24), p(off + 1, -4), p(off - 12, 22)], [1, 11 * scale, 2])
            c.add(c.dry(m, dry), PAPER)
        c.add(c.dry(c.circle(*p(19, 18), 5) | c.circle(*p(-20, -18), 4), dry), PAPER)
        if i == 0:
            c.add(drops(c, 31, h, h, 12, 58, 3.5), RED, 1.0)
        frames.append(c.render())
    strip("seal", frames)


def mud():
    """Mud crown splash on a throw (bottom pivot)."""
    frames = []
    n, w, h = 6, 224, 140
    rise = [0.55, 0.9, 1.0, 0.85, 0.5, 0.2]
    for i in range(n):
        t = i / (n - 1)
        c = Cell(w, h, 400 + i, tear=2.6)
        cx, base = w / 2, h - 16
        body = c.ellipse(cx, base, 44 + 56 * t, 13 - 5 * t)
        r = np.random.default_rng(41)
        for j in range(9):  # crown tongues
            u = (j - 4) / 4
            hh = (84 - 34 * abs(u)) * rise[i] * (0.75 + 0.45 * r.random())
            x0 = cx + u * (30 + 28 * t)
            tip = (cx + u * (48 + 52 * t), base - hh)
            if i < 4:
                body |= c.stroke([(x0, base), ((x0 + tip[0]) / 2 - u * 8, base - hh * 0.62), tip], [22 * (1 - t * 0.5), 12 * (1 - t * 0.4), 3])
            body |= c.circle(tip[0] + u * 6, tip[1] - 6 - 4 * i + 2.2 * i * i, max(2.0, (8 - 1.1 * i) * (0.7 + 0.6 * r.random())))
        c.add(c.dry(body, max(0, t - 0.55) * 0.8), MUD, 3.0)
        if i < 4:
            hl = c.ellipse(cx - 6, base - 3, 30 + 40 * t, 4)
            for j in (-3, -1, 2):
                u = j / 4
                hl |= c.stroke([(cx + u * 36, base - 8), (cx + u * (46 + 30 * t), base - 56 * rise[i] * (1 - 0.3 * abs(u)))], [6, 1])
            c.add(hl, CLAY)
        c.add(drops(c, 43, cx, base - 20, 14, 46 + 56 * t, 4.2 * (1 - 0.5 * t), 185, 355, gravity=34 * t * t), MUD, 2.0)
        frames.append(c.render())
    strip("mud_splash", frames)


def puffs(c, items, color, shade, dry):
    body = c.empty()
    for x, y, r in items:
        body |= c.circle(x, y, r)
    c.add(c.dry(body, dry), color, 2.6)
    for x, y, r in items:  # woodcut curl inside each puff
        if r > 7:
            c.add(c.dry(c.arc(x, y, r * 0.55, 160, 400, max(2.2, r * 0.2), (0.2, 1.0, 0.1)), dry) & body, shade)


def dust_land():
    frames = []
    n, w, h = 5, 196, 84
    for i in range(n):
        t = i / (n - 1)
        c = Cell(w, h, 500 + i, tear=1.8)
        base = h - 8
        items = []
        for side in (-1, 1):
            for j, (d, r) in enumerate([(14, 17), (34, 13), (52, 9)]):
                rr = r * (0.75 + 0.55 * math.sin(math.pi * min(1, t * 0.85 + 0.15)))
                if i == n - 1:
                    rr *= 0.6
                items.append((w / 2 + side * (d + 34 * t), base - rr * 0.75 - j * 2 - 8 * t * (j % 2), rr))
        puffs(c, items, DUST, MUD, 0)
        c.add(c.stroke([(w / 2 - 40 - 46 * t, base), (w / 2 - 6, base + 1)], [1, 4]) |
              c.stroke([(w / 2 + 6, base + 1), (w / 2 + 40 + 46 * t, base)], [4, 1]), MUD)
        frames.append(c.render())
    strip("dust_land", frames)


def dust_dash():
    """Dust kicked behind a fighter moving right (flipped with facing in game)."""
    frames = []
    n, w, h = 4, 140, 84
    for i in range(n):
        t = i / (n - 1)
        c = Cell(w, h, 550 + i, tear=1.8)
        base = h - 8
        items = [(102 - 30 * t, base - 16, 17 - 4 * t), (76 - 36 * t, base - 14 - 8 * t, 14 - 3 * t),
                 (54 - 32 * t, base - 8 - 10 * t, 10 - 3 * t)]
        puffs(c, items, DUST, MUD, 0)
        for k, y in enumerate((base - 44, base - 32, base - 3)):
            c.add(c.stroke([(30 + 8 * k - 14 * t, y), (108 - 20 * t, y + 2)], [0.5, 5 - 3 * t]), INK)
        frames.append(c.render())
    strip("dust_dash", frames)


def shards(name, seed, colors, wood):
    """Broken guard (carved shield pieces) or broken weapon (bamboo/wood splinters)."""
    frames = []
    n, S = 5, 168
    for i in range(n):
        t = i / (n - 1)
        c = Cell(S, S, seed + i, tear=1.0)
        h = S / 2
        r = np.random.default_rng(seed)
        count = 9 if wood else 8
        for j in range(count):
            a = (j + 0.6 * r.random()) / count * math.tau
            d = 14 + 56 * (1 - (1 - t) ** 2) * (0.7 + 0.45 * r.random())
            x, y = h + math.cos(a) * d, h + math.sin(a) * d + 22 * t * t
            spin = r.random() * math.tau + t * (4 if j % 2 else -4)
            s = (1 - 0.45 * t) * (0.75 + 0.5 * r.random())
            ux, uy = math.cos(spin), math.sin(spin)

            def p(u, v):
                return (x + (u * ux - v * uy) * s, y + (u * uy + v * ux) * s)

            if wood:
                m = c.poly([p(-24, -3), p(-10, -6), p(8, -4), p(26, -1), p(10, 1), p(15, 5), p(-8, 5), p(-15, 1)])
            else:
                m = c.poly([p(-14, -11), p(17, -3), p(3, 4), p(-6, 17)])
            col = colors[j % len(colors)]
            c.add(c.dry(m, max(0, t - 0.6)), col, 3.0)
            c.add(c.stroke([p(-11, -1), p(9, 0)], [1, 2.4]) & m, PAPER if col != PAPER else INK)
        if i < 2:
            pts = []
            for j in range(18):
                a = j / 18 * math.tau
                rr = (40 - 8 * i) if j % 2 == 0 else (14 - 3 * i)
                pts.append((h + rr * math.cos(a), h + rr * math.sin(a)))
            c.add(c.poly(pts), PAPER, 3.0)
            c.add(c.circle(h, h, 10 - 4 * i), RED if not wood else YELLOW)
        if wood:
            c.add(drops(c, seed + 9, h, h, 12, 26 + 44 * t, 2.6 * (1 - 0.6 * t), gravity=14 * t * t), CLAY, 1.2)
        frames.append(c.render())
    strip(name, frames)


def trail():
    """Long ink swipe left to right behind a special move."""
    frames = []
    n, w, h = 5, 280, 140
    for i in range(n):
        t = i / (n - 1)
        c = Cell(w, h, 600 + i, tear=3.0)
        head = [180, 250, 262, 266, 268][i]
        tail = [16, 20, 56, 112, 180][i]
        xs = np.linspace(tail, head, 14)

        def path(off, amp, wmax, ph):
            pts = [(x, h / 2 + off + amp * math.sin((x - 16) / 250 * math.pi * 1.5 + ph)) for x in xs]
            ws = [wmax * (1 - 0.6 * t) * np.interp(k / 13, [0, 0.75, 1], [0.04, 1.0, 0.35]) for k in range(14)]
            return c.stroke(pts, ws)

        across = c.y - (h / 2 + 16 * np.sin((c.x - 16) / 250 * math.pi * 1.5))
        main = c.bristle(path(0, 16, 46, 0), across, t * 0.75 + 0.08)
        c.add(c.bristle(path(-32, 10, 13, 0.8), across, t * 0.6, 9), INK)
        c.add(c.bristle(path(31, 9, 10, -0.7), across, t * 0.6, 11), RED, 1.5)
        c.add(main, INK)
        c.layers.insert(0, (dilate(main, 2.0), PAPER))
        c.add(c.bristle(path(-6, 16, 8, 0), across, t * 0.5, 13), PAPER)
        c.add(c.bristle(path(9, 16, 5, 0.15), across, t * 0.5, 15), RED)
        c.add(drops(c, 61, head - 20, h / 2, 9, 14 + 34 * t, 4.0 * (1 - 0.6 * t), -80, 80, sy=1.4), INK)
        frames.append(c.render())
    strip("special_trail", frames)


def roar():
    """Ho Khieu: ink shock wave fronts travelling right."""
    frames = []
    n, w, h = 5, 168, 224
    for i in range(n):
        t = i / (n - 1)
        c = Cell(w, h, 650 + i, tear=2.8)
        for k, (dx, r, wd, col) in enumerate([(0, 100, 26, INK), (-30, 76, 17, INDIGO), (-56, 52, 12, INK)]):
            span = 46 + 12 * t + k * 4
            arc = c.arc(30 + dx + 12 * t + (w - 150), h / 2, r * (0.82 + 0.18 * t), -span, span, wd * (1 - 0.45 * t), (0.05, 1.0, 0.05), sy=1.05)
            arc = c.bristle(arc, np.hypot(c.x - 30 - dx - 12 * t - (w - 150), c.y - h / 2), t * 0.6, 17 + k)
            c.add(arc, col, 0)
            c.layers.insert(len(c.layers) - 1, (dilate(arc, 2.2), PAPER))
        c.add(drops(c, 66, 70, h / 2, 9, 68 + 24 * t, 4.0 * (1 - 0.6 * t), -55, 55, sy=1.2), INK)
        frames.append(c.render())
    strip("roar_wave", frames)


def ring():
    """Brush ring (enso) pulsed for the drum cues; white-ish so the game can tint it."""
    frames = []
    S = 224
    for i in range(4):
        c = Cell(S, S, 700 + i, tear=2.6)
        h = S / 2
        a = i * 37 - 90
        m = c.arc(h, h, 92, a, a + 338, 20, (1.0, 0.75, 0.15), n=64)
        c.add(c.dry(m, 0.06 + 0.05 * i), PAPER, 3.5)
        c.add(c.arc(h, h, 77, a + 60, a + 250, 5, (0.1, 1.0, 0.1), n=40), PAPER, 1.8)
        frames.append(c.render())
    strip("drum_ring", frames)


def fleck():
    """Giay diep: mother-of-pearl powder flecks."""
    frames = []
    S = 32
    for i, s in enumerate([0.45, 0.75, 1.0, 0.65]):
        c = Cell(S, S, 800 + i, tear=0.5)
        h, r = S / 2, 12 * s
        star = c.poly([(h, h - r), (h + r * 0.28, h - r * 0.28), (h + r, h), (h + r * 0.28, h + r * 0.28),
                       (h, h + r), (h - r * 0.28, h + r * 0.28), (h - r, h), (h - r * 0.28, h - r * 0.28)])
        c.add(star, PAPER, 1.6)
        c.add(c.circle(h, h, 3 * s), YELLOW)
        frames.append(c.render())
    strip("diep_fleck", frames)


def banners():
    """Large calligraphy-like move names: ink brush band, paper lettering, red seal."""
    moves = json.loads((ROOT / "Design/data/chieu_hac_ho_quyen.json").read_text(encoding="utf-8"))
    moves = moves if isinstance(moves, list) else next(v for v in moves.values() if isinstance(v, list))
    fonts = ["/usr/share/fonts/truetype/dejavu/DejaVuSerif-BoldItalic.ttf",
             "/usr/share/fonts/truetype/dejavu/DejaVuSerif-Bold.ttf",
             "/usr/share/fonts/truetype/freefont/FreeSerifBoldItalic.ttf"]
    font_path = next(f for f in fonts if Path(f).exists())
    W, H = 560, 128
    for k, mv in enumerate(moves):
        mid, name = mv["id"], mv["ten"]
        c = Cell(W, H, 900 + k, tear=2.6)
        band = c.stroke([(18, 70), (90, 62), (280, 66), (470, 60), (540, 56)], [30, 92, 80, 66, 10])
        band |= c.stroke([(30, 98), (300, 104), (500, 92)], [2, 14, 2])
        c.add(c.dry(band, 0.06), INK)
        c.layers.insert(0, (dilate(band, 2.5), PAPER))
        base = c.render()

        size = 58
        while True:
            font = ImageFont.truetype(font_path, size * SS)
            box = font.getbbox(name)
            if box[2] - box[0] <= 420 * SS or size <= 30:
                break
            size -= 2
        txt = Image.new("L", (W * SS, H * SS))
        d = ImageDraw.Draw(txt)
        d.text((270 * SS - (box[0] + box[2]) / 2, 64 * SS - (box[1] + box[3]) / 2), name, font=font, fill=255)
        arr = np.asarray(txt, np.float32)
        yy, xx = np.mgrid[0:H * SS, 0:W * SS]
        dx = (noise(W * SS, H * SS, 5 * SS, 950 + k) * 1.3 * SS).astype(int)
        dy = (noise(W * SS, H * SS, 5 * SS, 970 + k) * 1.3 * SS).astype(int)
        m = arr[np.clip(yy + dy, 0, H * SS - 1), np.clip(xx + dx, 0, W * SS - 1)] > 110

        def layer(mask, color):
            a = Image.fromarray(mask.astype(np.uint8) * 255).resize((W, H), Image.BOX)
            im = Image.new("RGBA", (W, H), color + (0,))
            im.putalpha(a)
            return im

        out = base.copy()
        out.alpha_composite(layer(dilate(m, 3.0), RED))
        out.alpha_composite(layer(m, PAPER))
        stamp = Cell(W, H, 990, tear=1.2)
        sq = stamp.poly([(504, 74), (538, 70), (542, 104), (508, 108)])
        stamp.add(sq, RED, 2.5)
        stamp.add(stamp.stroke([(532, 78), (520, 92), (512, 102)], [1, 6, 1]) |
                  stamp.stroke([(520, 77), (513, 86)], [1, 4]), PAPER)
        out.alpha_composite(stamp.render())
        out.save(OUT / f"ten_{mid}.png", optimize=True)


def preview(dest):
    """Contact sheets on a grey-green and a night background, for eyeballing."""
    dest.mkdir(parents=True, exist_ok=True)
    files = sorted(OUT.glob("*f.png"))
    for part, group in enumerate([files[:7], files[7:]]):
        ims = [Image.open(f).convert("RGBA") for f in group]
        sheet = Image.new("RGBA", (max(i.width for i in ims) + 20, sum(i.height + 10 for i in ims) + 10), (150, 165, 130, 255))
        y = 10
        for n, im in enumerate(ims):
            if n % 2:
                sheet.paste((60, 78, 105, 255), (0, y - 5, sheet.width, y + im.height + 5))
            sheet.alpha_composite(im, (10, y))
            y += im.height + 10
        sheet.save(dest / f"strips{part}.png")
    names = sorted(OUT.glob("ten_*.png"))
    sheet = Image.new("RGBA", (560 * 2 + 30, 138 * 5 + 10), (150, 165, 130, 255))
    for i, f in enumerate(names):
        sheet.alpha_composite(Image.open(f).convert("RGBA"), (10 + (i % 2) * 570, 10 + (i // 2) * 138))
    sheet.save(dest / "names.png")


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    slash("slash_light", 112, 4, False)
    slash("slash_heavy", 196, 5, True)
    charge()
    seal()
    mud()
    dust_land()
    dust_dash()
    shards("guard_shards", 1100, [YELLOW, INDIGO, YELLOW, PAPER], False)
    shards("weapon_splinters", 1200, [MUD, YELLOW, CLAY], True)
    trail()
    roar()
    ring()
    fleck()
    banners()
    if "--preview" in sys.argv:
        preview(Path(sys.argv[sys.argv.index("--preview") + 1]))


if __name__ == "__main__":
    main()
