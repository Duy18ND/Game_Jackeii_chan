#!/usr/bin/env python3
"""Synthesises every temporary sound of the game from scratch (no samples, no downloads).

Run from anywhere:  python3 Tools/audio/make_sfx.py
Output: Assets/_Project/Audio/{Sfx,Drum,Music,Ambience}/*.wav, mono 44.1 kHz 16-bit, peak -3 dBFS.
The script re-reads every file it wrote and checks it numerically; exit code 1 when a check fails.
Deterministic: the same numpy version gives the same files.
"""
import os
import sys
import wave
import zlib

import numpy as np

SR = 44100
PEAK = 10 ** (-3 / 20)
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "_Project", "Audio")


# ---------------------------------------------------------------- basics
def rng(tag):
    return np.random.default_rng(zlib.crc32(tag.encode()))


def n_of(seconds):
    return int(round(seconds * SR))


def t_of(seconds):
    return np.arange(n_of(seconds)) / SR


def band(x, lo=0.0, hi=SR / 2, soft=0.25):
    """Zero-phase FFT band filter with soft edges. Circular, so a periodic input stays periodic."""
    spec = np.fft.rfft(x)
    f = np.fft.rfftfreq(len(x), 1 / SR)
    gain = np.ones_like(f)
    if lo > 0:
        gain *= 1 / (1 + (lo / np.maximum(f, 1e-3)) ** (2 / soft))
    if hi < SR / 2:
        gain *= 1 / (1 + (f / hi) ** (2 / soft))
    return np.fft.irfft(spec * gain, len(x))


def noise(seconds, lo, hi, tag):
    x = band(rng(tag).standard_normal(n_of(seconds)), lo, hi)
    return x / (np.max(np.abs(x)) + 1e-9)


def env(seconds, decay, attack=0.002):
    t = t_of(seconds)
    return np.exp(-t * decay) * np.clip(t / attack, 0, 1)


def sweep(seconds, f0, f1, rate):
    """Sine whose frequency falls (or rises) exponentially from f0 to f1."""
    t = t_of(seconds)
    f = f1 + (f0 - f1) * np.exp(-t * rate)
    return np.sin(2 * np.pi * np.cumsum(f) / SR)


def mix(length, *parts):
    """parts: (start_seconds, gain, samples)."""
    out = np.zeros(n_of(length))
    for start, gain, x in parts:
        a = n_of(start)
        b = min(len(out), a + len(x))
        if b > a:
            out[a:b] += gain * x[: b - a]
    return out


def add_loop(out, start, gain, x):
    """Adds x into a loop buffer; the tail wraps to the start, which keeps the seam continuous."""
    idx = (n_of(start) + np.arange(len(x))) % len(out)
    np.add.at(out, idx, gain * x)


# ---------------------------------------------------------------- instruments
def big_drum(tag="big", base=72.0, seconds=0.9, decay=6.0):
    body = sweep(seconds, base * 1.7, base, 28) * env(seconds, decay)
    mode = sweep(seconds, base * 2.6, base * 1.59, 30) * env(seconds, decay * 2)
    skin = noise(seconds, 150, 2500, tag) * env(seconds, 45, 0.001)
    return body + 0.45 * mode + 0.5 * skin


def small_drum(tag="small", base=190.0, seconds=0.35):
    body = sweep(seconds, base * 1.45, base, 40) * env(seconds, 16)
    mode = np.sin(2 * np.pi * base * 1.62 * t_of(seconds)) * env(seconds, 26)
    skin = noise(seconds, 600, 5000, tag) * env(seconds, 55, 0.001)
    return body + 0.35 * mode + 0.45 * skin


def rim(tag="rim"):
    s = 0.09
    return 0.6 * np.sin(2 * np.pi * 1750 * t_of(s)) * env(s, 90, 0.001) + noise(s, 1500, 7000, tag) * env(s, 110, 0.001)


def mo(freq=620.0, seconds=0.16):
    """Wooden fish block: hollow, quickly damped, inharmonic."""
    t = t_of(seconds)
    x = np.sin(2 * np.pi * freq * t) * env(seconds, 34, 0.001)
    x += 0.5 * np.sin(2 * np.pi * freq * 1.71 * t) * env(seconds, 55, 0.001)
    x += 0.25 * np.sin(2 * np.pi * freq * 2.93 * t) * env(seconds, 90, 0.001)
    return x


def pluck(freq, seconds, tag="pluck"):
    """Karplus-Strong plucked string."""
    n = n_of(seconds)
    period = max(2, int(round(SR / freq - 0.5)))
    line = rng(tag + str(freq)).uniform(-1, 1, period)
    line = np.convolve(line, [0.25, 0.5, 0.25], mode="same")
    line -= line.mean()
    out = np.empty(n)
    prev = line[-1]
    for i in range(n):
        v = line[i % period]
        out[i] = v
        line[i % period] = 0.4985 * (v + prev)
        prev = v
    fade = np.clip((seconds - t_of(seconds)) / 0.05, 0, 1)
    return out * fade


def flute(freq, seconds, tag="flute", slide=0.94):
    """Breathy bamboo flute: slight scoop into the note, delayed vibrato."""
    t = t_of(seconds)
    f = freq * (1 - (1 - slide) * np.exp(-t * 38))
    f *= 1 + 0.011 * np.sin(2 * np.pi * 5.4 * t) * np.clip((t - 0.12) / 0.2, 0, 1)
    ph = 2 * np.pi * np.cumsum(f) / SR
    tone = np.sin(ph) + 0.28 * np.sin(2 * ph) + 0.12 * np.sin(3 * ph) + 0.04 * np.sin(4 * ph)
    breath = noise(seconds, freq * 1.5, freq * 5, tag)
    shape = np.clip(t / 0.045, 0, 1) * np.clip((seconds - t) / 0.07, 0, 1)
    return (tone + 0.1 * breath) * shape


def formant_voice(seconds, f0, f1, formants, tag):
    t = t_of(seconds)
    f = f1 + (f0 - f1) * np.exp(-t * 9)
    ph = np.cumsum(f) / SR
    buzz = 2 * (ph % 1.0) - 1 + 0.35 * noise(seconds, 300, 6000, tag)
    spec = np.fft.rfft(buzz)
    fr = np.fft.rfftfreq(len(buzz), 1 / SR)
    gain = sum(a / (1 + ((fr - c) / w) ** 2) for c, w, a in formants)
    return np.fft.irfft(spec * gain, len(buzz))


# ---------------------------------------------------------------- effects
def punch(heavy):
    s = 0.34 if heavy else 0.18
    tag = "punch_heavy" if heavy else "punch_light"
    thump = sweep(s, 180 if heavy else 260, 55 if heavy else 110, 35) * env(s, 14 if heavy else 30, 0.001)
    slap = noise(s, 300, 3500 if heavy else 5500, tag) * env(s, 45 if heavy else 75, 0.001)
    out = thump + (0.6 if heavy else 0.8) * slap
    if heavy:
        out += 0.3 * noise(s, 80, 700, tag + "b") * env(s, 18)
    return np.tanh(1.6 * out)


def swoosh(seconds, lo, hi, tag, peak_at=0.55):
    t = t_of(seconds)
    k = t / seconds
    bell = np.exp(-((k - peak_at) / 0.2) ** 2)
    low = noise(seconds, lo, lo * 3, tag + "l")
    high = noise(seconds, hi / 2.5, hi, tag + "h")
    return (low * (1 - k) + high * k) * bell


def mud(seconds, tag, gain=1.0):
    """Wet splat: low noise broken up by a fast random tremolo."""
    r = rng(tag)
    steps = r.uniform(0.15, 1.0, int(seconds * 90) + 2)
    trem = np.interp(t_of(seconds), np.arange(len(steps)) / 90, steps)
    return gain * noise(seconds, 90, 1400, tag) * trem * env(seconds, 11, 0.004)


def ring(freqs, seconds, decay):
    t = t_of(seconds)
    return sum(a * np.sin(2 * np.pi * f * t) * np.exp(-t * decay * (1 + i * 0.35))
               for i, (f, a) in enumerate(freqs)) * np.clip(t / 0.001, 0, 1)


def crack(seconds, tag, count, lo, hi):
    r = rng(tag)
    parts = []
    for i in range(count):
        at = 0 if i == 0 else r.uniform(0.01, seconds * 0.55)
        piece = noise(0.05, lo, hi, tag + str(i)) * env(0.05, 110, 0.001)
        piece += 0.7 * np.sin(2 * np.pi * r.uniform(lo, lo * 3) * t_of(0.05)) * env(0.05, 90, 0.001)
        parts.append((at, 1.0 if i == 0 else r.uniform(0.25, 0.7), piece))
    return mix(seconds, *parts)


def sfx():
    out = {}
    out["punch_light"] = punch(False)
    out["punch_heavy"] = punch(True)
    out["whoosh"] = swoosh(0.22, 250, 3200, "whoosh")
    out["guard_block"] = mix(0.2, (0, 1.0, mo(330, 0.16)), (0, 0.8, punch(False)))
    out["parry_clack"] = mix(0.4, (0, 1.0, mo(1180, 0.14)), (0, 0.7, rim("parry")),
                             (0.004, 0.5, ring([(2350, 1), (3170, 0.6)], 0.38, 11)))
    out["guard_break"] = mix(0.55, (0, 1.0, crack(0.4, "gbreak", 7, 500, 4500)), (0, 0.9, punch(True)),
                             (0.05, 0.6, big_drum("gbreak_d", 58, 0.45, 9)))
    out["throw_thud_mud"] = mix(0.75, (0, 1.0, big_drum("thud", 48, 0.6, 9)), (0.01, 1.1, mud(0.6, "thudmud")),
                                (0.12, 0.35, mud(0.3, "splash")))
    out["footstep"] = mix(0.14, (0, 0.7, sweep(0.1, 150, 70, 60) * env(0.1, 45)), (0.008, 0.8, mud(0.12, "step")))
    out["jump"] = mix(0.24, (0, 0.8, swoosh(0.22, 200, 1800, "jump", 0.4)), (0, 0.6, mud(0.12, "jumpmud")))
    out["land"] = mix(0.3, (0, 1.0, sweep(0.2, 130, 55, 40) * env(0.2, 22)), (0.005, 0.8, mud(0.28, "land")))
    out["weapon_swing"] = swoosh(0.3, 180, 2400, "wswing", 0.6)
    out["weapon_hit"] = mix(0.3, (0, 1.0, mo(430, 0.25)), (0, 0.6, mo(690, 0.2)), (0, 0.8, punch(False)))
    out["weapon_break"] = mix(0.6, (0, 1.0, crack(0.55, "wbreak", 11, 700, 6000)), (0, 0.8, mo(280, 0.3)))
    out["weapon_throw"] = mix(0.45, *[(i * 0.11, 1 - i * 0.18, swoosh(0.14, 300, 2600, "throw%d" % i))
                                      for i in range(4)])
    out["coin"] = mix(0.45, (0, 0.8, ring([(2093, 1), (3137, 0.5), (4670, 0.25)], 0.3, 14)),
                      (0.07, 1.0, ring([(2794, 1), (4186, 0.45)], 0.36, 12)))
    out["eat"] = mix(0.55, *[(i * 0.17, 1.0 - 0.1 * i, noise(0.1, 500, 2800, "chew%d" % i) * env(0.1, 34, 0.008)
                              + 0.5 * sweep(0.1, 260, 140, 30) * env(0.1, 40)) for i in range(3)])
    out["break_jar"] = mix(0.65, (0, 1.0, crack(0.6, "jar", 14, 1200, 9000)),
                           (0, 0.6, ring([(1420, 1), (2210, 0.7), (3650, 0.4)], 0.3, 18)), (0, 0.5, punch(False)))
    out["break_basket"] = mix(0.5, (0, 1.0, crack(0.45, "basket", 12, 250, 2600)), (0, 0.5, mud(0.3, "straw")))
    out["ui_move"] = mo(880, 0.09)
    out["ui_confirm"] = mix(0.3, (0, 0.9, mo(784, 0.12)), (0.08, 1.0, mo(1175, 0.18)))
    out["ui_back"] = mix(0.3, (0, 0.9, mo(784, 0.12)), (0.08, 1.0, mo(523, 0.18)))
    out["save_chime"] = mix(1.3, *[(i * 0.13, 1.0 - 0.1 * i, ring([(f, 1), (f * 2.01, 0.3)], 0.9, 4.5))
                                   for i, f in enumerate([587.33, 783.99, 880.0, 1174.66])])
    ink = swoosh(0.8, 120, 2600, "ink", 0.35) + 0.45 * noise(0.8, 60, 400, "inkrumble") * env(0.8, 4, 0.1)
    out["special_ink_rush"] = mix(0.85, (0, 1.0, ink), (0.02, 0.7, big_drum("inkd", 62, 0.7, 6)),
                                  (0.3, 0.35, mud(0.4, "inksplat")))
    s = 0.34
    out["shout"] = formant_voice(s, 215, 150, [(750, 110, 1.0), (1250, 140, 0.6), (2600, 220, 0.25)], "shout") \
        * env(s, 6, 0.02) * np.clip((s - t_of(s)) / 0.1, 0, 1)
    return out


def drums():
    out = {}
    out["drum_vao_the"] = mix(0.62, (0, 0.8, small_drum("v0")), (0.11, 0.85, small_drum("v1")),
                              (0.22, 1.0, big_drum("v2", 85, 0.4, 10)), (0.22, 0.4, rim("v3")))
    times, at, gap = [], 0.0, 0.14
    while at < 0.82:
        times.append(at)
        at += gap
        gap = max(0.045, gap * 0.82)
    out["drum_sap_nga"] = mix(1.1, *[(x, 0.45 + 0.55 * i / (len(times) - 1), small_drum("s%d" % i, 180 + 4 * i))
                                     for i, x in enumerate(times)])
    out["drum_qua_nguy"] = mix(1.3, (0, 0.9, big_drum("q0", 66, 0.9, 5.5)), (0.42, 0.7, big_drum("q1", 60, 0.85, 5.5)),
                               (0.0, 0.3, mo(420)), (0.42, 0.25, mo(390)))
    final = big_drum("p0", 55, 1.6, 3.2) + mix(1.6, (0, 0.7, big_drum("p1", 90, 0.6, 9)), (0, 0.5, rim("p2")))
    out["drum_phan_thang_bai"] = np.tanh(1.3 * final)
    return out


# ---------------------------------------------------------------- music (original melodies, pentatonic)
NOTE = {"C": -9, "D": -7, "E": -5, "F": -4, "G": -2, "A": 0, "B": 2}


def hz(name):
    return 440.0 * 2 ** ((NOTE[name[0]] + 12 * (int(name[-1]) - 4)) / 12)


def room(x, seconds, wet, tag):
    """Small outdoor echo by circular convolution (keeps loops seamless)."""
    ir = noise(seconds, 200, 4000, tag) * env(seconds, 9, 0.01)
    full = np.zeros(len(x))
    full[: len(ir)] = ir
    y = np.fft.irfft(np.fft.rfft(x) * np.fft.rfft(full), len(x))
    return x + wet * y * (np.max(np.abs(x)) / (np.max(np.abs(y)) + 1e-9))


def song(bpm, bars, percussion, melody, bass, tag, flute_gain, pluck_gain):
    """percussion: per bar pattern of 8 eighths per instrument; melody/bass: (note or None, beats) lists."""
    beat = 60.0 / bpm
    out = np.zeros(n_of(bars * 4 * beat))
    kit = {"T": (big_drum(tag + "T", 70, 0.8, 7), 0.75), "t": (small_drum(tag + "t"), 0.42),
           "c": (rim(tag + "c"), 0.16), "m": (mo(640), 0.3), "M": (mo(470), 0.34)}
    accent = rng(tag + "accent")
    for bar in range(bars):
        for line in percussion[bar % len(percussion)]:
            assert len(line) == 8, line
            for step, ch in enumerate(line):
                if ch != ".":
                    x, g = kit[ch]
                    add_loop(out, (bar * 4 + step * 0.5) * beat, g * accent.uniform(0.85, 1.0), x)

    for notes, voice, gain in ((melody, "flute", flute_gain), (bass, "pluck", pluck_gain)):
        at = 0.0
        cache = {}
        for name, beats in notes:
            if name is not None:
                key = (name, beats)
                if key not in cache:
                    dur = beats * beat
                    cache[key] = flute(hz(name), dur * 0.97, tag + name) if voice == "flute" \
                        else pluck(hz(name), max(dur, 0.5), tag)
                add_loop(out, at * beat, gain, cache[key])
            at += beats
        assert abs(at - bars * 4) < 1e-6 or at == 0, (tag, voice, at, bars * 4)
    return room(out, 0.35, 0.12, tag + "room")


def phrase(text):
    """'D5:1 E5:.5 -:2' -> [(note|None, beats)]."""
    return [(None if a == "-" else a, float(b)) for a, b in (tok.split(":") for tok in text.split())]


def plucks(roots):
    """One bar per root: low note, rest, fifth, low note."""
    fifth = {"D3": "A3", "E3": "B3", "G3": "D4", "A2": "E3", "B2": "E3", "A3": "E4", "C3": "G3", "F3": "C4",
             "D2": "A2", "F2": "C3", "G2": "D3", "C2": "G2"}
    out = []
    for r in roots:
        out += [(r, 1.0), (None, 0.5), (fifth[r], 0.5), (r, 1.0), (fifth[r], 1.0)]
    return out


def music():
    out = {}
    # Festival: D E G A B, 100 bpm, 12 bars = 28.8 s.
    mel = phrase(
        "A4:1 B4:.5 D5:.5 E5:1.5 D5:.5   B4:1 A4:.5 B4:.5 A4:1 G4:1   E4:.5 G4:.5 A4:1 B4:.5 A4:.5 G4:1   A4:3 -:1 "
        "D5:1 E5:.5 G5:.5 E5:1 D5:1      B4:.5 D5:.5 E5:1 D5:.5 B4:.5 A4:1   G4:1 A4:.5 B4:.5 D5:1.5 B4:.5   A4:2 -:2 "
        "E5:.5 D5:.5 B4:1 D5:.5 E5:.5 G5:1   E5:1.5 D5:.5 B4:1 A4:1   G4:.5 E4:.5 G4:.5 A4:.5 B4:1 G4:1   A4:2.5 E4:.5 -:1")
    perc = [["T...T...", "..t...tt", "m.m.m.mm"], ["T...T.T.", "..t.t...", "m.m.m.mm"],
            ["T...T...", "..tt..t.", "m.mmm.m.", "c...c..."], ["T..TT...", "t.ttt.tt", "m.m.M.M."]]
    out["music_festival"] = song(100, 12, perc, mel, plucks(
        ["D3", "G3", "E3", "A2", "D3", "E3", "G3", "A2", "E3", "A2", "E3", "A2"]), "festival", 0.34, 0.45)

    # Fight: 132 bpm, 16 bars = 29.09 s. Drums lead, short flute calls.
    call_a = "D5:.5 D5:.5 E5:.5 D5:.5 B4:1 -:1   A4:.5 B4:.5 D5:1 -:2   "
    call_b = "E5:.5 G5:.5 E5:.5 D5:.5 E5:1 -:1   D5:.5 B4:.5 A4:1 -:2   "
    mel = phrase(call_a + call_b + "-:8 " + "A5:1.5 G5:.5 E5:1 D5:1   E5:2 -:2   "
                 + call_a + call_b + "-:8 " + "G5:.5 E5:.5 D5:.5 B4:.5 D5:1 E5:1   D5:2 -:2")
    perc = [["T..T..T.", ".t.t.ttt", "m.m.m.m."], ["T..T..T.", ".t.t.t.t", "m.m.m.m.", "..c...c."],
            ["T..T..TT", ".t.tt.tt", "mmm.mmm."], ["T.T.T.TT", "tttt.ttt", "M.M.M.M.", "..c...c."]]
    out["music_fight"] = song(132, 16, perc, mel, plucks(["D3", "D3", "E3", "A2"] * 4), "fight", 0.3, 0.42)

    # Boss: D F G A C (darker pentatonic), 112 bpm, 14 bars = 30 s.
    mel = phrase(
        "D4:3 F4:1   G4:2 F4:1 D4:1   -:4   A4:3 C5:1   D5:2 C5:1 A4:1   G4:3 -:1   "
        "D5:1 F5:1 D5:1 C5:1   A4:2 G4:2   -:4   F4:1 G4:1 A4:1 C5:1   D5:4   C5:2 A4:2   G4:1 F4:1 D4:2   -:4")
    perc = [["T.....T.", "..tt....", "M...M..."], ["T..T..T.", "......tt", "M...M..."],
            ["T.T...T.", "..t...tt", "M.M.M.M.", "....c..."], ["TT.TT.T.", "..t..ttt", "M.M.M.M."]]
    out["music_boss"] = song(112, 14, perc, mel, plucks(
        ["D2", "D2", "C2", "D2", "F2", "G2", "D2", "C2", "D2", "F2", "D2", "C2", "G2", "D2"]), "boss", 0.34, 0.5)
    return out


# ---------------------------------------------------------------- ambience
def periodic_noise(seconds, lo, hi, tag):
    x = band(rng(tag).standard_normal(n_of(seconds)), lo, hi)
    return x / (np.std(x) + 1e-9)


def lfo(seconds, cycles, phase=0.0):
    """0..1 wave with a whole number of cycles per loop."""
    return 0.5 + 0.5 * np.sin(2 * np.pi * cycles * t_of(seconds) / seconds + phase)


def ambience():
    out = {}
    s = 20.0
    wind = periodic_noise(s, 80, 500, "w1") * (0.35 + 0.65 * lfo(s, 3) * (0.6 + 0.4 * lfo(s, 7, 1.0)))
    wind += 0.35 * periodic_noise(s, 500, 1100, "w2") * lfo(s, 5, 2.0) ** 3
    wind += 0.12 * periodic_noise(s, 2500, 6000, "w3") * (0.3 + 0.7 * lfo(s, 4, 0.5))  # grass
    out["amb_dyke_wind"] = wind

    river = 0.6 * periodic_noise(s, 200, 1600, "r1") * (0.6 + 0.4 * lfo(s, 9))
    river += 0.25 * periodic_noise(s, 1600, 5000, "r2") * lfo(s, 13, 2.0) ** 2
    r = rng("bubbles")
    for _ in range(150):
        d = r.uniform(0.03, 0.09)
        f = r.uniform(350, 1100)
        add_loop(river, r.uniform(0, s), r.uniform(0.2, 0.9), sweep(d, f, f * r.uniform(1.2, 1.7), 30) * env(d, 45, 0.006))
    out["amb_river"] = river

    # Village festival: murmuring crowd (formant bursts), distant drum, mõ and a few calls. Secular only.
    fest = 0.18 * periodic_noise(s, 200, 2000, "crowd") * (0.7 + 0.3 * lfo(s, 6))
    r = rng("voices")
    for i in range(170):
        d = r.uniform(0.12, 0.4)
        f0 = r.uniform(130, 320)
        v = formant_voice(d, f0, f0 * r.uniform(0.85, 1.2),
                          [(r.uniform(400, 850), 120, 1.0), (r.uniform(1000, 2100), 180, 0.5)], "v%d" % i)
        v *= np.sin(np.pi * t_of(d) / d) ** 2
        add_loop(fest, r.uniform(0, s), r.uniform(0.2, 0.75) / (np.max(np.abs(v)) + 1e-9), v)
    far = band(big_drum("far", 70, 0.8, 7), 0, 700)
    for start in (1.0, 1.4, 1.8, 6.5, 11.0, 11.4, 11.8, 12.0, 16.5):
        add_loop(fest, start, 0.8, far)
    for start in (4.0, 4.25, 9.0, 14.0, 14.25, 14.5, 18.5):
        add_loop(fest, start, 0.3, mo(560))
    out["amb_village_festival"] = room(fest, 0.4, 0.25, "festroom")
    return out


# ---------------------------------------------------------------- finishing and checks
def finish_oneshot(x):
    x = band(x, 30, soft=0.5)
    x = x - x.mean()
    n_in, n_out = n_of(0.001), min(n_of(0.015), len(x) // 4)
    x[:n_in] *= np.linspace(0, 1, n_in)
    x[-n_out:] *= np.linspace(1, 0, n_out) ** 2
    return x * (PEAK / np.max(np.abs(x)))


def finish_loop(x):
    spec = np.fft.rfft(x)
    f = np.fft.rfftfreq(len(x), 1 / SR)
    spec[f < 25] = 0
    x = np.fft.irfft(spec, len(x))
    # Rotate so the file starts at a quiet zero crossing; a rotation does not change a seamless loop.
    w = n_of(0.01)
    loud = np.convolve(np.abs(np.concatenate([x, x[: w - 1]])), np.ones(w) / w, mode="valid")
    cross = np.where(np.abs(x) < 0.01 * np.max(np.abs(x)))[0]
    cut = cross[np.argmin(loud[(cross - w // 2) % len(x)])]
    x = np.roll(x, -cut)
    return x * (PEAK / np.max(np.abs(x)))


def write(path, x):
    pcm = np.round(x * 32767).astype("<i2")
    with wave.open(path, "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(pcm.tobytes())


def check(path, loop):
    with wave.open(path, "rb") as w:
        fmt = (w.getnchannels(), w.getsampwidth(), w.getframerate())
        x = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2").astype(float) / 32767
    peak_db = 20 * np.log10(np.max(np.abs(x)))
    dc = float(x.mean())
    power = np.abs(np.fft.rfft(x)) ** 2
    f = np.fft.rfftfreq(len(x), 1 / SR)
    total = power.sum()
    centroid = float((f * power).sum() / total)
    sub = float(power[f < 25].sum() / total)
    top = float(power[f > 12000].sum() / total)
    steps = np.abs(np.diff(x))
    seam = abs(x[0] - x[-1])
    errors = []
    if fmt != (1, 2, SR):
        errors.append("format %s" % (fmt,))
    if not -3.2 < peak_db < -2.8:
        errors.append("peak")
    if abs(dc) > 0.003:
        errors.append("dc")
    if not (40 < centroid < 8000) or sub > 0.02 or top > 0.2:
        errors.append("spectrum")
    if loop:
        # The wrap-around step must look like any other step of the signal.
        if seam > np.percentile(steps, 99.9) + 1e-4:
            errors.append("seam %.4f" % seam)
        if len(x) < 10 * SR:
            errors.append("short loop")
    else:
        if abs(x[0]) > 0.001 or abs(x[-1]) > 0.001:
            errors.append("click")
        if not 0.04 < len(x) / SR < 2.0:
            errors.append("length")
    print("%-42s %6.2fs peak %6.2f dB  dc %+.5f  centroid %5.0f Hz  seam %.4f  %s"
          % (os.path.relpath(path, ROOT), len(x) / SR, peak_db, dc, centroid, seam, " ".join(errors) or "ok"))
    return not errors


def main():
    groups = [("Sfx", sfx(), False, "sfx_"), ("Drum", drums(), False, ""),
              ("Music", music(), True, ""), ("Ambience", ambience(), True, "")]
    ok = True
    total = 0
    for folder, sounds, loop, prefix in groups:
        target = os.path.join(ROOT, folder)
        os.makedirs(target, exist_ok=True)
        for name, data in sounds.items():
            path = os.path.join(target, prefix + name + ".wav")
            write(path, finish_loop(data) if loop else finish_oneshot(data))
            ok &= check(path, loop)
            total += os.path.getsize(path)
    print("total %.1f MB" % (total / 1e6))
    ok &= total < 25e6
    print("ALL CHECKS PASSED (numbers only - nobody has listened to these files)" if ok else "CHECKS FAILED")
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
