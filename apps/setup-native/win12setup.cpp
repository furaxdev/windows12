// =============================================================================
// Windows 12 Setup — frontend natif Win32 + GDI+ pour WinPE
// =============================================================================
// Tourne dans WinPE (deps : gdiplus/kernel32/user32/gdi32/ole32/msvcrt, toutes
// présentes dans boot.wim). Reproduit le setup de la vidéo concept d'AR 4789
// (reprise autorisée). Écran 1 = "Activate Windows" (pixel-perfect, Segoe UI).
//
// Le vrai moteur d'installation reste Microsoft : ce frontend PILOTE l'install
// via des scripts (diskpart/DISM/bcdboot) lancés par install.cmd — il ne
// réimplémente aucun partitionneur/imageur maison bas niveau.
//
// Design en coordonnées 1920x1080, mis à l'échelle + centré sur l'écran réel.
// =============================================================================
#include <windows.h>
#include <gdiplus.h>
#include <shlobj.h>
#include <algorithm>
#include <cmath>
using std::min;
using namespace Gdiplus;

static ULONG_PTR gTok;
static int   gScreenW, gScreenH;
static float gScale;              // échelle design->écran
static float gOX, gOY;           // offset de centrage (letterbox)
static HWND  gHwnd;
static RECT  gNextHit, gNoKeyHit; // zones cliquables (coords écran réelles)
static Bitmap* gIllus = nullptr;
static Bitmap* gBg = nullptr;     // wallpaper vagues (vidéo), embarqué
static Bitmap* gBgBlur = nullptr; // même wallpaper pré-flouté (effet acrylique de la carte)
static ULONGLONG gStart = 0;      // horodatage de lancement (animation d'entrée, jouée une fois)

// Palette relevée pixel par pixel sur la vidéo
static const Color C_TXT      (255, 251,246,255);
static const Color C_TXT_DIM  (255, 224,219,234);
static const Color C_CARD     (236,  14,  2, 34);
static const Color C_CARD_BRD ( 40, 255,255,255);
static const Color C_ACCENT_A (255, 139, 76,230);
static const Color C_ACCENT_B (255, 236, 72,153);
static const Color C_LINK     (255,  90,150,245);

// ---- mise à l'échelle design(1920x1080) -> écran ----
static inline float X(float x){ return gOX + x*gScale; }
static inline float Y(float y){ return gOY + y*gScale; }
static inline float S(float v){ return v*gScale; }

// ---- chargement d'un PNG embarqué (RCDATA) via IStream ----
static Bitmap* LoadPngRes(int id){
    HRSRC h = FindResourceW(NULL, MAKEINTRESOURCEW(id), L"PNG");
    if(!h) return nullptr;
    DWORD sz = SizeofResource(NULL, h);
    HGLOBAL g = LoadResource(NULL, h);
    if(!g || !sz) return nullptr;
    void* p = LockResource(g);
    HGLOBAL mem = GlobalAlloc(GMEM_MOVEABLE, sz);
    if(!mem) return nullptr;
    void* dst = GlobalLock(mem); memcpy(dst, p, sz); GlobalUnlock(mem);
    IStream* st = nullptr;
    if(CreateStreamOnHGlobal(mem, TRUE, &st) != S_OK) return nullptr;
    Bitmap* bmp = Bitmap::FromStream(st);
    st->Release();
    if(bmp && bmp->GetLastStatus()!=Ok){ delete bmp; bmp=nullptr; }
    return bmp;
}

static void Path_RoundRect(GraphicsPath& p, float x, float y, float w, float h, float r){
    p.Reset();
    p.AddArc(x, y, r, r, 180, 90);
    p.AddArc(x+w-r, y, r, r, 270, 90);
    p.AddArc(x+w-r, y+h-r, r, r, 0, 90);
    p.AddArc(x, y+h-r, r, r, 90, 90);
    p.CloseFigure();
}
static void FillRound(Graphics& g, const Color& c, float x, float y, float w, float h, float r){
    GraphicsPath p; Path_RoundRect(p, x,y,w,h,r); SolidBrush b(c); g.FillPath(&b,&p);
}

// texte en coords design ; size en px design
static void Text(Graphics& g, const wchar_t* t, const wchar_t* fam, float size, int style, const Color& c, float dx, float dy){
    FontFamily ff(fam);
    Font f(&ff, S(size), style, UnitPixel);
    SolidBrush b(c);
    g.DrawString(t, -1, &f, PointF(X(dx), Y(dy)), &b);
}

static void PaintWave(Graphics& g){
    // Fond = vrai wallpaper vagues de la vidéo (embarqué), étiré plein écran.
    if(gBg){
        g.DrawImage(gBg, RectF(0,0,(REAL)gScreenW,(REAL)gScreenH),
                    0,0,(REAL)gBg->GetWidth(),(REAL)gBg->GetHeight(), UnitPixel);
        return;
    }
    // Repli : dégradé diagonal bleu(haut-droite) -> magenta(bas-gauche) + 2 vagues
    RectF full(0,0,(REAL)gScreenW,(REAL)gScreenH);
    LinearGradientBrush bg(PointF(0,0), PointF((REAL)gScreenW,(REAL)gScreenH),
                           Color(255,16,6,52), Color(255,150,26,96));
    g.FillRectangle(&bg, full);
    // vague supérieure bleutée (droite)
    GraphicsPath w1; w1.StartFigure();
    w1.AddBezier(X(900),Y(60), X(1250),Y(220), X(1500),Y(60), X(1920),Y(180));
    w1.AddLine(X(1920),Y(180), X(1920),Y(-10));
    w1.AddLine(X(1920),Y(-10), X(900),Y(-10)); w1.CloseFigure();
    LinearGradientBrush b1(PointF(X(900),Y(0)),PointF(X(1920),Y(220)),Color(90,40,90,180),Color(120,30,120,190));
    g.FillPath(&b1,&w1);
    // vague inférieure magenta
    GraphicsPath w2; w2.StartFigure();
    w2.AddBezier(X(-10),Y(760), X(500),Y(690), X(1100),Y(840), X(1930),Y(720));
    w2.AddLine(X(1930),Y(720), X(1930),Y(1090));
    w2.AddLine(X(1930),Y(1090), X(-10),Y(1090)); w2.CloseFigure();
    LinearGradientBrush b2(PointF(0,Y(700)),PointF(0,Y(1080)),Color(150,170,30,110),Color(180,150,20,95));
    g.FillPath(&b2,&w2);
}

static void PaintActivate(Graphics& g){
    // ---- carte 417..1505 x 173..821 : acrylique givré (comme la vidéo) ----
    GraphicsPath card; Path_RoundRect(card, X(417),Y(173),S(1088),S(648),S(26));
    if(gBgBlur){
        // on découpe à la carte et on peint le wallpaper FLOUTÉ (aligné sur le fond net),
        // puis une teinte sombre translucide par-dessus -> verre dépoli.
        GraphicsState st = g.Save();
        g.SetClip(&card);
        g.DrawImage(gBgBlur, RectF(0,0,(REAL)gScreenW,(REAL)gScreenH),
                    0,0,(REAL)gBgBlur->GetWidth(),(REAL)gBgBlur->GetHeight(), UnitPixel);
        SolidBrush tint(Color(205, 10, 2, 40)); g.FillRectangle(&tint, RectF(0,0,(REAL)gScreenW,(REAL)gScreenH));
        g.Restore(st);
    } else {
        SolidBrush cb(C_CARD); g.FillPath(&cb,&card);
    }
    // liseré dégradé bleu(haut-droite) -> magenta(bas-gauche), comme la vidéo
    LinearGradientBrush bordb(PointF(X(1505),Y(173)), PointF(X(417),Y(821)),
                              Color(235, 85, 85, 182), Color(235, 138, 26, 100));
    Pen cp(&bordb, S(2.0f)); g.DrawPath(&cp,&card);

    // ---- header ----
    Pen wp(C_TXT, S(3));
    g.DrawLine(&wp, X(476),Y(216), X(462),Y(224)); g.DrawLine(&wp, X(462),Y(224), X(476),Y(232)); // back
    FillRound(g, Color(255,60,180,90), X(512),Y(212), S(28),S(26), S(6));                          // setup icon
    SolidBrush wsb(C_TXT); PointF dp[3]={{X(520),Y(218)},{X(532),Y(218)},{X(526),Y(230)}}; g.FillPolygon(&wsb,dp,3);
    Text(g, L"Windows Setup", L"Segoe UI", 21, FontStyleRegular, C_TXT_DIM, 560, 211);
    g.DrawLine(&wp, X(1442),Y(214), X(1462),Y(234)); g.DrawLine(&wp, X(1462),Y(214), X(1442),Y(234)); // close

    // ---- illustration + glow du bout du doigt + animation d'entrée (jouée une seule fois) ----
    // Reproduit la vidéo d'AR : le doigt apparaît en fondu, puis un "tap" allume un coeur
    // vert (0,245,77) + un halo bleu radial (15,90,185) qui montent en intensité, puis ça reste.
    {
        double now = (double)GetTickCount64();
        double p = (now - (double)gStart) / 1800.0; if(p<0)p=0; if(p>1)p=1;
        double pe = 1.0 - pow(1.0-p, 3.0);        // easeOutCubic (fondu/glissement du doigt)
        double gi = (p-0.25)/0.75; if(gi<0)gi=0; if(gi>1)gi=1;  // intensité du glow (un peu après)
        double cx = 612, cy = 438;                // point de contact (coords design)

        // halo bleu radial (sous le doigt)
        {
            float R=90;
            GraphicsPath gp; gp.AddEllipse(X((float)(cx-R)),Y((float)(cy-R)),S(R*2),S(R*2));
            PathGradientBrush pgb(&gp);
            pgb.SetCenterPoint(PointF(X((float)cx),Y((float)cy)));
            pgb.SetCenterColor(Color((int)(165*gi), 15, 90, 185));
            Color surr[]={ Color(0,15,90,185) }; int n=1; pgb.SetSurroundColors(surr,&n);
            g.FillPath(&pgb,&gp);
        }
        // doigt : fondu + léger glissement vers le haut pendant l'entrée
        if(gIllus){
            float yoff = (float)((1.0-pe)*22.0);
            ColorMatrix cm = {{
                {1,0,0,0,0},{0,1,0,0,0},{0,0,1,0,0},{0,0,0,(REAL)pe,0},{0,0,0,0,1}}};
            ImageAttributes ia; ia.SetColorMatrix(&cm);
            RectF dr(X(468),Y(328.0f+yoff),S(300),S(370));
            g.DrawImage(gIllus, dr, 0,0,(REAL)gIllus->GetWidth(),(REAL)gIllus->GetHeight(),
                        UnitPixel, &ia);
        }
        // coeur vert vif au point de contact (par-dessus le doigt)
        {
            float R=20;
            GraphicsPath gp; gp.AddEllipse(X((float)(cx-R)),Y((float)(cy-R)),S(R*2),S(R*2));
            PathGradientBrush pgb(&gp);
            pgb.SetCenterPoint(PointF(X((float)cx),Y((float)cy)));
            pgb.SetCenterColor(Color((int)(235*gi), 0, 245, 77));
            Color surr[]={ Color(0,0,245,77) }; int n=1; pgb.SetSurroundColors(surr,&n);
            g.FillPath(&pgb,&gp);
        }
    }

    // ---- titre + corps ----
    Text(g, L"Activate Windows", L"Segoe UI Semibold", 40, FontStyleBold, C_TXT, 843, 218);
    const wchar_t* body[] = {
      L"If this is the first time you're installing Windows on this PC (or you're installing a",
      L"different edition), you need to enter a valid Windows product key. Your product",
      L"key should be in the confirmation email you received after buying a digital copy",
      L"of Windows or on a label inside the box that Windows came in." };
    float yy=306;
    for(auto l: body){ Text(g,l,L"Segoe UI",18,FontStyleRegular,C_TXT_DIM,843,yy); yy+=24; }
    yy+=14; Text(g,L"The product key looks like this:",L"Segoe UI",18,FontStyleRegular,C_TXT_DIM,843,yy); yy+=24;
    Text(g,L"XXXXX-XXXXX-XXXXX-XXXXX-XXXXX",L"Segoe UI",18,FontStyleBold,C_TXT,843,yy); yy+=32;
    const wchar_t* body2[]={
      L"If you doesn't have a valid product key, select I don't have product key, then",
      L"you must to have a 30-days trial and after trial ends, you must insert a valid",
      L"product key." };
    for(auto l: body2){ Text(g,l,L"Segoe UI",18,FontStyleRegular,C_TXT_DIM,843,yy); yy+=24; }

    // ---- champ clé + underline magenta ----
    FillRound(g, Color(255,2,1,2), X(843),Y(596), S(440),S(46), S(6));
    Pen mag(C_ACCENT_B, S(2)); g.DrawLine(&mag, X(845),Y(640), X(1281),Y(640));

    // ---- bas : liens + bouton Next ----
    Text(g,L"Privacy Statement",L"Segoe UI",18,FontStyleRegular,C_LINK,843,752);
    Text(g,L"I don't have product key",L"Segoe UI",18,FontStyleRegular,C_TXT_DIM,1098,752);
    GraphicsPath nb; Path_RoundRect(nb, X(1360),Y(740),S(100),S(45),S(8));
    LinearGradientBrush ng(PointF(X(1360),0),PointF(X(1460),0),C_ACCENT_A,C_ACCENT_B); g.FillPath(&ng,&nb);
    { FontFamily ff(L"Segoe UI"); Font f(&ff,S(18),FontStyleRegular,UnitPixel); SolidBrush tb(C_TXT);
      RectF rc(X(1360),Y(740),S(100),S(45)); StringFormat sf; sf.SetAlignment(StringAlignmentCenter); sf.SetLineAlignment(StringAlignmentCenter);
      g.DrawString(L"Next",-1,&f,rc,&sf,&tb); }
    gNextHit = { (LONG)X(1360),(LONG)Y(740),(LONG)X(1460),(LONG)Y(785) };
    gNoKeyHit= { (LONG)X(1098),(LONG)Y(748),(LONG)X(1330),(LONG)Y(778) };

    // ---- progression bas d'écran ----
    Pen base(Color(255,120,40,90), S(2)); g.DrawLine(&base, X(0),Y(946), X(1920),Y(946));
    Pen prog(Color(255,90,120,230), S(3)); g.DrawLine(&prog, X(0),Y(946), X(215),Y(946));
    Text(g,L"1",L"Segoe UI Semibold",54,FontStyleBold,C_TXT,40,970);
    Text(g,L"Collecting information",L"Segoe UI",20,FontStyleRegular,C_TXT_DIM,92,988);
    Text(g,L"2",L"Segoe UI Semibold",54,FontStyleBold,Color(255,150,140,165),395,970);
    Text(g,L"Installing Windows",L"Segoe UI",20,FontStyleRegular,Color(255,150,140,165),455,988);
}

static void LaunchInstall(){
    // Lance le backend d'installation (script bundlé dans WinPE). Si absent (hors WinPE,
    // test UI), affiche un message au lieu de planter.
    wchar_t cmd[] = L"X:\\Setup\\install.cmd";
    if(GetFileAttributesW(cmd) != INVALID_FILE_ATTRIBUTES){
        STARTUPINFOW si={sizeof(si)}; PROCESS_INFORMATION pi={};
        wchar_t line[] = L"cmd.exe /c X:\\Setup\\install.cmd";
        CreateProcessW(NULL, line, NULL, NULL, FALSE, 0, NULL, NULL, &si, &pi);
    } else {
        MessageBoxW(gHwnd, L"(Aperçu UI — le backend d'installation (install.cmd) n'est pas présent ici.\n"
                           L"En WinPE, ceci lancerait diskpart + DISM + bcdboot.)",
                    L"Windows 12 Setup", MB_OK|MB_ICONINFORMATION|MB_TOPMOST|MB_SETFOREGROUND);
    }
}

LRESULT CALLBACK WndProc(HWND h, UINT m, WPARAM w, LPARAM l){
    switch(m){
        case WM_PAINT:{
            PAINTSTRUCT ps; HDC dc=BeginPaint(h,&ps);
            HDC mem=CreateCompatibleDC(dc); HBITMAP bmp=CreateCompatibleBitmap(dc,gScreenW,gScreenH);
            HGDIOBJ old=SelectObject(mem,bmp);
            { Graphics g(mem); g.SetSmoothingMode(SmoothingModeAntiAlias);
              g.SetTextRenderingHint(TextRenderingHintClearTypeGridFit);
              g.SetInterpolationMode(InterpolationModeHighQualityBicubic);
              PaintWave(g); PaintActivate(g); }
            BitBlt(dc,0,0,gScreenW,gScreenH,mem,0,0,SRCCOPY);
            SelectObject(mem,old); DeleteObject(bmp); DeleteDC(mem);
            EndPaint(h,&ps); return 0; }
        case WM_LBUTTONUP:{
            POINT p={LOWORD(l),HIWORD(l)};
            if(PtInRect(&gNextHit,p) || PtInRect(&gNoKeyHit,p)) LaunchInstall();
            return 0; }
        case WM_TIMER:
            InvalidateRect(h,NULL,FALSE);
            if(GetTickCount64() - gStart > 2100) KillTimer(h,1);  // anim d'entrée jouée -> stop redraw
            return 0;
        case WM_KEYDOWN: if(w==VK_ESCAPE) PostQuitMessage(0); return 0;
        case WM_ERASEBKGND: return 1;
        case WM_DESTROY: PostQuitMessage(0); return 0;
    }
    return DefWindowProc(h,m,w,l);
}

int WINAPI wWinMain(HINSTANCE hi, HINSTANCE, LPWSTR, int){
    GdiplusStartupInput si; GdiplusStartup(&gTok,&si,NULL);
    gIllus  = LoadPngRes(101);
    gBg     = LoadPngRes(102);
    gBgBlur = LoadPngRes(103);
    gScreenW = GetSystemMetrics(SM_CXSCREEN);
    gScreenH = GetSystemMetrics(SM_CYSCREEN);
    if(gScreenW<=0) gScreenW=1920; if(gScreenH<=0) gScreenH=1080;
    gScale = min(gScreenW/1920.0f, gScreenH/1080.0f);
    gOX = (gScreenW - 1920*gScale)/2.0f;
    gOY = (gScreenH - 1080*gScale)/2.0f;

    WNDCLASSW wc={}; wc.lpfnWndProc=WndProc; wc.hInstance=hi; wc.lpszClassName=L"Win12Setup";
    wc.hCursor=LoadCursor(NULL,IDC_ARROW); RegisterClassW(&wc);
    gHwnd = CreateWindowExW(WS_EX_TOPMOST, L"Win12Setup", L"Windows 12 Setup",
        WS_POPUP, 0,0, gScreenW, gScreenH, NULL,NULL,hi,NULL);
    ShowWindow(gHwnd, SW_SHOW); UpdateWindow(gHwnd);
    gStart = GetTickCount64();
    SetTimer(gHwnd, 1, 33, NULL);   // ~30 fps pendant l'animation d'entrée (s'arrête ensuite)
    MSG msg; while(GetMessageW(&msg,0,0,0)){ TranslateMessage(&msg); DispatchMessageW(&msg); }
    GdiplusShutdown(gTok); return 0;
}
