import subprocess,json,base64,wave,time,os,sys
p=subprocess.Popen([sys.executable,"-I","-u",sys.argv[1],os.path.expanduser(r"~\Wingover\wingover\.venv\Lib\site-packages\nvidia\cublas\bin")],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=open("ouvido.err","w")); t=time.time()
print("abriu:",p.stdout.readline().decode().strip()[:200],"%.1fs"%(time.time()-t))
for k in ["janelas","fecha","pode","vai","livre","anota"]:
    w=wave.open("fala-%s.wav"%k); a=w.readframes(w.getnframes())+bytes(32000); 
    for op in ("olha","texto"):
        t=time.time(); p.stdin.write((json.dumps({"op":op,"som":base64.b64encode(a).decode(),"parcial":True,"nomes":"Íris, Estok, Estok API, Instagram, ChatGPT, YouTube, WhatsApp, Spotify, Figma, Chrome"})+"\n").encode()); p.stdin.flush(); print(k,op,p.stdout.readline().decode().strip()[:200],"%.0fms"%((time.time()-t)*1000))
p.stdin.close(); p.wait(); print(open("ouvido.err").read()[-600:])
