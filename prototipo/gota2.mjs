import fs from 'node:fs'; const f='project/Main.dc.html'; let h=fs.readFileSync(f,'utf8'); const t=(a,b,n=1)=>{const q=h.split(a).length-1;if(q!==n)throw new Error(q+'x '+a.slice(0,60));h=h.split(a).join(b)};
t('.gira[data-on="1"] ellipse{animation:gira 2.4s linear infinite;transform-origin:12px 12px}','.gira[data-on="1"]{animation:gira 2.4s linear infinite}');
t('.surge,.gira ellipse,.som i{animation:none!important}','.surge,.gira,.som i{animation:none!important}');
t('<filter id="tinta" ','<filter id="tinta" color-interpolation-filters="sRGB" ');
h=h.replaceAll('background: #0b0907','background: #080605').replace('--bg:#0b0907','--bg:#080605');
fs.writeFileSync(f,h);
