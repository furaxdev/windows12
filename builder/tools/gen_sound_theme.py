#!/usr/bin/env python3
"""gen_sound_theme.py — genere les sons "Windows 12" de notification et d'erreur,
100% originaux (synthetises, aucune ressource tierce) — complement du son de
demarrage deja fait par gen_startup_sound.py (backlog docs/FEATURES.md #71 :
"Theme sonore complet (demarrage, notifications, erreurs)").

Usage: python3 gen_sound_theme.py <dossier_sortie>
Produit : windows12-notification.wav, windows12-error.wav
"""
from __future__ import annotations

import math
import struct
import sys
import wave
from pathlib import Path

RATE = 44100


def envelope(j: int, n: int, attack_s: float, release_s: float) -> float:
    attack = min(1.0, j / max(1, RATE * attack_s))
    release = min(1.0, (n - j) / max(1, RATE * release_s))
    return attack * release


def synth_notes(freqs_and_durs: list[tuple[float, float]], attack_s: float, release_s: float, volume: float) -> list[float]:
    samples: list[float] = []
    for freq, dur in freqs_and_durs:
        n = int(RATE * dur)
        for j in range(n):
            t = j / RATE
            env = envelope(j, n, attack_s, release_s)
            val = math.sin(2 * math.pi * freq * t) * 0.6 + math.sin(2 * math.pi * freq * 2 * t) * 0.15
            samples.append(val * env * volume)
    return samples


def write_wav(path: Path, samples: list[float]) -> None:
    with wave.open(str(path), "w") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(RATE)
        frames = b"".join(struct.pack("<h", int(max(-1.0, min(1.0, s)) * 32767)) for s in samples)
        w.writeframes(frames)


def main() -> int:
    if len(sys.argv) < 2:
        print("Usage: gen_sound_theme.py <dossier_sortie>", file=sys.stderr)
        return 1
    outdir = Path(sys.argv[1])
    outdir.mkdir(parents=True, exist_ok=True)

    # Notification : deux notes courtes et douces (Si-Mi, quinte ascendante) — meme
    # famille tonale (Mi majeur) que le son de demarrage, pour une identite coherente.
    notif = synth_notes([(493.88, 0.12), (659.25, 0.18)], attack_s=0.01, release_s=0.08, volume=0.5)
    write_wav(outdir / "windows12-notification.wav", notif)

    # Erreur : une seule note plus grave et plus courte, volontairement moins "positive"
    # qu'une notification normale (distincte au premier coup d'oreille), sans etre stridente.
    error = synth_notes([(220.00, 0.22)], attack_s=0.005, release_s=0.12, volume=0.55)
    write_wav(outdir / "windows12-error.wav", error)

    print(f"Sons generes dans {outdir} : windows12-notification.wav, windows12-error.wav")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
