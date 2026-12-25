// Prüft die Simulation ohne Grafik: node test.js
require('./simulation.js');const{Hafen,ART,idx}=globalThis.PORTSIM;const assert=require('assert');
function pruefe(h,n){const i=h.imHafen();for(const a in ART)assert.equal(h.bilanz[a].an-h.bilanz[a].ab,i[a],n+': Bilanz '+a+' Tag '+h.zeit/1440);
 for(const z of h.zonen){assert(z.geplant>=0,n+': geplant '+z.name);assert(h.inhalt(z)<=h.kapazitaet(z),n+': Kapazität '+z.name);}}
function frei(h,n){assert.equal(h.verwaist().length,0,n+': eingelagert, aber blockiert');}
function zeig(n,h){console.log(n.padEnd(22),'fertig',h.zahl.fertig,JSON.stringify(h.zahl.art),'pünktl.',Math.round(100*h.zahl.puenktlich/Math.max(1,h.zahl.fertig))+'%','Stufe',h.stufe,'Geld',Math.round(h.geld/1000)+'k','umgest.',h.umstapler,'Tor',h.vorTor.length,'Schiffe',h.schiffe.filter(s=>s.zustand!='kommt').map(s=>s.zustand[0]).join(''),'|',h.engpaesse().slice(0,3).map(e=>e.name).join(' / '));}
function lauf(name,saat,bau,tage,opt){const h=new Hafen(saat,opt);bau(h);for(let t=0;t<tage*48;t++){h.lauf(30);pruefe(h,name);frei(h,name);}zeig(name,h);return h;}
const gross=h=>{h.stufe=9;h.geld=9e6;h.kaufeLand(0);h.kaufeLand(1);const S=(c0,r0,c1,r1)=>{for(let r=r0;r<=r1;r++)for(let c=c0;c<=c1;c++)h.setzeStrasse(idx(c,r));};
 S(0,1,13,1);S(33,1,41,1);S(1,1,1,14);S(1,7,23,7);S(12,1,12,14);S(35,1,35,14);S(1,14,46,14);
 for(const c of[14,20,27,30])assert(h.baueKai('kran',c));assert(h.baueKai('rampe',4));assert(h.baueKai('pumpe',8));
 const Z=(...a)=>{const z=h.baueZone(...a);assert(z,'Zone '+a);return z;};
 Z('schuett',19,2,22,4).sorte='Sand';Z('schuett',13,2,14,5).sorte='Schrott';Z('container',25,4,33,6);Z('container',25,8,34,13);Z('container',36,8,45,13);Z('stueck',13,8,17,13);Z('stueck',18,8,23,13);
 Z('auto',2,8,6,13);Z('auto',7,8,11,13);Z('fluessig',2,2,6,3).sorte='Diesel';Z('fluessig',2,5,6,6).sorte='Rapsöl';Z('pax',42,1,46,3);S(36,4,46,4);S(41,4,41,7);
 assert(h.baueHaus('werkstatt',36,5));assert(h.baueHaus('zoll',38,5));for(let i=0;i<16;i++)h.kaufeZugmaschine();for(const z of[...h.zonen,h.bahn]){h.kaufeGeraet(z);h.kaufeGeraet(z);}h.vertraege.forEach((v,i)=>h.nimmVertrag(i));};
for(const s of[7,21,99]){
 lauf('Start',s,()=>{},8);lauf('Kies + Rheinlinie',s,h=>h.nimmVertrag(1),10);
 lauf('groß, alles',s,gross,12);
 lauf('groß, alle Techniken',s,h=>{gross(h);h.punkte=99;for(const k of['kran','spreader','portal','einfahrt','stapel','drohnen','autonom','zug','takt','solar'])assert(h.lerne(k),k);},12);
 lauf('alles, nichts gebaut',s,h=>{h.stufe=9;h.vertraege.forEach((v,i)=>h.nimmVertrag(i));},9);
}
// Speichern und Laden ergibt denselben Hafen
{const a=new Hafen(5);gross(a);a.lauf(4321);const t=a.speichern(),b=Hafen.laden(t);a.lauf(3000);b.lauf(3000);assert.equal(b.speichern().length,a.speichern().length);assert.equal(a.geld,b.geld);assert.equal(a.zahl.fertig,b.zahl.fertig);pruefe(b,'geladen');console.log('Speichern ok, Größe',Math.round(t.length/1024),'KB');}
// Kündigen mitten im Betrieb, Umbau
{const h=new Hafen(3);gross(h);h.lauf(2500);h.vertraege.forEach((v,i)=>h.kuendige(i));for(let i=0;i<300;i++){h.lauf(30);pruefe(h,'gekündigt');}console.log('nach Kündigung übrig',JSON.stringify(h.imHafen()),'Sendungen',h.sendungen.size,'vor Tor',h.vorTor.length);}
