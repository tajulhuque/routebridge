import fs from 'node:fs/promises';
import path from 'node:path';
import {pathToFileURL} from 'node:url';
import {Presentation,PresentationFile} from '@oai/artifact-tool';
const root='C:/Users/Ehsan/routebridge';
const temp=root+'/.tmp/presentation';
const output=root+'/docs/presentation';
const library='C:/Users/Ehsan/.codex/plugins/cache/openai-primary-runtime/presentations/26.723.12215/skills/presentations/assets/builtin_templates/codex-grid-layout-library/artifact-tool-compose';
const body=(title,description)=>({titleHere:title,titleGoesHere:title,loremIpsumDolorSitAmetConsecteturAdipiscing:description});
const slides=[
{layout:'01',heading:'RouteBridge',time:'0:00–0:35',tokens:{title:'FREIGHT BROKERAGE',title2:'RouteBridge',title3:'One shared workflow for every load.'},script:`Imagine a customer calls and says, “I need a refrigerated truck to pick up tomorrow and deliver the next day.” That sounds like a simple request. But for a freight broker, it opens a chain of decisions: what equipment is required, which carrier can take the load, whether that carrier has accepted, and what happens after delivery. RouteBridge is a transportation management app that brings those decisions together around one shipment record.`},
{layout:'06',heading:'Three parties, different responsibilities',time:'0:35–1:15',tokens:{title:'Three parties, different responsibilities',body1:body('Customer','Requests the movement.\nPays the freight invoice.'),body2:body('Broker','Plans the load.\nCoordinates the agreements.'),body3:body('Carrier','Supplies truck and driver.\nPerforms the movement.'),footer1:'02'},script:`To understand the app, it helps to understand the business. The customer hires the brokerage to arrange transportation. The broker coordinates the shipment, but does not own the truck. The carrier supplies the truck and driver and moves the freight. That means the broker is managing two separate agreements: what the customer will pay, and what the carrier will receive. At the same time, the team needs a clear answer to a very practical question: what needs to happen next on this load?`},
{layout:'17',heading:'One load connects the whole team',time:'1:15–1:55',tokens:{title:'One load connects the whole team',label1:'Plan',label2:'Assign',label3:'Coordinate',body1:body('Operations','Customer, equipment,\nstops and amounts.'),body2:body('Carrier desk','Eligibility, tender\nand acceptance.'),body3:body('Team lead','Shared visibility\nand next actions.'),footer1:'03'},script:`Let’s follow that refrigerated load. An operations coordinator turns the customer request into a shipment plan. The carrier desk then finds capacity and manages the carrier’s response. A team lead uses the dashboard and shipment list to keep track of the work. These are connected tasks, not isolated records. The same shipment carries the plan, its assignment history, and its business context. So when the next person takes over, they can understand the load without rebuilding the story from messages and spreadsheets.`},
{layout:'05',heading:'A clear plan makes a load bookable',time:'1:55–2:40',tokens:{title:'A clear plan makes a load bookable',body1:body('Capture the request','Customer and equipment\nPickup and delivery appointments\nCustomer charge and carrier pay'),body2:body('Make readiness explicit','Save unfinished work as Draft.\nMake a valid plan ready for assignment.\nFind it again with search and filters.'),footer1:'04'},script:`The first workflow is shipment creation. The coordinator enters the customer, selects refrigerated equipment, and adds the pickup and delivery stops in order. They also record the customer charge and carrier pay separately. If details are still missing, the shipment can remain a draft. When the plan meets the requirements, it becomes ready for assignment. That distinction matters: a load should not be offered to a carrier before the operational plan is usable. Search and status filters then help the team find that shipment and work through the appropriate queue.`},
{layout:'06',heading:'An eligible carrier still has to accept',time:'2:40–3:25',tokens:{title:'An eligible carrier still has to accept',body1:body('Check eligibility','Active account.\nValid insurance.\nRequired equipment.'),body2:body('Tender the load','Offer the shipment.\nRecord the response.\nKeep attempt history.'),body3:body('Confirm assignment','Acceptance assigns it.\nRejection or cancellation\nallows another attempt.'),footer1:'05'},script:`Next, the carrier representative needs a carrier who can actually handle the shipment. RouteBridge checks three things: an active account, insurance that has not expired as of the business date, and explicit support for the required equipment. It also explains why a carrier is blocked. But eligibility is only the first question. A tender is an offer; it is not acceptance. The app records tender, accept, reject, and cancel actions separately. If an attempt closes, the team can try another carrier while keeping the history of what happened.`},
{layout:'13',heading:'Other features carry the load through billing',time:'3:25–4:10',tokens:{title:'Other features carry the load through billing',body1:body('Stop execution','Arrival, departure and ordered completion.'),body2:body('Documents','Bills of lading, rate confirmations and POD.'),body3:body('Charges','Separate customer and carrier additions.'),body4:body('Invoicing','Delivery evidence establishes billing readiness.'),footer1:'06'},script:`Other features include stop execution, shipment activity history, document management, additional charges, and invoicing. The business rules remain important throughout. Arriving at a stop is different from completing it, and required stops must finish in sequence. A delivered load also needs proof of delivery before it is ready to invoice. On the financial side, an extra charge can affect the customer and carrier differently. For example, detention might add two hundred fifty dollars to the customer invoice and two hundred dollars to carrier cost. Those are separate amounts, not a single net charge.`},
{layout:'01',heading:'Clear facts. Clear next actions.',time:'4:10–4:40',tokens:{title:'ROUTEBRIDGE',title2:'Clear facts.\nClear next actions.',title3:'A shared operational story,\nfrom request to invoice.'},script:`The central idea of RouteBridge is that every shipment should tell a clear operational story. What did the customer request? Who accepted the work? What has actually happened? And what evidence supports billing? By keeping those facts connected and making the rules explicit, the app helps brokerage staff coordinate their work with fewer assumptions. As you look at the app, keep that refrigerated load in mind: one request, several people, and a shared path from planning through completion.`}
];
await fs.mkdir(output,{recursive:true});
const deck=Presentation.create({slideSize:{width:1280,height:720}});
for(let i=0;i<slides.length;i++){
 const spec=slides[i]; const name='slide-'+spec.layout;
 let code=await fs.readFile(path.join(library,name+'.mjs'),'utf8');
 code=code.replace('import { contentTokens } from "./runtime.mjs";','const contentTokens = {};');
 await fs.writeFile(path.join(temp,name+'.mjs'),code);
 const module=await import(pathToFileURL(path.join(temp,name+'.mjs')).href);
 const slide=module['buildSlide'+spec.layout](deck,spec.tokens);
 slide.background.fill='#FFFFFF';
 // Keep the selected layout hierarchy; repair the source timeline's off-canvas rule.
 for(const shape of slide.shapes.items){
  if(shape.name==='Google-Shape-2259-p159-4')shape.position={left:41.33,top:354.2,width:1197.33,height:0.03};
  if(i>0&&i<6&&['Google-Shape-533-p58-3','Title-10-3','Title-2-3'].includes(shape.name))shape.text.style={fontSize:48};
 }
 slide.speakerNotes.textFrame.setText(`Slide ${i+1} | ${spec.time}\n\n${spec.script}\n\n[Sources]\nRepository: README.md; docs/domain/glossary.md; docs/domain/shipment-lifecycle.md; docs/domain/carrier-eligibility.md; docs/domain/stop-management.md; docs/domain/charges.md; docs/domain/documents-and-invoicing.md.\nRefrigerated-load scenario and dollar amounts are illustrative.\n[/Sources]`);
}
const pptx=await PresentationFile.exportPptx(deck); await pptx.save(output+'/routebridge-introduction.pptx');
await fs.rename(output+'/routebridge-introduction.pptx.inspect.ndjson',temp+'/deck.inspect.ndjson').catch(()=>{});
const text=slides.map((s,i)=>`## Slide ${i+1}: ${s.heading}\n\n${s.time}\n\n${s.script}\n`).join('\n');
const count=slides.reduce((sum,s)=>sum+s.script.split(/\s+/).length,0);
await fs.writeFile(output+'/routebridge-speaking-script.md',`# RouteBridge introduction\n\nSeven slides. Approximately ${count} spoken words; allow 4–5 minutes at a comfortable pace with brief pauses. The script stands alone; no live demo is required.\n\n${text}`);
await fs.writeFile(temp+'/source-notes.txt','Sources: local RouteBridge README and domain documentation. All scenarios are illustrative. No external assets. Selected Codex Grid layouts: 01, 06, 17, 05, 13.');
await fs.writeFile(temp+'/slide-content.json',JSON.stringify(slides,null,2));
for(let i=0;i<deck.slides.items.length;i++){
 const slide=deck.slides.items[i]; const png=await deck.export({slide,format:'png',scale:1});
 await fs.writeFile(temp+`/slide-${i+1}.png`,new Uint8Array(await png.arrayBuffer()));
 const layout=await slide.export({format:'layout'});await fs.writeFile(temp+`/slide-${i+1}.json`,await layout.text());
}
console.log(`Created seven slides and ${count}-word script.`);
