/* PORTSIM Daddel-Demo: Simulation ohne Grafik. Wegwerf-Prototyp, keine Grundlage fürs Spiel.
   Alles ist eine Sendung mit Herkunft, Ziel, Weiterreise und Frist. Zeit in Minuten, Längen in Metern. */
(function(g){
'use strict';
const BREIT=48,TIEF=16,ZELLE=10,GLEIS=15,TOR=7*48+47,X0=-240;
const idx=(c,r)=>r*BREIT+c,sp=i=>i%BREIT,ze=i=>Math.floor(i/BREIT);
const uhr=t=>{const m=((Math.floor(t)%1440)+1440)%1440;return String(Math.floor(m/60)).padStart(2,'0')+':'+String(m%60).padStart(2,'0');};
/* Frachtarten: stapel = einzelne Einheiten mit Zugriffsregel, sonst Partien nach Menge */
const ART={
 container:{name:'Container',einheit:'Container',last:1,stapel:true,kai:'kran',erloes:265,wagen:1},
 schuett:{name:'Schüttgut',einheit:'t',last:25,kai:'kran',erloes:200,wagen:.4,sorten:['Kies','Sand','Schrott']},
 stueck:{name:'Stückgut',einheit:'Rollen',last:2,kai:'kran',erloes:235,wagen:.4},
 auto:{name:'Autos',einheit:'Autos',mal:6,last:1,stapel:true,kai:'rampe',erloes:320,wagen:1},
 fluessig:{name:'Flüssigkeit',einheit:'t',last:25,kai:'pumpe',erloes:225,wagen:.4,sorten:['Diesel','Rapsöl']},
 pax:{name:'Passagiere',einheit:'Gäste',last:40,kai:'terminal',erloes:420,wagen:9},
};
const LAGER={
 container:{name:'Containerlager',zelle:1400,geraet:18000,gname:'Stapler',stufe:1,info:'Nur der oberste Container im Stapel ist erreichbar.'},
 schuett:{name:'Halde',zelle:1000,geraet:16000,gname:'Radlader',stufe:1,proZelle:250,info:'Sorten dürfen sich nicht mischen.'},
 stueck:{name:'Lagerhalle',zelle:3000,geraet:12000,gname:'Gabelstapler',stufe:2,proZelle:8,info:'Für Papier und Stahl. Jede Rolle ist direkt erreichbar.'},
 auto:{name:'Autoplatz',zelle:900,geraet:9000,gname:'Fahrerteam',stufe:3,info:'Autos stehen in Reihen. Nur die vordersten kommen heraus.'},
 fluessig:{name:'Tanklager',zelle:4200,geraet:14000,gname:'Pumpstation',stufe:4,proZelle:300,info:'Ein Tank, ein Produkt. Beim Wechsel wird gereinigt.'},
 pax:{name:'Passagierterminal',zelle:5200,geraet:12000,gname:'Schalter',stufe:5,proZelle:40,info:'Muss direkt hinter der Kaikante stehen. Gäste gehen zu Fuß an Bord.'},
};
const KAI={kran:{name:'Kran',preis:55000,stufe:1,tag:500},rampe:{name:'RoRo-Rampe',preis:38000,stufe:3,tag:200},pumpe:{name:'Löscharm',preis:42000,stufe:4,tag:250}};
const HAUS={werkstatt:{name:'Werkstatt',preis:36000,stufe:2,tag:300,info:'Techniker reparieren Pannen in einer statt in vier Stunden.'},zoll:{name:'Zollstation',preis:32000,stufe:3,tag:250,info:'Zollprüfungen dauern zwei statt acht Stunden.'}};
const PREIS={strasse:900,zugmaschine:16000,deko:250};
const STUFEN=[0,40,110,220,380,600,900,1300,1800,2500,3500,5000,7000];
const SKILL={
 kran:{name:'Schulung für Kranführer',text:'Alle Krane arbeiten 20 % schneller.',preis:1},
 spreader:{name:'Doppelspreader',text:'Krane schaffen Container noch einmal 30 % schneller.',preis:2,nach:'kran'},
 portal:{name:'Kundenportal',text:'10 % mehr Erlös für pünktliche Lieferungen.',preis:1},
 einfahrt:{name:'Digitale Einfahrt',text:'Lkw kommen mehr als doppelt so schnell aufs Gelände.',preis:1},
 stapel:{name:'Stapelsoftware',text:'Freie Stapler räumen von selbst auf, bevor der Lkw kommt.',preis:2,nach:'einfahrt'},
 drohnen:{name:'Drohnen-Inspektion',text:'Drohnen finden Schäden früh. Halb so viele Pannen.',preis:2},
 autonom:{name:'Autonome Zugmaschinen',text:'25 % schneller und nur ein Drittel der laufenden Kosten.',preis:3,nach:'drohnen'},
 zug:{name:'Längere Züge',text:'28 statt 18 Wagen pro Zug.',preis:2},
 takt:{name:'Dritter Zug am Tag',text:'Alle acht Stunden fährt ein Zug.',preis:2,nach:'zug'},
 solar:{name:'Solardächer',text:'20 % weniger laufende Kosten.',preis:1},
};
const VERTRAEGE=[
 {name:'Kieswerk Nahe',art:'schuett',sorte:'Kies',imp:500,exp:0,alle:20,liegezeit:9,bahn:0,stufe:1},
 {name:'Rheinlinie',art:'container',imp:18,exp:12,alle:18,liegezeit:9,bahn:.3,stufe:1},
 {name:'Papierfabrik Obermain',art:'stueck',sorte:'Papierrollen',imp:40,exp:0,alle:24,liegezeit:10,bahn:.3,stufe:2},
 {name:'Sandkontor Main',art:'schuett',sorte:'Sand',imp:600,exp:0,alle:22,liegezeit:10,bahn:.5,stufe:2},
 {name:'Fahrwerk Logistik',art:'auto',imp:14,exp:0,alle:24,liegezeit:9,bahn:.3,stufe:3},
 {name:'Schrotthandel Lohr',art:'schuett',sorte:'Schrott',imp:0,exp:450,alle:26,liegezeit:10,bahn:0,stufe:3},
 {name:'Oberrhein-Express',art:'container',imp:34,exp:26,alle:16,liegezeit:10,bahn:.45,stufe:4},
 {name:'Tankdienst Süd',art:'fluessig',sorte:'Diesel',imp:700,exp:0,alle:24,liegezeit:9,bahn:.3,stufe:4},
 {name:'Weiße Flotte',art:'pax',imp:120,exp:120,alle:24,liegezeit:8,bahn:0,stufe:5},
 {name:'Autowerk Taunus',art:'auto',imp:0,exp:16,alle:22,liegezeit:9,bahn:0,stufe:5},
 {name:'Ölmühle Ried',art:'fluessig',sorte:'Rapsöl',imp:500,exp:0,alle:28,liegezeit:9,bahn:.5,stufe:6},
 {name:'Nordsee-Shuttle',art:'container',imp:46,exp:38,alle:15,liegezeit:11,bahn:.5,stufe:6},
 {name:'Stahlwerk Saar',art:'stueck',sorte:'Stahlcoils',imp:56,exp:0,alle:20,liegezeit:10,bahn:.6,stufe:7},
 {name:'Donau-Kreuzfahrten',art:'pax',imp:200,exp:200,alle:20,liegezeit:9,bahn:0,stufe:8},
];
const KUNDEN={Kies:['Betonwerk Süd','Tiefbau Krämer','Baustoffhof Lahn'],Sand:['Straßenbau Ried','Fertigteile Weber','Glashütte Spessart'],Papierrollen:['Druckerei Hanau','Verlag Mainufer','Kartonwerk Fulda'],Stahlcoils:['Karosseriebau Rhön','Maschinenbau Keller','Rohrwerk Wetterau'],Diesel:['Tankhof Nord','Spedition Albers','Landhandel Vogel'],'Rapsöl':['Margarinewerk Main','Biodiesel Hessen','Feinkost Berger'],Schrott:['Stahlwerk Duisburg'],pax:['Bamberg','Würzburg','Köln','Amsterdam','Passau']};
const ORTE=['Mannheim','Basel','Duisburg','Straßburg','Rotterdam','Antwerpen'],LAND=['Darmstadt','Aschaffenburg','Gießen','Fulda','Heilbronn','Würzburg','Kassel'];
const griff=s=>s.abgang-(s.weiter=='bahn'?240:s.weiter=='schiff'?180:0);
const zellX=i=>X0+sp(i)*ZELLE+5,zellZ=i=>-(ze(i)*ZELLE+5);

class Hafen{
 constructor(saat=7,opt={}){
  Object.assign(this,{saat,entspannt:!!opt.entspannt,zeit:360,geld:opt.entspannt?450000:180000,kredit:0,version:1,ladeVersion:1,nr:1,xp:0,punkte:0,stufe:1,skills:{},
   kai:[],zonen:[],haeuser:[],fahrzeuge:[],schiffe:[],offen:[],vorTor:[],termine:[],deko:[],sendungen:new Map(),geliefert:[],zahl:{fertig:0,puenktlich:0,art:{}},konto:[],stau:new Map(),meldungen:[],umstapler:0,ziele:{},
   sturm:null,niedrig:null,bilanz:{}});
  this._klang=[];for(const a in ART)this.bilanz[a]={an:0,ab:0};
  this.land=[{name:'Westgelände',c0:0,c1:11,preis:110000,da:false},{name:'Ostgelände',c0:36,c1:47,preis:90000,da:false}];
  this.feld=Array(BREIT*TIEF).fill(null);for(let c=0;c<BREIT;c++)this.feld[idx(c,GLEIS)]={typ:'gleis'};
  this.bahn={art:'bahn',name:'Bahnverladung',warte:[],geraete:[{}],zug:null};
  this.vertraege=VERTRAEGE.map((v,i)=>({...v,id:i,aktiv:false,nr:0,ausbau:0}));
  for(let c=36;c<=47;c++)this.feld[idx(c,7)]={typ:'strasse',verkehr:0,fest:true};
  if(!opt.leer){for(let c=14;c<=32;c++)this.setzeStrasse(idx(c,1),true);for(let c=24;c<=35;c++)this.setzeStrasse(idx(c,7),true);for(let r=1;r<=14;r++)this.setzeStrasse(idx(24,r),true);
   this.baueKai('kran',17,true);this.baueZone('schuett',15,2,18,4,true);this.baueZone('container',26,2,29,3,true);}
  else for(let c=33;c<=35;c++)this.setzeStrasse(idx(c,7),true);
  this.kaufeZugmaschine(true);this.kaufeZugmaschine(true);this.planeZug();
  if(!opt.leer)this.nimmVertrag(0,50);
  if(!this.entspannt)this.termin(3*1440+this.zw(0,900),{art:'ereignis'});
 }
 zuf(){this.saat=(this.saat*1664525+1013904223)%4294967296;return this.saat/4294967296;}
 zw(a,b){return a+this.zuf()*(b-a);} wahl(a){return a[Math.floor(this.zuf()*a.length)];}
 klang(art,x,z){if(this._klang&&this._klang.length<40)this._klang.push({art,x,z});}
 melde(text,ort,schlimm){this.meldungen.unshift({zeit:this.zeit,text,schlimm:!!schlimm,nr:this.nr++});this.meldungen.length=Math.min(this.meldungen.length,40);}
 buche(was,betrag){this.geld+=betrag;const t=Math.floor(this.zeit/1440);let k=this.konto[0];if(!k||k.tag!=t){k={tag:t,ein:{},aus:{}};this.konto.unshift(k);this.konto.length=Math.min(this.konto.length,8);}
  const s=betrag>=0?k.ein:k.aus;s[was]=(s[was]||0)+Math.abs(betrag);}
 termin(zeit,d){let i=this.termine.length;while(i>0&&this.termine[i-1].zeit>zeit)i--;this.termine.splice(i,0,{zeit,...d});}

 /* ---------- Bauen ---------- */
 kann(p){return this.geld>=p;}
 zahle(p,frei){if(frei)return true;if(!this.kann(p))return false;this.buche('Bau',-p);return true;}
 landDa(i){const c=sp(i);return !this.land.some(l=>!l.da&&c>=l.c0&&c<=l.c1);}
 frei(i){return !this.feld[i]&&this.landDa(i);}
 kaufeLand(k){const l=this.land[k];if(l.da||!this.zahle(l.preis))return false;l.da=true;this.version++;this.melde(l.name+' gehört jetzt dir');return true;}
 nimmKredit(){if(this.kredit>=300000)return false;this.kredit+=100000;this.buche('Kredit',100000);return true;}
 tilge(){if(this.kredit<=0||!this.kann(100000))return false;this.kredit-=100000;this.buche('Kredit',-100000);return true;}
 setzeStrasse(i,frei){if(!this.frei(i)||ze(i)>=GLEIS||!this.zahle(PREIS.strasse,frei))return false;this.feld[i]={typ:'strasse',verkehr:0};this.version++;return true;}
 baueKai(typ,c,frei){const i=idx(c,0);if(!this.frei(i)||!this.zahle(KAI[typ].preis,frei))return null;
  const n=1+Math.max(0,...this.kai.filter(k=>k.typ==typ).map(k=>k.n)),k={art:'kai',typ,id:this.nr++,n,name:KAI[typ].name+' '+n,c,platz:Math.floor(c/12),zellen:[i],x:zellX(i),z:-5,warte:[],geraete:[{}],grund:''};this.kai.push(k);this.feld[i]={typ:'kai',o:k};this.version++;return k;}
 baueHaus(typ,c,r,frei){const z=[idx(c,r),idx(c+1,r)];if(c+1>=BREIT||r<1||r>=GLEIS||z.some(i=>!this.frei(i))||!this.zahle(HAUS[typ].preis,frei))return null;
  const h={art:'haus',typ,id:this.nr++,name:HAUS[typ].name,zellen:z,x:zellX(z[0])+5,z:zellZ(z[0]),c,r};this.haeuser.push(h);z.forEach(i=>this.feld[i]={typ:'haus',o:h});this.version++;return h;}
 hatHaus(t){return this.haeuser.some(h=>h.typ==t&&this.zugaenge(h).length);}
 flaecheFrei(c0,r0,c1,r1){for(let r=r0;r<=r1;r++)for(let c=c0;c<=c1;c++)if(r<1||r>=GLEIS||c<0||c>=BREIT||!this.frei(idx(c,r)))return false;return true;}
 zonePasst(art,c0,r0,c1,r1){return this.flaecheFrei(c0,r0,c1,r1)&&(c1-c0+1)*(r1-r0+1)>=2&&(art!='pax'||r0==1);}
 zonePreis(art,c0,r0,c1,r1,dazu){return (c1-c0+1)*(r1-r0+1)*LAGER[art].zelle+(dazu?0:LAGER[art].geraet);}
 /* Plätze einer Teilfläche: Container in Stapeln, Autos in Reihen zu je sechs */
 static plaetze(art,c0,r0,c1,r1){const w=(c1-c0+1)*ZELLE,t=(r1-r0+1)*ZELLE,q=t>w,L=Math.max(w,t),B=Math.min(w,t),mx=X0+c0*ZELLE+w/2,mz=-(r0*ZELLE+t/2),o=[];
  if(art=='container'){const na=Math.floor((L-1)/12.8),nb=Math.floor((B-1)/2.75);for(let a=0;a<na;a++)for(let b=0;b<nb;b++){const l=(a-(na-1)/2)*12.8,k=(b-(nb-1)/2)*2.75;o.push(q?{x:mx+k,z:mz+l,ry:Math.PI/2}:{x:mx+l,z:mz+k,ry:0});}}
  else{const na=Math.floor((L-2)/16),nb=Math.floor((B-1)/5.4);if(na)for(let b=0;b<nb;b++){const k=(b-(nb-1)/2)*5.4;o.push(q?{x:mx+k,z:mz,ry:Math.PI/2,tiefe:na}:{x:mx,z:mz+k,ry:0,tiefe:na});}}
  return o;}
 static kapazitaetVon(art,c0,r0,c1,r1){return ART[art].stapel?Hafen.plaetze(art,c0,r0,c1,r1).reduce((a,p)=>a+(p.tiefe||3),0)*(ART[art].mal||1):(c1-c0+1)*(r1-r0+1)*LAGER[art].proZelle;}
 baueZone(art,c0,r0,c1,r1,frei){if(!this.zonePasst(art,c0,r0,c1,r1)||!this.zahle(this.zonePreis(art,c0,r0,c1,r1),frei))return null;
  const n=1+Math.max(0,...this.zonen.filter(x=>x.art==art).map(x=>x.n)),z={art,id:this.nr++,n,name:LAGER[art].name+' '+n,teile:[],zellen:[],warte:[],geraete:[{}],geplant:0,umstapler:0,farbe:0};
  if(ART[art].stapel)Object.assign(z,{stapel:[],plaetze:[],hoehe:3,fuer:'alle',regel:'flach'});else z.partien=new Map();
  if(ART[art].sorten){const da=this.zonen.filter(x=>x.art==art).map(x=>x.sorte),will=this.vertraege.filter(v=>v.art==art&&(v.aktiv||v.stufe<=this.stufe)).map(v=>v.sorte);z.sorte=will.find(s=>!da.includes(s))||will[0]||ART[art].sorten[0];}
  this.zonen.push(z);this.teil(z,c0,r0,c1,r1);return z;}
 teil(z,c0,r0,c1,r1){z.teile.push({c0,r0,c1,r1});for(let r=r0;r<=r1;r++)for(let c=c0;c<=c1;c++){const i=idx(c,r);z.zellen.push(i);this.feld[i]={typ:'zone',o:z};}
  if(z.stapel)for(const p of Hafen.plaetze(z.art,c0,r0,c1,r1)){z.plaetze.push(p);z.stapel.push([]);}
  z.x=z.zellen.reduce((a,i)=>a+zellX(i),0)/z.zellen.length;z.z=z.zellen.reduce((a,i)=>a+zellZ(i),0)/z.zellen.length;this.version++;this.ladeVersion++;}
 kannErweitern(z,c0,r0,c1,r1){if(!this.flaecheFrei(c0,r0,c1,r1))return false;for(let r=r0;r<=r1;r++)for(let c=c0;c<=c1;c++)if(this.nachbarn(idx(c,r)).some(i=>this.feld[i]?.o==z))return true;return false;}
 erweitere(z,c0,r0,c1,r1){if(!this.kannErweitern(z,c0,r0,c1,r1)||!this.zahle(this.zonePreis(z.art,c0,r0,c1,r1,true)))return false;this.teil(z,c0,r0,c1,r1);return true;}
 kaufeZugmaschine(frei){if(!this.zahle(PREIS.zugmaschine,frei))return false;const n=1+this.fahrzeuge.filter(f=>f.typ=='intern').length;
  this.fahrzeuge.push({id:this.nr++,typ:'intern',name:'Zugmaschine '+n,pfad:[TOR],s:0,sicht:0,zustand:'frei',plan:[],ladung:null,grund:''});return true;}
 kaufeGeraet(st){const p=st.art=='bahn'?18000:LAGER[st.art].geraet;if(st.geraete.length>=5||!this.zahle(p))return false;st.geraete.push({});return true;}
 inhalt(z){if(z.stapel){let n=0;for(const s of z.stapel)n+=s.length;return n;}let n=0;for(const m of z.partien.values())n+=m;return n;}
 maxH(z,i){return z.art=='auto'?z.plaetze[i].tiefe:z.hoehe;}
 kapazitaet(z){if(z.art=='auto')return z.plaetze.reduce((a,p)=>a+p.tiefe,0);return z.stapel?z.stapel.length*z.hoehe:z.zellen.length*LAGER[z.art].proZelle;}
 setzeSorte(z,s){if(z.sorte==s)return '';if(this.inhalt(z)||z.geplant)return 'Erst muss alles raus.';if(z.art=='fluessig'){if(!this.zahle(4000))return 'Die Reinigung kostet 4.000 €.';z.reinigung=this.zeit+360;}z.sorte=s;this.version++;return '';}
 abriss(i){const f=this.feld[i];if(!f)return 'Hier steht nichts.';if(f.typ=='gleis')return 'Das Gleis gehört der Bahn.';if(i==TOR||f.fest)return 'Die Zufahrt bleibt.';
  if(f.typ=='strasse'){if(this.fahrzeuge.some(v=>this.zelleVon(v)==i))return 'Hier steht gerade ein Fahrzeug.';this.feld[i]=null;this.buche('Rückbau',PREIS.strasse*.4);}
  else if(f.typ=='haus'){const h=f.o;this.haeuser=this.haeuser.filter(x=>x!=h);h.zellen.forEach(k=>this.feld[k]=null);this.buche('Rückbau',HAUS[h.typ].preis*.5);}
  else if(f.typ=='kai'){const k=f.o;if(k.warte.length||k.geraete.some(x=>x.job)||this.jobsVon(k))return k.name+' arbeitet noch.';this.kai=this.kai.filter(x=>x!=k);this.feld[i]=null;this.buche('Rückbau',KAI[k.typ].preis*.5);}
  else{const z=f.o;if(this.inhalt(z)||z.geplant||z.warte.length||z.geraete.some(x=>x.job))return z.name+' ist noch belegt.';this.zonen=this.zonen.filter(x=>x!=z);z.zellen.forEach(k=>this.feld[k]=null);this.buche('Rückbau',(z.zellen.length*LAGER[z.art].zelle+z.geraete.length*LAGER[z.art].geraet)*.5);}
  this.version++;this.ladeVersion++;return '';}
 lerne(k){const s=SKILL[k];if(this.skills[k]||this.punkte<s.preis||s.nach&&!this.skills[s.nach])return false;this.punkte-=s.preis;this.skills[k]=true;this.version++;if(k=='zug'&&!this.bahn.zug.da)this.bahn.zug.plaetze=28;return true;}

 /* ---------- Wege ---------- */
 nachbarn(i){const c=sp(i),r=ze(i),n=[];if(c>0)n.push(i-1);if(c<BREIT-1)n.push(i+1);if(r>0)n.push(i-BREIT);if(r<TIEF-1)n.push(i+BREIT);return n;}
 flut(von){const d=new Int16Array(BREIT*TIEF).fill(-1),her=new Int16Array(BREIT*TIEF).fill(-1),q=[von];d[von]=0;for(let k=0;k<q.length;k++)for(const n of this.nachbarn(q[k]))if(d[n]<0&&this.feld[n]?.typ=='strasse'){d[n]=d[q[k]]+1;her[n]=q[k];q.push(n);}return{d,her};}
 zugaenge(st){if(st._zv===this.version)return st._zu;const s=new Set(),Z=st==this.bahn?Array.from({length:BREIT},(_,c)=>idx(c,GLEIS)):st.zellen;for(const z of Z)for(const n of this.nachbarn(z))if(this.feld[n]?.typ=='strasse')s.add(n);
  if(this._torV!==this.version){this._torF=this.flut(TOR).d;this._torV=this.version;}st._zu=[...s].filter(i=>this._torF[i]>=0);st._zv=this.version;return st._zu;}
 weg(von,ziele){const f=this.flut(von),w8={};for(const v of this.fahrzeuge)if(v.zustand=='wartet'||v.zustand=='dran'){const e=v.pfad[v.pfad.length-1];w8[e]=(w8[e]||0)+1;}let b=-1,bw=1e9;for(const z of ziele){if(f.d[z]<0)continue;const w=f.d[z]+5*(w8[z]||0);if(w<bw){bw=w;b=z;}}
  if(b<0)return null;const p=[b];while(p[0]!=von)p.unshift(f.her[p[0]]);return p;}
 zelleVon(v){return v.pfad[Math.max(0,Math.min(v.pfad.length-1,Math.round((v.sicht??v.s)/ZELLE)))];}
 fahre(v,st){v.ziel=st;v.zustand='fahrt';v.grund='';const von=this.zelleVon(v),p=this.weg(von,st=='tor'?[TOR]:this.zugaenge(st));v.version=this.version;
  if(!p){v.pfad=[von];v.s=0;v.sicht=0;v.zustand='verirrt';v.grund='Keine Straße zum Ziel';return;}v.pfad=p;v.s=0;v.sicht=0;}
 weiter(v){const p=v.plan[0];if(p)return this.fahre(v,p.st);if(v.typ=='lkw')return this.fahre(v,'tor');v.job=null;v.pfad=[this.zelleVon(v)];v.s=0;v.sicht=0;v.zustand='frei';v.grund='';}
 angekommen(v){if(v.ziel=='tor'){this.lkwRaus(v);return;}const p=v.plan[0];v.zustand='wartet';p.st.warte.push({v,...p});}

 /* ---------- Lager ---------- */
 zollSperre(s){return s.zollBis!==undefined&&this.zeit<s.zollBis;}
 stapelVon(s){const z=s.wo;return z&&z.stapel?z.stapel.findIndex(x=>x.includes(s)):-1;}
 /* Der Zoll sperrt diesen Container oder einen, der darüber liegt */
 blockiert(s){if(!ART[s.art].stapel||s.ort!='zone')return false;const S=s.wo.stapel[this.stapelVon(s)];for(let i=S.indexOf(s);i<S.length;i++)if(this.zollSperre(S[i]))return true;return false;}
 stapelWahl(z,s,ohne=-1,regel=z.regel){let b=-1,bw=1e12;z.stapel.forEach((st,i)=>{if(i==ohne||st.length>=this.maxH(z,i)||z.geraete.some(g=>g.job&&g.sperre===i))return;let w;
   if(regel=='flach')w=st.length*10+(st.length&&griff(st[st.length-1])<griff(s)?5:0);else if(regel=='voll')w=st.length?10-st.length:20;
   else if(!st.length)w=5e5;else{const m=Math.min(...st.map(griff));w=griff(s)<=m?(m-griff(s))/100:1e6+st.filter(x=>griff(x)<griff(s)).length*1e5;}
   if(w<bw){bw=w;b=i;}});return b;}
 platzDa(z){return this.kapazitaet(z)-this.inhalt(z)-z.geplant;}
 findeZone(s,menge){let b=null,bw=1e9;for(const z of this.zonen){if(z.art!=s.art||z.reinigung>this.zeit||!this.zugaenge(z).length)continue;if(z.fuer&&z.fuer!='alle'&&z.fuer!=s.weiter)continue;if(ART[s.art].sorten&&z.sorte!=s.sorte)continue;if(this.platzDa(z)<menge)continue;
   const w=(!z.fuer||z.fuer=='alle'?1000:0)+(this.inhalt(z)+z.geplant)/this.kapazitaet(z)*100;if(w<bw){bw=w;b=z;}}return b;}
 gebucht(z,s){let t=0;for(const v of this.fahrzeuge)for(const p of v.plan)if(p.st==z&&p.s==s&&p.art=='auf')t+=p.menge;for(const j of this.offen)for(const p of j.plan)if(p.st==z&&p.s==s&&p.art=='auf')t+=p.menge;return t;}
 /* Partie in Reichweite? Liefert ein Lager mit genug freier Menge */
 lagerMit(s,menge){for(const z of this.zonen)if(z.partien&&z.partien.has(s)&&z.partien.get(s)-this.gebucht(z,s)>=menge)return z;return null;}
 dauer(st,q){const a=q.s.art,S=this.skills;let d;if(st.art=='kai'){d={container:3,schuett:4,stueck:3,auto:2.2,fluessig:3.5}[a];if(st.typ=='kran'&&S.kran)d/=1.2;if(a=='container'&&S.spreader)d/=1.3;}
  else if(st.art=='bahn')d=2.5;else d={container:2.2,schuett:q.art=='ab'?1:2.5,stueck:2,auto:2.4,fluessig:3,pax:3}[a];return d;}
 ort(s,art,o){s.ort=art;s.wo=o;if(ART[s.art].stapel){const t={zone:'eingelagert: '+o.name,zug:'auf dem Zug',schiff:'an Bord der '+o.name,fahrzeug:'auf '+(o.typ=='lkw'?'Lkw':o.name)}[art];s.verlauf.push([this.zeit,t]);
   if(art=='zone'&&s.zoll){s.zoll=false;s.zollBis=this.zeit+(this.hatHaus('zoll')?120:480);s.frist+=s.zollBis-this.zeit;s.verlauf.push([this.zeit,'vom Zoll gesperrt bis '+uhr(s.zollBis)]);this.melde('Der Zoll prüft '+s.name+'. Der Stapel ist bis '+uhr(s.zollBis)+' blockiert.',null,true);}}}
 vomSchiff(S,s,menge){const l=S.anBord.find(x=>x.s==s&&!x.exp);l.menge-=menge;if(l.menge<=0)S.anBord.splice(S.anBord.indexOf(l),1);}
 anBord(S,s,menge){const l=S.anBord.find(x=>x.s==s&&x.exp);if(l)l.menge+=menge;else S.anBord.push({s,menge,exp:true});s.verladen+=menge;this.ort(s,'schiff',S);}
 insLager(z,s,menge){z.partien.set(s,(z.partien.get(s)||0)+menge);this.ort(s,'zone',z);}
 ausLager(z,s,menge){const r=z.partien.get(s)-menge;if(r>0)z.partien.set(s,r);else z.partien.delete(s);}
 /* Ein Arbeitsschritt ist fertig. true = Auftrag erledigt */
 schrittFertig(st,g){const q=g.job,{v,s,menge}=q;this.ladeVersion++;
  if(q.direkt){if(q.direkt=='rein'){this.vomSchiff(q.schiff,s,menge);q.z.geplant-=menge;this.insLager(q.z,s,menge);}else{this.ausLager(q.z,s,menge);this.anBord(q.schiff,s,menge);}return true;}
  if(q.aufraeumen){const S=st.stapel[q.von],o=S[S.length-1];if(o&&!this.zollSperre(o)){const k=this.stapelWahl(st,o,q.von,'zeit');if(k>=0&&!st.stapel[k].some(x=>griff(x)<griff(o))){S.pop();st.stapel[k].push(o);g.stapel=k;}}return true;}
  if(q.art=='ab'){v.ladung=null;
   if(st.stapel){let i=this.stapelWahl(st,s);if(i<0){i=0;st.stapel.forEach((x,k)=>{if(x.length<st.stapel[i].length)i=k;});}st.stapel[i].push(s);s.gebucht=false;g.stapel=i;st.geplant--;this.ort(s,'zone',st);}
   else if(st.partien){st.geplant-=menge;this.insLager(st,s,menge);}
   else if(st.art=='bahn'){st.zug.ladung.push({s,menge});this.ort(s,'zug',st.zug);}
   else this.anBord(q.schiff,s,menge);
   this.klang(s.art=='container'?'klonk':'rums',st.x??0,st.z??-155);return true;}
  if(st.stapel){const i=this.stapelVon(s),S=st.stapel[i];g.stapel=i;
   if(S[S.length-1]!=s){const o=S.pop(),k=this.stapelWahl(st,o,i);st.umstapler++;this.umstapler++;o.umgestapelt=(o.umgestapelt||0)+1;if(k<0){S.splice(S.indexOf(s),0,o);g.rest+=4;}else{st.stapel[k].push(o);g.rest+=2.2;}this.klang('klonk',st.x,st.z);return false;}
   S.pop();}
  else if(st.partien)this.ausLager(st,s,menge);
  else if(st.art=='bahn'){const l=st.zug.ladung.find(x=>x.s==s&&x.rein);st.zug.ladung.splice(st.zug.ladung.indexOf(l),1);}
  else this.vomSchiff(q.schiff,s,menge);
  v.ladung={s,menge};if(ART[s.art].stapel)this.ort(s,'fahrzeug',v);this.klang(s.art=='container'?'klonk':'rums',st.x??0,st.z??-155);return true;}
 station(st,dt){const sturm=st.typ=='kran'&&this.imSturm();
  for(const g of st.geraete){if(g.kaputtBis!==undefined){if(this.zeit<g.kaputtBis){this.zaehle(st.name+': Gerät defekt',st,dt,'Ein Techniker ist dran, fertig um '+uhr(g.kaputtBis));continue;}delete g.kaputtBis;}
   if(sturm)continue;
   if(g.job){g.rest-=dt;if(g.rest<=0&&this.schrittFertig(st,g)){const v=g.job.v;g.job=null;g.sperre=undefined;if(v){v.plan.shift();this.weiter(v);}
      if(!this.entspannt&&this.zeit>2000&&this.zuf()<.0022*(this.skills.drohnen?.5:1)){g.kaputtBis=this.zeit+(this.hatHaus('werkstatt')?60:240);this.melde(st.name+' hat eine Panne'+(this.hatHaus('werkstatt')?'':'. Eine eigene Werkstatt wäre schneller.'),st,true);}}
     continue;}
   if(st.art=='bahn'&&!st.zug.da)continue;
   if(this.direkt(st,g))continue;
   let n=0;if(st.stapel)n=st.warte.findIndex(q=>q.art=='ab'||!this.blockiert(q.s)&&!st.geraete.some(x=>x!=g&&x.job&&x.sperre===this.stapelVon(q.s)));
   const q=n<0?null:st.warte.splice(n,1)[0];
   if(q){g.sperre=st.stapel&&q.art=='auf'?this.stapelVon(q.s):undefined;g.job=q;q.v.zustand='dran';g.dauer=g.rest=this.dauer(st,q);}
   else if(st.art=='container'&&this.skills.stapel&&!st.warte.length)this.raeumeAuf(st,g);}
  if(st.warte.length)this.zaehle(st.name+': Fahrzeuge warten',st,st.warte.length*dt,'Fahrzeuge warten hier auf ein freies Gerät');}
 raeumeAuf(z,g){for(let i=0;i<z.stapel.length;i++){const S=z.stapel[i],o=S[S.length-1];if(S.length<2||this.zollSperre(o)||z.geraete.some(x=>x.job&&x.sperre===i)||!S.some(x=>griff(x)<griff(o)-30))continue;const k=this.stapelWahl(z,o,i,'zeit');if(k<0||z.stapel[k].some(x=>griff(x)<griff(o)))continue;g.job={aufraeumen:true,von:i,s:o,menge:1};g.sperre=i;g.stapel=i;g.dauer=g.rest=2.5;return;}}
 /* Löscharm und Terminal arbeiten ohne Fahrzeuge */
 direkt(st,g){if(st.typ=='pumpe'){const S=st.schiff;if(!S||!S.loeschen.length)return false;const l=S.loeschen[0],z=this.findeZone(l.s,l.menge);if(!z){st.grund='Kein Tank für '+l.s.sorte;this.zaehle('Kein Tank für '+l.s.sorte,st,this.dt*2,'Das Schiff kann nicht gelöscht werden');return true;}S.loeschen.shift();z.geplant+=l.menge;g.job={direkt:'rein',s:l.s,menge:l.menge,z,schiff:S};g.dauer=g.rest=this.dauer(st,g.job);return true;}
  if(st.art!='pax')return false;const S=this.schiffe.find(s=>s.zustand=='liegt'&&s.art=='pax'&&this.terminalAn(st,s.platz));if(!S)return false;
  if(S.loeschen.length&&this.platzDa(st)>=S.loeschen[0].menge){const l=S.loeschen.shift();st.geplant+=l.menge;g.job={direkt:'rein',s:l.s,menge:l.menge,z:st,schiff:S};g.dauer=g.rest=3;return true;}
  for(const s of S.exp){const da=(st.partien.get(s)||0)-st.geraete.reduce((a,x)=>a+(x.job?.direkt=='raus'&&x.job.s==s?x.job.menge:0),0);if(da>0){const m=Math.min(40,da);g.job={direkt:'raus',s,menge:m,z:st,schiff:S};g.dauer=g.rest=3;return true;}}
  return false;}
 terminalAn(z,p){return z.zellen.some(i=>ze(i)==1&&Math.floor(sp(i)/12)==p);}
 zaehle(k,o,m,text){const e=this.stau.get(k)||{wert:0};e.wert+=m;e.o=typeof o=='object'?o:null;e.text=text;this.stau.set(k,e);}

 /* ---------- Sendungen und Verträge ---------- */
 neueSendung(o){const s={id:this.nr++,verlauf:[],menge:1,geliefertT:0,verladen:0,eingetroffen:0,ort:'unterwegs',farbe:Math.floor(this.zuf()*1e6),...o};if(s.art=='container')s.name=this.wahl(['VDLU','NLGU','KSTU','OSTU'])+' '+Math.floor(this.zw(1e6,9999999));if(s.art=='auto')s.name='Autogruppe '+s.id;this.sendungen.set(s.id,s);return s;}
 zugZeiten(){return this.skills.takt?[6,14,22]:[10,22];}
 zugNach(t){for(let d=Math.floor(t/1440);;d++)for(const h of this.zugZeiten()){const z=d*1440+h*60;if(z>=t)return z;}}
 nimmVertrag(i,vorlauf){const v=this.vertraege[i];if(v.aktiv||v.stufe>this.stufe)return false;v.aktiv=true;this.planeSchiff(v,this.zeit+(vorlauf??(v.exp?14*60:7*60)));this.melde('Vertrag mit '+v.name+' läuft');return true;}
 kuendige(i){this.vertraege[i].aktiv=false;}
 baueAus(i){const v=this.vertraege[i];if(!this.kannAusbauen(v))return false;v.ausbau++;this.melde(v.name+' schickt ab dem nächsten Schiff mehr Ladung');return true;}
 kannAusbauen(v){return v.aktiv&&v.ausbau<3&&this.stufe>=v.stufe+1+v.ausbau&&this.quote()>=.8;}
 mengen(v){const f=(1+.25*v.ausbau)*(this.niedrig&&v.art!='pax'?.6:1),L=ART[v.art].last,r=x=>x?Math.max(L,Math.round(x*f/L)*L):0;return{imp:r(v.imp),exp:r(v.exp)};}
 quote(){const l=this.geliefert;return l.length?l.filter(x=>x).length/l.length:1;}
 planeSchiff(v,an){v.nr++;const A=ART[v.art],{imp,exp}=this.mengen(v),S={id:this.nr++,vertrag:v,art:v.art,name:v.name+' '+v.nr,ankunft:an,frist:an+v.liegezeit*60,zustand:'kommt',anBord:[],loeschen:[],exp:[],platz:-1,strafe:0,zuschlag:this.niedrig&&v.art!='pax'?1.4:1};S.voll=imp||exp;
  const was=v.sorte||A.name;
  if(A.stapel){for(let i=0;i<imp;i++){const bahn=this.zuf()<v.bahn,ab=bahn?this.zugNach(an+12*60):an+this.zw(9,40)*60,s=this.neueSendung({art:v.art,von:this.wahl(ORTE),nach:this.wahl(LAND),weiter:bahn?'bahn':'lkw',abgang:ab,frist:bahn?ab+820:ab+200});
     if(v.art=='container'&&!this.entspannt&&this.stufe>=2&&this.zuf()<.03)s.zoll=true;S.anBord.push({s,menge:1});S.loeschen.push({s,menge:1});if(!bahn)this.termin(ab,{art:'holen',s,menge:1});}
   for(let i=0;i<exp;i++){const perZug=v.art=='container'&&this.zuf()<v.bahn*.7&&an-this.zeit>13*60,s=this.neueSendung({art:v.art,von:this.wahl(LAND),nach:this.wahl(ORTE),weiter:'schiff',abgang:an+240,frist:S.frist+120,schiff:S,perZug});S.exp.push(s);if(!perZug)this.termin(Math.max(this.zeit+20,an-this.zw(1.5,14)*60),{art:'bringen',s,menge:1});}}
  else{const pax=v.art=='pax',teile=(M,f)=>{const n=M/A.last>=16?3:M/A.last>=2?2:1;let rest=M;for(let i=0;i<n;i++){const t=i==n-1?rest:Math.max(A.last,Math.round(M/n/A.last)*A.last);rest-=t;if(t>0)f(t,i,n);}},K=KUNDEN[pax?'pax':v.sorte]||['Kunde'];
   if(imp)teile(imp,(t,i,n)=>{const bahn=i/n<v.bahn-.01&&i<n-1,anf=an+(pax?this.zw(.6,1.2):this.zw(6,10))*60,ende=an+(pax?this.zw(2.5,4):this.zw(22,32))*60,za=this.zugNach(an+13*60),nach=this.wahl(K);
     const s=this.neueSendung({art:v.art,sorte:v.sorte,menge:t,name:pax?'Reisegruppe nach '+nach:was+' für '+nach,von:v.name,nach,weiter:bahn?'bahn':'lkw',abgang:bahn?za:ende,frist:bahn?za+820:ende+(pax?200:300)});
     S.anBord.push({s,menge:t});for(let k=0;k<t;k+=A.last)S.loeschen.push({s,menge:A.last});if(!bahn){const k=t/A.last;for(let j=0;j<k;j++)this.termin(anf+(ende-anf)*j/k,{art:'holen',s,menge:A.last});}});
   if(exp)teile(exp,t=>{const nach=this.wahl(K),s=this.neueSendung({art:v.art,sorte:v.sorte,menge:t,name:pax?'Reisegruppe nach '+nach:was+' für '+nach,von:this.wahl(LAND),nach,weiter:'schiff',abgang:an+240,frist:S.frist+120,schiff:S});S.exp.push(s);const k=t/A.last;for(let j=0;j<k;j++)this.termin(Math.max(this.zeit+15,an-(pax?this.zw(.2,2.5):this.zw(1.5,13))*60),{art:'bringen',s,menge:A.last});});}
  this.schiffe.push(S);}
 lkwRein(e){const{s,menge}=e,A=ART[s.art];let plan;
  if(e.art=='holen'){let z=null;if(A.stapel){if(s.ort=='zone'){if(this.blockiert(s)){e.grund='Der Zoll prüft noch';return false;}z=s.wo;}}else z=this.lagerMit(s,menge);
   if(!z){e.grund=s.ort=='unterwegs'||s.ort=='schiff'?'Ware ist noch auf dem Schiff':'Ware ist noch nicht im Lager';return false;}if(!this.zugaenge(z).length){e.grund=z.name+' hat keine Straße';return false;}
   s.gebucht=true;plan=[{st:z,art:'auf',s,menge}];}
  else{if(this.schiffe.some(x=>x!=s.schiff&&x.vertrag==s.schiff.vertrag&&x.ankunft<s.schiff.ankunft&&x.zustand!='ausfahrt'&&this.zeit>x.ankunft)){e.grund='Das vorige Schiff ist noch nicht weg';return false;}
   const z=this.findeZone(s,menge);if(!z){const w=A.name+(s.sorte?' ('+s.sorte+')':'');e.grund='Kein Lagerplatz für '+w;this.zaehle('Kein Lagerplatz: '+w,null,8,'Lkw warten vor dem Tor, weil kein Lager frei ist');return false;}z.geplant+=menge;plan=[{st:z,art:'ab',s,menge}];}
  const v={id:this.nr++,typ:'lkw',name:s.art=='pax'?'Reisebus':'Lkw',pfad:[TOR],s:0,sicht:0,plan,ladung:e.art=='bringen'?{s,menge}:null,rein:this.zeit,grund:'',fracht:s.art,ton:Math.floor(this.zuf()*5)};this.fahrzeuge.push(v);
  if(v.ladung){this.zaehler(s,menge,'an');if(A.stapel)s.verlauf.push([this.zeit,'mit Lkw angekommen aus '+s.von]);this.ort(s,'fahrzeug',v);}this.weiter(v);return true;}
 lkwRaus(v){this.fahrzeuge.splice(this.fahrzeuge.indexOf(v),1);const d=this.zeit-v.rein;this.lkwZeit=this.lkwZeit?this.lkwZeit*.9+d*.1:d;if(v.ladung)this.fertig(v.ladung.s,v.ladung.menge,'mit Lkw nach '+v.ladung.s.nach);}
 zaehler(s,menge,wie){this.bilanz[s.art][wie]+=menge;if(wie=='an')s.eingetroffen+=menge;}
 fertig(s,menge,text,zuschlag=1){const A=ART[s.art],p=this.zeit<=s.frist;this.zaehler(s,menge,'ab');s.geliefertT+=menge;const n=menge/A.last;this.buche(A.name,Math.round(A.erloes*n*zuschlag*(p?(this.skills.portal?1.1:1):.4)));this.gibXp(n*(p?1:.3));
  if(s.geliefertT>=s.menge){this.zahl.fertig++;this.zahl.art[s.art]=(this.zahl.art[s.art]||0)+1;if(p)this.zahl.puenktlich++;this.geliefert.push(p);if(this.geliefert.length>80)this.geliefert.shift();s.ort='weg';s.verlauf.push([this.zeit,text]);this.sendungen.delete(s.id);}}
 gibXp(n){this.xp+=n;while(this.stufe<STUFEN.length&&this.xp>=STUFEN[this.stufe]){this.stufe++;this.punkte+=2;this.melde('Stufe '+this.stufe+' erreicht: 2 Entwicklungspunkte');this.klang('stufe',0,0);}}
 verfall(s){s.ort='weg';this.sendungen.delete(s.id);}

 /* ---------- Kai, Bahn, Schiffe ---------- */
 jobsVon(st){let n=0;for(const j of this.offen)if(j.st==st)n++;for(const v of this.fahrzeuge)if(v.job&&v.job.st==st&&v.plan.length)n++;return n;}
 job(st,plan){this.offen.push({st,plan});}
 planeKai(k){k.grund='';const S=this.schiffe.find(s=>s.zustand=='liegt'&&s.platz==k.platz&&ART[s.art].kai==k.typ);k.schiff=S||null;if(!S||k.typ=='pumpe')return;
  if(k.typ=='kran'&&this.imSturm()){k.grund='Sturm';return;}
  if(!this.zugaenge(k).length){k.grund='Keine Straße';this.zaehle(k.name+': keine Straße',k,1,'Kein Anschluss an die Straße');return;}
  let n=this.jobsVon(k);const A=ART[S.art];
  while(n<4&&S.loeschen.length){const l=S.loeschen[0],z=this.findeZone(l.s,l.menge);if(!z){const w=A.name+(l.s.sorte?' ('+l.s.sorte+')':' ('+WEITER[l.s.weiter]+')');k.grund='Kein Lagerplatz für '+w;this.zaehle('Kein Lagerplatz: '+w,k,this.dt*2,'Das Schiff kann nicht weiter entladen werden');
     const j=S.loeschen.findIndex(x=>this.findeZone(x.s,x.menge));if(j<0)break;S.loeschen.unshift(S.loeschen.splice(j,1)[0]);continue;}
   S.loeschen.shift();z.geplant+=l.menge;this.job(k,[{st:k,art:'auf',s:l.s,menge:l.menge,schiff:S},{st:z,art:'ab',s:l.s,menge:l.menge}]);n++;}
  const klemmt=S.loeschen.length&&k.grund;
  if(n<4&&(klemmt||!S.loeschen.length&&this.zeit<S.frist)){if(A.stapel){for(const s of S.exp.filter(s=>s.ort=='zone'&&!s.gebucht&&!this.blockiert(s)).sort((a,b)=>this.tiefe(a)-this.tiefe(b))){if(n>=4)break;s.gebucht=true;this.job(k,[{st:s.wo,art:'auf',s,menge:1},{st:k,art:'ab',s,menge:1,schiff:S}]);n++;}}
   else for(const s of S.exp)while(n<4){const z=this.lagerMit(s,A.last);if(!z)break;this.job(k,[{st:z,art:'auf',s,menge:A.last},{st:k,art:'ab',s,menge:A.last,schiff:S}]);n++;}}
  if(n&&!k.warte.length&&!k.geraete[0].job){k.grund='Wartet auf Zugmaschine';this.zaehle(k.name+' wartet auf Zugmaschinen',k,this.dt,'Hier könnte gearbeitet werden, aber es ist kein Fahrzeug da');}}
 tiefe(s){if(s.ort!='zone'||!s.wo.stapel)return 0;const S=s.wo.stapel[this.stapelVon(s)];return S.length-1-S.indexOf(s);}
 planeZug(){const ab=this.zugNach(this.zeit+241);this.bahn.zug={an:ab-240,ab,da:false,ladung:[],plaetze:this.skills.zug?28:18,nr:(this.bahn.zug?.nr||0)+1};}
 zugVoll(){const z=this.bahn.zug;let n=0;const w=l=>ART[l.s.art].stapel?1:ART[l.s.art].wagen;for(const l of z.ladung)n+=w(l);for(const v of this.fahrzeuge)for(const p of v.plan)if(p.st==this.bahn&&p.art=='ab')n+=w(p);for(const j of this.offen)for(const p of j.plan)if(p.st==this.bahn&&p.art=='ab')n+=w(p);return n;}
 planeBahn(){const b=this.bahn,z=b.zug;b.grund='';
  if(!z.da&&this.zeit>=z.an){z.da=true;this.klang('zug',0,-155);if(this.zugaenge(b).length)for(const s of this.sendungen.values()){if(z.ladung.length>=8)break;if(s.perZug&&s.ort=='unterwegs'&&s.schiff&&s.schiff.ankunft-this.zeit<30*60){z.ladung.push({s,menge:1,rein:true});this.zaehler(s,1,'an');s.verlauf.push([this.zeit,'mit der Bahn angekommen aus '+s.von]);this.ort(s,'zug',z);}}this.ladeVersion++;}
  if(!z.da)return;const jobs=this.jobsVon(b),aktiv=b.geraete.some(g=>g.job);
  if(this.zeit>=z.ab-20){if((!jobs&&!aktiv||this.zeit>z.ab+75&&!aktiv)&&this.zeit>=z.ab){for(const l of z.ladung)if(!l.rein)this.fertig(l.s,l.menge,'mit der Bahn nach '+l.s.nach);else{this.zaehler(l.s,1,'ab');l.s.eingetroffen=0;l.s.gebucht=false;l.s.ort='unterwegs';l.s.perZug=false;this.termin(this.zeit+120,{art:'bringen',s:l.s,menge:1});}
     this.offen=this.offen.filter(j=>!(j.st==b&&j.plan[0].st==b)||(j.plan[1].st.geplant-=j.plan[1].menge,false));for(const v of this.fahrzeuge)if(v.plan[0]?.st==b&&v.plan[0].art=='auf'){b.warte=b.warte.filter(q=>q.v!=v);v.plan[1].st.geplant-=v.plan[1].menge;v.plan=[];this.weiter(v);}
     b.abfahrt={ladung:z.ladung,zeit:this.zeit};this.klang('zug',0,-155);this.planeZug();this.ladeVersion++;}return;}
  if(!this.zugaenge(b).length){if([...this.sendungen.values()].some(s=>s.weiter=='bahn'&&s.ort=='zone')){b.grund='Keine Straße zur Bahn';this.zaehle('Bahn: keine Straße',b,1,'Die Bahnverladung hat keinen Straßenanschluss');}return;}
  let n=jobs;const max=4+b.geraete.length*2;
  for(const l of z.ladung)if(l.rein&&!l.s.gebucht&&n<max){const y=this.findeZone(l.s,1);if(!y){this.zaehle('Kein Lagerplatz: Container (Zug)',b,this.dt,'Container können nicht vom Zug');break;}l.s.gebucht=true;y.geplant++;l.s._ent=true;this.job(b,[{st:b,art:'auf',s:l.s,menge:1},{st:y,art:'ab',s:l.s,menge:1,frei:true}]);n++;}
  const K=[...this.sendungen.values()].filter(s=>s.weiter=='bahn'&&s.ort!='unterwegs').sort((a,c)=>a.abgang-c.abgang||this.tiefe(a)-this.tiefe(c));
  if(this.zugVoll()>=z.plaetze&&K.some(s=>s.ort=='zone'&&s.abgang<=z.ab&&!s.gebucht))this.zaehle('Der Zug ist voll',b,this.dt*2,'Fracht für die Bahn muss auf den nächsten Zug warten');
  for(const s of K){if(n>=max||this.zugVoll()>=z.plaetze)break;const A=ART[s.art];if(A.stapel){if(s.ort!='zone'||s.gebucht||this.blockiert(s))continue;s.gebucht=true;this.job(b,[{st:s.wo,art:'auf',s,menge:1},{st:b,art:'ab',s,menge:1}]);n++;}
   else while(n<max&&this.zugVoll()<z.plaetze){const y=this.lagerMit(s,A.last);if(!y)break;this.job(b,[{st:y,art:'auf',s,menge:A.last},{st:b,art:'ab',s,menge:A.last}]);n++;}}}
 passt(S,p){const t=ART[S.art].kai;if(t=='terminal')return this.zonen.some(z=>z.art=='pax'&&this.terminalAn(z,p)&&this.zugaenge(z).length);return this.kai.some(k=>k.platz==p&&k.typ==t&&(t=='pumpe'||this.zugaenge(k).length));}
 schiffSchritt(S){const T=this.zeit,A=ART[S.art];
  if(S.zustand=='kommt'&&T>=S.ankunft){S.zustand='wartet';for(const l of S.anBord){this.zaehler(l.s,l.menge,'an');l.s.ort='schiff';l.s.wo=S;l.s.verlauf.push([T,'angekommen mit '+S.name]);}if(S.vertrag.aktiv)this.planeSchiff(S.vertrag,S.ankunft+S.vertrag.alle*60);}
  if(S.zustand=='wartet'){let p=-1;for(const k of[1,2,0,3])if(this.passt(S,k)&&!this.schiffe.some(s=>s.platz==k)){p=k;break;}
   if(p>=0){S.platz=p;S.zustand='einfahrt';S.seit=T;S.frist=Math.max(S.frist,T+S.vertrag.liegezeit*30);this.klang('horn',X0+p*120+60,30);}
   else{const n={kran:'Kran',rampe:'RoRo-Rampe',pumpe:'Löscharm',terminal:'Passagierterminal'}[A.kai];this.zaehle('Kein freier Liegeplatz mit '+n,null,this.dt*2,S.name+' wartet auf dem Fluss');
    if(T>S.ankunft+20*60){if(!this.entspannt)this.buche('Vertragsstrafen',-3000);this.melde(S.name+' hat 20 Stunden gewartet und fährt weiter',S,true);for(const l of S.anBord){this.zaehler(l.s,l.menge,'ab');this.verfall(l.s);}for(let i=0;i<5;i++)this.geliefert.push(false);this.geliefert=this.geliefert.slice(-80);this.umbuchen(S,S.exp);this.schiffe.splice(this.schiffe.indexOf(S),1);return;}}}
  if(S.zustand=='einfahrt'&&T>=S.seit+30){S.zustand='liegt';S.an=T;}
  if(S.zustand=='liegt'){if(this.imSturm()&&A.kai=='kran')S.frist+=this.dt;
   if(T>S.frist&&!this.entspannt){const h=Math.floor((T-S.frist)/60)+1;if(h>S.strafe){S.strafe=h;this.buche('Vertragsstrafen',-350);if(h==1)this.melde(S.name+' liegt länger als vereinbart',S,true);}}
   const unter=this.fahrzeuge.some(v=>v.plan.some(p=>p.schiff==S))||this.offen.some(j=>j.plan.some(p=>p.schiff==S))||[...this.kai,...this.zonen].some(k=>k.geraete.some(g=>g.job&&g.job.schiff==S));
   const fehlt=S.exp.filter(s=>s.verladen<s.menge);
   if(!unter&&S.loeschen.length&&T>S.frist+20*60){this.melde(S.name+' fährt mit Restladung weiter, weil Lagerplatz fehlt',S,true);for(const l of S.anBord.filter(l=>!l.exp)){this.zaehler(l.s,l.menge,'ab');l.s.menge-=l.menge;if(l.s.menge<=l.s.geliefertT)this.verfall(l.s);this.geliefert.push(false);}S.anBord=S.anBord.filter(l=>l.exp);S.loeschen=[];}
   if(!unter&&!S.loeschen.length&&(!fehlt.length||T>=S.frist)){S.zustand='ausfahrt';S.seit=T;this.klang('horn',X0+S.platz*120+60,30);const L=S.anBord;S.anBord=L.slice();for(const l of L)this.fertig(l.s,l.menge,'mit '+S.name+' nach '+l.s.nach,S.zuschlag);S.ab=true;
    if(fehlt.length){const n=fehlt.reduce((a,s)=>a+s.menge-s.verladen,0)*(A.mal||1);this.melde(n+' '+A.einheit+' haben '+S.name+' verpasst',S,true);this.umbuchen(S,fehlt);}}}
  if(S.zustand=='ausfahrt'&&T>=S.seit+30)this.schiffe.splice(this.schiffe.indexOf(S),1);}
 /* Verpasste Ausfuhr nimmt das nächste Schiff oder wird per Lkw abgeholt */
 umbuchen(S,liste){const N=this.schiffe.find(x=>x!=S&&x.vertrag==S.vertrag&&x.ankunft>S.ankunft);for(const s of liste.slice()){if(N){s.schiff=N;s.abgang=N.ankunft+240;N.exp.push(s);continue;}
   s.schiff=null;const L=ART[s.art].last;s.menge=s.eingetroffen;if(s.menge<=s.geliefertT){this.verfall(s);continue;}s.weiter='lkw';s.abgang=this.zeit;for(let k=s.verladen;k<s.menge;k+=L)this.vorTor.push({art:'holen',s,menge:L,seit:this.zeit,grund:''});}}
 imSturm(){return !!this.sturm&&this.zeit>=this.sturm.von&&this.zeit<this.sturm.bis;}
 ereignis(){const T=this.zeit;if(this.zuf()<.55){const von=T+720,bis=von+this.zw(150,330);this.sturm={von,bis};this.melde('Sturmwarnung: Ab '+uhr(von)+' stehen die Krane für etwa '+Math.round((bis-von)/60)+' Stunden still.',null,true);this.termin(bis,{art:'sturmende'});}
  else{this.niedrig={bis:T+2.5*1440};this.melde('Niedrigwasser: Neue Schiffe laden 40 % weniger, zahlen aber einen Zuschlag.',null,true);this.termin(this.niedrig.bis,{art:'wasserende'});}
  this.termin(T+this.zw(3,5)*1440,{art:'ereignis'});}

 /* ---------- Ein Zeitschritt ---------- */
 schritt(dt){this.dt=dt;const alt=this.zeit;this.zeit+=dt;const T=this.zeit;
  while(this.termine.length&&this.termine[0].zeit<=T){const t=this.termine.shift();if(t.art=='ereignis')this.ereignis();else if(t.art=='sturmende'){this.sturm=null;this.melde('Der Sturm ist vorbei');}else if(t.art=='wasserende'){this.niedrig=null;this.melde('Der Fluss führt wieder normal Wasser');}else if(t.s.ort!='weg')this.vorTor.push({art:t.art,s:t.s,menge:t.menge,seit:T,grund:''});}
  if(Math.floor(T/60)!=Math.floor(alt/60)){let k=0;for(const x of this.kai)k+=KAI[x.typ].tag;for(const x of this.haeuser)k+=HAUS[x.typ].tag;for(const z of this.zonen)k+=z.geraete.length*200+z.zellen.length*12;k+=this.bahn.geraete.length*200;k+=this.fahrzeuge.filter(v=>v.typ=='intern').length*(this.skills.autonom?70:210);this.buche('Betrieb',-k/24*(this.skills.solar?.8:1));if(this.kredit)this.buche('Zinsen',-this.kredit*.01/24);}
  if(Math.floor(T/3)!=Math.floor(alt/3)){let rein=0;const max=this.skills.einfahrt?5:2,bleibt=[];for(const e of this.vorTor){if(e.s.ort=='weg'||e.art=='bringen'&&!e.s.schiff)continue;if(rein<max&&this.lkwRein(e))rein++;else bleibt.push(e);}this.vorTor=bleibt;}
  for(const S of this.schiffe.slice())this.schiffSchritt(S);
  for(const k of this.kai)this.planeKai(k);this.planeBahn();
  for(const v of this.fahrzeuge)if(v.typ=='intern'&&v.zustand=='frei'&&this.offen.length){const j=this.offen.shift();v.job=j;v.plan=j.plan;this.weiter(v);}
  const reihe=new Map(),belegt=new Map(),TE=16;
  for(const v of this.fahrzeuge){if(v.zustand=='wartet'||v.zustand=='dran'){const e=v.pfad[v.pfad.length-1],n=reihe.get(e)||0;reihe.set(e,n+1);const z=Math.max(0,(v.pfad.length-1)*ZELLE-n*15);v.sicht=v.sicht<z?Math.min(z,v.sicht+TE*dt):z;}
   if(v.zustand!='frei'){const i=Math.max(0,Math.min(v.pfad.length-1,Math.round((v.sicht??v.s)/ZELLE)));v.i=i;v.r=v.pfad[i+1]!==undefined?v.pfad[i+1]-v.pfad[i]:v.pfad[i]-(v.pfad[i-1]??v.pfad[i]);const k=v.pfad[i]*200+v.r;belegt.set(k,(belegt.get(k)||0)+1);}}
  for(const v of this.fahrzeuge.slice()){
   if(v.zustand=='verirrt'){if(v.version!=this.version)this.weiter(v);else this.zaehle('Fahrzeuge finden keinen Weg',v,dt,'Eine Straße fehlt');continue;}
   if(v.zustand!='fahrt')continue;if(v.version!=this.version){this.fahre(v,v.ziel);if(v.zustand!='fahrt')continue;}
   const L=(v.pfad.length-1)*ZELLE,a=v.pfad[v.i],b=v.pfad[v.i+1];let f=1;if(b!==undefined){const r=v.pfad[v.i+2]!==undefined?v.pfad[v.i+2]-b:b-a,n=belegt.get(b*200+r)||0;f=[1,.6,.35,.2][Math.min(n,3)];}
   if(f<.5)this.zaehle('Stau auf der Straße',{zelle:a},dt,'Fahrzeuge behindern sich gegenseitig');
   const i0=Math.floor(v.s/ZELLE);v.s=Math.min(L,v.s+TE*(v.typ=='intern'&&this.skills.autonom?1.25:1)*f*dt);v.sicht=v.s;if(Math.floor(v.s/ZELLE)!=i0){const c=this.feld[v.pfad[Math.floor(v.s/ZELLE)]];if(c)c.verkehr=(c.verkehr||0)+1;}
   if(v.s>=L)this.angekommen(v);}
  for(const st of[...this.kai,...this.zonen,this.bahn])this.station(st,dt);
  const d=Math.exp(-dt/200);for(const[k,e]of this.stau){e.wert*=d;if(e.wert<1.5)this.stau.delete(k);}}
 lauf(min,dt=.25){for(let t=0;t<min;t+=dt)this.schritt(dt);}
 engpaesse(){return[...this.stau].map(([k,e])=>({name:k,...e})).filter(e=>e.wert>8).sort((a,b)=>b.wert-a.wert).slice(0,5);}
 imHafen(){const n={};for(const a in ART)n[a]=0;const p=(s,m)=>n[s.art]+=m;for(const z of this.zonen){if(z.stapel)z.stapel.forEach(s=>s.forEach(x=>p(x,1)));else for(const[s,m]of z.partien)p(s,m);}
  for(const v of this.fahrzeuge)if(v.ladung)p(v.ladung.s,v.ladung.menge);for(const S of this.schiffe)if(S.zustand!='kommt'&&!S.ab)S.anBord.forEach(l=>p(l.s,l.menge));this.bahn.zug.ladung.forEach(l=>p(l.s,l.menge));return n;}

 /* ---------- Speichern: der ganze Objektgraph mit Verweisen ---------- */
 speichern(){const ids=new Map(),out=[],liste=[],ref=v=>{if(v===undefined)return{u:1};if(v===null||typeof v!='object')return v;if(!ids.has(v)){ids.set(v,liste.length);liste.push(v);}return{r:ids.get(v)};};ref(this);
  for(let i=0;i<liste.length;i++){const v=liste[i];if(Array.isArray(v))out.push({a:Array.from(v,ref)});else if(v instanceof Map)out.push({m:[...v].map(([a,b])=>[ref(a),ref(b)])});else{const o={};for(const k in v)if(k[0]!='_')o[k]=ref(v[k]);out.push({o});}}return JSON.stringify({v:1,out});}
 static laden(text){const{v,out}=JSON.parse(text);if(v!=1)throw new Error('Unbekannter Spielstand');const obj=out.map((e,i)=>i==0?Object.create(Hafen.prototype):e.a?[]:e.m?new Map():{}),ref=x=>x!==null&&typeof x=='object'?(x.u?undefined:obj[x.r]):x;
  out.forEach((e,i)=>{const o=obj[i];if(e.a)for(const x of e.a)o.push(ref(x));else if(e.m)for(const[a,b]of e.m)o.set(ref(a),ref(b));else for(const k in e.o)o[k]=ref(e.o[k]);});obj[0]._klang=[];obj[0].heile();return obj[0];}
 /* Ältere Spielstände: eingelagerte Einheiten ohne laufenden Auftrag wieder freigeben */
 verwaist(){const an=new Set();for(const j of this.offen)for(const p of j.plan)an.add(p.s);for(const v of this.fahrzeuge)for(const p of v.plan)an.add(p.s);const l=[];for(const z of this.zonen)if(z.stapel)for(const S of z.stapel)for(const s of S)if(s.gebucht&&!an.has(s))l.push(s);return l;}
 heile(){for(const s of this.verwaist())s.gebucht=false;}
}
const WEITER={lkw:'Lkw',bahn:'Bahn',schiff:'Schiff'};
g.PORTSIM={Hafen,BREIT,TIEF,ZELLE,TOR,GLEIS,X0,ART,LAGER,KAI,HAUS,PREIS,SKILL,STUFEN,WEITER,idx,sp,ze,uhr,zellX,zellZ};
})(typeof window!='undefined'?window:globalThis);
