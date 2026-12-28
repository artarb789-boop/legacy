using Legacy;
// Пункт меню или окна. Run возвращает true, если ход потрачен.
sealed record Row(string Title,string Cost,string Reason,Func<Village,bool>? Run){
 public bool Ready=>Run!=null&&Reason=="";
}
sealed record Entry(string Title,string Amount,string Text,Row[] Rows,bool Alien=false,Stack? Item=null);
partial class View {
 // Сторона 0 — вещи героя, 1 — земля рядом. bagRow<0 — выбирается вещь, иначе действие.
 int bagSide,bagPick,bagRow=-1;
 bool bagLore;
 // Вещь, чья история открыта.
 Stack? relic;
 // Открытый сундук. Он занимает правую сторону вместо земли.
 Box? chest;
 const int BagTop=222,BagLine=30,BagSize=7,ActTop=530;
 public void OpenBag(){bagSide=0;bagPick=0;bagRow=-1;bagLore=false;relic=null;chest=null;}
 public void OpenBox(Village v,Box b){OpenBag();chest=b;if(v.Inside(b).Any())bagSide=1;}
 static Entry Lore()=>new("Память мира","","Герой, судьба меча и сердца, доверие деревни.",[new("Открыть","","",_=>false)]);
 // Хозяин чужой вещи и что будет, если её взять.
 static string Claim(Stack s)=>s.Owner==null?"":$" Чужое, хозяин {Property.Name(s.Owner)}: он не купит и не починит.";
 static List<Entry> Inside(Village v,Box b)=>[..v.Inside(b).Select(s=>{
  int n=s.Count,fit=Math.Min(n,v.World.Hero.Fits(s.Id));
  string why=v.Barred(b) is var shut&&shut!=""?shut:fit==0?"Нет места. Сначала что-нибудь положи.":"",take=s.Owner!=null?"Украсть":"Взять",cost=s.Owner!=null?"1 ход, "+v.Watch:"1 ход";
  Row all=new(fit==0||fit==n?take+(n>1?" все "+n:""):$"{take} {fit} из {n}",cost,why,x=>x.Fetch(b,s,n));
  return new Entry(s.Title,"×"+n+(s.Owner!=null?" чужое":""),Items.About(s.Id,s.Quality,s.Wear)+Weight(s.Info)+Claim(s),n>1&&fit!=1?[all,new(take+" одну единицу",cost,why,x=>x.Fetch(b,s,1))]:[all],s.Owner!=null,s);
 })];
 static List<Entry> Stowable(Village v,Box b)=>[..v.World.Hero.Items.OrderBy(s=>Items.Order(s.Id)).ThenByDescending(s=>s.Quality).ThenBy(s=>s.Wear).ThenBy(s=>s.Owner).Select(s=>{
  int n=s.Count;string put=b.Owner!=""?"Вернуть":"Положить";
  Row all=new(put+(n>1?" все "+n:""),"1 ход",v.Unfit(b,s,n),x=>x.Stow(b,s,n));
  return new Entry(s.Title,"×"+n+(s.Owner!=null?" чужое":""),Items.About(s.Id,s.Quality,s.Wear)+Weight(s.Info)+Claim(s),n>1?[all,new(put+" одну единицу","1 ход",v.Unfit(b,s,1),x=>x.Stow(b,s,1))]:[all],s.Owner!=null,s);
 })];
 static List<Entry> Carried(Village v){
  var hero=v.World.Hero;var list=new List<Entry>();
  Row hold=new("Взять в руку",Gain(v,Items.InHand,null),"",x=>x.Wield(null));
  if(v.Armed)list.Add(new("Клинок «Заря»",v.World.Hero.Hand!=null?"":"в руке","Урон 4. Последний владелец: "+v.Origin+".",[..hero.Hand!=null?new[]{hold}:[],new("Положить на землю","1 ход",v.Player==v.Relic?"Здесь лежит сердце.":"",x=>{int turn=x.Turn;x.Drop();return x.Turn!=turn;})]));
  if(v.Carry)list.Add(new("Сердце шагохода","","Его место в колоколе Соль-Дола. Из рук его не выпускают.",[]));
  foreach(var s in hero.Items.OrderBy(s=>Items.Order(s.Id)).ThenByDescending(s=>s.Quality).ThenBy(s=>s.Wear).ThenBy(s=>s.Owner)){
   var (id,q,n,w,o,t)=(s.Id,s.Quality,s.Count,s.Wear,s.Owner,s.Past);
   Row[] rows=[new(n>1?"Положить все "+n:"Положить на землю","1 ход","",x=>x.PutDown(id,q,n,w,o,t))];
   // Изношенные кладут по одной, чтобы хватило места строкам починки.
   if(n>1&&w>0)rows=[new("Положить одну единицу","1 ход","",x=>x.PutDown(id,q,1,w,o,t))];
   else if(n>1)rows=[..rows,new("Положить одну единицу","1 ход","",x=>x.PutDown(id,q,1,0,o,t))];
   string slot=s.Info.Slot,bound=v.Bound(id,q,n,w,o);bool held=slot!=""&&id==hero.Slot(slot)&&(slot!=Items.InHand||hero.Working(id)==s);
   if(bound!="")rows=[..rows.Select((r,i)=>i==0?r with{Reason=bound}:r)];
   if(id==Items.Bandage)rows=[new("Перевязать",$"1 ход, +{Math.Min(hero.Care,10-v.HP)} здоровья"+(hero.Wound?", рана закроется":""),v.Unhealed,x=>x.Treat()),..rows];
   if(w>0&&s.Full>0)rows=[new(s.Info.Mend==Items.Wood?"Починить у горна или верстака":"Починить у горна",v.Quote(s,false),v.Unfixed(s,false),x=>x.Mend(id,q,w,false,o,t)),new("Починить у Брана",v.Quote(s,true),v.Unfixed(s,true),x=>x.Mend(id,q,w,true,o,t)),..rows];
   if(slot==Items.InHand&&!held&&id==hero.Hand)rows=[new("Взять в руку","",s.Broken?"Вещь сломана.":"В руке такая же, она лучше или старее.",null),..rows];
   else if(slot==Items.InHand)rows=[held?new("Убрать из руки",Gain(v,slot,null),"",x=>x.Wield(null)):new("Взять в руку",Gain(v,slot,id),s.Broken?"Вещь сломана.":"",x=>x.Wield(id)),..rows];
   else if(slot!=""&&!held)rows=[new("Надеть",Gain(v,slot,id),"",x=>x.Wear(id)),..rows];
   else if(slot!=""){
    var extra=v.Excess(slot);
    rows=[new("Снять",Gain(v,slot,null),extra.Count>0?"Груз не поместится. Разгрузись.":"",x=>x.Doff(slot)),..extra.Count>0?new[]{new Row("Снять, лишнее на землю","1 ход, "+Village.Listed(extra),"",x=>x.Doff(slot,true))}:[],..rows];
   }
   list.Add(new(s.Title,"×"+n+(!held?o!=null?" чужое":"":slot==Items.InHand?" в руке":" надето"),Items.About(id,q,w)+Weight(s.Info)+Claim(s),rows,o!=null,s));
  }
  list.Add(Lore());return list;
 }
 // Цена действия и перемена показателей до подтверждения.
 static string Gain(Village v,string slot,string? id)=>"1 ход"+(v.Compare(slot,id) is var c&&c!=""?", "+c:"");
 static string Weight(ItemInfo i)=>i.Weight==0?" Не занимает места.":" Место: "+Items.Places(i.Weight)+".";
 static readonly string[] Sides=["под ногами","север","запад","восток","юг"];
 static List<Entry> Around(Village v){
  var list=new List<Entry>();P[] cells=[v.Player,..Village.Dir.Select(d=>v.Player+d)];
  for(int i=0;i<cells.Length;i++){
   P p=cells[i];
   if(p==v.Blade||p==v.Relic)list.Add(new(p==v.Blade?"Клинок «Заря»":"Сердце шагохода",Sides[i],v.Describe(p),[new(v.Verb(p),"1 ход","",x=>x.Use(p))]));
   foreach(var s in v.Piles(p))list.Add(new(s.Title+" ×"+s.Count,Sides[i],Items.About(s.Id,s.Quality,s.Wear)+Weight(s.Info)+Claim(s),Lift(v,s),s.Owner!=null,s));
  }
  return list;
 }
 static Row[] Lift(Village v,Loot s){
  var (p,id,q,n,w,o,t)=(s.At,s.Id,s.Quality,s.Count,s.Wear,s.Owner,s.Past);string grab=o!=null?"Взять чужое: ":"Взять ",cost=o!=null?"1 ход, "+v.Watch:"1 ход";int fit=Math.Min(n,v.World.Hero.Fits(id));
  string far=p.Dist(v.Player)>1?"Встань рядом по прямой.":fit==0?"Нет места. Сначала что-нибудь положи.":"";
  Row all=new(fit==0||fit==n?grab+(n>1?"все "+n:"с земли"):$"{grab}{fit} из {n}",cost,far,x=>x.PickUp(p,id,q,n,w,o,t));
  return n>1&&fit!=1?[all,new(grab+"одну единицу",cost,far,x=>x.PickUp(p,id,q,1,w,o,t))]:[all];
 }
 List<Entry> Side(Village v,int side)=>chest is Box b?side==0?Stowable(v,b):Inside(v,b):side==0?Carried(v):Around(v);
 Entry? Chosen(Village v){
  var list=Side(v,bagSide);
  if(list.Count==0){bagSide=chest==null?0:1-bagSide;list=Side(v,bagSide);}
  if(list.Count==0){bagPick=0;bagRow=-1;return null;}
  bagPick=Math.Clamp(bagPick,0,list.Count-1);
  if(bagRow>=list[bagPick].Rows.Length)bagRow=list[bagPick].Rows.Length-1;
  return list[bagPick];
 }
 bool Perform(Village v){
  if(Chosen(v) is not Entry e||bagRow<0||!e.Rows[bagRow].Ready)return false;
  if(e.Title=="Память мира"&&bagSide==0){bagLore=true;bagRow=-1;return false;}
  bool spent=e.Rows[bagRow].Run!(v);bagRow=-1;return spent;
 }
 // Возвращает (потрачен ход, закрыть окно).
 public (bool spent,bool close) BagKey(Village v,int k){
  if(k==73)return (false,true);
  if(bagLore||relic!=null){bagLore=false;relic=null;return (false,false);}
  if(Chosen(v) is not Entry e)return (false,k==27);
  switch(k){
   case 27:if(bagRow<0)return (false,true);bagRow=-1;break;
   case 72:Recall(v);break;
   case 13:if(bagRow>=0)return (Perform(v),false);if(e.Rows.Length>0)bagRow=0;break;
   case 87 or 38:if(bagRow>0)bagRow--;else if(bagRow<0)bagPick--;break;
   case 83 or 40:if(bagRow>=0)bagRow++;else bagPick++;break;
   case 65 or 37:case 68 or 39:if(bagRow<0){int to=k is 65 or 37?0:1;if(Side(v,to).Count>0){bagSide=to;bagPick=0;}}break;
  }
  Chosen(v);return (false,false);
 }
 void Recall(Village v){if(Chosen(v)?.Item is Stack s&&v.History(s).Count>0)relic=s;}
 int Scroll(int side)=>side==bagSide?Math.Max(0,bagPick-BagSize+1):0;
 public (bool spent,bool close) BagClick(Village v,int x,int y,bool right){
  if(x<244||x>1036||y<93||y>703)return (false,!right);
  if(bagLore||relic!=null){bagLore=false;relic=null;return (false,false);}
  int side=x<640?0:1,at=(y-BagTop)/BagLine;
  if(y>=BagTop&&at<BagSize){
   int pick=at+Scroll(side);
   if(pick<Side(v,side).Count){bagSide=side;bagPick=pick;bagRow=right&&Chosen(v)?.Rows.Length>0?0:-1;}
   return (false,false);
  }
  if(!right&&y>=460&&y<488&&x>=590){Recall(v);return (false,false);}
  at=(y-ActTop)/BagLine;
  if(!right&&y>=ActTop&&at<(Chosen(v)?.Rows.Length??0)){bagRow=at;return (Perform(v),false);}
  bagRow=-1;return (false,false);
 }
 void DrawBag(Village v){
  if(bagLore){int ly=185;foreach(var l in Bag(v))ly=Wrap(284,ly,l,705,18,Paper)+19;Text(284,656,"Esc   К вещам",16,Green);return;}
  if(relic is Stack past){
   Text(284,168,past.Title,22,Gold);int ly=Wrap(284,204,Items.About(past.Id,past.Quality,past.Wear)+(past.Quality>0?" Качество: добротное.":" Качество: обычное."),704,16,Muted)+16;
   foreach(var l in v.History(past))ly=Wrap(284,ly,l,704,16,Paper)+10;
   Text(284,656,"Esc   К вещам",16,Green);return;
  }
  var hero=v.World.Hero;var e=Chosen(v)??new Entry("","","",[]);
  Text(284,160,$"Груз {Items.Places(hero.Used)} / {v.Room}",18,hero.Used>=v.Room*2?Red:Paper);Text(420,160,"Монеты "+hero.Money,18,Gold);
  string On(string slot)=>hero.Slot(slot) is string id?Items.Info(id).Name.Split(' ')[^1].ToLower():"пусто";
  Text(560,162,$"Рука: {(hero.Hand!=null?On(Items.InHand):v.Weapon.ToLower())}    Корпус: {On(Items.OnBody)}    Спина: {On(Items.OnBack)}",16,Paper,440);
  Text(284,194,"ПРИ СЕБЕ",14,Gold);Text(652,194,chest==null?"НА ЗЕМЛЕ РЯДОМ":chest.Owner!=""?"ЧУЖОЕ ИМУЩЕСТВО":chest.Site is Site own&&own.Holder!=v.Id?v.Ownerless(own)?"СКЛАД БЕЗ ХОЗЯИНА":"СКЛАД ПРЕЖНЕГО ГЕРОЯ":"ЛЕЖИТ В ЯЩИКЕ",14,chest?.Owner is null or ""?Gold:Red);R(640,196,1,238,Edge);
  for(int side=0;side<2;side++){
   var list=Side(v,side);int left=side==0?284:652,from=Scroll(side);
   for(int i=from;i<Math.Min(list.Count,from+BagSize);i++){
    int y=BagTop+(i-from)*BagLine;bool on=side==bagSide&&i==bagPick;
    if(on){R(left-8,y,348,BagLine-2,Edge);if(bagRow<0)R(left-8,y,3,BagLine-2,Gold);}
    Text(left,y+4,list[i].Title,16,list[i].Alien?Red:on?Paper:Muted,230);Text(left+240,y+4,list[i].Amount,16,Muted,96);
   }
   if(list.Count>from+BagSize)Text(left,BagTop+BagSize*BagLine,"Ниже ещё "+(list.Count-from-BagSize),14,Muted);
   if(list.Count==0)Text(left,BagTop+4,"Пусто",16,Muted);
  }
  R(284,452,704,1,Edge);Text(284,464,e.Title,18,e.Alien?Red:Gold,300);
  if(e.Item is Stack made&&v.Maker(made) is var by&&by!=""){Text(600,466,by,16,Muted,280);if(v.History(made).Count>0){Text(892,466,"H",16,Gold);Text(914,466,"История",16,Green);}}
  Wrap(284,490,e.Text,704,16,Muted);
  for(int i=0;i<e.Rows.Length;i++){
   var a=e.Rows[i];int y=ActTop+i*BagLine;
   if(i==bagRow){R(276,y,720,BagLine-2,Edge);R(276,y,3,BagLine-2,Gold);}
   Text(284,y+4,a.Title,16,a.Ready?Paper:Muted,300);Text(600,y+4,a.Reason==""?a.Cost:a.Reason,16,a.Reason==""?Green:Red,390);
  }
  Text(284,656,bagRow<0?"Стрелки   Выбор      Enter   Действия      Esc   Закрыть":"Стрелки   Выбор      Enter   Выполнить      Esc   Назад",16,Green);
 }
 // Стопки на земле. Рисуются поверх клетки и не мешают проходу.
 void Pile(int x,int y,IEnumerable<Loot> items){
  var list=items.Take(3).ToList();
  for(int n=0;n<list.Count;n++){
   int u=x+(list.Count==1?9:list.Count==2?1+n*18:n*11),w=y+(list.Count==3&&n==1?6:14);
   void B(int a,int b,int c,int d,int color)=>R(u+a,w+b,c,d,color);
   switch(list[n].Id){
    case Items.Wood:for(int i=0;i<3;i++){int b=i==2?0:8,a=i==2?3:i*3;B(a-1,b+i%2*7,21,8,0x1b120c);B(a,b+1+i%2*7,17,6,0x8f5e37);B(a+2,b+2+i%2*7,12,1,0xb98350);B(a+16,b+1+i%2*7,4,6,0xe0b980);}break;
    case Items.Ore:B(0,8,21,13,0x14181a);B(4,3,13,8,0x14181a);B(1,9,19,11,0x59636a);B(5,4,11,7,0x7b868c);B(3,11,5,4,0xd08442);B(11,7,4,3,0xe09a55);B(13,14,5,4,0xc06f35);break;
    case Items.Board:for(int i=0;i<3;i++){B(i*2-1,14-i*6,21,6,0x1b120c);B(i*2,15-i*6,19,4,0xc4925a);B(i*2+2,16-i*6,13,1,0x94683c);}break;
    case Items.Club:for(int i=0;i<18;i++){int t=i<7?3:i<12?5:7;B(1+i-t/2,19-i-t/2,t+2,t+2,0x1b120c);}for(int i=0;i<18;i++){int t=i<7?2:i<12?4:6;B(2+i-t/2,20-i-t/2,t,t,i%5==4?0x7a4d2a:0x9a6538);}break;
    case Items.Axe:for(int i=0;i<18;i++)B(1+i,19-i,5,5,0x1b120c);for(int i=0;i<18;i++)B(2+i,20-i,3,3,0x9a6538);B(10,-2,12,12,0x14181a);B(11,-1,10,10,0xa9b7bc);B(11,-1,3,10,0xe6f0f1);break;
    case Items.Vest:B(2,3,18,18,0x14181a);B(0,5,22,7,0x14181a);B(3,4,16,16,0x8a4f3a);B(1,6,20,5,0x8a4f3a);B(8,4,6,4,0x3a2018);for(int i=0;i<3;i++)B(4+i*6,9,1,10,0xc98a5e);B(3,13,16,1,0xc98a5e);break;
    case Items.Pack:B(3,1,15,20,0x1b120c);B(4,2,13,18,0x7d6a3e);B(4,2,13,7,0xa48c55);B(9,8,3,4,Gold);B(5,14,11,5,0x5f5030);break;
    case Items.Cloth:B(1,7,20,13,0x2b2a26);B(2,8,18,11,0xc9bfa2);B(2,12,18,2,0x9d947a);B(14,8,2,11,0xe6dec6);break;
    case Items.Bandage:B(2,7,18,13,0x2b2a26);B(3,8,16,11,0xe6dec6);B(9,9,4,9,0xb8503c);B(6,12,10,3,0xb8503c);break;
    case Items.Coin:B(2,12,15,8,0x3f2f0d);B(3,13,13,6,Gold);B(6,7,13,8,0x3f2f0d);B(7,8,11,6,0xf3cb74);B(10,9,4,2,0xfff3c8);break;
    default:B(1,5,19,15,0x1b120c);B(2,6,17,13,0xa98a5e);break;
   }
  }
 }
}
