# -*- coding: utf-8 -*-
"""Библиотека шаблонов для учебных презентаций по конфликтологии.

Строгий академический стиль: тёмно-синий + золотой акцент, белый фон,
крупные тезисы, минимум декора.
"""
from pptx import Presentation
from pptx.util import Inches, Pt, Emu
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR, MSO_AUTO_SIZE
from pptx.enum.shapes import MSO_SHAPE
from pptx.oxml.ns import qn

# ---------------------------------------------------------------- палитра
NAVY = RGBColor(0x1B, 0x2A, 0x41)
NAVY_SOFT = RGBColor(0x2A, 0x3F, 0x5C)
GOLD = RGBColor(0xC9, 0xA2, 0x27)
INK = RGBColor(0x2B, 0x2B, 0x2B)
BODY = RGBColor(0x3A, 0x44, 0x50)
MUTED = RGBColor(0x6B, 0x7A, 0x8F)
LIGHT = RGBColor(0xF3, 0xF5, 0xF8)
LINE = RGBColor(0xD8, 0xDE, 0xE6)
WHITE = RGBColor(0xFF, 0xFF, 0xFF)

HEAD_FONT = "Cambria"
BODY_FONT = "Calibri"

W = 13.333
H = 7.5
MARGIN = 0.85
TEXT_W = W - 2 * MARGIN


# ---------------------------------------------------------------- утилиты
def _blank(prs):
    return prs.slides.add_slide(prs.slide_layouts[6])


def rect(slide, x, y, w, h, color, shape=MSO_SHAPE.RECTANGLE, line=None, lw=1.0):
    shp = slide.shapes.add_shape(shape, Inches(x), Inches(y), Inches(w), Inches(h))
    shp.fill.solid()
    shp.fill.fore_color.rgb = color
    if line is None:
        shp.line.fill.background()
    else:
        shp.line.color.rgb = line
        shp.line.width = Pt(lw)
    shp.shadow.inherit = False
    if shp.has_text_frame:
        shp.text_frame.word_wrap = True
    return shp


def textbox(slide, x, y, w, h, anchor=MSO_ANCHOR.TOP, margins=(0, 0, 0, 0)):
    tb = slide.shapes.add_textbox(Inches(x), Inches(y), Inches(w), Inches(h))
    tf = tb.text_frame
    tf.word_wrap = True
    tf.auto_size = MSO_AUTO_SIZE.NONE
    tf.vertical_anchor = anchor
    tf.margin_left = Inches(margins[0])
    tf.margin_top = Inches(margins[1])
    tf.margin_right = Inches(margins[2])
    tf.margin_bottom = Inches(margins[3])
    return tb


def para(tf, text, size=20, bold=False, color=BODY, font=BODY_FONT,
         space_before=0, space_after=8, align=PP_ALIGN.LEFT, line=1.12,
         italic=False, first=False):
    p = tf.paragraphs[0] if first else tf.add_paragraph()
    p.alignment = align
    p.space_before = Pt(space_before)
    p.space_after = Pt(space_after)
    p.line_spacing = line
    run = p.add_run()
    run.text = text
    f = run.font
    f.size = Pt(size)
    f.bold = bold
    f.italic = italic
    f.name = font
    f.color.rgb = color
    return p


def bullet(p, char="•", color=GOLD, marl=0.28, indent=-0.28, size_pct=100):
    pPr = p._p.get_or_add_pPr()
    pPr.set("marL", str(int(Inches(marl))))
    pPr.set("indent", str(int(Inches(indent))))
    for tag in ("a:buNone", "a:buChar", "a:buAutoNum", "a:buFont", "a:buClr", "a:buSzPct"):
        for el in pPr.findall(qn(tag)):
            pPr.remove(el)
    buClr = pPr.makeelement(qn("a:buClr"), {})
    srgb = buClr.makeelement(qn("a:srgbClr"), {"val": str(color)})
    buClr.append(srgb)
    buSz = pPr.makeelement(qn("a:buSzPct"), {"val": str(int(size_pct * 1000))})
    buFont = pPr.makeelement(qn("a:buFont"), {"typeface": "Arial"})
    buChar = pPr.makeelement(qn("a:buChar"), {"char": char})
    for el in (buClr, buSz, buFont, buChar):
        pPr.append(el)


def no_bullet(p):
    pPr = p._p.get_or_add_pPr()
    for el in pPr.findall(qn("a:buChar")):
        pPr.remove(el)
    pPr.append(pPr.makeelement(qn("a:buNone"), {}))


def slide_no(slide, n, total):
    tb = textbox(slide, W - MARGIN - 1.4, H - 0.62, 1.4, 0.35)
    para(tb.text_frame, f"{n} / {total}", size=11, color=MUTED, align=PP_ALIGN.RIGHT, first=True)


def picture_fit(slide, path, x, y, w, h):
    """Вставляет фото, вписывая его в рамку с сохранением пропорций."""
    from PIL import Image
    with Image.open(path) as im:
        iw, ih = im.size
    scale = min(w / iw, h / ih)
    pw, ph = iw * scale, ih * scale
    left = x + (w - pw) / 2
    top = y + (h - ph) / 2
    return slide.shapes.add_picture(path, Inches(left), Inches(top), Inches(pw), Inches(ph))


def footer(slide, text, n=None, total=None):
    tb = textbox(slide, MARGIN, H - 0.62, 8.0, 0.35)
    para(tb.text_frame, text, size=11, color=MUTED, first=True)
    if n:
        slide_no(slide, n, total)


def header(slide, title, kicker=None):
    y = 0.42 if kicker else 0.55
    if kicker:
        tb = textbox(slide, MARGIN, 0.34, TEXT_W, 0.32)
        para(tb.text_frame, kicker.upper(), size=11, bold=True, color=GOLD, first=True)
        y = 0.68
    tb = textbox(slide, MARGIN, y, TEXT_W, 0.85)
    para(tb.text_frame, title, size=29, bold=True, color=NAVY, font=HEAD_FONT,
         line=0.98, first=True)
    rect(slide, MARGIN, y + 0.92, 1.1, 0.045, GOLD)
    return y + 1.12


# ---------------------------------------------------------------- слайды
def title_slide(prs, title, subtitle, meta_lines, kicker="ДЕЛОВЫЕ КОММУНИКАЦИИ", image=None):
    s = _blank(prs)
    rect(s, 0, 0, W, H, NAVY)
    # тонкая золотая рамка
    rect(s, 0, 0, 0.18, H, GOLD)
    tb = textbox(s, 0.95, 1.35, 8.6, 0.35)
    para(tb.text_frame, kicker.upper(), size=12, bold=True, color=GOLD, first=True)

    tw = 7.0 if image else 11.2
    tb = textbox(s, 0.95, 1.85, tw, 2.3)
    para(tb.text_frame, title, size=40, bold=True, color=WHITE, font=HEAD_FONT,
         line=0.95, first=True)

    if image:
        rect(s, 8.36, 1.4, 4.22, 4.72, RGBColor(0x2E, 0x3E, 0x55))
        picture_fit(s, image, 8.42, 1.46, 4.1, 4.6)
        tb = textbox(s, 8.42, 6.15, 4.1, 0.3)
        para(tb.text_frame, "Фото: public domain, Wikimedia Commons", size=8,
             color=RGBColor(0x8C, 0x9C, 0xB2), first=True)

    rect(s, 0.95, 4.35, 1.6, 0.05, GOLD)

    tb = textbox(s, 0.95, 4.62, 6.9 if image else 10.6, 1.0)
    para(tb.text_frame, subtitle, size=19, color=RGBColor(0xC9, 0xD3, 0xDF),
         line=1.15, first=True)

    tb = textbox(s, 0.95, 5.95, 6.6, 1.2)
    for i, line in enumerate(meta_lines):
        para(tb.text_frame, line, size=13, color=RGBColor(0x9F, 0xAF, 0xC3),
             space_after=2, first=(i == 0))
    return s


def section_slide(prs, number, title, subtitle=None):
    s = _blank(prs)
    rect(s, 0, 0, W, H, NAVY)
    rect(s, 0, 0, 0.18, H, GOLD)
    tb = textbox(s, 0.95, 2.0, 3.0, 1.6)
    para(tb.text_frame, number, size=110, bold=True, color=RGBColor(0x3A, 0x50, 0x70),
         font=HEAD_FONT, first=True)
    tb = textbox(s, 0.95, 3.55, 10.5, 1.3)
    para(tb.text_frame, title, size=36, bold=True, color=WHITE, font=HEAD_FONT,
         line=1.0, first=True)
    if subtitle:
        tb = textbox(s, 0.95, 4.95, 9.8, 1.0)
        para(tb.text_frame, subtitle, size=17, color=RGBColor(0xB9, 0xC5, 0xD5),
             line=1.2, first=True)
    return s


def bullets_slide(prs, title, items, kicker=None, n=None, total=None, foot=None):
    """items: список (text, level) или строк."""
    s = _blank(prs)
    y = header(s, title, kicker)
    airy = len(items) <= 6
    top = y + (0.5 if airy else 0.05)
    tb = textbox(s, MARGIN, top, TEXT_W, H - top - 0.9)
    tf = tb.text_frame
    first = True
    for it in items:
        if isinstance(it, tuple):
            text, level = it
        else:
            text, level = it, 0
        if level == 0:
            p = para(tf, text, size=21 if airy else 20, bold=True, color=NAVY,
                     space_before=10 if airy else 6, space_after=16 if airy else 6,
                     first=first)
            bullet(p, "▪", GOLD, marl=0.3, indent=-0.3)
        else:
            p = para(tf, text, size=16, color=BODY, space_before=0,
                     space_after=9 if airy else 6, first=first, line=1.12)
            bullet(p, "–", MUTED, marl=0.75, indent=-0.22)
        first = False
    footer(s, foot or "", n, total)
    return s


def _est_lines(texts, cpl=32):
    """Грубая оценка числа строк для подбора высоты карточки."""
    total = 0
    for t in texts:
        total += max(1, -(-len(t) // cpl))
    return total


def cards_slide(prs, title, cards, kicker=None, n=None, total=None, foot=None,
                cols=None):
    """cards: список (заголовок, текст)."""
    s = _blank(prs)
    y = header(s, title, kicker)
    cols = cols or min(len(cards), 3)
    gap = 0.32
    cw = (TEXT_W - gap * (cols - 1)) / cols
    rows = (len(cards) + cols - 1) // cols
    avail = H - y - 1.15
    need = max(_est_lines(c[1]) for c in cards)
    auto = 1.0 + need * 0.30 + 0.15
    ch = min(3.4, auto, (avail - 0.28 * (rows - 1)) / rows)
    block = ch * rows + 0.28 * (rows - 1)
    y0 = y + 0.05 + max(0.0, (avail - block) / 3.5)
    for i, (head, body) in enumerate(cards):
        r, c = divmod(i, cols)
        x = MARGIN + c * (cw + gap)
        yy = y0 + r * (ch + 0.28)
        rect(s, x, yy, cw, ch, LIGHT)
        rect(s, x, yy, cw, 0.075, GOLD if i % 2 == 0 else NAVY_SOFT)
        tb = textbox(s, x + 0.28, yy + 0.35, cw - 0.56, ch - 0.6)
        tf = tb.text_frame
        para(tf, head, size=17, bold=True, color=NAVY, space_after=8, first=True, line=1.0)
        for line in body if isinstance(body, list) else [body]:
            p = para(tf, line, size=13.5, color=BODY, space_after=6, line=1.16)
            bullet(p, "•", GOLD, marl=0.2, indent=-0.2)
    footer(s, foot or "", n, total)
    return s


def two_col_slide(prs, title, left, right, kicker=None, n=None, total=None, foot=None):
    """left/right: (заголовок, [строки])."""
    s = _blank(prs)
    y = header(s, title, kicker)
    gap = 0.45
    cw = (TEXT_W - gap) / 2
    for i, (head, lines) in enumerate((left, right)):
        x = MARGIN + i * (cw + gap)
        accent = NAVY if i == 0 else GOLD
        rect(s, x, y + 0.05, 0.06, 0.45, accent)
        tb = textbox(s, x + 0.2, y, cw - 0.2, 0.5)
        para(tb.text_frame, head, size=18, bold=True, color=NAVY, first=True)
        tb = textbox(s, x, y + 0.62, cw, H - y - 1.55, anchor=MSO_ANCHOR.TOP)
        tf = tb.text_frame
        first = True
        for line in lines:
            p = para(tf, line, size=15.5, color=BODY, space_after=11, first=first, line=1.18)
            bullet(p, "•", accent, marl=0.24, indent=-0.24)
            first = False
    footer(s, foot or "", n, total)
    return s


def steps_slide(prs, title, steps, kicker=None, n=None, total=None, foot=None):
    """steps: список (номер-подпись, текст). Вертикальная лента этапов."""
    s = _blank(prs)
    y = header(s, title, kicker)
    top = y + 0.15
    avail = H - top - 0.95
    rowh = min(1.0, avail / len(steps))
    for i, (head, body) in enumerate(steps):
        yy = top + i * rowh
        rect(s, MARGIN, yy + 0.06, 0.52, 0.52, NAVY, MSO_SHAPE.OVAL)
        tb = textbox(s, MARGIN, yy + 0.1, 0.52, 0.45, anchor=MSO_ANCHOR.MIDDLE)
        para(tb.text_frame, str(i + 1), size=17, bold=True, color=WHITE,
             align=PP_ALIGN.CENTER, first=True)
        tb = textbox(s, MARGIN + 0.78, yy, 2.6, rowh)
        para(tb.text_frame, head, size=16, bold=True, color=NAVY, first=True, line=1.0)
        tb = textbox(s, MARGIN + 3.5, yy + 0.02, TEXT_W - 3.55, rowh)
        para(tb.text_frame, body, size=14.5, color=BODY, first=True, line=1.15)
    footer(s, foot or "", n, total)
    return s


def table_slide(prs, title, headers, rows, kicker=None, n=None, total=None,
                foot=None, col_widths=None, size=13):
    s = _blank(prs)
    y = header(s, title, kicker)
    n_rows = len(rows) + 1
    avail = H - y - 0.95
    height = min(avail, 0.62 * n_rows + 0.25)
    top = y + 0.1 + max(0.0, (avail - height) / 2.6)
    shape = s.shapes.add_table(n_rows, len(headers), Inches(MARGIN), Inches(top),
                               Inches(TEXT_W), Inches(height))
    table = shape.table
    if col_widths:
        cw_total = float(sum(col_widths))
        for i, cw in enumerate(col_widths):
            table.columns[i].width = Emu(int(Inches(TEXT_W) * cw / cw_total))
    table.rows[0].height = Inches(0.5)
    for j, h in enumerate(headers):
        cell = table.cell(0, j)
        cell.fill.solid()
        cell.fill.fore_color.rgb = NAVY
        cell.margin_left = Inches(0.12)
        cell.margin_right = Inches(0.1)
        cell.vertical_anchor = MSO_ANCHOR.MIDDLE
        tf = cell.text_frame
        tf.word_wrap = True
        p = tf.paragraphs[0]
        r = p.add_run()
        r.text = h
        r.font.size = Pt(size)
        r.font.bold = True
        r.font.color.rgb = WHITE
        r.font.name = BODY_FONT
    for i, row in enumerate(rows, start=1):
        table.rows[i].height = Inches(0.42)
        for j, val in enumerate(row):
            cell = table.cell(i, j)
            cell.fill.solid()
            cell.fill.fore_color.rgb = WHITE if i % 2 else LIGHT
            cell.margin_left = Inches(0.12)
            cell.margin_right = Inches(0.1)
            cell.margin_top = Inches(0.04)
            cell.margin_bottom = Inches(0.04)
            cell.vertical_anchor = MSO_ANCHOR.MIDDLE
            tf = cell.text_frame
            tf.word_wrap = True
            p = tf.paragraphs[0]
            r = p.add_run()
            r.text = val
            r.font.size = Pt(size)
            r.font.color.rgb = NAVY if j == 0 else BODY
            r.font.bold = (j == 0)
            r.font.name = BODY_FONT
    footer(s, foot or "", n, total)
    return s


def quote_slide(prs, quote, author, comment=None, n=None, total=None, foot=None):
    s = _blank(prs)
    rect(s, 0, 0, W, H, NAVY)
    rect(s, 0, 0, 0.18, H, GOLD)
    tb = textbox(s, 1.2, 1.5, 1.2, 1.0)
    para(tb.text_frame, "«", size=90, bold=True, color=GOLD, font=HEAD_FONT, first=True)
    tb = textbox(s, 1.2, 2.3, 10.6, 2.6)
    para(tb.text_frame, quote, size=26, color=WHITE, font=HEAD_FONT, line=1.2, first=True)
    tb = textbox(s, 1.2, 5.0, 10.0, 0.4)
    para(tb.text_frame, "— " + author, size=15, color=GOLD, first=True)
    if comment:
        tb = textbox(s, 1.2, 5.6, 10.6, 1.0)
        para(tb.text_frame, comment, size=14, color=RGBColor(0xB9, 0xC5, 0xD5),
             line=1.2, first=True)
    if n:
        slide_no(s, n, total)
    return s


def closing_slide(prs, line1="Спасибо за внимание", line2="Вопросы?"):
    s = _blank(prs)
    rect(s, 0, 0, W, H, NAVY)
    rect(s, 0, 0, 0.18, H, GOLD)
    tb = textbox(s, 0.95, 2.6, 11.0, 1.1)
    para(tb.text_frame, line1, size=40, bold=True, color=WHITE, font=HEAD_FONT, first=True)
    rect(s, 0.95, 3.95, 1.6, 0.05, GOLD)
    tb = textbox(s, 0.95, 4.25, 10.0, 0.8)
    para(tb.text_frame, line2, size=20, color=RGBColor(0xB9, 0xC5, 0xD5), first=True)
    return s


def image_slide(prs, title, image, points, caption=None, kicker=None,
                n=None, total=None, foot=None):
    """Фото слева, тезисы справа."""
    s = _blank(prs)
    y = header(s, title, kicker)
    box_w, box_h = 3.85, 4.55
    rect(s, MARGIN, y + 0.05, box_w, box_h, LIGHT)
    picture_fit(s, image, MARGIN + 0.08, y + 0.13, box_w - 0.16, box_h - 0.16)
    if caption:
        tb = textbox(s, MARGIN, y + box_h + 0.16, box_w + 0.3, 0.6)
        for j, line in enumerate(caption.split("\n")):
            para(tb.text_frame, line, size=9, color=MUTED, space_after=0,
                 line=1.25, first=(j == 0))

    x = MARGIN + box_w + 0.55
    tb = textbox(s, x, y + 0.05, W - x - MARGIN, box_h)
    tf = tb.text_frame
    first = True
    for item in points:
        p = para(tf, item, size=16, color=BODY, space_after=13, line=1.16, first=first)
        bullet(p, "•", GOLD, marl=0.26, indent=-0.26)
        first = False
    footer(s, foot or "", n, total)
    return s


def chart_slide(prs, title, points, kicker=None, x_title=None, y_title=None,
                x_range=None, y_range=None, n=None, total=None, foot=None):
    """Точечная диаграмма (native chart, редактируется в PowerPoint)."""
    from pptx.chart.data import XyChartData
    from pptx.enum.chart import XL_CHART_TYPE, XL_MARKER_STYLE, XL_LEGEND_POSITION

    s = _blank(prs)
    y = header(s, title, kicker)

    data = XyChartData()
    ser = data.add_series("Выборка")
    for px, py in points:
        ser.add_data_point(px, py)

    gf = s.shapes.add_chart(XL_CHART_TYPE.XY_SCATTER, Inches(MARGIN), Inches(y + 0.02),
                            Inches(TEXT_W), Inches(H - y - 1.15), data)
    chart = gf.chart
    chart.has_legend = False
    chart.has_title = False
    chart.font.size = Pt(12)
    chart.font.name = BODY_FONT
    chart.font.color.rgb = BODY

    plot = chart.plots[0]
    series = plot.series[0]
    series.marker.style = XL_MARKER_STYLE.CIRCLE
    series.marker.size = 8
    series.marker.format.fill.solid()
    series.marker.format.fill.fore_color.rgb = NAVY
    series.marker.format.line.color.rgb = NAVY
    series.format.line.fill.background()

    va = chart.value_axis
    va.has_major_gridlines = True
    va.major_gridlines.format.line.color.rgb = LINE
    va.format.line.fill.background()
    va.tick_labels.font.size = Pt(12)
    if y_range:
        va.minimum_scale, va.maximum_scale = y_range

    ca = chart.category_axis
    ca.has_major_gridlines = False
    ca.format.line.color.rgb = LINE
    ca.tick_labels.font.size = Pt(12)
    if x_range:
        ca.minimum_scale, ca.maximum_scale = x_range

    if x_title:
        ca.has_title = True
        ca.axis_title.text_frame.text = x_title
        for p in ca.axis_title.text_frame.paragraphs:
            for r in p.runs:
                r.font.size = Pt(12)
                r.font.name = BODY_FONT
                r.font.color.rgb = MUTED
    if y_title:
        va.has_title = True
        va.axis_title.text_frame.text = y_title
        for p in va.axis_title.text_frame.paragraphs:
            for r in p.runs:
                r.font.size = Pt(12)
                r.font.name = BODY_FONT
                r.font.color.rgb = MUTED

    footer(s, foot or "", n, total)
    return s


def new_prs():
    prs = Presentation()
    prs.slide_width = Inches(W)
    prs.slide_height = Inches(H)
    return prs


def render(prs, spec, total, count=0):
    """Рендерит один слайд-описание. Возвращает число слайдов в колоде."""
    kind = spec["type"]
    common = dict(kicker=spec.get("kicker"), n=count, total=total, foot=spec.get("foot"))
    if kind == "section":
        section_slide(prs, spec["number"], spec["title"], spec.get("subtitle"))
    elif kind == "bullets":
        bullets_slide(prs, spec["title"], spec["items"], **common)
    elif kind == "bullets_nofoot":
        s = bullets_slide(prs, spec["title"], spec["items"], **common)
    elif kind == "cards":
        cards_slide(prs, spec["title"], spec["cards"], cols=spec.get("cols"), **common)
    elif kind == "two_col":
        two_col_slide(prs, spec["title"], spec["left"], spec["right"], **common)
    elif kind == "steps":
        steps_slide(prs, spec["title"], spec["steps"], **common)
    elif kind == "table":
        table_slide(prs, spec["title"], spec["headers"], spec["rows"],
                    col_widths=spec.get("col_widths"), size=spec.get("size", 13), **common)
    elif kind == "quote":
        quote_slide(prs, spec["quote"], spec["author"], spec.get("comment"), n=count, total=total)
    elif kind == "image":
        image_slide(prs, spec["title"], spec["image"], spec["points"],
                    caption=spec.get("caption"), **common)
    elif kind == "chart":
        chart_slide(prs, spec["title"], spec["points"], x_title=spec.get("x_title"),
                    y_title=spec.get("y_title"), x_range=spec.get("x_range"),
                    y_range=spec.get("y_range"), **common)
    elif kind == "closing":
        closing_slide(prs, spec.get("line1", "Спасибо за внимание"),
                      spec.get("line2", "Вопросы?"))
    else:
        raise ValueError(f"Неизвестный тип слайда: {kind}")
    return count


def build_deck(topic, path):
    """topic: dict(title, subtitle, meta, slides=[spec...]) -> сохраняет .pptx."""
    prs = new_prs()
    title_slide(prs, topic["title"], topic["subtitle"], topic["meta"],
                kicker=topic.get("kicker", "ДЕЛОВЫЕ КОММУНИКАЦИИ"),
                image=topic.get("image"))
    total = len(topic["slides"])
    for i, spec in enumerate(topic["slides"], start=2):
        render(prs, spec, total + 1, i)
    prs.save(path)
    return path
