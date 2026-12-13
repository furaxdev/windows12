#!/usr/bin/env python3
"""patch_setup_mui_strings.py — restyle les chaines françaises visibles de
sources/fr-FR/Setup.exe.mui (c'est CE fichier, pas sources/setup.exe, qui
fournit le texte réellement affiché sur une image fr-fr : Windows charge en
priorité la ressource localisée du dossier MUI correspondant à la langue de
l'image).

Constat fait en inspectant le fichier réel (pefile) : la table RT_STRING du
.mui n'est PAS une STRINGTABLE Win32 "pure" comme dans sources/setup.exe —
elle mélange métadonnées binaires et texte, et un parseur par bloc de 16
chaines produit un résultat illisible. Plutôt que de modéliser ce format
mal documenté, on cherche directement la séquence d'octets UTF-16LE exacte
de chaque chaine connue (lue manuellement dans le dump brut) et on la
remplace par une chaine de MÊME LONGUEUR UTF-16 — même principe de sécurité
que winstring_patch.py / patch_setup_strings.py, appliqué au niveau octet
plutôt qu'au niveau table de ressources.

Usage: python3 patch_setup_mui_strings.py <Setup.exe.mui en entree> <sortie>
"""
from __future__ import annotations

import sys

REPLACEMENTS = {
    "Veuillez patienter": "Win 12 démarre ici",
    "Le programme d’installation copie les fichiers temporaires": (
        "Windows 12 copie actuellement les fichiers temporaires ici"
    ),
    "Démarrage du programme d’installation": (
        "Démarrage de l’installeur Furax Win12"
    ),
    "Installer Windows": "Installer Win 12.",
}


def main() -> int:
    if len(sys.argv) != 3:
        print(f"usage: {sys.argv[0]} <in .mui> <out .mui>", file=sys.stderr)
        return 2
    in_path, out_path = sys.argv[1], sys.argv[2]

    with open(in_path, "rb") as f:
        data = bytearray(f.read())

    total = 0
    for orig, new in REPLACEMENTS.items():
        assert len(orig) == len(new), f"longueur differente pour {orig!r}"
        needle = orig.encode("utf-16-le")
        replacement = new.encode("utf-16-le")
        count = 0
        start = 0
        while True:
            i = data.find(needle, start)
            if i == -1:
                break
            data[i : i + len(needle)] = replacement
            count += 1
            start = i + len(needle)
        print(f"{orig!r} -> {new!r} : {count} occurrence(s) remplacee(s)")
        if count == 0:
            print(f"ERREUR: aucune occurrence trouvee pour {orig!r}", file=sys.stderr)
            return 1
        total += count

    with open(out_path, "wb") as f:
        f.write(data)

    print(f"OK: {total} occurrence(s) patchee(s) au total.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
