// Exercise every route selector and confirm the referenced media exist offline.
// This validates the script and its files, leaving actual playback to the browser.
const fs=require('node:fs'), vm=require('node:vm'), assert=require('node:assert')
process.chdir('Builds/0.8.10/Review')
const html=fs.readFileSync('index.html','utf8'), linked=new Set(), map=new Map()
function file(f){
  if(f.startsWith('#'))return
  assert.ok(fs.existsSync(f)&&fs.statSync(f).size>0,f)
  linked.add(f)
}
function check(markup){
  for(const item of markup.matchAll(/(?:src|href)="([^"]+?)"/g))file(item[1])
}
class Option { constructor(text,value){this.text=text;this.value=value} }
class Node {
  children=[]
  selectedIndex=0
  setAttribute(){}
  append(b){this.children.push(b)}
  add(b){this.append(b)}
  set value(v){this.selectedIndex=this.children.findIndex(b=>b.value===v);assert.ok(this.selectedIndex>=0)}
  get value(){return this.children[this.selectedIndex].value}
  replaceChildren(){this.children=[];this.selectedIndex=0}
  set innerHTML(m){check(m)}
  set src(f){file(f)}
  play(){return Promise.resolve()}
  pause(){}
}
for(const item of html.matchAll(/ id="([^"]+)"/g))map.set(item[1],new Node)
let document={createElement:()=>new Node,getElementById:id=>map.get(id)}
for(let key of ['Lane','Cafe','Leaves','Square'])map.get('reference').add(new Option(key,key))
check(html.split('<script>')[0]);check(fs.readFileSync('results.html','utf8'))
let code=html.split('<script>')[1].split('</script>')[0]
vm.runInNewContext(code+`
if(places.length!==21 || movies.length!==20)throw Error('Incomplete gallery')
for(let i=0;i<21;++i){
 jump.selectedIndex=i;jump.onchange();walk.ontimeupdate()
 s.selectedIndex=i;s.onchange()
 for(let j=0;j<a.children.length;j++){
   a.selectedIndex=j;a.onchange()
   el('dark').onclick();el('light').onclick()
 }
}
el('routes').children.forEach(b=>b.onclick())
for(let i=0;i<4;i++){el('reference').selectedIndex=i;home()}
`,{document,Option})
for(let sub of ['old','new','people']){
 for(let name of fs.readdirSync(sub))if(name.endsWith('.png'))assert.ok(linked.has(sub+'/'+name),'Unlinked '+sub+'/'+name)
}
console.log('Unique local links',linked.size,'including',Array.from(linked).filter(s=>s.endsWith('.mp4')).length,'movies')
