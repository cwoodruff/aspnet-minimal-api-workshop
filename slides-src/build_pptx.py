#!/usr/bin/env python3
"""
Generates one .pptx per workshop deck into docs/slides/pptx/, from the SAME
content as the HTML decks (slides-src/build.py) — it captures build.py's render
calls as structured specs, so the PowerPoints never drift from the web slides.

Run:  python3 slides-src/build_pptx.py
Dependencies: python-pptx and Pillow  (pip install python-pptx Pillow)
Regenerate the HTML decks with build.py; regenerate these with this script.
"""
import importlib.util, math, html, re, os, tempfile
from PIL import Image, ImageDraw
from pptx import Presentation
from pptx.util import Inches, Pt, Emu
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE
from pptx.oxml.ns import qn

HERE=os.path.dirname(os.path.abspath(__file__))
OUT=os.path.abspath(os.path.join(HERE,"..","docs","slides","pptx")); os.makedirs(OUT,exist_ok=True)
ASSET=tempfile.mkdtemp(prefix="deck-logo-")

# ---- palette ----
DARK=RGBColor(0x1A,0x15,0x12); CREAM=RGBColor(0xF3,0xEC,0xE4)
WHITE=RGBColor(0xFF,0xFF,0xFF); INK=RGBColor(0x2B,0x21,0x1C)
MUTED=RGBColor(0x6F,0x5F,0x54); MUTEDD=RGBColor(0xB8,0xA4,0x94)
ACCENT=RGBColor(0xB5,0x65,0x1D); ACCENT2=RGBColor(0x3C,0x6E,0x57)
LINE=RGBColor(0xE7,0xDC,0xCF); TINT=RGBColor(0xF8,0xF2,0xEC)
CODEBG=RGBColor(0x20,0x18,0x11); CODEINK=RGBColor(0xF0,0xE6,0xDA); CODEKEY=RGBColor(0xE3,0xA8,0x66)
BODY="Calibri"; MONO="Consolas"

# ---- coffee-cup logo (drawn, since no SVG rasterizer) ----
def draw_logo(path, rgb):
    S=512; im=Image.new("RGBA",(S,S),(0,0,0,0)); d=ImageDraw.Draw(im)
    col=rgb+(255,); w=24
    # steam
    for x0 in (200,256,312):
        pts=[]
        for t in range(0,101,5):
            y=150-(t/100.0)*86          # 150 -> 64
            x=x0+20*math.sin((150-y)*0.07)
            pts.append((x,y))
        d.line(pts,fill=col,width=w,joint="curve")
    # cup body (flat-bottom trapezoid, rounded joins)
    body=[(132,198),(388,198),(360,372),(152,372),(132,198)]
    d.line(body,fill=col,width=w,joint="curve")
    # handle
    d.arc([384,214,452,300],start=-78,end=86,fill=col,width=w)
    # saucer
    d.line([(112,420),(400,420)],fill=col,width=w,joint="curve")
    im.save(path)
draw_logo(os.path.join(ASSET,"logo_accent.png"), (0xB5,0x65,0x1D))
draw_logo(os.path.join(ASSET,"logo_cream.png"),  (0xF3,0xEC,0xE4))
LOGO_ACCENT=os.path.join(ASSET,"logo_accent.png"); LOGO_CREAM=os.path.join(ASSET,"logo_cream.png")

# ---- load build.py content as specs ----
def load_decks():
    spec=importlib.util.spec_from_file_location("build",os.path.join(HERE,"build.py"))
    b=importlib.util.module_from_spec(spec); spec.loader.exec_module(b)
    def mk(kind):
        def f(*a,**k): return {"kind":kind,"a":a,"k":k}
        return f
    for n in ["title","section","points","code","table","twocol","lab"]:
        setattr(b,n,mk(n))
    b.build_deck=lambda fn,t,slides:(fn,t,slides)
    return [b.deck_welcome(),b.deck_m1(),b.deck_m2(),b.deck_m3(),b.deck_m4(),b.deck_m5()]

def arg(s,i,name,default=None):
    a=s["a"]
    if i is not None and len(a)>i: return a[i]
    return s["k"].get(name,default)

# ---- inline HTML -> runs(text,bold,mono) ----
TAG=re.compile(r"(<b>|</b>|<code>|</code>)")
def runs(sval):
    if sval is None: return [("",False,False)]
    out=[]; bold=False; mono=False
    for tok in TAG.split(str(sval)):
        if tok=="<b>": bold=True
        elif tok=="</b>": bold=False
        elif tok=="<code>": mono=True
        elif tok=="</code>": mono=False
        elif tok:
            out.append((html.unescape(tok),bold,mono))
    return out or [("",False,False)]

def set_runs(p, items, size, color, mono_color):
    first=True
    for text,bold,mono in items:
        r=p.add_run(); r.text=text
        f=r.font; f.size=Pt(size); f.name=MONO if mono else BODY
        f.bold=bold or False
        f.color.rgb=(mono_color if mono else color)
    return p

def plain(sval):
    return html.unescape(TAG.sub("",str(sval))) if sval is not None else ""

# ---- pptx helpers ----
def bg(slide, color):
    slide.background.fill.solid(); slide.background.fill.fore_color.rgb=color

def box(slide,x,y,w,h):
    tb=slide.shapes.add_textbox(Inches(x),Inches(y),Inches(w),Inches(h))
    tf=tb.text_frame; tf.word_wrap=True
    tf.margin_left=0; tf.margin_right=0; tf.margin_top=0; tf.margin_bottom=0
    return tb,tf

def para(tf, first=False):
    p=tf.paragraphs[0] if first and not tf.paragraphs[0].runs else tf.add_paragraph()
    return p

def text(slide,x,y,w,h,s,size,color,bold=False,align=PP_ALIGN.LEFT,font=BODY,anchor=None,spacing=None):
    tb,tf=box(slide,x,y,w,h)
    if anchor: tf.vertical_anchor=anchor
    p=tf.paragraphs[0]; p.alignment=align
    if spacing: p.line_spacing=spacing
    r=p.add_run(); r.text=s; f=r.font; f.size=Pt(size); f.bold=bold; f.name=font; f.color.rgb=color
    return tb

def rrect(slide,x,y,w,h,fill,line=None,radius=0.08,shadow=False):
    sp=slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE,Inches(x),Inches(y),Inches(w),Inches(h))
    sp.fill.solid(); sp.fill.fore_color.rgb=fill
    if line is None: sp.line.fill.background()
    else: sp.line.color.rgb=line; sp.line.width=Pt(1)
    try: sp.adjustments[0]=radius
    except Exception: pass
    sp.shadow.inherit=False
    return sp

def circle(slide,x,y,d,fill):
    sp=slide.shapes.add_shape(MSO_SHAPE.OVAL,Inches(x),Inches(y),Inches(d),Inches(d))
    sp.fill.solid(); sp.fill.fore_color.rgb=fill; sp.line.fill.background(); sp.shadow.inherit=False
    return sp

def eyebrow(slide,x,y,s,color=ACCENT):
    return text(slide,x,y,11,0.4," ".join(list(s.upper())) if False else s.upper(),13,color,bold=True)

def footer(slide,deck,idx,total,dark=False):
    c=MUTEDD if dark else MUTED
    slide.shapes.add_picture(LOGO_ACCENT,Inches(0.62),Inches(7.0),height=Inches(0.22))
    text(slide,0.92,6.96,8,0.3,deck,10.5,c)
    text(slide,11.4,6.96,1.5,0.3,f"{idx} / {total}",10.5,c,align=PP_ALIGN.RIGHT)

def title_with_mark(slide,head,y=0.62):
    # accent circle + cream cup, then header text to the right
    circle(slide,0.62,y,0.62,ACCENT)
    slide.shapes.add_picture(LOGO_CREAM,Inches(0.73),Inches(y+0.11),height=Inches(0.4))
    tb=text(slide,1.45,y-0.04,11.2,0.9,head,30,INK,bold=True)
    tb.text_frame.paragraphs[0].line_spacing=1.0
    return y+0.95

# ---- slide builders ----
def s_title(prs,deck,idx,total,spec,wrap=False):
    sl=prs.slides.add_slide(prs.slide_layouts[6]); bg(sl,DARK)
    sl.shapes.add_picture(LOGO_ACCENT,Inches(0.7),Inches(0.66),height=Inches(0.8))
    text(sl,1.72,0.82,9,0.5,"Minimal API Workshop",18,ACCENT,bold=True)
    kick=plain(arg(spec,0,"kicker")); t=plain(arg(spec,1,"t"))
    sub=plain(arg(spec,2,"sub","")); meta=plain(arg(spec,3,"meta",""))
    text(sl,0.7,2.25,11.9,0.4,kick.upper(),14,ACCENT,bold=True)
    text(sl,0.7,2.75,11.3,2.4,t,42 if len(t)<40 else 36,CREAM,bold=True)
    if sub: text(sl,0.7,5.25,11.3,0.8,sub,24,MUTEDD)
    if meta: text(sl,0.7,6.35,11.3,0.5,meta,16,MUTEDD)
    sl.notes_slide.notes_text_frame.text=arg(spec,None,"notes","") or ""
    return sl

def s_section(prs,deck,idx,total,spec):
    sl=prs.slides.add_slide(prs.slide_layouts[6]); bg(sl,DARK)
    sl.shapes.add_picture(LOGO_ACCENT,Inches(0.7),Inches(0.66),height=Inches(0.55))
    t=plain(arg(spec,0,"t")); sub=plain(arg(spec,1,"sub",""))
    text(sl,0.7,2.9,11.9,1.6,t,46,CREAM,bold=True)
    if sub: text(sl,0.7,4.6,11.9,0.8,sub,24,MUTEDD)
    sl.notes_slide.notes_text_frame.text=arg(spec,None,"notes","") or ""
    footer(sl,deck,idx,total,dark=True); return sl

def s_points(prs,deck,idx,total,spec):
    sl=prs.slides.add_slide(prs.slide_layouts[6]); bg(sl,WHITE)
    head=plain(arg(spec,0,"head")); items=arg(spec,1,"items",[]) or []
    lead=arg(spec,None,"lead",""); 
    y=title_with_mark(sl,head)
    top=y+0.05
    if lead:
        tb,tf=box(sl,1.45,top,11.0,0.6); p=tf.paragraphs[0]
        set_runs(p,runs(lead),20,MUTED,ACCENT); top+=0.75
    tb,tf=box(sl,1.0,top,11.5,6.4-top)
    tf.vertical_anchor=MSO_ANCHOR.TOP
    for i,it in enumerate(items):
        p=tf.paragraphs[0] if i==0 else tf.add_paragraph()
        p.space_after=Pt(10); p.line_spacing=1.05
        # bullet square (as leading accent glyph)
        rb=p.add_run(); rb.text="▪  "; rb.font.size=Pt(16); rb.font.color.rgb=ACCENT; rb.font.name=BODY
        set_runs(p,runs(it),19,INK,ACCENT)
    sl.notes_slide.notes_text_frame.text=arg(spec,None,"notes","") or ""
    footer(sl,deck,idx,total); return sl

def s_code(prs,deck,idx,total,spec):
    sl=prs.slides.add_slide(prs.slide_layouts[6]); bg(sl,WHITE)
    head=plain(arg(spec,0,"head")); lang=plain(arg(spec,1,"lang","")); src=arg(spec,2,"source","")
    cap=arg(spec,None,"caption","")
    y=title_with_mark(sl,head)
    nlines=src.count("\n")+1
    ph=min(4.7, max(1.4, 0.34*nlines+0.5))
    px,py,pw=0.7,y+0.05,11.93
    rrect(sl,px,py,pw,ph,CODEBG,radius=0.05)
    text(sl,px+pw-1.6,py+0.12,1.4,0.3,lang.upper(),10,MUTEDD,align=PP_ALIGN.RIGHT,font=MONO)
    tb,tf=box(sl,px+0.3,py+0.3,pw-0.6,ph-0.5)
    for i,ln in enumerate(src.split("\n")):
        p=tf.paragraphs[0] if i==0 else tf.add_paragraph()
        p.line_spacing=1.12
        r=p.add_run(); r.text=ln if ln else " "; r.font.name=MONO; r.font.size=Pt(13.5); r.font.color.rgb=CODEINK
    if cap:
        tb,tf=box(sl,px,py+ph+0.12,pw,0.7); p=tf.paragraphs[0]
        set_runs(p,runs(cap),14,MUTED,ACCENT)
    sl.notes_slide.notes_text_frame.text=arg(spec,None,"notes","") or ""
    footer(sl,deck,idx,total); return sl

def s_table(prs,deck,idx,total,spec):
    sl=prs.slides.add_slide(prs.slide_layouts[6]); bg(sl,WHITE)
    head=plain(arg(spec,0,"head")); headers=arg(spec,1,"headers",[]); rows=arg(spec,2,"rows",[])
    cap=arg(spec,None,"caption","")
    y=title_with_mark(sl,head)
    ncol=len(headers); nrow=len(rows)+1
    tw=11.93; th=min(4.8, 0.52*nrow+0.2)
    gt=sl.shapes.add_table(nrow,ncol,Inches(0.7),Inches(y+0.05),Inches(tw),Inches(th)).table
    # kill banding
    tblPr=gt._tbl.tblPr
    for a in ("firstRow","bandRow"): tblPr.set(a,"0")
    colw=tw/ncol
    for c in range(ncol): gt.columns[c].width=Inches(colw)
    for c,h in enumerate(headers):
        cell=gt.cell(0,c); cell.fill.solid(); cell.fill.fore_color.rgb=ACCENT
        cell.margin_left=Inches(0.12); cell.margin_top=Inches(0.05); cell.margin_bottom=Inches(0.05)
        tf=cell.text_frame; tf.word_wrap=True; p=tf.paragraphs[0]
        set_runs(p,runs(h),15,WHITE,WHITE); 
        for r in p.runs: r.font.bold=True
    for ri,row in enumerate(rows):
        for c,val in enumerate(row):
            cell=gt.cell(ri+1,c); cell.fill.solid()
            cell.fill.fore_color.rgb=(TINT if ri%2 else WHITE)
            cell.margin_left=Inches(0.12); cell.margin_top=Inches(0.04); cell.margin_bottom=Inches(0.04)
            tf=cell.text_frame; tf.word_wrap=True; p=tf.paragraphs[0]
            set_runs(p,runs(val),14.5,INK,ACCENT)
    if cap:
        tb,tf=box(sl,0.7,y+0.1+th+0.1,tw,0.7); p=tf.paragraphs[0]
        set_runs(p,runs(cap),13.5,MUTED,ACCENT)
    sl.notes_slide.notes_text_frame.text=arg(spec,None,"notes","") or ""
    footer(sl,deck,idx,total); return sl

def s_twocol(prs,deck,idx,total,spec):
    sl=prs.slides.add_slide(prs.slide_layouts[6]); bg(sl,WHITE)
    head=plain(arg(spec,0,"head")); lt=plain(arg(spec,1,"lt","")); li=arg(spec,2,"li",[])
    rt=plain(arg(spec,3,"rt","")); ri=arg(spec,4,"ri",[])
    y=title_with_mark(sl,head); top=y+0.1
    cw=5.85; ch=5.9-top+0.4; gap=0.23
    for k,(ct,ci,x) in enumerate([(lt,li,0.7),(rt,ri,0.7+cw+gap)]):
        rrect(sl,x,top,cw,ch,TINT,radius=0.06)
        text(sl,x+0.35,top+0.28,cw-0.7,0.5,ct,20,ACCENT2,bold=True)
        tb,tf=box(sl,x+0.35,top+0.95,cw-0.7,ch-1.2)
        for i,it in enumerate(ci):
            p=tf.paragraphs[0] if i==0 else tf.add_paragraph()
            p.space_after=Pt(9); p.line_spacing=1.05
            rb=p.add_run(); rb.text="▪  "; rb.font.size=Pt(14); rb.font.color.rgb=ACCENT
            set_runs(p,runs(it),16,INK,ACCENT)
    sl.notes_slide.notes_text_frame.text=arg(spec,None,"notes","") or ""
    footer(sl,deck,idx,total); return sl

def s_lab(prs,deck,idx,total,spec):
    sl=prs.slides.add_slide(prs.slide_layouts[6]); bg(sl,DARK)
    head=plain(arg(spec,0,"head")); items=arg(spec,1,"items",[]); cp=plain(arg(spec,2,"checkpoint",""))
    sl.shapes.add_picture(LOGO_ACCENT,Inches(0.7),Inches(0.66),height=Inches(0.55))
    text(sl,0.7,1.7,11,0.4,"LAB",14,ACCENT,bold=True)
    text(sl,0.7,2.15,11.9,1.0,head,34,CREAM,bold=True)
    tb,tf=box(sl,0.72,3.3,11.5,2.6)
    for i,it in enumerate(items):
        p=tf.paragraphs[0] if i==0 else tf.add_paragraph()
        p.space_after=Pt(10); p.line_spacing=1.05
        rb=p.add_run(); rb.text="▪  "; rb.font.size=Pt(16); rb.font.color.rgb=ACCENT
        set_runs(p,runs(it),19,CREAM,CODEKEY)
    chip=rrect(sl,0.7,6.15,5.6,0.62,RGBColor(0x2E,0x24,0x1C),radius=0.3)
    tb=chip.text_frame; tb.word_wrap=True; p=tb.paragraphs[0]; p.alignment=PP_ALIGN.CENTER
    r=p.add_run(); r.text="Ends at  "; r.font.size=Pt(15); r.font.color.rgb=MUTEDD; r.font.name=BODY
    r2=p.add_run(); r2.text=cp; r2.font.size=Pt(15); r2.font.name=MONO; r2.font.bold=True; r2.font.color.rgb=CODEKEY
    sl.notes_slide.notes_text_frame.text=arg(spec,None,"notes","") or ""
    return sl

BUILDERS={"title":s_title,"section":s_section,"points":s_points,"code":s_code,
          "table":s_table,"twocol":s_twocol,"lab":s_lab}

def build():
    decks=load_decks()
    for fn,deck_title,slides in decks:
        prs=Presentation(); prs.slide_width=Inches(13.333); prs.slide_height=Inches(7.5)
        total=len(slides)
        for i,spec in enumerate(slides,1):
            BUILDERS[spec["kind"]](prs,deck_title,i,total,spec)
        out=os.path.join(OUT,fn.replace(".html",".pptx"))
        prs.save(out); print("wrote",out,f"({total} slides)")

if __name__=="__main__":
    build()
