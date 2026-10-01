"""Render an offline interactive expected/actual architecture comparison."""
import html
import os
import json
import sys
from pathlib import Path

out = Path(sys.argv[1])
comparison = json.loads((out/'comparison.json').read_text())
items=[]
for snapshot, data in comparison.items():
    graph=json.loads((out/(snapshot+'-method-graph.json')).read_text())
    methods={m['id']:m for m in graph['methods']}
    for row in data['importers']:
        bypasses=[]
        for b in row['directRoleBypasses']:
            method=methods[b['target']]
            bypasses.append({**b,'label':method['type'].split('.')[-1]+'.'+method['name']})
        item={k:row[k] for k in ['importer','file','line','executorPathFound','roleBindings','manualTraceSites','rules','resolvedExecutorDefinitions']}
        item['snapshot']=snapshot
        item['bypasses']=bypasses
        item['manualOutputs']=[]
        if not row['executorPathFound']:
            root_index=next(i for i,m in enumerate(graph['methods']) if m['id']==row['entryMethod'])
            for role in ['ShapeTarget','ProjectResult']:
                binding=next(b for b in row['roleBindings'] if b['role']==role)
                constructors=[e for e in graph['calls'] if e[0]==root_index and e[2]=='construct' and graph['methods'][e[1]].get('type')==binding['outputType']]
                if constructors:
                    e=max(constructors,key=lambda e:e[4])
                    item['manualOutputs'].append({'role':role,'label':'new '+binding['outputType'].split('.')[-1],'file':graph['files'][e[3]],'line':e[4]})
        items.append(item)
items.sort(key=lambda i:(not bool(i['rules']),i['snapshot'],i['importer']))
roles=['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
expected=['來源集合 batch','驗證各來源與形式','依介面組合情境規則物件','整理同一目標 schema','形成完整 write plan','一次交易提交','投影 outcome']
repo = next(parent for parent in out.resolve().parents if (parent/'src/cli/src').is_dir())
source_base = os.path.relpath(repo, out.resolve()).replace(os.sep, '/') + '/'
payload=json.dumps({'items':items,'roles':roles,'expected':expected,'sourceBase':source_base},ensure_ascii=False).replace('</','<\\/')
page='''<!doctype html><html lang="zh-Hant"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>七階段 Seed：預期與實際架構</title>
<style>body{font:16px system-ui,sans-serif;color:#172b4d;background:#f6f8fb;margin:24px}main{max-width:1200px;margin:auto}h1{font-size:25px;margin-bottom:8px}select{max-width:100%;padding:9px;font-size:15px;border:1px solid #aebccc;border-radius:5px}p{line-height:1.6}.panel{background:white;border:1px solid #d6deea;border-radius:8px;padding:16px;margin-top:16px}.svgwrap{overflow-x:auto}svg{min-width:950px;width:100%;font:14px system-ui}svg .card{cursor:pointer}svg .card:hover rect{stroke-width:3}pre{white-space:pre-wrap;overflow-wrap:anywhere;font-size:13px}a{color:#1558b0}.red{color:#b3261e}small{color:#53667f}</style>
<main><h1>七階段 Seed：預期與實際架構</h1><p>預期：七個 role 由 Seed 編排，generic batch 與情境物件可組合。實際：Roslyn 解析的方法呼叫、泛型 definition binding 與公共 importer 路徑。點選節點可查看證據。</p>
<label>選擇 snapshot / importer：<select id="select"></select></label><p id="status"></p>
<div class="panel svgwrap"><svg id="diagram" viewBox="0 0 1080 975" role="img" aria-label="預期與實際架構對照"></svg></div>
<div class="panel"><strong>節點與來源證據</strong><pre id="detail">點選任一節點。</pre><a id="source"></a></div>
<div class="panel"><strong>判讀範圍</strong><p>紅色：公共入口繞過 Seed；綠色：找到 Seed 呼叫與對應 definition binding。binding / dispatch 不等於直接 C# call。圖以 role 順序呈現；來源集合可由 stage 的泛型輸入／輸出承接。找到路徑不代表所有 runtime branch 已驗收；interface / delegate 不會被虛構為已執行的實作。</p><p><a href="README.md">審查結果</a> · <a href="architecture-diagrams.md">Mermaid 圖</a> · <a href="importer-comparison.csv">43 個 importer 對照</a></p></div></main>
<script>const data=PAYLOAD;
const sel=document.querySelector('#select'),svg=document.querySelector('#diagram'),detail=document.querySelector('#detail'),source=document.querySelector('#source');
const NS='http://www.w3.org/2000/svg';
function el(tag,attrs={},text){const n=document.createElementNS(NS,tag);for(const [k,v] of Object.entries(attrs))n.setAttribute(k,v);if(text!==undefined)n.textContent=text;return n}
function evidence(info){detail.textContent=JSON.stringify(info,null,2);source.textContent='';source.removeAttribute('href');if(info.file){source.textContent=info.file+':'+info.line;source.href=data.sourceBase+info.file+(info.line?'#L'+info.line:'');if(data.items[Number(sel.value)].snapshot==='main')source.href='https://github.com/NYUopendata/udb/blob/5721e860781df84e69cd148a3e68ab864658c24d/'+info.file+(info.line?'#L'+info.line:'');}}
function text(x,y,content,size=14){svg.append(el('text',{x,y,'font-size':size},content))}
function arrow(x,y1,y2,color){svg.append(el('path',{d:`M${x} ${y1} L${x} ${y2-7}`,stroke:color,'stroke-width':2,fill:'none'}));svg.append(el('path',{d:`M${x-5} ${y2-12} L${x} ${y2-5} L${x+5} ${y2-12}`,stroke:color,'stroke-width':2,fill:'none'}))}
function card(x,y,title,subtitle,extra,fill,stroke,info){const g=el('g',{'class':'card'});g.append(el('rect',{x,y,width:460,height:78,rx:7,fill,stroke,'stroke-width':1.5}));g.append(el('text',{x:x+14,y:y+24,'font-weight':600},title));g.append(el('text',{x:x+14,y:y+47,'font-size':13},subtitle));if(extra)g.append(el('text',{x:x+14,y:y+66,'font-size':12,fill:'#53667f'},extra));g.addEventListener('click',()=>evidence(info));svg.append(g)}
data.items.forEach((item,i)=>{const o=document.createElement('option');o.value=i;o.textContent=(item.snapshot==='student'?'學生分支':'主線')+' / '+item.importer.split('.').at(-1)+(item.rules.length?' — 架構旁路':'');sel.append(o)});
function draw(){const item=data.items[Number(sel.value)];svg.replaceChildren();const bypass=!item.executorPathFound;
document.querySelector('#status').textContent=bypass?'已確認：公共 importer 未使用已存在的七階段 Seed，直接處理與提交。':'已解析到 Seed executor，且 Execute 的 definition argument 與七階段 binding 對應。這是編排路徑檢查。';document.querySelector('#status').className=bypass?'red':'';
text(35,30,'預期：Seed 擁有七階段執行權威',19);text(565,30,'實際：'+item.importer.split('.').at(-1),17);
card(35,48,'Importer → Seed executor','單一編排權威；失敗停止與 step status','每個 stage 以泛型 batch 與介面組裝','#e6f4ea','#188038',{kind:'expected',invariant:'公共入口委派給七階段 Seed'});
card(565,48,bypass?'Importer 自行選 sheet／迴圈／合併':'Importer → Pipeline.Import → Seed.Execute',bypass?'未呼叫 Seed；現有 definition 與實際入口分離':'泛型 definition 的實際參數已比對',bypass?'紅色節點呈現 importer 手動處理與 source 位置':'點選下方節點查看實際 stage / input / output',bypass?'#fce8e6':'#e6f4ea',bypass?'#c5221f':'#188038',item);
for(let i=0;i<7;i++){const role=data.roles[i],y=155+i*107,binding=item.roleBindings.find(b=>b.role===role);if(i===0){arrow(265,126,y,'#188038');arrow(795,126,y,bypass?'#c5221f':'#188038')}else{arrow(265,y-29,y,'#188038');arrow(795,y-29,y,bypass?'#c5221f':'#188038')}
card(35,y,(i+1)+'. '+role,data.expected[i],i===2?'情境差異放在 stage 實作／介面組合內':'七個 role 固定；資料型別可承載來源集合','#e6f4ea','#188038',{kind:'expected',role,interface:'I'+role+'Stage<TInput,TOutput>'});
if(bypass){const b=item.bypasses.find(b=>b.roles.includes(role)),manual=item.manualOutputs.find(m=>m.role===role);const info=b||manual||{role,note:'公共入口未走 Seed'};card(565,y,(i+1)+'. '+role+'：未經 stage',b?b.label:manual?manual.label:'importer 手動處理',b?(b.static?'static helper；':'instance / interface call；')+'L'+b.line:manual?'直接建立 DTO；L'+manual.line:'沒有 Seed step execution 證據','#fce8e6','#c5221f',info)}else{card(565,y,(i+1)+'. '+role,binding.stageType.split('.').at(-1),'definition binding；L'+binding.line,'#e6f4ea','#188038',binding)}}
text(35,941,'實線順序是 role 對照視圖；方法與 binding 證據請點選節點。',13);text(35,963,bypass?'七階段 definition 已存在，但不在這個公共 Import 路徑上。':'此 importer 未命中本次五項編排旁路規則；其他正確性仍需驗收。',13);evidence(item)}
sel.value=Math.max(0,data.items.findIndex(item=>item.snapshot==='student'&&item.importer.endsWith('.StatForeignStudentStatisticsImporter')));sel.addEventListener('change',draw);draw();</script></html>'''.replace('PAYLOAD',payload).replace('境外学生','境外學生')
(out/'comparison.html').write_text(page)
print('offline comparison rendered for',len(items),'importers')
