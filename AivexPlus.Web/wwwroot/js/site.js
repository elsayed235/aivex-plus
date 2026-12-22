{
const $=i=>document.getElementById(i),R=document.documentElement,calm=matchMedia('(prefers-reduced-motion:reduce)').matches||R.hasAttribute('data-preview');
/* everything editable arrives from the server in #data; texts are [Arabic, English] pairs */
const X=JSON.parse($('data').textContent),PV=R.hasAttribute('data-preview');
let L=X.lang;const say=p=>p[L==='ar'?0:1],esc=s=>s.replaceAll(/[&<>"]/g,c=>`&#${c.charCodeAt()};`);
const save=(k,v)=>{if(!PV)try{localStorage.setItem(k,v)}catch{}};

/* port scene */
if($('port')){const C=['#d2412b','#1c7f8c','#f0b04a','#e9eef0','#2c5f9e','#7f3b2c'];let s='',r=7;const rnd=()=>(r=(r*16807)%2147483647)/2147483647;
const far='var(--c17)',mid='var(--c18)';
let b='',lit='';const B=(x,w,h,f)=>{b+=`<rect x="${x}" y="${520-h}" width="${w}" height="${h}" fill="${f}"/>`;for(let y=530-h;y<500;y+=15)for(let i=x+7;i<x+w-7;i+=12)if(rnd()<.34)lit+=`<rect x="${i}" y="${y}" width="4" height="6"/>`};
for(let x=0;x<1600;x+=58)B(x,30+rnd()*22,90+rnd()*150,far);
b+=`<path d="M690 520V330h10V250h9v-70h8v-66h7V60l4-52 4 52v54h7v66h8v70h9v80h10v190z" fill="${mid}"/><path d="M1085 520V250q92 90 104 270z" fill="${mid}"/><path d="M1080 520V215h6v305z" fill="${mid}"/><path d="M395 520V210l46-44v354zM462 520V240l46-44v324z" fill="${mid}"/><path d="M890 520V280h12v-40h40v40h12v240z" fill="${mid}"/>`;
const box=(x,y,c,w=62,h=27)=>`<g transform="translate(${x} ${y})"><rect width="${w}" height="${h}" fill="${c}"/><path d="M7 3v${h-6}M14 3v${h-6}M21 3v${h-6}M28 3v${h-6}M35 3v${h-6}M42 3v${h-6}M49 3v${h-6}M56 3v${h-6}" stroke="#0003" stroke-width="1.6"/><path d="M0 ${h-1.5}h${w}" stroke="#0004" stroke-width="3"/></g>`;
let k='';const H=[2,3,4,5,5,4,5,5,4,3,5,4];H.forEach((n,i)=>{for(let j=0;j<n;j++)k+=box(395+i*64,429-j*28,C[Math.floor(rnd()*6)])});
const cr=(x,dx,d,c)=>`<g fill="none" stroke="var(--c19)" stroke-width="9"><path d="M${x} 560V170M${x+110} 560V170M${x} 400h110M${x} 170 ${x+110} 400M${x} 300h110" /><path d="M${x+55} 70 ${x} 170M${x+55} 70l55 100" stroke-width="7"/><path d="M${x-(dx<0?-dx+60:60)} 172H${x+(dx>0?dx+130:180)}" stroke-width="13"/><path d="M${x+55} 70 ${dx>0?x+dx+110:x+dx-40} 168" stroke-width="3"/></g><g class="tr" style="--dx:${dx}px;animation-delay:${d}s"><rect x="${x+34}" y="166" width="42" height="15" fill="#10313a"/><g class="ca" style="animation-delay:${d}s"><path d="M${x+38} 180v110M${x+72} 180v110" stroke="var(--c20)" stroke-width="2"/></g><g class="ho" style="animation-delay:${d}s">${box(x+24,288,c)}</g></g>`;
const wave=(y,f,a,c)=>`<path class="w ${c}" d="M-200 ${y}${'q50 -'+a+' 100 0t100 0'.repeat(1)}${'t100 0'.repeat(18)}V640H-200z" fill="${f}"/>`;
s=`<g>${b}</g><g class="lit" fill="#ffd98a">${lit}</g>${wave(520,'var(--c21)',5,'w2')}
<path d="M0 500h190v90H0zM1430 500h170v90h-170z" fill="var(--c22)"/><path d="M0 500h190v9H0zM1430 500h170v9h-170z" fill="var(--c23)"/>
<g class="sail"><g class="ship">${k}<path d="M1190 456V268h96v188z" fill="var(--c24)"/><path d="M1256 268h30v188h-30z" fill="#0002"/><path d="M1164 268h146v-24h-146z" fill="var(--c25)"/><path d="M1174 250h126v10h-126z" fill="var(--c26)"/><path d="M1204 290h64M1204 320h64M1204 350h64M1204 380h64M1204 410h64" stroke="var(--c26)" stroke-width="8" stroke-dasharray="9 8"/><path d="M1300 330h44v126h-44z" fill="#d2412b"/><path d="M1300 346h44v14h-44z" fill="#fff"/><path d="M1206 244V186" stroke="var(--c27)" stroke-width="5" stroke-linecap="round"/><path d="M1208 186q18-5 36 0t36 0v48q-18 5-36 0t-36 0z" fill="var(--c6)"/>${X.logo?`<image href="${esc(X.logo)}" x="1212" y="190" width="64" height="40"/>`:`<g transform="translate(1215 181) scale(1.65)"><path d="M6 27 14 7h5l3.4 8.5h-5L16.4 13 11 27z" fill="#fff"/><path d="M21 17h4v4h4v4h-4v4h-4v-4h-4v-4h4z" fill="#ff6a50"/></g>`}
<path d="M205 420q60 34 180 36h990l-8 124H330q-70-30-125-160z" fill="var(--c28)"/><path d="M205 420q60 34 180 36h990l-1 12H385q-110 0-174-32z" fill="#ffffff40"/><path d="M290 542h1081l-3 40H335q-26-14-45-40z" fill="#c4361f"/><text x="560" y="522" font-family="Alexandria,sans-serif" font-weight="700" font-size="54" fill="#fff" textLength="${Math.min(600,X.name.length*43)}" lengthAdjust="spacingAndGlyphs" direction="ltr">${esc(X.name)}</text></g></g>
${cr(60,330,0,'#f0b04a')}${cr(1440,-250,-6,'#1c7f8c')}
${wave(566,'var(--c29)',9,'')}${wave(598,'var(--c14)',10,'w2')}`;
$('port').innerHTML=s}

/* services */
const S=X.services;let cur=0;
if($('bento')){const D=$('dlg');
$('bento').addEventListener('pointermove',e=>{const c=e.target.closest('.sv');if(c){const r=c.getBoundingClientRect();c.style.setProperty('--x',e.clientX-r.x+'px');c.style.setProperty('--y',e.clientY-r.y+'px')}});
$('bento').onclick=e=>{const c=e.target.closest('.sv');if(!c)return;cur=+c.dataset.i;const v=S[cur];$('di').hidden=!v.image;if(v.image)$('di').src=v.image;$('dt').textContent=say(v.title);$('dp').textContent=say(v.text);$('dl').replaceChildren(...v.bullets.map(x=>{const l=document.createElement('li');l.textContent=say(x);return l}));D.showModal()};
$('dx').onclick=()=>D.close();D.onclick=e=>{if(e.target===D)D.close()};
if($('dq'))$('dq').onclick=()=>{D.close();const r=$('s'+cur);if(r)r.checked=true;tag();$('quote').scrollIntoView()}}

/* steps */
const step=()=>{const c=$('crane');if(!c)return;const r=c.getBoundingClientRect(),p=Math.max(0,Math.min(1,(innerHeight*.55-r.top)/r.height));c.style.setProperty('--p',p);const l=[...$('ol').children],y=r.top+p*r.height;l.forEach((e,i)=>{const b=e.getBoundingClientRect();e.classList.toggle('on',i===l.length-1?y>=b.top:y>=b.top&&y<b.bottom)})};
addEventListener('scroll',step,{passive:true});addEventListener('resize',step);

/* globe */
const RG=X.regions.map(r=>[r.name,r.lon,r.lat,r.ports.map(p=>[p.name,p.lat,p.lon])]);
let rg=0;const HOME=X.home.at,rad=Math.PI/180,V=(a,o)=>[Math.cos(a*rad)*Math.sin(o*rad),Math.sin(a*rad),Math.cos(a*rad)*Math.cos(o*rad)],ang=(a,b)=>Math.acos(Math.min(1,a[0]*b[0]+a[1]*b[1]+a[2]*b[2])),A=V(...HOME);
const ports=()=>{if(!$('globe'))return;$('chips').innerHTML=RG.map((r,i)=>`<button data-r="${i}" aria-pressed="${i===rg}">${esc(say(r[0]))}</button>`).join('');$('ports').innerHTML=RG[rg][3].map((p,i)=>`<li style="--i:${i}"><b>${esc(say(p[0]))}</b><span>≈ ${(Math.round(ang(A,V(p[1],p[2]))*6371/50)*50).toLocaleString('en')} km</span></li>`).join('')};
if($('globe')){const cv=$('globe'),x=cv.getContext('2d'),N=9000,m=atob('AAAAAICQEJJCBkJICggIIUMg5gAMhIADMnIAJszMkJhxEvP2ZlNee4t/f+Xt7/2dv7329v73ytp9f3t/f+2tvL2Vt/v3Vt7Oyln5Oysz5+ak3J2VlTNzWmbOyMm5OSE75+70zJyQnzNzen5OzM25OTk35+b03JyWm3Nzem5Oze25OTUn5+b0nJyak3Nzek5Oze25OTUnp+Z23Jyak3Nzam5Ozci4OT0nJ2bUnJyYkzEyek5Pzag4GTGn5ubUnJyYU3FyYkZNyKk4OTGnZsTknJiQUzFiYkZNyYkYMTGnZuTEjJyQkTNiakZMyOgZOSWjZ8TUjJiQUTNiSkZPiKkZMSWjJsSUjJ6SUXNiSkZNyCk5NSWnpsSUnJqSU3NqSk5BiSk5JSWnpMSUnJISU3NKSk5BqSkpJSWjoJSUnJISU1BKSk5BKSkoJSWipJQUnJJSUVJKCkxJKSkoJYWippQUkJJSQ0FKCgxJKSkgNYWCpJQUmJJSQUBqCgwJKSkgJYWCgNQUEBJSQUBKCg8BqSkgJIWCgNQUEIJSUkBoCgkBqSkgFIWAgNAUFoJSQkAoCgkBKSggBIWEgBAUEgJSQEAoCgsBIaAgBIWEgpAQEgJSUlEoKgkBIaEgBKSEghBQEgpSUkEIKAkFIaAoBJSEghBQEApSUkEIKAlFIaAgBJSEggBQEAoKUEEAKEhFBaAgABSAggBQEIoKUEEAKEgFBaAgEBWgggBQEIoKQFEgKkAFAaAgFBWggkBUAAoKQEEgKkJFBaAAFBWggkJUAAqKQAEhKkJFRaCAFBShAkJQAIqKQAEhKABFxaCAFBSBAmJQQAqKQAEhKAAHxaiAFBSBAmJQQAqKQAEhKgBFhKCAFBSAAmJQAAoKQAEpKAAFhKAAFBSAAkJQAAoKQAEpKAAFhKAIFBSBIlJQAAoIQFEoKAAFhKAAFBSBIlBQAIoIQFEoKAJFpaAIFBGBolBQAIoIQBEoIgJFIaAIFBGBolBABIoIQBEoIgJFIagIFBGBIlBEBIoCUBEoIgJFoIgIFAWhIlBEBIoCUBEoAkJFoIgIFAWhIlAEBIrAEREoAkJFoAgIFAEhIlAEBIpAEREoAkJFoAgIFAEjIlAEBIpAERAoAkJEoAgIFAEjIFAEhIhAERAoAEZAoAAIEAAiIFAAhIBAARAgAARAgAAIAAACIEAACAAAARAgAARAgAAIAAACIEAACAAAARAAAAQCAAAQAAACAAAACAAAABAAAAQCAAAQAAACIAAACAAAAAAAAAQAAAAQAAAAACAACAAAACAAAAAAAAAQAAAAQAAACAAAACAAAAAAAAAQAAAAQAAAAAAAACAAAAAAAAAAAAAAQAAAAAAAACAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA'),P=[];for(let i=0;i<N;i++)if(m.charCodeAt(i>>3)>>(i&7)&1){let o=(i*137.50776405)%360;P.push(V(Math.asin(1-2*(i+.5)/N)/rad,o))}
let lo=RG[0][1],la=RG[0][2],tl=lo,tp=la,w=0,h=0,seen=false,drag=null,t0=0,raf=0;
let K;const pal=()=>{const s=getComputedStyle(R),g=n=>s.getPropertyValue(n).trim();K=R.dataset.mode==='dark'?['#1f5a68','#10303a','#ffffff0a','#9fd4d9',g('--c1'),g('--c0'),g('--c7'),'#ffe0a3']:['#f4fafb','#c9dfe4','#0f4a5812',g('--c6'),g('--c1'),g('--c0'),g('--c7'),g('--c1')]};pal();
const size=()=>{const d=Math.min(2,devicePixelRatio||1);w=cv.clientWidth;h=cv.clientHeight;cv.width=w*d;cv.height=h*d;x.setTransform(d,0,0,d,0,0);draw(performance.now())};
function draw(t){const r=Math.min(w,h)*.43,cx=w/2,cy=h/2,a=lo*rad,b=la*rad,ca=Math.cos(a),sa=Math.sin(a),cb=Math.cos(b),sb=Math.sin(b);
const pj=(v,k=1)=>{const X=v[0]*ca-v[2]*sa,Z=v[2]*ca+v[0]*sa;return[cx+X*r*k,cy-(v[1]*cb-Z*sb)*r*k,(v[1]*sb+Z*cb)*k]};
x.clearRect(0,0,w,h);const g=x.createRadialGradient(cx-r*.4,cy-r*.45,r*.1,cx,cy,r);g.addColorStop(0,K[0]);g.addColorStop(1,K[1]);x.fillStyle=K[2];x.beginPath();x.arc(cx,cy,r*1.1,0,7);x.fill();x.fillStyle=g;x.beginPath();x.arc(cx,cy,r,0,7);x.fill();
x.fillStyle=K[3];const q=r/210;for(const v of P){const p=pj(v);if(p[2]>.03){x.globalAlpha=.25+.75*p[2];const s=q*(1+1.5*p[2]);x.fillRect(p[0]-s/2,p[1]-s/2,s,s)}}x.globalAlpha=1;
x.font='600 '+(w<420?14:16)+'px Alexandria,sans-serif';x.textAlign='center';x.direction=L==='ar'?'rtl':'ltr';
const dot=(p,c,s)=>{x.fillStyle=c;x.beginPath();x.arc(p[0],p[1],s,0,7);x.fill()},name=(p,s,dy)=>{x.lineWidth=5;x.strokeStyle=K[5];x.lineJoin='round';x.strokeText(s,p[0],p[1]+dy);x.fillStyle=K[4];x.fillText(s,p[0],p[1]+dy)};
const age=Math.min(1,(t-t0)/1100);RG[rg][3].forEach((pt,i)=>{const B=V(pt[1],pt[2]),o=ang(A,B),lift=.08+o*.16,at=u=>{const s=Math.sin(o),f=Math.sin((1-u)*o)/s,e=Math.sin(u*o)/s;return pj([A[0]*f+B[0]*e,A[1]*f+B[1]*e,A[2]*f+B[2]*e],1+lift*Math.sin(Math.PI*u))};
const n=48,e=calm?1:age;x.strokeStyle=K[6];x.lineWidth=2.6;x.beginPath();let on=false;for(let j=0;j<=n*e;j++){const p=at(j/n);if(p[2]>0){on?x.lineTo(p[0],p[1]):x.moveTo(p[0],p[1]);on=true}else on=false}x.stroke();
const p=pj(B);if(p[2]>0){dot(p,K[4],4.5);name(p,say(pt[0]),i%2?22:-12)}if(!calm&&age===1){let u=(t/3600+i*.33)%2;if(u>1)u=2-u;const k=at(u);if(k[2]>0)dot(k,K[7],5)}});
const d=pj(A);if(d[2]>0){if(!calm){const u=(t%2000)/2000;x.strokeStyle=K[6];x.globalAlpha=1-u;x.lineWidth=2;x.beginPath();x.arc(d[0],d[1],7+u*20,0,7);x.stroke();x.globalAlpha=1}dot(d,K[6],7);name(d,say(X.home.name),-15)}}
const loop=t=>{raf=0;if(!seen)return;if(!drag){lo+=(tl-lo)*.07;la+=(tp-la)*.07}draw(t);raf=requestAnimationFrame(loop)};
const go=()=>{if(!raf&&seen)raf=requestAnimationFrame(loop)};
const ioG=new IntersectionObserver(e=>{seen=e[0].isIntersecting;go()});ioG.observe(cv);const roG=new ResizeObserver(size);roG.observe(cv);const moG=new MutationObserver(()=>{pal();draw(performance.now())});moG.observe(R,{attributes:true,attributeFilter:['data-mode']});cv.replay=()=>{t0=performance.now()};
cv.onpointerdown=e=>{drag=[e.clientX,e.clientY,lo,la];cv.setPointerCapture(e.pointerId)};cv.onpointermove=e=>{if(drag){lo=tl=drag[2]-(e.clientX-drag[0])*.35;la=tp=Math.max(-60,Math.min(70,drag[3]+(e.clientY-drag[1])*.35))}};cv.onpointerup=cv.onpointercancel=()=>drag=null;
$('chips').onclick=e=>{const b=e.target.closest('button');if(!b)return;rg=+b.dataset.r;tl=RG[rg][1];tp=RG[rg][2];lo=((lo-tl+540)%360+360)%360-180+tl;t0=performance.now();ports();$('chips').children[rg].focus();if(calm){lo=tl;la=tp;draw(t0)}go()}}

/* quote form */
function tag(){if(!$('form'))return;const s=document.querySelector('[name=Service]:checked');$('t-s').textContent=s?say(S[+s.dataset.i].title):'';for(const k of['from','to','goods','name']){const v=$('q-'+k).value.trim();$('t-'+k).textContent=v||say(X.text['tag.'+k]);$('t-'+k).style.opacity=v?1:.45}}
if($('form')){const F=$('form'),B=$('send'),bad=(k,i)=>{$('err').textContent=say(X.text['quote.'+k]);if(i){$(i).ariaInvalid='true';$(i).focus()}};
F.addEventListener('input',()=>{tag();$('err').textContent='';F.querySelectorAll('[aria-invalid]').forEach(e=>e.removeAttribute('aria-invalid'))});
F.onsubmit=async e=>{e.preventDefault();if(B.disabled)return;
if(!$('q-goods').value.trim())return bad('errGoods','q-goods');if(!$('q-name').value.trim())return bad('errName','q-name');if(!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test($('q-mail').value.trim()))return bad('errEmail','q-mail');
const d=new FormData(F);d.set('Lang',L);B.disabled=true;B.textContent=say(X.text['quote.sending']);let r;try{r=await fetch(F.action,{method:'POST',body:d})}catch{}
B.disabled=false;B.textContent=say(X.text['quote.send']);if(!r?.ok)return bad(r?.status===429?'errLimit':'errSend');
F.hidden=true;$('done').hidden=false;$('done').focus()};
$('again').onclick=()=>{F.reset();F.hidden=false;$('done').hidden=true;tag();$('q-goods').focus()}}

/* closing wordmark: draws every time the page end is reached */
const W=$('word');if(W){const ioW=new IntersectionObserver(e=>{const v=e[0];if(v.intersectionRatio>=.45)W.classList.add('go');else if(!v.isIntersecting)W.classList.remove('go')},{threshold:[0,.45]});ioW.observe(W);
W.onpointermove=e=>{const b=W.getBoundingClientRect();$('spot').setAttribute('cx',(e.clientX-b.x)/b.width*1240);$('spot').setAttribute('cy',(e.clientY-b.y)/b.height*177)}}

/* header */
const H=$('hd'),lk=[...$('nav').querySelectorAll('a')],pill=$('pill');let act=null;
const mark=a=>{lk.forEach(x=>x.classList.toggle('hi',x===a));pill.style.opacity=a?1:0;if(a){pill.style.width=a.offsetWidth+'px';pill.style.transform=`translateX(${a.offsetLeft}px)`}};
const spy=()=>{H.classList.toggle('on',scrollY>40);let a=null;for(const l of lk){if($(l.hash.slice(1)).getBoundingClientRect().top<innerHeight*.4)a=l}if($('quote')?.getBoundingClientRect().top<innerHeight*.4)a=null;if(a!==act){act=a;mark(a)}};
lk.forEach(a=>{a.onpointerenter=()=>mark(a);a.onfocus=()=>mark(a);a.onblur=()=>mark(act)});$('nav').onpointerleave=()=>mark(act);
addEventListener('scroll',spy,{passive:true});addEventListener('resize',()=>mark(act));document.fonts?.ready.then(()=>mark(act));

/* sections appear once, as they scroll in */
if(!calm&&'IntersectionObserver'in window){
const ioR=new IntersectionObserver(es=>es.forEach(e=>{if(!e.isIntersecting)return;const x=e.target;ioR.unobserve(x);x.classList.add('in');if(x===$('globe'))x.replay();if(x.classList.contains('ph'))count();x.addEventListener('animationend',v=>{if(v.target===x&&!x.classList.contains('sv'))x.classList.remove('rv','in')})}),{threshold:.12,rootMargin:'0px 0px -7% 0px'});
const rv=(q,k,t)=>document.querySelectorAll(q).forEach(x=>{const b=[...x.parentElement.children].filter(y=>y.matches(q));x.style.setProperty('--i',b.indexOf(x));x.style.setProperty('--k',k);if(t)x.style.setProperty('--t',t);x.classList.add('rv');ioR.observe(x)});
rv('.band h2','title','1s');rv('.band .lead','up');rv('.sv','wipe','1.1s');rv('.rail','far','1.6s');rv('#globe','grow','1.3s');rv('.chips,.note','up');rv('.flow img','wipe','1.1s');rv('.crane li','side');rv('.hook','up');rv('.ph','wipe','1.1s');rv('.bol','side','1s');rv('.bol dl div','up');rv('.vals>div','up');rv('form>*','up');rv('.tag','swing','1.1s');rv('.ft>div','up');
const sail=document.querySelector('.sail');if(sail){sail.classList.add('off');const ioS=new IntersectionObserver(e=>{if(e[0].isIntersecting){sail.classList.remove('off');ioS.disconnect()}},{threshold:.3});ioS.observe($('port'))}
function count(){const y=document.querySelector('.yr'),end=+y.dataset.en;if(!end)return;const t0=performance.now(),f=t=>{const p=Math.min(1,(t-t0)/1400);y.textContent=p<1?Math.round(end-24*(1-p)**3):say([y.dataset.ar,y.dataset.en]);if(p<1)requestAnimationFrame(f)};requestAnimationFrame(f)}}

/* language and theme */
const lang=l=>{L=l;R.lang=l;R.dir=l==='ar'?'rtl':'ltr';document.querySelectorAll('[data-ar]').forEach(e=>e.textContent=l==='ar'?e.dataset.ar:e.dataset.en);document.querySelectorAll('[data-aa]').forEach(e=>e.ariaLabel=l==='ar'?e.dataset.aa:e.dataset.al);const b=$('lang');b.textContent=l==='ar'?'EN':'عربي';b.ariaLabel=l==='ar'?'English':'العربية';if($('err'))$('err').textContent='';ports();tag();step();spy();mark(act)};
$('lang').onclick=()=>{const l=L==='ar'?'en':'ar';lang(l);if(!PV){document.cookie=`aivex-lang=${l};path=/;max-age=31536000;samesite=lax`;history.replaceState(null,'','/'+l+location.hash)}};
$('theme').onclick=e=>{const n=R.dataset.mode==='dark'?'light':'dark',set=()=>{R.dataset.mode=n;save('aivex-mode',n)};if(!document.startViewTransition||calm)return set();const b=$('theme').getBoundingClientRect(),X=b.x+b.width/2,Y=b.y+b.height/2;document.startViewTransition(set).ready.then(()=>R.animate({clipPath:[`circle(0 at ${X}px ${Y}px)`,`circle(${Math.hypot(Math.max(X,innerWidth-X),innerHeight)}px at ${X}px ${Y}px)`]},{duration:650,easing:'ease-in-out',pseudoElement:'::view-transition-new(root)'})).catch(()=>{})};
if($('burger'))$('burger').onclick=()=>$('burger').ariaExpanded=String($('nav').classList.toggle('open'));$('nav').onclick=()=>{$('nav').classList.remove('open');if($('burger'))$('burger').ariaExpanded='false'};
ports();tag();step();spy();
if(PV)window.aivexPreview={lang,mode:m=>R.dataset.mode=m};
}