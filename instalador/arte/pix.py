# Gera o QR Code do Pix, sem valor fixo, no padrão do Banco Central. Uso: python instalador/arte/pix.py (precisa do segno e do Pillow)
import os
import segno
from PIL import Image
CHAVE, NOME, CIDADE = "b4cd1182-c346-4d15-9862-d4c9480f1ac3", "JOAO VICTOR DA SILVA", "IRACEMAPOLIS"
AQUI = os.path.dirname(os.path.abspath(__file__)); RAIZ = os.path.dirname(os.path.dirname(AQUI))


def campo(n, v): return "%s%02d%s" % (n, len(v), v)


def crc(t):
    c = 0xFFFF
    for b in t.encode():
        c ^= b << 8
        for _ in range(8): c = (c << 1 ^ 0x1021 if c & 0x8000 else c << 1) & 0xFFFF
    return "%04X" % c


assert len(NOME) <= 25 and len(CIDADE) <= 15
texto = campo("00", "01") + campo("26", campo("00", "br.gov.bcb.pix") + campo("01", CHAVE)) + campo("52", "0000") + campo("53", "986") + campo("58", "BR") + campo("59", NOME) + campo("60", CIDADE) + campo("62", campo("05", "***")) + "6304"
texto += crc(texto); print(texto)
f = os.path.join(RAIZ, "imagens", "pix.png"); segno.make(texto, error="m").save(f, scale=10, border=4)
Image.open(f).convert("RGB").save(os.path.join(AQUI, "pix.png"), optimize=True); os.replace(os.path.join(AQUI, "pix.png"), f)
