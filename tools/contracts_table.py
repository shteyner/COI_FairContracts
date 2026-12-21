"""Computes how much of the contracts profitability bonus the unmodded game really gives.

Usage: python tools/contracts_table.py work/base.cs work/rows.json

The first argument is Mafi.Base.dll decompiled by tools/dump. The script finds every contract in it
and prints one line per contract: what you pay, what you get, the real bonus at +10 %, +20 % and
+30 % of office focus (no difficulty bonus), and on how many of the 15 focus steps the real bonus is
below or above the stated one. The same data goes to the JSON file given as the second argument.
"""
import io
import json
import re
import sys


def half_up(num, den):
    """round(num / den) with halves rounded up, as the game's Percent.Apply does."""
    return (2 * num + den) // (2 * den)


def main():
    src = io.open(sys.argv[1], encoding="utf-8", errors="replace").read()
    contracts, seen = [], set()
    pattern = r"createContract\(Ids\.Products\.(\w+), (\d+), Ids\.Products\.(\w+), (\d+),"
    for m in re.finditer(pattern, src):
        if m.groups() in seen:
            continue
        seen.add(m.groups())
        contracts.append((m.group(1), int(m.group(2)), m.group(3), int(m.group(4))))
    if not contracts:
        sys.exit("No contracts found: the game data has changed, update the pattern in this script.")

    rows = []
    for pay, npay, buy, nbuy in contracts:
        got = [100.0 * half_up(nbuy * (100 + pct), 100) / nbuy - 100.0 for pct in (10, 20, 30)]
        below = above = 0
        for step in range(1, 16):
            diff = 100.0 * half_up(nbuy * (100 + 2 * step), 100) / nbuy - (100 + 2 * step)
            if diff < -0.05:
                below += 1
            elif diff > 0.05:
                above += 1
        rows.append(dict(pay=pay, npay=npay, buy=buy, nbuy=nbuy, got=got, below=below, above=above))

    with io.open(sys.argv[2], "w", encoding="utf-8") as f:
        json.dump(rows, f, indent=1)
    print("%d contracts" % len(rows))
    for r in sorted(rows, key=lambda r: (r["nbuy"], r["buy"])):
        print("%4d %-22s -> %4d %-16s  %5.1f %5.1f %5.1f  below %2d above %2d" % (
            r["npay"], r["pay"], r["nbuy"], r["buy"], r["got"][0], r["got"][1], r["got"][2],
            r["below"], r["above"]))


if __name__ == "__main__":
    main()
