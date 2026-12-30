import fs from 'node:fs'; let f='project/Main.dc.html', h=fs.readFileSync(f,'utf8'); const t=(a,b)=>{const q=h.split(a).length-1;if(q!==1)throw new Error(q+'x '+a.slice(0,70));h=h.replace(a,()=>b)};
t('margin: 0 0 0 -8px; font-size: 158px;','margin: 0 0 0 -8px; font-size: {{ relT }}px;');
t('top: 44px; font-size: 190px;','top: 54px; font-size: {{ lkT }}px;'); t('top: 244px; font-size: 21px','top: {{ lkD }}px; font-size: 21px');
t('relX: qd ? 300 : 64,','relX: qd ? 290 : 64, relT: qd ? 134 : 158, lkT: qd ? 134 : 180, lkD: qd ? 204 : 250,'); t('lkX: qd ? 300 : 0','lkX: qd ? 290 : 0');
t('margin: 0; width: 190px; text-align: right; font-size: 13px','margin: 0; width: 220px; white-space: nowrap; text-align: right; font-size: 13px');
fs.writeFileSync(f,h);
f='navegar.mjs'; h=fs.readFileSync(f,'utf8');
t("const c = await a.js(cortes);","const c = await a.js(cortes); if (nome === 'mesa' || nome === 'bloqueio') ok('relógio longe da Gota: ' + nome, await a.js(`(()=>{const e=[...document.querySelectorAll('h1,.tit')].find(x=>/^\\\\d\\\\d:\\\\d\\\\d$/.test(x.textContent.trim())&&x.getBoundingClientRect().width);const r=document.createRange();r.selectNodeContents(e);return r.getBoundingClientRect().right<640})()`));");
fs.writeFileSync(f,h);
