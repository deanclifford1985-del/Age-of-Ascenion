function run(site,plan){
const data={West:[25.6,41.8,360,1366],East:[31.8,49.6,224,912],Poor:[31.8,48.2,144,560]}[site]
const [fund,open,w3,w10]=data, queue=plan.split(' '),cost={Cottage:[80,30],Farm:[120,45],Yard:[140,50],Tower:[95,35],Keep:[360,100]}
let food=0,spent=0,pop=5,cap=5,busy=0,order='',mil=0,drill=0,join=0,s=1,farm=0,yard=0,keep=0,wood=0,log=[],built=[],short=0,berries=180,first=0,latest=0
// One second per step. Stock checkpoints are net of the shed.
for(let t=1;
  t<=600;
  t++){
wood=Math.floor(t<fund?24*t/fund:t<open?0:t<=180?w3*(t-open)/(180-open):w3+(w10-w3)*(t-180)/420)-spent
if(t==Math.ceil(open))log.push([t,'Shed'])
if(t==busy){built.push(order);
  log.push([t,order]);
  if(order=='Cottage')cap+=3;
  if(order=='Farm')farm=1;
  if(order=='Yard')yard=1;
  if(order=='Keep')keep=1}
if(t==join){pop++;
  log.push([t,'Resident '+pop])}
if(t==drill){mil++;
  first=first||t;
  latest=t;
  log.push([t,'Reserve '+mil])}
let harvest=farm ? .7 :Math.min(berries,.6);
  if(!farm)berries-=harvest
food+=harvest-pop/20;
  if(food<-.0001)short++;
  food=Math.max(food,0)
// Construction gets first claim on wood, then training.
if(t>=open&&t>=busy&&queue.length&&wood>=cost[queue[0]][0]){order=queue.shift();
  let [w,d]=cost[order];
  spent+=w;
  wood-=w;
  busy=t+d}
if(t>=join&&pop<cap&&food>=24+(pop+1)*3){food-=24;
  join=t+60}
if(yard&&t>=drill&&mil<(plan.startsWith('Yard')?4:plan.startsWith('Cottage')?2:1)&&pop-4-(plan.startsWith("Yard")?0:1)-mil>0&&wood>=40){if(plan.startsWith('Yard')&&!mil)log.push([t,'Scout leaves']);
  wood-=40;
  spent+=40;
  drill=t+40}
}
return {keep,order,busy,pop,mil,wood,food:Math.floor(food),first,short,log}}
const plans=["Cottage Farm Yard Cottage Tower Keep","Yard Cottage Farm Tower Keep","Tower Farm Cottage Keep Yard"]
for (const plan of plans) for (const site of ['West','East','Poor']) console.log(plan,site,JSON.stringify(run(site,plan)))
