T="$1"; W="$(cygpath -w "$T")"
IRIS_SEM_IA=1 IRIS_SEM_BARRA=1 ../Iris.exe --sentido "$W\\hab.txt" & IRIS_SEM_IA=1 IRIS_SEM_BARRA=1 ../Iris.exe --sentido "$W\\agenda.txt" & 
for n in 1 2 3; do [ -f "$T/frases$n.txt" ] && ../Iris.exe --sentido "$W\\frases$n.txt" & done; wait
python - "$T" <<'P'
import json,sys
T=sys.argv[1]; e=json.load(open(T+'/hab.txt.json',encoding='utf-8')); s=open(T+'/hab.txt.saida',encoding='utf-8-sig').read().splitlines(); r=0
for (d,f,a,n),l in zip(e,s):
    c=l.split('\t')
    if not (c[1]==f and (c[2]==a or f in('tempo','videos','foco','agua','hora','resumo')) ): r+=1; print('DIF',l,'| esperava',f,a)
print(len(s),'frases,',r,'diferentes')
P
cat "$T/agenda.txt.saida"
