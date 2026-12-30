# Desenha o ícone e as imagens do instalador a partir da pintura. Uso: python instalador/arte/gerar.py (precisa do Pillow)
import os
from PIL import Image, ImageDraw, ImageEnhance, ImageFilter
AQUI = os.path.dirname(os.path.abspath(__file__)); RAIZ = os.path.dirname(os.path.dirname(AQUI)); K = 4


def olhos(d, cx, cy, h, cor="white"):
    w = h * .40; vao = h * .45
    for x in (cx - vao, cx + vao): d.rounded_rectangle([x - w / 2, cy - h / 2, x + w / 2, cy + h / 2], w / 2, fill=cor)


def icone(n):
    im = Image.new("RGBA", (n * K, n * K)); d = ImageDraw.Draw(im); m = n * K * .03
    d.rounded_rectangle([m, m, n * K - m, n * K - m], n * K * .24, fill="#0A0807", outline="#CC6238", width=max(1, int(n * K * .035)))
    olhos(d, n * K / 2, n * K / 2, n * K * .40); return im.resize((n, n), Image.LANCZOS)


icone(256).save(os.path.join(RAIZ, "Iris", "iris.ico"), sizes=[(x, x) for x in (16, 20, 24, 32, 40, 48, 64, 128, 256)])
icone(240).save(os.path.join(AQUI, "pequena.png"))

# a lateral: a mão estendida da pintura, com a barrinha da Íris no topo
L, A = 498, 953; p = Image.open(os.path.join(RAIZ, "Windows", "pintura-1920.jpg")).convert("RGB")
w = int(p.height * L / A); x = int(p.width * .635); p = p.crop((x, 0, x + w, p.height)).resize((L, A), Image.LANCZOS)
p = ImageEnhance.Brightness(p).enhance(.80)
sombra = Image.new("L", (1, A)); [sombra.putpixel((0, y), int(230 * max(0, (y / A - .5) / .5) ** 1.3)) for y in range(A)]
p = Image.composite(Image.new("RGB", (L, A), "#14100D"), p, sombra.resize((L, A)))
c = Image.new("RGBA", (L * K, A * K)); d = ImageDraw.Draw(c); bw, bh = 300 * K, 74 * K; bx = (L * K - bw) / 2; r = 30 * K
d.rounded_rectangle([bx, -r, bx + bw, bh], r, fill="black"); olhos(d, L * K / 2, bh * .5, 32 * K)
p.paste(c.resize((L, A), Image.LANCZOS), (0, 0), c.resize((L, A), Image.LANCZOS)); p.save(os.path.join(AQUI, "lateral.png"), optimize=True)
