# O ouvido da Íris: recebe o som pela entrada padrão e devolve o texto, tudo na memória. Nada é gravado nem enviado.
import base64, json, os, sys

saida = os.fdopen(os.dup(1), "w", encoding="utf-8", newline="\n"); sys.stdout = sys.stderr
os.environ["HF_HUB_OFFLINE"] = "1"
pasta = sys.argv[1] if len(sys.argv) > 1 else ""
# A biblioteca da NVIDIA que o Whisper usa na placa de vídeo: a pasta que a Íris passou ou, se ela não existir, a que veio pelo pip (instalar-tudo.ps1).
if not os.path.isdir(pasta):
    pasta = os.path.join(sys.prefix, "Lib", "site-packages", "nvidia", "cublas", "bin")
if os.path.isdir(pasta):
    os.add_dll_directory(pasta); os.environ["PATH"] = pasta + ";" + os.environ["PATH"]


def responde(**k):
    saida.write(json.dumps(k, ensure_ascii=False) + "\n"); saida.flush()


import numpy as np
from faster_whisper import WhisperModel
from faster_whisper.vad import VadOptions, get_speech_timestamps

TAXA = 16000
INVENTADAS = ("amara.org", "legendas pela", "legenda por", "obrigado por assistir", "inscreva-se", "tchau, tchau")


def ouve(m, a, nomes, feixe):
    # Não ficar sorteando decodificações de uma conversa distante. O nível
    # original continua chegando ao filtro de voz da sessão no C#.
    nivel = float(np.quantile(np.abs(a), .98)) if len(a) else 0
    fraca = nivel < .01
    if fraca and nivel > 0:
        a = np.clip(a * min(6, .025 / nivel), -1, 1)
    # Limite de tokens só nas hipóteses. Nunca cortar uma possível correção
    # no fim da frase que será usada para executar um comando.
    opcoes = {"max_new_tokens": min(160, 16 + int(10 * len(a) / TAXA))} if feixe == 1 else {}
    temperaturas = 0.0 if feixe == 1 or fraca else (0.0, 0.2)
    s, _ = m.transcribe(a, language="pt", beam_size=feixe, temperature=temperaturas, vad_filter=True, condition_on_previous_text=False, without_timestamps=True, hotwords=nomes or None, **opcoes)
    s = list(s); t = "".join(x.text for x in s).strip()
    if not s or any(x in t.lower() for x in INVENTADAS): return "", 0.0
    if fraca and any(x.avg_logprob < -.85 or x.compression_ratio > 2.4 for x in s):
        return "", 0.0
    return t, min(x.avg_logprob for x in s)


# Com música ou vídeo tocando: ele chamou "Íris"? Só responde depois da pausa (ou de 2,2 s de fala). Com a dica do nome ele acerta, mas às vezes
# inventa o nome em cima de música; por isso ouve de novo sem a dica, e o C# (NomeComSom.Chamou) só aceita quando as duas contam a mesma história.
CHAMADAS = "Íris, abre o YouTube. Ei Íris, que horas são? Oi, Íris."


def chamada(m, a, visto):
    v = get_speech_timestamps(a, VadOptions(min_silence_duration_ms=200, speech_pad_ms=60, min_speech_duration_ms=160))
    if not v: return {"fala": False}
    r = {"fala": True, "inicio": v[0]["start"] / TAXA, "fim": v[-1]["end"] / TAXA}
    if r["fim"] < visto + .15 or len(a) / TAXA - r["fim"] < .22 and r["fim"] - r["inicio"] < 2.2: return r  # nada de novo desde a última vez, ou ainda falando
    b = a[max(0, v[0]["start"] - 3200):v[-1]["end"] + 3200]; n = float(np.quantile(np.abs(b), .98))
    if 0 < n < .05: b = np.clip(b * min(8, .1 / n), -1, 1)
    def le(dica):
        s = list(m.transcribe(b, language="pt", beam_size=2, temperature=0.0, vad_filter=False, condition_on_previous_text=False, without_timestamps=True, max_new_tokens=40, initial_prompt=dica)[0])
        return "" if any(dica and x.avg_logprob < -1.0 or x.compression_ratio > 2.4 for x in s) else "".join(x.text for x in s).strip()
    r["texto"] = le(CHAMADAS); r["sem"] = le(None) if "ris" in r["texto"].lower() or "ísis" in r["texto"].lower() else ""
    return r


# Fala de um vídeo, em qualquer idioma (tradução ao vivo). "sei" é o idioma visto até agora; só troca com bastante certeza,
# para um pedaço curto não virar "galês". Devolve o texto no idioma original e qual é ele.
SOBRAS = ("thank you.", "thanks for watching", "thank you for watching", "subscribe", "you", "bye.", "gracias por ver el video", "ご視聴ありがとうございました", "продолжение следует...")


def legenda(m, a, sei, parcial=False):
    if parcial and sei:  # a frase ainda está sendo dita: uma escuta rápida, no idioma já conhecido
        s, i = m.transcribe(a, language=sei, beam_size=1, temperature=0.0, vad_filter=False, condition_on_previous_text=False, without_timestamps=True, max_new_tokens=min(120, 16 + int(10 * len(a) / TAXA)))
        t = " ".join(x.text.strip() for x in s if x.avg_logprob > -1.0 and x.compression_ratio < 2.4 and x.no_speech_prob < .8).strip()
        return ("", "", 0.0) if t.lower().strip(" !") in SOBRAS else (t, sei, 1.0)
    opcoes = dict(beam_size=2, temperature=0.0, vad_filter=True, condition_on_previous_text=False, without_timestamps=True, max_new_tokens=min(200, 24 + int(12 * len(a) / TAXA)))
    s, i = m.transcribe(a, **opcoes); lingua, certeza = i.language, i.language_probability
    if sei and lingua != sei and certeza < .85:
        lingua = sei; s, i = m.transcribe(a, language=sei, **opcoes)
    elif not sei and certeza < .55:
        return "", "", 0.0
    s = [x for x in s if x.avg_logprob > -1.0 and x.compression_ratio < 2.4 and x.no_speech_prob < .8]
    t = " ".join(x.text.strip() for x in s).strip()
    return ("", "", 0.0) if t.lower().strip(" !") in SOBRAS or any(x in t.lower() for x in INVENTADAS) else (t, lingua, float(certeza))


# O turbo erra bem menos em português. Na placa de vídeo ele vem primeiro; só no processador o small vem antes, porque é mais leve.
# Se o turbo ainda não foi baixado (baixar-turbo.ps1), ela segue com o small, como antes.
TURBO, PEQUENO = "mobiuslabsgmbh/faster-whisper-large-v3-turbo", "Systran/faster-whisper-small"
modelo, nome, erro = None, "", "nenhum modelo do Whisper encontrado"
for onde, conta, nomes in (("cuda", "float16", (TURBO, PEQUENO)), ("cpu", "int8", (PEQUENO, TURBO))):
    for n in nomes:
        try:
            modelo = WhisperModel(n, device=onde, compute_type=conta, local_files_only=True, cpu_threads=min(8, os.cpu_count() or 4))
            list(modelo.transcribe(np.zeros(TAXA, np.float32), language="pt", beam_size=1)[0])  # aquece
            nome = n.split("/")[-1].replace("faster-whisper-", ""); break
        except Exception as e:
            modelo = None; erro = str(e)
    if modelo is not None: break
if modelo is None:
    responde(erro=erro[:200]); sys.exit(1)
get_speech_timestamps(np.zeros(TAXA, np.float32), VadOptions())
responde(pronto=True, rapido=onde == "cuda", modelo=nome)

PAUSA = 300 if os.environ.get("IRIS_ESPERA_ANTIGA") == "1" else 130  # quanto silêncio já conta como pausa: ela começa a entender na primeira pausa curta
for linha in sys.stdin.buffer:
    try:
        p = json.loads(linha.decode("utf-8-sig")); a = np.frombuffer(base64.b64decode(p["som"]), np.int16).astype(np.float32) / 32768; r = {}
        if p["op"] == "olha":
            v = get_speech_timestamps(a, VadOptions(min_silence_duration_ms=PAUSA, speech_pad_ms=60, min_speech_duration_ms=160))
            r = {"fala": bool(v), "fim": v[-1]["end"] / TAXA if v else 0.0}
            if v and p.get("parcial") and len(a) / TAXA - r["fim"] < .22:
                r["texto"], r["certeza"] = ouve(modelo, a, p.get("nomes"), 1)
        elif p["op"] == "nome":
            r = chamada(modelo, a, float(p.get("nomes") or -1))
        elif p["op"] == "legenda":
            t, l, z = legenda(modelo, a, p.get("nomes"), p.get("parcial")); r = {"texto": t, "lingua": l, "certeza": z}
        else:
            t, c = ouve(modelo, a, p.get("nomes"), 5); r = {"texto": t, "certeza": c}
        responde(**r)
    except Exception as e:
        responde(erro=str(e)[:200])
