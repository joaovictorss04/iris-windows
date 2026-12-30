# sorteia frases da própria gramática e confere se o sentido bate com a regra
import os,random,sys,xml.etree.ElementTree as E,subprocess
N='{http://www.w3.org/2001/06/grammar}'; r=E.parse(os.path.join(os.environ['TEMP'],'iris-fala.grxml')).getroot(); R={x.get('id'):x for x in r.findall(N+'rule')}; random.seed(5)
def g(e):
    s=e.text or ''
    for c in e:
        if c.tag==N+'ruleref': s+=' '+g(R[c.get('uri')[1:]])
        elif c.tag==N+'one-of': s+=' '+g(random.choice(list(c)))
        elif c.tag==N+'item' and (c.get('repeat')!='0-1' or random.random()<.5): s+=' '+g(c)
        s+=' '+(c.tail or '')
    return s
ok={'pedjanelas':{'janelas'},'pedtempo':{'tempo'},'pedvideo':{'videos'},'peddia':{'resumo'},'pedhora':{'hora'},'pedmusica':{'pausar','proxima','anterior','tocar'},'pedvolume':{'volume','volume-passo','mudo'},'pedfoco':{'foco','foco-fim'},'pedagua':{'agua'},'peddescanso':{'descanso'},'pedtela':{'print','bloquear'},'pedabrir':{'app','projeto','pasta'},'pedfechar':{'fechar'}}
L=[]
for k in ok:
    for _ in range(120): L.append((k,' '.join(g(R[k]).split())))
L=list(dict.fromkeys(L)); p=os.path.abspath('sorteio.txt'); open(p,'w',encoding='utf-8').write('\n'.join(x[1] for x in L)); subprocess.run([sys.argv[1],'--sentido',p]); o=open(p+'.saida',encoding='utf-8-sig').read().splitlines(); ruim={}
for (k,f),l in zip(L,o):
    t=l.split('\t')[1]
    if t not in ok[k]: ruim.setdefault(k,[]).append((f,t,l.split('\t')[2]))
print(len(L),'frases,',sum(map(len,ruim.values())),'erradas')
for k,v in ruim.items(): print(k,len(v)); [print('   ',x) for x in v[:9]]
