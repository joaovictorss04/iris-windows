# Abre o ouvido.py do jeito que a Íris abre e manda uma fala sintética. Uso: provar-voz.py <ouvido.py> <pasta dos wavs>
import base64, json, os, subprocess, sys, time, wave
sys.stdout.reconfigure(encoding="utf-8")
p = subprocess.Popen([sys.executable, "-I", "-u", sys.argv[1], ""], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL); t = time.time()
print("abriu:", p.stdout.readline().decode().strip(), "%.1f s" % (time.time() - t))
for k in ("livre", "janelas"):
    w = wave.open(os.path.join(sys.argv[2], "fala-%s.wav" % k)); a = w.readframes(w.getnframes()) + bytes(32000); t = time.time()
    p.stdin.write((json.dumps({"op": "texto", "som": base64.b64encode(a).decode(), "nomes": "Íris"}) + "\n").encode()); p.stdin.flush()
    print(k, p.stdout.readline().decode().strip(), "%.1f s" % (time.time() - t))
print(subprocess.run(["powershell", "-NoProfile", "-Command", "'memória do Whisper: ' + [int]((Get-Process -Id %d).PeakWorkingSet64 / 1MB) + ' MB no pico'" % p.pid], capture_output=True).stdout.decode("cp437", "replace").strip())
p.stdin.close(); p.wait()
