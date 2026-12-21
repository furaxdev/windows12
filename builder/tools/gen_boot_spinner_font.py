#!/usr/bin/env python3
"""Redessine les glyphes d'animation du spinner de boot ('Segoe Boot Semilight').

Confirmé par inspection réelle (20/12/2026) : le spinner de boot Windows est stocké comme
241 glyphes (U+E052 a U+E176) dans Windows/Boot/Fonts/segoe_slboot*.ttf — chaque glyphe
est une frame de l'animation, ses contours etant des points ronds places a differents
endroits (contours multiples par glyphe = plusieurs points visibles a la fois).

Ce script remplace chaque contour de chaque glyphe PUA par une forme de "carre arrondi"
(meme esthetique que le reste du projet : cf. furax-arrow.cur, les icones) de la MEME
boite englobante que le contour original — donc memes positions/tailles d'animation,
seule la silhouette du point change. Les autres tables (cmap, hmtx, name, DSIG...) et
tous les glyphes non-PUA (texte normal) restent inchanges a l'octet pres.

Limite assumee et documentee : la table DSIG (signature de police OpenType) n'est pas
recalculee - elle devient incoherente avec le nouveau contenu. Rendu reel au boot
UNCONFIRMED (le moteur de rendu de police au niveau boot ignore ou non cette signature :
pas verifie ici, a tester en VM).
"""
import sys
from fontTools.ttLib import TTFont
from fontTools.pens.boundsPen import BoundsPen
from fontTools.pens.ttGlyphPen import TTGlyphPen

PUA_LO, PUA_HI = 0xE000, 0xF8FF


def rounded_square_contour(pen, xmin, ymin, xmax, ymax, corner_frac=0.32):
    """Dessine un carre arrondi dans la boite donnee, via qCurveTo (quadratique, natif TrueType)."""
    w = xmax - xmin
    h = ymax - ymin
    r = min(w, h) * corner_frac
    pen.moveTo((xmin + r, ymin))
    pen.lineTo((xmax - r, ymin))
    pen.qCurveTo((xmax, ymin), (xmax, ymin + r))
    pen.lineTo((xmax, ymax - r))
    pen.qCurveTo((xmax, ymax), (xmax - r, ymax))
    pen.lineTo((xmin + r, ymax))
    pen.qCurveTo((xmin, ymax), (xmin, ymax - r))
    pen.lineTo((xmin, ymin + r))
    pen.qCurveTo((xmin, ymin), (xmin + r, ymin))
    pen.closePath()


def redraw_font(path_in, path_out):
    f = TTFont(path_in)
    glyf = f['glyf']
    cmap = f.getBestCmap()
    pua_glyphs = sorted({name for cp, name in cmap.items() if PUA_LO <= cp <= PUA_HI})

    changed = 0
    for name in pua_glyphs:
        g = glyf[name]
        if not g.numberOfContours or g.numberOfContours <= 0:
            continue  # glyphe vide (espace, etc.) : on ne touche pas

        # Récupère les contours existants (liste de (x,y) par contour) pour connaitre
        # leurs boites englobantes individuelles — chaque contour = un point du spinner.
        coords, end_pts, flags = g.getCoordinates(glyf)
        contours = []
        start = 0
        for end in end_pts:
            pts = coords[start:end + 1]
            xs = [p[0] for p in pts]
            ys = [p[1] for p in pts]
            contours.append((min(xs), min(ys), max(xs), max(ys)))
            start = end + 1

        pen = TTGlyphPen(glyf)
        for (xmin, ymin, xmax, ymax) in contours:
            rounded_square_contour(pen, xmin, ymin, xmax, ymax)
        glyf[name] = pen.glyph()
        changed += 1

    f.save(path_out)
    return changed, len(pua_glyphs)


def main():
    if len(sys.argv) != 3:
        print(f"Usage: {sys.argv[0]} <police.ttf en entree> <police.ttf en sortie>", file=sys.stderr)
        sys.exit(1)
    changed, total = redraw_font(sys.argv[1], sys.argv[2])
    print(f"{changed}/{total} glyphes PUA redessinés -> {sys.argv[2]}")


if __name__ == "__main__":
    main()
