#!/usr/bin/env python3
"""patch_setup_strings.py — restyle quelques chaines RT_STRING de setup.exe
(bootstrapper racine de l'ISO Windows 11) en préservant la longueur UTF-16LE
exacte de chaque chaine, comme winstring_patch.py le fait déjà ailleurs dans
ce projet pour le labo de debranding.

Ne touche QUE les 5 chaines visibles en usage normal (barre de progression /
titre de fenetre), jamais les messages d'erreur (ID 501-560 restants) -
portee volontairement minimale.

Usage: python3 patch_setup_strings.py <setup.exe en entree> <setup.exe en sortie>
"""
from __future__ import annotations

import struct
import sys

import pefile

REPLACEMENTS = {
    400: "Windows 12!",
    401: "Windows 12 is copying the files.",
    402: "Windows 12 starts",
    502: "Get Windows 12.",
    550: "Get Windows 12.",
}

RT_STRING = pefile.RESOURCE_TYPE["RT_STRING"]


def patch(data: bytearray, pe: pefile.PE) -> int:
    applied = 0
    for entry in pe.DIRECTORY_ENTRY_RESOURCE.entries:
        if entry.struct.Id != RT_STRING:
            continue
        for id_entry in entry.directory.entries:
            block_id = id_entry.struct.Id
            string_id_base = (block_id - 1) * 16
            for lang_entry in id_entry.directory.entries:
                data_entry = lang_entry.data
                rva = data_entry.struct.OffsetToData
                size = data_entry.struct.Size
                file_off = pe.get_offset_from_rva(rva)
                block = bytes(data[file_off : file_off + size])
                offsets = []
                p = 0
                idx = 0
                while p < len(block):
                    (length,) = struct.unpack_from("<H", block, p)
                    offsets.append((string_id_base + idx, p, length))
                    p += 2 + length * 2
                    idx += 1
                for str_id, local_off, length in offsets:
                    if str_id in REPLACEMENTS and length > 0:
                        new_text = REPLACEMENTS[str_id]
                        new_utf16 = new_text.encode("utf-16-le")
                        assert len(new_text) == length, (
                            f"ID={str_id} longueur attendue {length}, "
                            f"remplacement fait {len(new_text)}"
                        )
                        abs_off = file_off + local_off + 2
                        old_bytes = bytes(data[abs_off : abs_off + length * 2])
                        old_text = old_bytes.decode("utf-16-le")
                        print(f"ID={str_id}: {old_text!r} -> {new_text!r}")
                        data[abs_off : abs_off + length * 2] = new_utf16
                        applied += 1
    return applied


def main() -> int:
    if len(sys.argv) != 3:
        print(f"usage: {sys.argv[0]} <in setup.exe> <out setup.exe>", file=sys.stderr)
        return 2
    in_path, out_path = sys.argv[1], sys.argv[2]

    with open(in_path, "rb") as f:
        raw = bytearray(f.read())

    pe = pefile.PE(in_path, fast_load=False)
    applied = patch(raw, pe)
    pe.close()

    if applied != len(REPLACEMENTS):
        print(
            f"ERREUR: {applied}/{len(REPLACEMENTS)} chaines appliquees, abandon.",
            file=sys.stderr,
        )
        return 1

    with open(out_path, "wb") as f:
        f.write(raw)

    # Re-parse the patched file to make sure the PE is still structurally valid.
    pe2 = pefile.PE(out_path, fast_load=False)
    pe2.parse_data_directories()
    warnings = pe2.get_warnings()
    pe2.close()
    print(f"OK: {applied} chaines patchees, PE re-parse reussi.")
    if warnings:
        print("Avertissements pefile (a verifier):")
        for w in warnings:
            print(" -", w)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
