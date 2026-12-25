/* PORTSIM Spieltest: Simulation ohne Grafik.
   Alles, was durch den Hafen geht, ist eine Sendung mit Herkunft, Ziel, Weiterreise und Frist.
   Zwei Grundformen: Stück (Container) und Menge (Kies, Sand). Zeit in Minuten, Längen in Metern. */
(function(g){
'use strict';
const BREIT=24,TIEF=14,ZELLE=10,TOR=7*24+23,GLEIS=13;
const PREIS={strasse:900,zelle:1400,geraet:18000,kran:55000,zugmaschine:16000,deko:300};
const TAG={kran:550,geraet:220,zugmaschine:220,zelle:12};
const LADUNG_T=25,TEMPO=16,ERLOES={container:260,tonne:8};
const WEITER={lkw:'Lkw',bahn:'Bahn',schiff:'Schiff'};
const idx=(c,r)=>r*BREIT+c,sp=i=>i%BREIT,ze=i=>Math.floor(i/BREIT);
const uhr=t=>{const m=((Math.floor(t)%1440)+1440)%1440;return String(Math.floor(m/60)).padStart(2,'0')+':'+String(m%60).padStart(2,'0');};
const VERTRAEGE=[
 {name:'Kieswerk Nahe',art:'schuett',sorte:'Kies',tonnen:500,alle:20,liegezeit:9,bahn:0,ab:null},
 {name:'Rheinlinie',art:'container',imp:18,exp:12,alle:18,liegezeit:9,bahn:.3,ab:null},
 {name:'Sandkontor Main',art:'schuett',sorte:'Sand',tonnen:600,alle:22,liegezeit:10,bahn:.5,ab:{n:25,p:.7}},
 {name:'Oberrhein-Express',art:'container',imp:34,exp:26,alle:16,liegezeit:10,bahn:.45,ab:{n:70,p:.75}},
];
const KUNDEN=['Betonwerk Süd','Tiefbau Krämer','Baustoffhof Lahn','Straßenbau Ried','Fertigteile Weber'];
const ORTE=['Mannheim','Basel','Duisburg','Straßburg','Rotterdam','Antwerpen'],LAND=['Darmstadt','Aschaffenburg','Gießen','Fulda','Heilbronn','Würzburg'];

/* Wann wird die Ware frühestens geholt? Zug und Schiff laden ab ihrer Ankunft */
const griff=s=>s.abgang-(s.weiter=='bahn'?240:s.weiter=='schiff'?180:0);
class Hafen{
 constructor(saat=7,leer=false){
  this.saat=saat;this.zeit=360;this.geld=150000;this.version=1;this.ladeVersion=1;this.nr=1;
  this.feld=Array(BREIT*TIEF).fill(null);for(let c=0;c<BREIT;c++)this.feld[idx(c,GLEIS)]={typ:'gleis'};
  this.kraene=[];this.zonen=[];this.fahrzeuge=[];this.schiffe=[];this.offen=[];this.vorTor=[];this.termine=[];this.sendungen=new Map();
  this.bahn={art:'bahn',name:'Bahnverladung',warte:[],geraete:[{}],zug:null};
  this.vertraege=VERTRAEGE.map((v,i)=>({...v,id:i,aktiv:false,nr:0}));this.geliefert=[];this.zahl={fertig:0,puenktlich:0};
  this.bilanz={container:{an:0,ab:0},tonnen:{an:0,ab:0}};this.konto=[];this.stau=new Map();this.meldungen=[];this.umstapler=0;
  this.setzeStrasse(TOR,true);
  if(!leer){for(let c=2;c<=20;c++)this.setzeStrasse(idx(c,1),true);for(let c=12;c<=23;c++)this.setzeStrasse(idx(c,7),true);for(let r=1;r<=12;r++)this.setzeStrasse(idx(12,r),true);
   this.baueKran(5,true);this.baueZone('schuett',3,2,6,4,true);this.baueZone('container',14,2,17,3,true);}
  this.kaufeZugmaschine(true);this.kaufeZugmaschine(true);
  this.planeZug();
  if(!leer)this.nimmVertrag(0,60);
 }
 zuf(){this.saat=(this.saat*1664525+1013904223)%4294967296;return this.saat/4294967296;}
 zw(a,b){return a+this.zuf()*(b-a);} wahl(a){return a[Math.floor(this.zuf()*a.length)];}
 melde(text,ort,schlimm){this.meldungen.unshift({zeit:this.zeit,text,ort,schlimm});this.meldungen.length=Math.min(this.meldungen.length,40);}
 buche(was,betrag){this.geld+=betrag;const t=Math.floor(this.zeit/1440);let k=this.konto[0];if(!k||k.tag!=t){k={tag:t,ein:{},aus:{}};this.konto.unshift(k);this.konto.length=Math.min(this.konto.length,8);}
  const s=betrag>=0?k.ein:k.aus;s[was]=(s[was]||0)+Math.abs(betrag);}
 termin(zeit,tu){let i=this.termine.length;while(i>0&&this.termine[i-1].zeit>zeit)i--;this.termine.splice(i,0,{zeit,tu});}

 /* ---------- Bauen ---------- */
 kann(preis){return this.geld>=preis;}
 setzeStrasse(i,frei){if(this.feld[i])return false;if(!frei){if(!this.kann(PREIS.strasse))return false;this.buche('Bau',-PREIS.strasse);}this.feld[i]={typ:'strasse',verkehr:0};this.version++;return true;}
 baueKran(c,frei){const i=idx(c,0);if(this.feld[i])return null;if(!frei){if(!this.kann(PREIS.kran))return null;this.buche('Bau',-PREIS.kran);}
  const k={art:'kran',id:this.nr++,name:'Kran '+(1+Math.max(0,...this.kraene.map(k=>+k.name.split(' ')[1]))),c,platz:c<12?0:1,zellen:[i],warte:[],geraete:[{}],grund:''};this.kraene.push(k);this.feld[i]={typ:'kran',o:k};this.version++;return k;}
 zonePasst(c0,r0,c1,r1){for(let r=r0;r<=r1;r++)for(let c=c0;c<=c1;c++)if(r<1||r>=GLEIS||c<0||c>=BREIT||this.feld[idx(c,r)])return false;return (c1-c0+1)*(r1-r0+1)>=2;}
 zonePreis(c0,r0,c1,r1){return (c1-c0+1)*(r1-r0+1)*PREIS.zelle+PREIS.geraet;}
 baueZone(art,c0,r0,c1,r1,frei){if(!this.zonePasst(c0,r0,c1,r1))return null;const p=this.zonePreis(c0,r0,c1,r1);if(!frei){if(!this.kann(p))return null;this.buche('Bau',-p);}
  const z={art,id:this.nr++,c0,r0,c1,r1,zellen:[],warte:[],geraete:[{}],geplant:0,umstapler:0};
  const n=1+Math.max(0,...this.zonen.filter(x=>x.art==art).map(x=>+x.name.split(' ').pop()));z.name=(art=='container'?'Containerlager ':'Halde ')+n;
  const w=(c1-c0+1)*ZELLE,t=(r1-r0+1)*ZELLE;
  if(art=='container'){z.quer=t>w;const L=Math.max(w,t),B=Math.min(w,t);z.na=Math.floor((L-1)/12.8);z.nb=Math.floor((B-1)/2.75);z.stapel=Array.from({length:z.na*z.nb},()=>[]);z.hoehe=3;z.fuer='alle';z.regel='flach';}
  else{const da=this.zonen.filter(x=>x.art=='schuett').map(x=>x.sorte);z.sorte=da.includes('Kies')&&!da.includes('Sand')?'Sand':'Kies';z.partien=new Map();z.kap=(c1-c0+1)*(r1-r0+1)*250;}
  for(let r=r0;r<=r1;r++)for(let c=c0;c<=c1;c++){const i=idx(c,r);z.zellen.push(i);this.feld[i]={typ:'zone',o:z};}
  this.zonen.push(z);this.version++;return z;}
 kaufeZugmaschine(frei){if(!frei){if(!this.kann(PREIS.zugmaschine))return false;this.buche('Bau',-PREIS.zugmaschine);}
  this.fahrzeuge.push({id:this.nr++,typ:'intern',name:'Zugmaschine '+(1+this.fahrzeuge.filter(f=>f.typ=='intern').length),zelle:TOR,pfad:[TOR],s:0,zustand:'frei',plan:[],ladung:null,grund:''});return true;}
 kaufeGeraet(st){if(st.geraete.length>=4||!this.kann(PREIS.geraet))return false;this.buche('Bau',-PREIS.geraet);st.geraete.push({});return true;}
 inhalt(z){return z.art=='container'?z.stapel.reduce((a,s)=>a+s.length,0):[...z.partien.values()].reduce((a,b)=>a+b,0);}
 kapazitaet(z){return z.art=='container'?z.stapel.length*z.hoehe:z.kap;}
 abriss(i){const f=this.feld[i];if(!f)return 'Hier steht nichts.';if(f.typ=='gleis')return 'Das Gleis gehört der Bahn.';if(i==TOR)return 'Die Einfahrt bleibt.';
  if(f.typ=='strasse'){if(this.fahrzeuge.some(v=>this.zelleVon(v)==i))return 'Hier steht gerade ein Fahrzeug.';this.feld[i]=null;this.buche('Bau',PREIS.strasse*.3);}
  else if(f.typ=='kran'){const k=f.o;if(k.warte.length||k.geraete.some(x=>x.job)||this.jobsVon(k))return 'Der Kran arbeitet noch.';this.kraene=this.kraene.filter(x=>x!=k);this.feld[i]=null;this.buche('Bau',PREIS.kran*.5);}
  else{const z=f.o;if(this.inhalt(z)||z.geplant||z.warte.length||z.geraete.some(x=>x.job))return z.name+' ist noch belegt.';this.zonen=this.zonen.filter(x=>x!=z);z.zellen.forEach(k=>this.feld[k]=null);this.buche('Bau',(z.zellen.length*PREIS.zelle+z.geraete.length*PREIS.geraet)*.4);}
  this.version++;return '';}

 /* ---------- Wege ---------- */
 nachbarn(i){const c=sp(i),r=ze(i),n=[];if(c>0)n.push(i-1);if(c<BREIT-1)n.push(i+1);if(r>0)n.push(i-BREIT);if(r<TIEF-1)n.push(i+BREIT);return n;}
 flut(von){const d=new Int16Array(BREIT*TIEF).fill(-1),her=new Int16Array(BREIT*TIEF).fill(-1),q=[von];d[von]=0;for(let k=0;k<q.length;k++)for(const n of this.nachbarn(q[k]))if(d[n]<0&&this.feld[n]?.typ=='strasse'){d[n]=d[q[k]]+1;her[n]=q[k];q.push(n);}return{d,her};}
 zugaenge(st){if(st.zv==this.version)return st.zu;const s=new Set(),Z=st==this.bahn?Array.from({length:BREIT},(_,c)=>idx(c,GLEIS)):st.zellen;for(const z of Z)for(const n of this.nachbarn(z))if(this.feld[n]?.typ=='strasse')s.add(n);
  if(this.torV!=this.version){this.torF=this.flut(TOR).d;this.torV=this.version;}st.zu=[...s].filter(i=>this.torF[i]>=0);st.zv=this.version;return st.zu;}
 weg(von,ziele){const f=this.flut(von);let b=-1,bw=1e9;for(const z of ziele){if(f.d[z]<0)continue;const w=f.d[z]+5*this.fahrzeuge.filter(v=>v.zustand=='wartet'&&v.pfad.at(-1)==z).length;if(w<bw){bw=w;b=z;}}
  if(b<0)return null;const p=[b];while(p[0]!=von)p.unshift(f.her[p[0]]);return p;}
 zelleVon(v){return v.pfad[Math.max(0,Math.min(v.pfad.length-1,Math.round((v.sicht??v.s)/ZELLE)))];}
 fahre(v,st){v.ziel=st;v.zustand='fahrt';v.grund='';const von=this.zelleVon(v),p=this.weg(von,st=='tor'?[TOR]:this.zugaenge(st));v.version=this.version;
  if(!p){v.pfad=[von];v.s=0;v.zustand='verirrt';v.grund='Keine Straße zum Ziel';return;}v.pfad=p;v.s=0;v.sicht=0;}
 weiter(v){v.platz=0;const p=v.plan[0];if(p)return this.fahre(v,p.st);if(v.typ=='lkw')return this.fahre(v,'tor');v.pfad=[this.zelleVon(v)];v.s=0;v.sicht=0;v.zustand='frei';v.grund='';}
 angekommen(v){if(v.ziel=='tor'){this.lkwRaus(v);return;}const p=v.plan[0];v.zustand='wartet';v.seit=this.zeit;p.st.warte.push({v,...p});}

 /* ---------- Lager: gleiche Schnittstelle, eigene Zugriffsregel ---------- */
 stapelWahl(z,s,ohne=-1){let b=-1,bw=1e12;z.stapel.forEach((st,i)=>{if(i==ohne||st.length>=z.hoehe||z.geraete.some(g=>g.job&&g.sperre===i))return;let w;
   if(z.regel=='flach')w=st.length;else if(z.regel=='voll')w=st.length?10-st.length:20;
   else if(!st.length)w=5e5;else{const m=Math.min(...st.map(griff));w=griff(s)<=m?(m-griff(s))/100:1e6+st.filter(x=>griff(x)<griff(s)).length*1e5;}
   if(w<bw){bw=w;b=i;}});return b;}
 findeZone(s,menge){let b=null,bw=1e9;for(const z of this.zonen){if(z.art!=s.art||!this.zugaenge(z).length)continue;
   if(s.art=='container'){if(z.fuer!='alle'&&z.fuer!=s.weiter)continue;if(this.kapazitaet(z)-this.inhalt(z)-z.geplant<1)continue;}
   else if(z.sorte!=s.sorte||z.kap-this.inhalt(z)-z.geplant<menge)continue;
   const w=(z.fuer=='alle'?1000:0)+(this.inhalt(z)+z.geplant)/this.kapazitaet(z)*100;if(w<bw){bw=w;b=z;}}return b;}
 dauer(st,q){if(st.art=='kran')return q.s.art=='container'?3:4;if(st.art=='bahn')return 2.5;return q.s.art=='container'?2.2:(q.art=='ab'?1:2.5);}
 /* Ein Arbeitsschritt ist fertig. true = Auftrag erledigt */
 schrittFertig(st,g){const q=g.job,{v,s,menge}=q;
  if(q.art=='ab'){v.ladung=null;
   if(st.art=='container'){let i=this.stapelWahl(st,s);if(i<0){i=0;st.stapel.forEach((x,k)=>{if(x.length<st.stapel[i].length)i=k;});}st.stapel[i].push(s);g.stapel=i;st.geplant--;this.ort(s,'zone',st);}
   else if(st.art=='schuett'){st.partien.set(s,(st.partien.get(s)||0)+menge);st.geplant-=menge;this.ort(s,'zone',st);}
   else if(st.art=='bahn'){st.zug.ladung.push({s,menge});this.ort(s,'zug',st.zug);}
   else{q.schiff.anBord.push({s,menge});this.ort(s,'schiff',q.schiff);}
   this.ladeVersion++;return true;}
  if(st.art=='container'){const i=st.stapel.findIndex(x=>x.includes(s)),S=st.stapel[i];g.stapel=i;
   if(S.at(-1)!=s){const o=S.pop(),k=this.stapelWahl(st,o,i);st.umstapler++;this.umstapler++;o.umgestapelt=(o.umgestapelt||0)+1;this.ladeVersion++;
    if(k<0){S.splice(S.indexOf(s),0,o);g.rest+=4;}else{st.stapel[k].push(o);g.rest+=2.2;}g.umstapeln=true;return false;}
   S.pop();}
  else if(st.art=='schuett'){const r=st.partien.get(s)-menge;r>0?st.partien.set(s,r):st.partien.delete(s);s.gebuchtT-=menge;}
  else{const l=q.schiff.anBord.find(x=>x.s==s);l.menge-=menge;if(l.menge<=0)q.schiff.anBord.splice(q.schiff.anBord.indexOf(l),1);}
  v.ladung={s,menge};if(s.art=='container')this.ort(s,'fahrzeug',v);this.ladeVersion++;return true;}
 ort(s,art,o){s.ort=art;s.wo=o;if(s.art=='container'){const t={zone:'eingelagert in '+o.name,zug:'auf den Zug verladen',schiff:'an Bord der '+o.name,fahrzeug:'auf '+(o.typ=='lkw'?'Lkw':o.name)}[art];s.verlauf.push([this.zeit,t]);}}
 station(st,dt){for(const g of st.geraete){if(g.job){g.rest-=dt;if(g.rest<=0&&this.schrittFertig(st,g)){const v=g.job.v;g.job=null;g.umstapeln=false;v.plan.shift();this.weiter(v);}continue;}
   if(st.art=='bahn'&&(!st.zug||!st.zug.da))continue;let n=0;g.sperre=undefined;
   if(st.art=='container'){n=st.warte.findIndex(q=>q.art=='ab'||!st.geraete.some(x=>x!=g&&x.job&&x.sperre===st.stapel.findIndex(y=>y.includes(q.s))));if(n<0)continue;}
   const q=st.warte.splice(n,1)[0];if(q){if(st.art=='container'&&q.art=='auf')g.sperre=st.stapel.findIndex(y=>y.includes(q.s));g.job=q;q.v.zustand='dran';g.dauer=g.rest=this.dauer(st,q);}}
  if(st.warte.length)this.zaehle(st.name+': Fahrzeuge warten',st,st.warte.length*dt,'Fahrzeuge warten hier auf '+(st.art=='kran'?'den Kran':'ein Gerät'));}
 zaehle(k,o,m,text){const e=this.stau.get(k)||{wert:0,o,text};e.wert+=m;e.o=o;e.text=text;this.stau.set(k,e);}

 /* ---------- Sendungen und Verträge ---------- */
 neueSendung(o){const s={id:this.nr++,verlauf:[],geliefertT:0,gebuchtT:0,ort:'unterwegs',...o};if(s.art=='container'){s.name='VDLU '+Math.floor(this.zw(1e6,9999999));s.menge=1;s.farbe=Math.floor(this.zuf()*1e6);}this.sendungen.set(s.id,s);return s;}
 zugNach(t){const tage=Math.floor(t/1440);for(let d=tage;;d++)for(const h of[10,22]){const z=d*1440+h*60;if(z>=t)return z;}}
 nimmVertrag(i,vorlauf){const v=this.vertraege[i];if(v.aktiv||!this.angebot(v))return false;v.aktiv=true;this.planeSchiff(v,this.zeit+(vorlauf??(v.art=='container'?14*60:6*60)));this.melde('Vertrag mit '+v.name+' läuft');return true;}
 kuendige(i){this.vertraege[i].aktiv=false;}
 angebot(v){return !v.ab||this.zahl.fertig>=v.ab.n&&this.quote()>=v.ab.p;}
 quote(){const l=this.geliefert;return l.length?l.filter(x=>x).length/l.length:1;}
 planeSchiff(v,an){v.nr++;const S={id:this.nr++,vertrag:v,art:v.art,name:v.name+' '+v.nr,ankunft:an,frist:an+v.liegezeit*60,zustand:'kommt',anBord:[],loeschen:[],exp:[],platz:-1,strafe:0};
  if(v.art=='container'){
   for(let i=0;i<v.imp;i++){const bahn=this.zuf()<v.bahn,ab=bahn?this.zugNach(an+12*60):an+this.zw(9,44)*60;const s=this.neueSendung({art:'container',von:this.wahl(ORTE),nach:this.wahl(LAND),weiter:bahn?'bahn':'lkw',abgang:ab,frist:ab+(bahn?100:180)});S.anBord.push({s,menge:1});S.loeschen.push({s,menge:1});if(!bahn)this.termin(ab,()=>this.hole(s,1));}
   for(let i=0;i<v.exp;i++){const s=this.neueSendung({art:'container',von:this.wahl(LAND),nach:this.wahl(ORTE),weiter:'schiff',abgang:an+240,frist:S.frist+60,schiff:S});S.exp.push(s);this.termin(Math.max(this.zeit+20,an-this.zw(1.5,14)*60),()=>this.bringe(s));}
  }else{const n=v.tonnen>=600?3:2;let rest=v.tonnen;for(let i=0;i<n;i++){const t=i==n-1?rest:Math.round(v.tonnen/n/LADUNG_T)*LADUNG_T;rest-=t;const bahn=i/n<v.bahn-.01&&i<n-1,anf=an+this.zw(6,10)*60,ende=an+this.zw(22,32)*60,zugab=this.zugNach(an+13*60);
    const s=this.neueSendung({art:'schuett',sorte:v.sorte,menge:t,name:v.sorte+' für '+this.wahl(KUNDEN),von:v.name,weiter:bahn?'bahn':'lkw',abgang:bahn?zugab:ende,frist:bahn?zugab+100:ende+240});s.nach=s.name.split(' für ')[1];
    S.anBord.push({s,menge:t});for(let k=0;k<t;k+=LADUNG_T)S.loeschen.push({s,menge:LADUNG_T});
    if(!bahn){const k=t/LADUNG_T;for(let j=0;j<k;j++)this.termin(anf+(ende-anf)*j/k,()=>this.hole(s,LADUNG_T));}}}
  this.schiffe.push(S);}
 /* Lkw holt ab. Kommt erst aufs Gelände, wenn die Ware greifbar ist */
 hole(s,menge){this.vorTor.push({s,menge,art:'holen',seit:this.zeit,grund:''});}
 bringe(s){this.vorTor.push({s,menge:1,art:'bringen',seit:this.zeit,grund:''});}
 lkwRein(e){const{s,menge}=e;let plan;
  if(e.art=='holen'){let z=null;if(s.art=='container'){if(s.ort=='zone')z=s.wo;}else z=this.zonen.find(z=>z.art=='schuett'&&(z.partien.get(s)||0)-this.gebucht(z,s)>=menge);
   if(!z){e.grund=s.ort=='unterwegs'||s.ort=='schiff'?'Ware ist noch auf dem Schiff':'Ware ist noch nicht im Lager';return false;}if(!this.zugaenge(z).length){e.grund=z.name+' hat keine Straße';return false;}
   if(s.art=='schuett')s.gebuchtT+=menge;s.gebucht=true;plan=[{st:z,art:'auf',s,menge}];}
  else{if(s.schiff&&this.schiffe.some(x=>x!=s.schiff&&x.vertrag==s.schiff.vertrag&&x.ankunft<s.schiff.ankunft&&x.zustand!='ausfahrt'&&this.zeit>x.ankunft)){e.grund='Das vorige Schiff ist noch nicht weg';return false;}
   const z=this.findeZone(s,1);if(!z){e.grund='Kein Lagerplatz für Container zum Schiff';this.zaehle('Kein Lagerplatz: Container (Schiff)','tor',10,'Lkw warten vor dem Tor, weil kein Lager frei ist');return false;}z.geplant++;plan=[{st:z,art:'ab',s,menge}];}
  const v={id:this.nr++,typ:'lkw',name:'Lkw',zelle:TOR,pfad:[TOR],s:0,sicht:0,plan,ladung:e.art=='bringen'?{s,menge}:null,rein:this.zeit,grund:'',auflieger:s.art};this.fahrzeuge.push(v);
  if(v.ladung){this.zaehler(s,menge,'an');s.verlauf.push([this.zeit,'mit Lkw angekommen aus '+s.von]);this.ort(s,'fahrzeug',v);}this.weiter(v);return true;}
 gebucht(z,s){let t=0;for(const v of this.fahrzeuge)for(const p of v.plan)if(p.st==z&&p.s==s&&p.art=='auf')t+=p.menge;for(const j of this.offen)for(const p of j.plan)if(p.st==z&&p.s==s&&p.art=='auf')t+=p.menge;return t;}
 lkwRaus(v){this.fahrzeuge.splice(this.fahrzeuge.indexOf(v),1);const d=this.zeit-v.rein;this.lkwZeit=this.lkwZeit?this.lkwZeit*.9+d*.1:d;if(v.ladung)this.weg_(v.ladung.s,v.ladung.menge,'mit Lkw nach '+v.ladung.s.nach);}
 zaehler(s,menge,wie){this.bilanz[s.art=='container'?'container':'tonnen'][wie]+=menge;}
 weg_(s,menge,text){this.zaehler(s,menge,'ab');s.geliefertT+=menge;const p=this.zeit<=s.frist,e=(s.art=='container'?ERLOES.container:ERLOES.tonne*menge)*(p?1:.4);this.buche(s.art=='container'?'Container':'Schüttgut',e);
  if(s.geliefertT>=s.menge){this.zahl.fertig++;if(p)this.zahl.puenktlich++;this.geliefert.push(p);if(this.geliefert.length>60)this.geliefert.shift();s.ort='weg';s.verlauf.push([this.zeit,text]);if(!p&&s.art=='schuett')this.melde(s.name+' zu spät geliefert',null,true);this.sendungen.delete(s.id);}}

 /* ---------- Kran, Bahn, Schiffe planen Umfuhren ---------- */
 /* Wie viele Container liegen über diesem? */
 tiefe(s){if(s.ort!='zone'||s.art!='container')return 0;const S=s.wo.stapel.find(x=>x.includes(s));return S.length-1-S.indexOf(s);}
 jobsVon(st){let n=0;for(const j of this.offen)if(j.st==st)n++;for(const v of this.fahrzeuge)if(v.job?.st==st&&v.plan.length)n++;return n;}
 job(st,plan){this.offen.push({st,plan});}
 planeKran(k){k.grund='';const S=this.schiffe.find(s=>s.zustand=='liegt'&&s.platz==k.platz);k.schiff=S;if(!S)return;
  if(!this.zugaenge(k).length){k.grund='Keine Straße am Kran';this.zaehle(k.name+': keine Straße',k,1,'Der Kran hat keinen Anschluss an die Straße');return;}
  let n=this.jobsVon(k);
  while(n<4&&S.loeschen.length){const l=S.loeschen[0],z=this.findeZone(l.s,l.menge);if(!z){const w=l.s.art=='container'?'Container ('+WEITER[l.s.weiter]+')':l.s.sorte;k.grund='Kein Lagerplatz für '+w;this.zaehle('Kein Lagerplatz: '+w,k,this.dt*2,'Das Schiff kann nicht weiter entladen werden');
     const j=S.loeschen.findIndex(x=>this.findeZone(x.s,x.menge));if(j<0)break;S.loeschen.unshift(S.loeschen.splice(j,1)[0]);continue;}
   S.loeschen.shift();z.geplant+=l.menge;this.job(k,[{st:k,art:'auf',s:l.s,menge:l.menge,schiff:S},{st:z,art:'ab',s:l.s,menge:l.menge}]);n++;}
  const klemmt=S.loeschen.length&&k.grund;
  if(klemmt||!S.loeschen.length&&this.zeit<S.frist)for(const s of S.exp.filter(s=>s.ort=='zone'&&!s.gebucht).sort((a,b)=>this.tiefe(a)-this.tiefe(b))){if(n>=4)break;s.gebucht=true;this.job(k,[{st:s.wo,art:'auf',s,menge:1},{st:k,art:'ab',s,menge:1,schiff:S}]);n++;}
  if(n&&!k.warte.length&&!k.geraete[0].job){k.grund='Wartet auf Zugmaschine';this.zaehle(k.name+' wartet auf Zugmaschinen',k,this.dt,'Der Kran könnte arbeiten, aber es ist kein Fahrzeug da');}}
 planeZug(){const ab=this.zugNach(this.zeit+241);this.bahn.zug={an:ab-240,ab,da:false,ladung:[],plaetze:14,nr:(this.bahn.zug?.nr||0)+1};}
 zugVoll(){const z=this.bahn.zug;let n=0;const w=l=>l.s.art=='container'?1:.4;z.ladung.forEach(l=>n+=w(l));for(const v of this.fahrzeuge)for(const p of v.plan)if(p.st==this.bahn)n+=w(p);for(const j of this.offen)for(const p of j.plan)if(p.st==this.bahn)n+=w(p);return n;}
 planeBahn(){const b=this.bahn,z=b.zug;b.grund='';if(!z.da&&this.zeit>=z.an){z.da=true;}if(!z.da)return;
  const jobs=this.jobsVon(b);
  if(this.zeit>=z.ab-20){if(!jobs&&!b.geraete.some(g=>g.job)||this.zeit>z.ab+75&&!b.geraete.some(g=>g.job)){if(this.zeit>=z.ab){z.ladung.forEach(l=>this.weg_(l.s,l.menge,'mit der Bahn nach '+l.s.nach));b.abfahrt={ladung:z.ladung,zeit:this.zeit};this.planeZug();this.ladeVersion++;}}return;}
  const K=[...this.sendungen.values()].filter(s=>s.weiter=='bahn').sort((a,c)=>a.abgang-c.abgang||this.tiefe(a)-this.tiefe(c));if(!K.some(s=>s.ort=='zone'))return;
  if(!this.zugaenge(b).length){b.grund='Keine Straße zur Bahn';this.zaehle('Bahn: keine Straße',b,1,'Die Bahnverladung hat keinen Straßenanschluss');return;}
  let n=jobs;for(const s of K){if(n>=4||this.zugVoll()>=z.plaetze)break;if(s.art=='container'){if(s.ort!='zone'||s.gebucht)continue;s.gebucht=true;this.job(b,[{st:s.wo,art:'auf',s,menge:1},{st:b,art:'ab',s,menge:1}]);n++;}
   else for(const y of this.zonen)if(y.art=='schuett')while(n<4&&this.zugVoll()<z.plaetze&&(y.partien.get(s)||0)-this.gebucht(y,s)>=LADUNG_T){s.gebuchtT+=LADUNG_T;this.job(b,[{st:y,art:'auf',s,menge:LADUNG_T},{st:b,art:'ab',s,menge:LADUNG_T}]);n++;}}}
 schiffSchritt(S){const T=this.zeit;
  if(S.zustand=='kommt'&&T>=S.ankunft){S.zustand='wartet';S.anBord.forEach(l=>{this.zaehler(l.s,l.menge,'an');l.s.verlauf.push([T,'angekommen mit '+S.name]);});if(S.vertrag.aktiv)this.planeSchiff(S.vertrag,S.ankunft+S.vertrag.alle*60);}
  if(S.zustand=='wartet'){let p=-1;for(const k of[0,1])if(this.kraene.some(x=>x.platz==k&&this.zugaenge(x).length)&&!this.schiffe.some(s=>s.platz==k)){p=k;break;}
   if(p>=0){S.platz=p;S.zustand='einfahrt';S.seit=T;}else this.zaehle('Kein Liegeplatz mit Kran frei','kai',this.dt*2,'Schiffe warten auf dem Fluss');
   if(p<0&&T>S.ankunft+20*60){this.buche('Vertragsstrafen',-3000);this.melde(S.name+' hat 20 Stunden gewartet und fährt weiter',S,true);S.anBord.forEach(l=>{this.zaehler(l.s,l.menge,'ab');l.s.ort='weg';this.sendungen.delete(l.s.id);});for(let i=0;i<6;i++)this.geliefert.push(false);this.geliefert=this.geliefert.slice(-60);
    this.umbuchen(S,S.exp);this.schiffe.splice(this.schiffe.indexOf(S),1);return;}}
  if(S.zustand=='einfahrt'&&T>=S.seit+30){S.zustand='liegt';S.an=T;}
  if(S.zustand=='liegt'){
   if(T>S.frist){const h=Math.floor((T-S.frist)/60)+1;if(h>S.strafe){S.strafe=h;this.buche('Vertragsstrafen',-350);if(h==1)this.melde(S.name+' liegt länger als vereinbart',S,true);}}
   const unter=this.fahrzeuge.some(v=>v.plan.some(p=>p.schiff==S))||this.offen.some(j=>j.plan.some(p=>p.schiff==S))||this.kraene.some(k=>k.geraete[0].job?.schiff==S);
   const fehlt=S.exp.filter(s=>s.ort!='schiff');
   if(!unter&&S.loeschen.length&&T>S.frist+24*60){this.melde(S.name+' fährt mit Restladung weiter, weil Lagerplatz fehlt',S,true);for(const l of S.anBord.filter(l=>l.s.schiff!=S)){this.zaehler(l.s,l.menge,'ab');if(l.s.art=='container'){l.s.ort='weg';this.sendungen.delete(l.s.id);}this.geliefert.push(false);}S.anBord=S.anBord.filter(l=>l.s.schiff==S);S.loeschen=[];this.geliefert=this.geliefert.slice(-60);}
   if(!unter&&!S.loeschen.length&&(!fehlt.length||T>=S.frist)){S.zustand='ausfahrt';S.seit=T;
    S.anBord.forEach(l=>this.weg_(l.s,l.menge,'mit '+S.name+' nach '+l.s.nach));
    if(fehlt.length){this.melde(fehlt.length+' Container haben '+S.name+' verpasst',S,true);this.umbuchen(S,fehlt);}}}
  if(S.zustand=='ausfahrt'&&T>=S.seit+30)this.schiffe.splice(this.schiffe.indexOf(S),1);}

 umbuchen(S,liste){const N=this.schiffe.find(x=>x!=S&&x.vertrag==S.vertrag&&x.ankunft>S.ankunft);for(const s of liste){if(N){s.schiff=N;s.abgang=N.ankunft+240;N.exp.push(s);}else if(s.ort=='unterwegs'){s.ort='weg';this.sendungen.delete(s.id);}else{s.weiter='bahn';s.schiff=null;s.abgang=this.zugNach(this.zeit+60);}}}

 /* ---------- Ein Zeitschritt ---------- */
 schritt(dt){this.dt=dt;const alt=this.zeit;this.zeit+=dt;const T=this.zeit;
  while(this.termine.length&&this.termine[0].zeit<=T)this.termine.shift().tu();
  if(Math.floor(T/60)!=Math.floor(alt/60)){const k=(this.kraene.length*TAG.kran+[...this.zonen,this.bahn].reduce((a,z)=>a+z.geraete.length*TAG.geraet,0)+this.fahrzeuge.filter(v=>v.typ=='intern').length*TAG.zugmaschine+this.zonen.reduce((a,z)=>a+z.zellen.length*TAG.zelle,0))/24;this.buche('Betrieb',-k);}
  if(Math.floor(T/3)!=Math.floor(alt/3)){let rein=0;this.vorTor=this.vorTor.filter(e=>e.s.ort!='weg').filter(e=>rein>=2||!this.lkwRein(e)||(rein++,false));}
  for(const S of[...this.schiffe])this.schiffSchritt(S);
  for(const k of this.kraene)this.planeKran(k);this.planeBahn();
  for(const v of this.fahrzeuge)if(v.typ=='intern'&&v.zustand=='frei'&&this.offen.length){const j=this.offen.shift();v.job=j;v.plan=j.plan;this.weiter(v);}
  // Wartende stehen hintereinander auf der Straße
  const reihe=new Map(),belegt=new Map();
  for(const v of this.fahrzeuge){if(v.zustand=='wartet'||v.zustand=='dran'){const e=v.pfad.at(-1),n=reihe.get(e)||0;reihe.set(e,n+1);const z=Math.max(0,(v.pfad.length-1)*ZELLE-n*15);v.sicht=v.sicht<z?Math.min(z,v.sicht+TEMPO*dt):z;}
   if(v.zustand!='frei'){const i=Math.max(0,Math.min(v.pfad.length-1,Math.round((v.sicht??v.s)/ZELLE)));v.i=i;v.r=v.pfad[i+1]!==undefined?v.pfad[i+1]-v.pfad[i]:v.pfad[i]-(v.pfad[i-1]??v.pfad[i]);const k=v.pfad[i]*100+v.r;belegt.set(k,(belegt.get(k)||0)+1);}}
  for(const v of[...this.fahrzeuge]){
   if(v.zustand=='verirrt'){if(v.version!=this.version)this.weiter(v);else if(v.typ=='lkw')this.zaehle('Fahrzeuge finden keinen Weg',v,dt,'Eine Straße fehlt');continue;}
   if(v.zustand!='fahrt')continue;if(v.version!=this.version){this.fahre(v,v.ziel);if(v.zustand!='fahrt')continue;}
   const L=(v.pfad.length-1)*ZELLE,a=v.pfad[v.i],b=v.pfad[v.i+1];let f=1;if(b!==undefined){const r=v.pfad[v.i+2]!==undefined?v.pfad[v.i+2]-b:b-a,n=belegt.get(b*100+r)||0;f=[1,.6,.35,.2][Math.min(n,3)];}
   if(f<.5)this.zaehle('Stau auf der Straße',{zelle:a},dt,'Fahrzeuge behindern sich gegenseitig');
   const i0=Math.floor(v.s/ZELLE);v.s=Math.min(L,v.s+TEMPO*f*dt);v.sicht=v.s;if(Math.floor(v.s/ZELLE)!=i0){const c=this.feld[v.pfad[Math.floor(v.s/ZELLE)]];if(c)c.verkehr=(c.verkehr||0)+1;}
   if(v.s>=L)this.angekommen(v);}
  for(const st of[...this.kraene,...this.zonen,this.bahn])this.station(st,dt);
  const d=Math.exp(-dt/200);for(const[k,e]of this.stau){e.wert*=d;if(e.wert<1.5)this.stau.delete(k);}}
 lauf(min,dt=.25){for(let t=0;t<min;t+=dt)this.schritt(dt);}
 engpaesse(){return[...this.stau].map(([k,e])=>({name:k,...e})).filter(e=>e.wert>8).sort((a,b)=>b.wert-a.wert).slice(0,4);}
 /* Prüfung: Was hereinkam, muss draußen oder an genau einem Ort sein */
 imHafen(){const n={container:0,tonnen:0},p=(s,m)=>n[s.art=='container'?'container':'tonnen']+=m;for(const z of this.zonen){if(z.art=='container')z.stapel.forEach(s=>s.forEach(x=>p(x,1)));else for(const[s,m]of z.partien)p(s,m);}
  for(const v of this.fahrzeuge)if(v.ladung)p(v.ladung.s,v.ladung.menge);for(const S of this.schiffe)if(S.zustand!='kommt'&&S.zustand!='ausfahrt')S.anBord.forEach(l=>p(l.s,l.menge));this.bahn.zug.ladung.forEach(l=>p(l.s,l.menge));return n;}
}
g.PORTSIM={Hafen,BREIT,TIEF,ZELLE,TOR,GLEIS,PREIS,WEITER,LADUNG_T,idx,sp,ze,uhr};
})(typeof window!='undefined'?window:globalThis);
