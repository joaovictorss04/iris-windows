import os,re,sys
d=sys.argv[1]
t=open(os.path.join(os.environ['TEMP'],'gota-fala.grxml'),encoding='utf-8-sig').read()
cab=t[:t.index('<rule')]; corpo={m.group(1):m.group(0) for m in re.finditer(r'<rule id="([^"]+)".*?</rule>',t,re.S)}
def grava(n,x): open(os.path.join(d,n+'.grxml'),'w',encoding='utf-8-sig').write(x)
for r in corpo:
    if r=='tudo': continue
    ids=[r]+list(dict.fromkeys(re.findall(r'uri="#([^"]+)"',corpo[r])))
    b=''.join(corpo[i].replace('<rule id="%s"'%i,'<rule id="%s" scope="public"'%i) if i==r else corpo[i] for i in ids)
    grava('1-'+r,cab.replace('root="tudo"','root="%s"'%r)+b+'</grammar>')
grava('2-tudo',t); grava('3-sem-tag',t.replace(' tag-format="semantics/1.0"','')); grava('4-sem-hifen',re.sub(r'(id="|#)p-',r'\1p',t))
print(len(corpo),'regras')
