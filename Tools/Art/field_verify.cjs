// Smoke test for all offline selectors and links. No network requests.
// ffprobe counts are verified separately in field_record.py.
const fs=require('node:fs'), vm=require('node:vm'), assert=require('node:assert/strict')
process.chdir("Builds/0.8.12/Review")
const html=fs.readFileSync('index.html','utf8'), code=html.split('<script>')[1].split('</script>')[0]
const elements=new Map(), files=new Set()
function local(s){
 if (s.startsWith('#'))return
 const p=s.startsWith('file:')?new URL(s):s.split('#')[0]
 assert.ok(fs.statSync(p).size>0,s)
 files.add(String(p))
}
class Option{constructor(label,val){this.text=label;this.value=val}}
class Node{
 children=[];selectedIndex=0;
 setAttribute(){}
 set src(s){local(s)}
 set href(s){local(s)}
 append(s){this.children.push(s)}
 add(s){this.append(s)}
 replaceChildren(){this.children=[];this.selectedIndex=0}
 get value(){return this.children[this.selectedIndex].value}
 set value(v){this.selectedIndex=this.children.findIndex(x=>x.value===v);assert(this.selectedIndex>=0)}
 play(){return Promise.resolve()}
 pause(){}
 scrollIntoView(){}
 querySelector(){return this}
}
for(const m of html.matchAll(/ id="([^"]+)"/g))elements.set(m[1],new Node())
for(const m of html.matchAll(/ href="([^"]+)"/g))local(m[1])
const document={getElementById:k=>elements.get(k),createElement:()=>new Node()}
vm.runInNewContext(code+`
assert.equal(places.length,21)
assert.equal(data.chapters.length,21)
assert.equal(data.evening.length,21)
for(let i=0;i<21;i++){
 el('town').selectedIndex=i;el('town').onchange()
 assert.equal(data.chapters[i][3],'PASS')
 assert.equal(data.evening[i][2],'PASS')
 for(const b of el('movies').children)b.onclick()
 for(const f of places[i].r){el('target').value=f;el('target').onchange()}
 for(const f of places[i].views){
  el('angle').value=f;el('angle').onchange();el('day').onclick();el('dusk').onclick()
 }
}
for(const k of ['star','well','valley','bay','prev','next'])el(k).onclick()
`,{Option,document,assert})
console.log('21 sites, matched positions, both suns, selector links',files.size,'including',Array.from(files).filter(f=>f.endsWith('.mp4')).length,'films')
