#!/usr/bin/env python3
"""gen_startup_sound.py — génère le son de démarrage "Windows 12" (assets/sounds/
windows12-startup.wav), 100% original : chime synthétisé (arpège montant, aucune
ressource tierce), pas un .wav vide ou un placeholder.

Usage: python3 gen_startup_sound.py [sortie.wav]
"""
from __future__ import annotations

import math
import struct
import sys
import wave

RATE = 44100
# Arpège montant Mi-Sol#-Si-Mi (accord de Mi majeur), cohérent avec une sonorité
# "ascendante/positive" classique de son de démarrage.
FREQS = [329.63, 415.30, 493.88, 659.25]
DURATION = 2.2


def main() -> int:
    out_path = sys.argv[1] if len(sys.argv) > 1 else "windows12-startup.wav"
    note_dur = DURATION / len(FREQS)

    samples: list[float] = []
    for f in FREQS:
        n = int(RATE * note_dur)
        for j in range(n):
            t = j / RATE
            env = min(1.0, j / (RATE * 0.02)) * min(1.0, (n - j) / (RATE * 0.15))
            val = math.sin(2 * math.pi * f * t) * 0.5 + math.sin(2 * math.pi * f * 2 * t) * 0.15
            samples.append(val * env * 0.6)

    with wave.open(out_path, "w") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(RATE)
        frames = b"".join(struct.pack("<h", int(max(-1.0, min(1.0, s)) * 32767)) for s in samples)
        w.writeframes(frames)

    print(f"OK: {out_path} ecrit ({DURATION}s, {RATE}Hz mono 16-bit).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
