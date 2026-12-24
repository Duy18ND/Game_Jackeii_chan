"""Copy the processed pixel art of level 1 into the Unity project.

Usage (from the project root, after pixelize.py):
    python -I Tools/pixel/export_to_unity.py            # copy changed files, list extra ones
    python -I Tools/pixel/export_to_unity.py --dry-run  # only print what would change
    python -I Tools/pixel/export_to_unity.py --hd       # the full-size cut-outs (pixelize.py --hd)

Source: Design_v2/art_ref/map/pixel/  (the AI originals never go into Assets/)
Target: Assets/_Project/Art/Map/Man1/
    Far/     man1_*_xa.png, man1_nui_chung.png   far backgrounds (seamless, 360 px)
    Ground/  man1_*_dat.png                       ground strips, 352 px = 22 tiles of 16 px
    Props/   man1_<area>_do_vat/*.png             standing props
    Dong/    dong_*/*.png (+ *.json), dong_song.png  moving scenery (wind, swing, flap, drift)
A file is written only when its bytes changed, so Unity reimports only what is new. Files in the
target that no longer exist in the source are listed, never deleted: remove them (with .meta) by hand.
The _xem/ review sheets are not exported.
--hd copies Design_v2/art_ref/map/hd/ to Assets/_Project/Art/MapHD/Man1/ with the same sub-folders
(3.5x the pixel size, imported at 56 pixels per unit, so world sizes are the same).
"""
import argparse
import filecmp
import os
import shutil

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "Design_v2", "art_ref", "map", "pixel")
DST = os.path.join(ROOT, "Assets", "_Project", "Art", "Map", "Man1")
SRC_HD = os.path.join(ROOT, "Design_v2", "art_ref", "map", "hd")
DST_HD = os.path.join(ROOT, "Assets", "_Project", "Art", "MapHD", "Man1")


def plan():
    """(source, target) pairs."""
    pairs = []
    for n in sorted(os.listdir(SRC)):
        p = os.path.join(SRC, n)
        if os.path.isfile(p) and n.endswith(".png"):
            if n == "dong_song.png":
                pairs.append((p, os.path.join(DST, "Dong", n)))
            elif n.endswith("_xa.png") or n == "man1_nui_chung.png":
                pairs.append((p, os.path.join(DST, "Far", n)))
            elif n.endswith("_dat.png"):
                pairs.append((p, os.path.join(DST, "Ground", n)))
        elif os.path.isdir(p) and n.startswith("man1_") and "_do_vat" in n:
            for f in sorted(os.listdir(p)):
                if f.endswith(".png"):
                    pairs.append((os.path.join(p, f), os.path.join(DST, "Props", n, f)))
    dong = os.path.join(SRC, "dong")
    for g in sorted(os.listdir(dong)):
        gp = os.path.join(dong, g)
        if os.path.isdir(gp):
            for f in sorted(os.listdir(gp)):
                if f.endswith((".png", ".json")):
                    pairs.append((os.path.join(gp, f), os.path.join(DST, "Dong", g, f)))
    return pairs


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--dry-run", action="store_true")
    ap.add_argument("--hd", action="store_true", help="export the full-size art instead of the pixel art")
    args = ap.parse_args()
    if args.hd:
        global SRC, DST
        SRC, DST = SRC_HD, DST_HD
    pairs = plan()
    new = changed = same = 0
    for src, dst in pairs:
        if os.path.exists(dst) and filecmp.cmp(src, dst, shallow=False):
            same += 1
            continue
        tag = "changed" if os.path.exists(dst) else "new"
        new += tag == "new"
        changed += tag == "changed"
        print(f"{tag:8} {os.path.relpath(dst, ROOT)}")
        if not args.dry_run:
            os.makedirs(os.path.dirname(dst), exist_ok=True)
            shutil.copyfile(src, dst)
    targets = {os.path.normcase(d) for _, d in pairs}
    extra = []
    if os.path.isdir(DST):
        for dirpath, _, files in os.walk(DST):
            for f in files:
                if f.endswith((".png", ".json")):
                    p = os.path.join(dirpath, f)
                    if os.path.normcase(p) not in targets:
                        extra.append(p)
    for p in extra:
        print(f"extra    {os.path.relpath(p, ROOT)}  (not in source any more: delete it and its .meta by hand)")
    print(f"{new} new, {changed} changed, {same} unchanged, {len(extra)} extra"
          + (" (dry run, nothing written)" if args.dry_run else ""))


if __name__ == "__main__":
    main()
