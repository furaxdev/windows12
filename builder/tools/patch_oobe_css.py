#!/usr/bin/env python3
"""patch_oobe_css.py — restyle le fond + l'accent de l'OOBE réel (CloudExperienceHost,
variante "desktop") avec la palette déjà établie ailleurs dans le projet (apps/oobe-welcome/
Screens/Personalize.cs : "Bleu nuit" #3B4EE0, "Violet" #A78BFA — cohérent avec le "dégradé
magenta/bleu" du concept vidéo, docs/FEATURES.md ligne 124).

Contrairement aux patchs PE (setup.exe), ceci est un vrai fichier texte CSS : aucune
contrainte de longueur, remplacement libre.

Remplace :
- Les 2 fonds unis #005a9e (body/.control-chrome-bar, html) -> un dégradé CSS réel.
- Les 4 usages de l'accent #0078D4 (bouton principal, anneau de focus, barre de
  progression, lien au survol) -> #3B4EE0 (même teinte que le reste du projet).

Usage: python3 patch_oobe_css.py <oobe-desktop.css en entree> <sortie>
"""
from __future__ import annotations

import sys

GRADIENT = "linear-gradient(135deg,#3B4EE0 0%,#A78BFA 100%)"
NEW_ACCENT = "#3B4EE0"


def main() -> int:
    if len(sys.argv) != 3:
        print(f"usage: {sys.argv[0]} <in css> <out css>", file=sys.stderr)
        return 2
    in_path, out_path = sys.argv[1], sys.argv[2]

    with open(in_path, encoding="utf-8") as f:
        data = f.read()

    before_bg = data.count("#005a9e")
    before_accent = data.count("#0078D4")

    data = data.replace(
        ".control-chrome-bar,body{background-color:#005a9e}",
        f".control-chrome-bar,body{{background:{GRADIENT}}}",
    )
    data = data.replace(
        "html{background-color:#005a9e;color:#FFF}",
        f"html{{background:{GRADIENT};color:#FFF}}",
    )
    data = data.replace("#0078D4", NEW_ACCENT)

    after_bg = data.count("#005a9e")
    after_accent_old = data.count("#0078D4")
    after_accent_new = data.count(NEW_ACCENT)

    print(f"Fonds #005a9e restants apres patch : {after_bg} (attendu 0, etaient {before_bg})")
    print(
        f"Accents #0078D4 restants apres patch : {after_accent_old} (attendu 0, "
        f"etaient {before_accent}) ; occurrences de {NEW_ACCENT} : {after_accent_new}"
    )

    if after_bg != 0 or after_accent_old != 0:
        print("ERREUR: remplacement incomplet.", file=sys.stderr)
        return 1

    with open(out_path, "w", encoding="utf-8") as f:
        f.write(data)

    print("OK.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
