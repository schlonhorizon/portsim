// Prüft die Simulation ohne Grafik: node test.js
require('./simulation.js');const{Hafen,idx}=globalThis.PORTSIM;const assert=require('assert');
function pruefe(h,n){const i=h.imHafen(),b=h.bilanz;assert.equal(b.container.an-b.container.ab,i.container,n+': Container-Bilanz');assert.equal(b.tonnen.an-b.tonnen.ab,i.tonnen,n+': Tonnen-Bilanz');
 for(const z of h.zonen){assert(z.geplant>=0,n+': geplant');if(z.art=='container')assert(h.inhalt(z)<=h.kapazitaet(z),n+': Kapazität');}}
function lauf(name,saat,bau,tage){const h=new Hafen(saat);bau(h);let max=0;for(let t=0;t<tage*48;t++){h.lauf(30);pruefe(h,name);max=Math.max(max,h.fahrzeuge.length);}
 console.log(name.padEnd(26),'geliefert',h.zahl.fertig,'pünktlich',Math.round(100*h.zahl.puenktlich/Math.max(1,h.zahl.fertig))+'%','Geld',Math.round(h.geld),'Umstapeln',h.umstapler,'Lkw-Zeit',Math.round(h.lkwZeit),'vor Tor',h.vorTor.length,'Schiffe',h.schiffe.map(s=>s.zustand).join(','),'|',h.engpaesse().map(e=>e.name).join(' / '));return h;}
for(const s of[7,21]){
 lauf('nur Kies',s,h=>{},8);
 lauf('Kies + Rheinlinie',s,h=>h.nimmVertrag(1),10);
 const alle=h=>{h.vertraege.forEach(v=>v.ab=null);[1,2,3].forEach(i=>h.nimmVertrag(i));};
 lauf('alles, nichts gebaut',s,alle,10);
 const reich=h=>{alle(h);h.geld=2e6;h.baueKran(16);h.baueKran(18);h.baueZone('schuett',7,2,10,4);h.baueZone('container',14,4,20,6);h.baueZone('container',13,8,21,10);for(let i=0;i<5;i++)h.kaufeZugmaschine();h.zonen.forEach(z=>h.kaufeGeraet(z));h.kaufeGeraet(h.bahn);};
 lauf('alles, ausgebaut',s,reich,10);
 for(const r of['flach','voll','zeit'])lauf('Stapelregel '+r,s,h=>{reich(h);h.zonen.forEach(z=>{if(z.regel){z.regel=r;z.hoehe=4;}});},10);
}
// Umbau im Betrieb
const h=new Hafen(3);h.nimmVertrag(1);h.lauf(900);const v=h.abriss(idx(12,4));h.lauf(300);if(!v)h.setzeStrasse(idx(12,4));h.lauf(3000);pruefe(h,'Umbau');console.log('Umbau ok',v||'Straße weg und wieder da',h.zahl.fertig);
