using Legacy;
void Check(bool x,string msg){if(!x)throw new Exception(msg);Console.WriteLine("OK · "+msg);}
var a=World.New(17,3,0);
var b=World.Load(a.Save());
a.Attack(0); b.Attack(0,false);
Check(a.Here.Guard==-1 && a.Towns[1].News[0]==null,"no instant defence or omniscient towns");
a.Tick(); b.Tick();
Check(a.Here.Guard==0 && b.Here.Guard==-1 && b.Towns.All(t=>t.News[0]==null),"witness vs no witness");
Check(a.Towns[1].News[0]?.Confidence==1 && a.Towns[2].News[0]==null,"one hop only");
var money=a.Hero.Money;a.Attack(0);Check(a.Hero.Money==money,"counter stops repeated raid");
a.Tick();a.Tick();a.Tick();
Check(a.Towns[1].Guard==0 && a.Towns[2].Guard==-1,"reliable report travels and weakens");
for(int i=0;i<25;i++)a.Tick();
Check(a.Towns.All(t=>t.Guard<0),"forgetting");
var c=World.New(12,3,0); c.Here.Iron=0;c.Attack(1);c.Tick();
Check(c.Here.Guard<0,"defence requires ore");
c.Work();Check(c.Here.Guard==1,"iron supplied by player");
var d=World.New(43,3,0);d.Travel(d.Key.Place);d.Search();d.Work();d.Retire("Эйра",4);
Check(d.Lives[0].Habits[3]==2 && d.Key.Owner==0 && d.Hero.Money==0,"former smith works, owns relic, no wallet inheritance");
d.Work();Check(d.Meet(0) && d.Hero.Learned[2]==2,"paid lesson from previous self");
var e=World.Load(d.Save());
for(int i=0;i<730;i++){d.Tick();e.Tick();}
Check(d.Save()==e.Save(),"identical timeline after reload");
Check(d.Key.Owner<0 && d.Search() && d.Key.History.Count==4,"rediscovery after death and provenance");
var f=World.New(99,3,0);f.Attack(1);f.Retire("Лин",4);
Check(f.Lives[0].Place!=0 && f.Here.Guard==1,"former raider reacts to local defence");
var g=World.New(98,3,0,0);var h=World.New(98,3,0,6);
for(int i=0;i<23;i++){g.Tick();h.Tick();}
Check(g.Towns[8].LastMonth==12 && h.Towns[8].LastMonth==23,"far economy sleeps");
for(int i=0;i<9;i++){g.Settle(i);h.Settle(i);}
g.Radius=6;Check(g.Save()==h.Save(),"lazy and eager settlement equivalent");
long months=0;
for(int n=0;n<100;n++){
 var w=World.New(n,2+n%9,300,n%3);
 for(int i=0;i<12;i++){
  w.Work();w.Attack(i%3);w.Retire("Жизнь "+i,40);
 }
 months+=w.Month;
 if(w.Towns.Any(t=>t.Iron<0 || t.Wealth<0 || t.Population<1) || w.Lives.Any(l=>l.Money<0))throw new Exception("bad state "+n);
}
Check(true,$"100 worlds · {months} months · 1200 retirements");
var v=Village.New();
void Go(int index,int n){for(int i=0;i<n;i++)if(!v.Step(Village.Dir[index]))throw new Exception("blocked at "+v.Player+" toward "+index+" hp="+v.HP);}
Go(0,4);Go(1,1);v.Use(Village.Table);
Check(v.Armed&&v.Wanted&&v.Thefts==1,"witness sees theft");
for(int i=0;i<30&&v.HP>0;i++)v.Wait();
Check(v.HP==0&&v.Sword==v.Player&&v.Graves.Count==1,"death leaves sword");
v.Next();
Check(!v.Armed&&v.Id==1&&!v.Wanted&&v.World.Lives[0].Died>=0,"new life");
v=Village.New();Go(1,10);Go(3,2);v.Use(Village.Mine);Go(0,2);Go(2,9);Go(0,4);v.Use(Village.Table);
Check(v.Armed&&!v.Wanted,"ore trade from spawn");
v.Next();var former=v.Folks.Single(x=>x.Role=="old");
v.Player=former.At+Village.Dir[3];v.Use(former.At);Check(v.Armed&&v.TakenBy<0,"former hero passes blade");
v=Village.New();v.Player=new(15,14);v.Ore=1;v.Use(Village.Table);Go(3,4);
for(int i=0;i<55&&v.Player.X<42;i++)v.Step(Village.Dir[2]);
Check(v.Player.X==42&&v.HP>0,"crossing and wolf combat");
Go(0,1);v.Use(Village.Ruins);Go(3,1);
for(int i=0;i<40&&v.Player.X>20;i++)v.Step(Village.Dir[1]);
Go(3,1);v.Use(Village.Altar);
Check(v.Restored,"return heart to village");
var saved=System.Text.Json.JsonSerializer.Serialize(v);
var again=System.Text.Json.JsonSerializer.Deserialize<Village>(saved)!;
Check(again.Player==v.Player&&again.Restored&&again.Armed&&again.Turn==v.Turn,"restore village");
v=Village.New();v.Player=new(15,14);
for(int j=0;j<51;j++)v.Wait();
v.Use(Village.Table);
Check(v.Armed&&!v.Wanted,"unseen theft");
// Память Брана. Герой переставляется вплотную к собеседнику, чтобы не зависеть от маршрутов.
Village Thief(){var x=Village.New();x.Player=new(15,14);x.Use(Village.Table);return x;}
void Beside(Village x,Being a)=>x.Player=Village.Dir.Select(q=>a.At+q).First(q=>Village.Open(q)&&x.At(q)==null);
string[] Talk(Village x,string role){
 var a=x.Folks.First(n=>n.Role==role);Beside(x,a);int from=x.Journal.Count;
 if(!x.Use(a.At))throw new Exception("no talk with "+role);
 return x.Journal.Skip(from).ToArray();
}
bool Says(string[] lines,string part)=>lines.Any(l=>l.StartsWith("Бран:")&&l.Contains(part));
List<Memory> Mind(Village x,string role)=>x.Folks.First(n=>n.Role==role).Memories;
// Сохранение прежней версии: без личной памяти, при необходимости со строкой SmithMemory.
string OldJson(Village x,string? smith){
 var o=System.Text.Json.Nodes.JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(x))!.AsObject();
 foreach(var n in o["Folks"]!.AsArray())n!.AsObject().Remove("Memories");
 if(smith!=null)o["SmithMemory"]=System.Text.Json.Nodes.JsonNode.Parse(smith);
 return o.ToJsonString();
}
Village FromJson(string s)=>System.Text.Json.JsonSerializer.Deserialize<Village>(s)!;
Village Reload(Village x)=>System.Text.Json.JsonSerializer.Deserialize<Village>(System.Text.Json.JsonSerializer.Serialize(x))!;
v=Village.New();
Check(!Says(Talk(v,"smith"),"кража")&&Mind(v,"smith").Count==0,"no theft, no memory");
v=Village.New();v.Wait();v.Wait();v.Player=new(15,14);v.Use(Village.Table);
Check(v.Wanted&&Mind(v,"smith").Count==1&&Mind(v,"smith")[0].Life==0&&Mind(v,"smith")[0].Turn==2&&Mind(v,"smith")[0].Closed<0,"seen theft remembered by life and turn");
Check(!Says(Talk(v,"smith"),"кража"),"no reminder during chase");
int trust=v.World.Here.Trust,stolen=v.Thefts;
var back=Talk(v,"guard");
Check(back[0]=="Ты вернул меч. Стражник отступил."&&v.Sword==Village.Table&&!v.Wanted&&Mind(v,"smith")[0].Closed==4,"return through guard remembered");
v=Reload(v);var said=Talk(v,"smith");
Check(Says(said,"твоих рук")&&Says(said,"ты возвращаешь")&&!Says(said,"не вернулся")&&Says(said,"Принеси руду"),"same hero reminded of theft and return after reload");
Check(v.World.Here.Trust==trust&&v.Thefts==stolen&&v.HP>0,"memory adds no penalty");
v.Ore=1;said=Talk(v,"smith");
Check(v.Legal&&v.Ore==0&&Says(said,"Мы в расчёте")&&!Says(said,"твоих рук"),"trade works for remembered thief");
v.Next();said=Talk(v,"smith");
Check(Says(said,"Вор — Ивар, не ты")&&Says(said,"мне вернули")&&!Says(said,"твоих рук"),"new hero hears of returned sword");
v=Thief();v.Drop();
Check(v.Wanted&&Mind(v,"smith")[0].Closed<0,"dropping sword is not a return");
Talk(v,"guard");Check(v.Wanted&&Mind(v,"smith")[0].Closed<0,"empty hands return nothing");
v.Next();v=Reload(v);said=Talk(v,"smith");
Check(v.Id==1&&Says(said,"Вор — Ивар, не ты")&&Says(said,"не вернулся")&&!Says(said,"твоих рук"),"new hero not accused after reload");
v=Thief();v.Heart=null;v.Player=Village.Altar+Village.Dir[3];v.Use(Village.Altar);
said=Talk(v,"smith");
Check(!v.Wanted&&v.Armed&&Says(said,"твоих рук")&&Says(said,"не вернулся"),"pardon is not a return");
v=Village.New();v.Player=new(15,14);
for(int j=0;j<51;j++)v.Wait();
v.Use(Village.Table);said=Talk(v,"smith");
Check(v.Armed&&Mind(v,"smith").Count==0&&!Says(said,"кража"),"secret theft stays unknown");
v.Next();Check(!Says(Talk(v,"smith"),"кража"),"secret theft unknown to next life");
var legacy=OldJson(Thief(),null);
Check(!legacy.Contains("SmithMemory")&&!legacy.Contains("Memories"),"legacy save has no memory field");
v=FromJson(legacy);
Check(v.Wanted&&v.Armed&&Mind(v,"smith").Count==0,"legacy save loads");
Talk(v,"guard");Check(!v.Wanted&&v.Sword==Village.Table&&!Says(Talk(v,"smith"),"кража"),"legacy chase ends without invented memory");
// Две смены героя. Один сценарий проходит с загрузкой после каждой смены и без неё.
Village Lives(bool secret,bool reload){
 var x=Village.New();x.Player=new(15,14);
 if(secret)for(int i=0;i<51;i++)x.Wait();
 x.Use(Village.Table);
 string kind=(secret?"secret":"seen")+(reload?" with reload":" without reload");
 if(!x.Armed||x.Wanted==secret)throw new Exception("bad start "+kind);
 if(!secret)Talk(x,"guard");
 int trust=x.World.Here.Trust,thefts=x.Thefts;
 for(int life=1;life<=2;life++){
  x.Next();if(reload)x=Reload(x);
  var lines=Talk(x,"smith");
  if(x.Id!=life||x.Wanted||Says(lines,"твоих рук"))throw new Exception("blamed life "+life+" "+kind);
  if(Says(lines,"Вор — Ивар, не ты")==secret||Says(lines,"мне вернули")==secret||Says(lines,"кража")==secret)throw new Exception("wrong story for life "+life+" "+kind);
  if(x.World.Here.Trust!=trust||x.Thefts!=thefts)throw new Exception("penalty for life "+life+" "+kind);
 }
 return x;
}
string Json(Village x)=>System.Text.Json.JsonSerializer.Serialize(x);
var plain=Lives(false,false);var loaded=Lives(false,true);
Check(Mind(loaded,"smith").Count==1&&Mind(loaded,"smith")[0] is {Life:0,Turn:0,Closed:>=0}&&loaded.World.Lives[0].Name=="Ивар","two heirs hear about first life only");
Check(Json(plain)==Json(loaded),"same memory after two lives with and without reload");
plain=Lives(true,false);loaded=Lives(true,true);
Check(Mind(loaded,"smith").Count==0&&loaded.TakenBy==0,"secret theft stays secret for two heirs");
Check(Json(plain)==Json(loaded),"same secret after two lives with and without reload");
// Бран напоминает о событии один раз каждой жизни.
void Steal(Village x){x.Folks.First(n=>n.Role=="smith").At=new(13,13);x.Player=new(15,14);x.Use(Village.Table);}
v=Thief();Talk(v,"smith");
Check(v.Wanted&&Mind(v,"smith")[0].Heard.Count==0,"chase talk does not spend reminder");
Talk(v,"guard");said=Talk(v,"smith");var next=Talk(v,"smith");
Check(said.Count(l=>l.Contains("кража меча"))==1&&Says(said,"ты возвращаешь")&&!Says(said,"снова"),"theft and return told in one line");
Check(!Says(next,"кража")&&Says(next,"Принеси руду"),"second talk keeps only usual line");
v=Reload(v);Check(!Says(Talk(v,"smith"),"кража"),"no repeat after reload");
Steal(v);Check(v.Wanted&&Mind(v,"smith").Count==2,"second seen theft is a new event");
Talk(v,"guard");said=Talk(v,"smith");
Check(said.Count(l=>l.Contains("кража меча"))==1&&Says(said,"снова твоих рук")&&Says(said,"ты возвращаешь"),"repeated theft told as repeated");
Check(!Says(Talk(v,"smith"),"кража"),"older theft is not replayed");
v.Player=new(15,14);v.Folks.First(n=>n.Role=="smith").At=new(22,18);v.Use(Village.Table);
Check(v.Armed&&!v.Wanted&&Mind(v,"smith").Count==2&&!Says(Talk(v,"smith"),"кража"),"secret theft does not renew reminder");
v.Next();v.World.Hero.Name="Ивар";v=Reload(v);said=Talk(v,"smith");
Check(Says(said,"снова кража меча")&&Says(said,"не ты")&&!Says(said,"твоих рук"),"namesake heir told apart by life id");
v=Reload(v);Check(!Says(Talk(v,"smith"),"кража"),"heir hears it once");
v.Next();Check(Says(Talk(v,"smith"),"не ты")&&!Says(Talk(v,"smith"),"кража"),"each next heir hears it once");
v=Thief();Talk(v,"guard");v.Next();Talk(v,"smith");v.TakenBy=-1;v.Sword=Village.Table;Steal(v);Talk(v,"guard");said=Talk(v,"smith");
Check(Mind(v,"smith").Count==2&&Says(said,"твоих рук")&&!Says(said,"снова")&&!Says(Talk(v,"smith"),"Вор"),"own theft outranks earlier thief and hides him after");
v=Thief();Talk(v,"guard");Talk(v,"smith");
var older=OldJson(v,"""[{"Life":0,"Turn":0,"Returned":1}]""");
Check(older.Contains("SmithMemory")&&!older.Contains("Heard"),"older save has no heard list");
v=FromJson(older);
Check(Says(Talk(v,"smith"),"твоих рук")&&!Says(Talk(v,"smith"),"кража"),"older save reminds once more");
// Личная память: Бран помнит кражу, Лев помнит, как принял меч, Яра не знает ничего.
bool Lev(string[] lines,string part)=>lines.Any(l=>l.StartsWith("Лев:")&&l.Contains(part));
Village Returned(){var x=Thief();Talk(x,"guard");return x;}
foreach(var order in new[]{new[]{"smith","guard"},new[]{"guard","smith"}}){
 v=Returned();
 Check(!Lev(v.Journal.ToArray(),"возвращаешь")&&Mind(v,"guard").Count==1&&Mind(v,"guard")[0] is {Kind:"return",Life:0},"return itself keeps usual line, "+order[0]+" first");
 var told=order.SelectMany(r=>Talk(v,r)).ToArray();
 Check(Says(told,"твоих рук")&&Lev(told,"ты возвращаешь")&&Lev(told,"Есть руда"),"each tells own side, "+order[0]+" first");
 told=order.SelectMany(r=>Talk(v,r)).ToArray();
 Check(!Says(told,"кража")&&!Lev(told,"возвращаешь"),"nobody repeats, "+order[0]+" first");
}
v=Reload(v);Check(!Lev(Talk(v,"guard"),"возвращаешь"),"guard does not repeat after reload");
Steal(v);Check(!Lev(Talk(v,"villager"),"меч")&&Mind(v,"guard").Count==1,"second chase gives guard nothing new");
Talk(v,"guard");int latest=Mind(v,"guard")[1].Turn;said=Talk(v,"guard");
Check(said.Count(l=>l.Contains("возвращаешь"))==1&&Lev(said,"ход "+latest+":")&&!Lev(Talk(v,"guard"),"возвращаешь"),"guard tells latest return once");
v.Next();v.World.Hero.Name="Ивар";v=Reload(v);said=Talk(v,"guard");
Check(Lev(said,"Имя помню — Ивар. К тебе вопросов нет")&&!Lev(said,"ты возвращаешь"),"heir hears name without blame");
Check(!Lev(Talk(v,"guard"),"вернули")&&Says(Talk(v,"smith"),"не ты"),"guard talk does not spend smith memory");
Check(Mind(v,"villager").Count==0&&!Talk(v,"villager").Any(l=>l.Contains("меч")||l.Contains("клинок")),"villager knows nothing");
void Ignorant(Village x,string why)=>Check(!x.Wanted&&Mind(x,"guard").Count==0&&!Lev(Talk(x,"guard"),"возвращаешь"),"guard knows no return: "+why);
v=Village.New();v.Player=new(15,14);for(int i=0;i<51;i++)v.Wait();v.Use(Village.Table);Ignorant(v,"secret theft");
v=Thief();v.Next();Ignorant(v,"chase only");
v=Thief();v.Drop();Talk(v,"guard");v.Next();Ignorant(v,"dropped sword");
v=Thief();v.Heart=null;v.Player=Village.Altar+Village.Dir[3];v.Use(Village.Altar);Ignorant(v,"bell pardon");
v=FromJson(OldJson(Returned(),"""[{"Life":0,"Turn":0,"Returned":1,"Heard":[0]}]"""));
Check(Mind(v,"smith").Count==1&&Mind(v,"smith")[0] is {Kind:"theft",Life:0,Turn:0,Closed:1}&&Mind(v,"guard").Count==0,"old memory moves to smith only");
Check(!Says(Talk(v,"smith"),"кража")&&!Lev(Talk(v,"guard"),"возвращаешь"),"migration keeps heard mark, invents nothing for guard");
v=Reload(Reload(v));
Check(Mind(v,"smith").Count==1&&!Json(v).Contains("SmithMemory"),"one source of memory after repeated saves");
v.Next();Check(Says(Talk(v,"smith"),"Вор — Ивар, не ты"),"migrated memory reaches heir");
// Топор и рубка.
int Lvl(Village x,string id)=>x.World.Hero.Level(id);
P forge=new(12,10);
var trees=Enumerable.Range(0,Village.W*Village.H).Select(n=>new P(n%Village.W,n/Village.W)).Where(p=>Village.Tile(p)=='T'&&!Village.Edge(p)&&Village.Dir.Any(q=>Village.Open(p+q))).ToArray();
void Near(Village x,P p)=>x.Player=Village.Dir.Select(q=>p+q).First(q=>x.Passable(q)&&x.At(q)==null);
bool Cut(Village x,P p){Near(x,p);return x.Use(p);}
// Отказ не тратит ход и ничего не меняет, кроме строки в журнале.
bool Refused(Village x,P p){
 int turn=x.Turn,ore=x.Ore,wood=x.World.Hero.Wood,stumps=x.Stumps.Count,lines=x.Journal.Count;
 return !x.Use(p)&&x.Turn==turn&&x.Ore==ore&&x.World.Hero.Wood==wood&&x.Stumps.Count==stumps&&x.Journal.Count==lines+1;
}
Village Smithed(){var x=Village.New();foreach(var n in x.Folks)if(n.Role=="wolf")n.Hp=0;x.Ore=1;x.Player=new(12,11);x.Use(forge);return x;}
v=Village.New();v.Player=new(12,11);
Check(v.Nearby()==forge&&Refused(v,forge)&&!v.World.Hero.Axe,"forge without ore refuses for free");
Near(v,trees[0]);Check(Refused(v,trees[0])&&v.Journal[^1].Contains("топор"),"tree without axe explains tool");
v=Village.New();Go(1,10);Go(3,2);v.Use(Village.Mine);Go(0,2);Go(2,9);Go(0,4);
Check(v.Ore==1&&v.Nearby()==Village.Table,"ore route still leads to sword table");
Go(1,2);
for(int i=0;i<40&&v.At(new(12,12)) is not null;i++)v.Wait();
Go(1,1);Go(0,3);int before=v.Turn;
Check(v.Player==new P(12,11)&&v.Use(forge)&&v.World.Hero.Axe&&v.Ore==0&&v.Turn==before+1&&v.Sword==Village.Table&&!v.Armed,"axe forged on foot, sword untouched");
v.Ore=1;Check(Refused(v,forge),"second axe costs nothing");
v.Player=new(15,14);v.Use(Village.Table);
Check(v.Armed&&v.Legal&&v.World.Hero.Axe,"ore still trades for sword beside axe");
v=Village.New();v.Player=new(6,20);Check(v.Use(Village.Mine)&&v.Use(Village.Mine)&&v.Use(Village.Mine)&&v.Ore==3&&Refused(v,Village.Mine),"ore fills three places");v.Ore=0;Check(v.Use(Village.Mine),"mine stays after ore is spent");
v=Smithed();var edge=new P(0,17);v.Player=new(1,17);
Check(Refused(v,edge)&&v.TileAt(edge)=='T',"map edge cannot be cut");
v.Player=new(16,18);var far=trees.First(p=>p.Dist(v.Player)>1);int still=v.Turn;
Check(!v.Use(far)&&v.Turn==still&&v.Stumps.Count==0,"no cutting from afar");
var tree=trees[0];
Check(!v.Passable(tree)&&!v.World.Hero.Skills.ContainsKey(Skills.Woodcutting),"refusals teach nothing");
Check(Cut(v,tree)&&v.Turn==still+1&&v.World.Hero.Wood==1&&v.TileAt(tree)=='s'&&v.Passable(tree)&&v.Describe(tree)=="Низкий пень"&&Village.Tile(tree)=='T',"tree becomes passable stump");
Check(!v.Use(tree)&&v.World.Hero.Wood==1,"stump gives nothing more");
int dir=Enumerable.Range(0,4).First(i=>v.Player+Village.Dir[i]==tree);
Check(v.Step(Village.Dir[dir])&&v.Player==tree,"player walks over stump");
v=Reload(v);Check(v.World.Hero.Skills[Skills.Woodcutting] is {Practice:0,Exp:5}&&v.World.Hero.Axe&&v.World.Hero.Wood==1&&v.TileAt(tree)=='s',"axe, wood, stump and experience survive reload");
Cut(v,trees[1]);v=Reload(v);
Check(Lvl(v,Skills.Woodcutting)==1&&v.World.Hero is {Yield:2,Wood:2},"second tree raises woodcutting");
Near(v,trees[2]);Check(v.Describe(trees[2]).EndsWith("+1, места только на 1")&&v.Use(trees[2])&&v.World.Hero.Wood==3&&v.Journal[^1].Contains("на 1 вместо 2"),"bonus without room is told and gives one");
Near(v,trees[3]);Check(v.Describe(trees[3]).EndsWith("сумка полна")&&Refused(v,trees[3]),"base load is three");
v.World.Hero.Wood=0;Check(v.Use(trees[3])&&v.World.Hero.Wood==2,"woodcutting gives two");
v.World.Hero.Progress(Skills.Athletics).Practice=2;Cut(v,trees[4]);Cut(v,trees[5]);
Near(v,trees[6]);Check(v.World.Hero.Wood==5&&Refused(v,trees[6]),"athletics carries five");
v.Next();v=Reload(v);
Check(!v.World.Hero.Axe&&v.World.Hero is {Wood:0,Skills.Count:0,Load:3,Yield:1}&&v.Stumps.Count==6,"heir starts empty, clearing stays");
Check(v.World.Lives[0] is {Axe:true,Wood:5,Load:5,Yield:2},"former life keeps its progress");
v.Ore=1;v.Player=new(12,11);v.Use(forge);Cut(v,trees[6]);Check(v.World.Hero.Wood==1&&v.World.Hero.Skills[Skills.Woodcutting].Exp==5,"heir learns anew");
v.Next();Check(v.World.Hero.Skills.Count==0&&v.World.Lives[1].Skills[Skills.Woodcutting].Exp==5&&v.World.Lives[0].Yield==2,"three lives keep separate skills");
v=Smithed();Cut(v,trees[0]);v.HP=1;v.Folks[1].At=new(16,18);v.Player=new(16,19);v.Wanted=true;v.Wait();
before=v.World.Hero.Skills[Skills.Woodcutting].Exp;Check(v.HP==0&&!v.Use(trees[1])&&v.World.Hero.Skills[Skills.Woodcutting].Exp==before,"dead hero learns nothing");
v.Next();Check(v.Stumps.Count==1&&!v.World.Hero.Axe,"clearing survives death");
// Волк идёт к герою напрямую только через срубленное дерево.
var gap=trees.First(p=>Village.Open(p+new P(-1,0))&&Village.Open(p+new P(1,0))&&!Village.House(p+new P(1,0)));
foreach(bool cut in new[]{false,true}){
 v=Smithed();v.World.Hero.Axe=true;if(cut)v.Stumps.Add(gap);
 var beast=v.Folks.First(n=>n.Role=="wolf");beast.Hp=5;beast.At=gap+new P(-1,0);v.Player=gap+new P(1,0);v.Turn=0;v.Wait();
 Check((beast.At==gap)==cut,cut?"NPC path uses stump":"NPC path avoids tree");
}
var plainOld=System.Text.Json.Nodes.JsonNode.Parse(Json(Smithed()))!.AsObject();plainOld.Remove("Stumps");
foreach(var life in plainOld["World"]!["Lives"]!.AsArray())foreach(var key in new[]{"Axe","Wood","Items","Skills","Stats"})life!.AsObject().Remove(key);
v=FromJson(plainOld.ToJsonString());
Check(v.Stumps.Count==0&&v.World.Hero is {Axe:false,Wood:0,Skills.Count:0,Load:3,Stats.Strength:8},"save before axe loads empty");
// Переправа из настила.
// Путь героя по проходимым клеткам без постоянного моста, с ожиданием встречных.
bool Trek(Village x,Func<P,bool> goal){
 for(int guard=0;guard<400&&x.HP>0;guard++){
  if(goal(x.Player))return true;
  var prev=new Dictionary<P,P>{{x.Player,x.Player}};var todo=new Queue<P>();todo.Enqueue(x.Player);P? end=null;
  while(end==null&&todo.TryDequeue(out var p))foreach(var q in Village.Dir.Select(k=>p+k)){
   if(!x.Passable(q)||x.TileAt(q)=='+'||x.At(q)!=null||!prev.TryAdd(q,p))continue;
   if(goal(q)){end=q;break;}
   todo.Enqueue(q);
  }
  if(end is not P n){x.Wait();continue;}
  while(prev[n]!=x.Player)n=prev[n];
  x.Step(new(n.X-x.Player.X,n.Y-x.Player.Y));
 }
 return false;
}
bool Fell(Village x){
 var wood=trees.Where(p=>x.TileAt(p)=='T'&&p.X<Village.River(p.Y)).ToHashSet();
 return Trek(x,p=>Village.Dir.Any(k=>wood.Contains(p+k)))&&x.Use(Village.Dir.Select(k=>x.Player+k).First(wood.Contains));
}
int row=Enumerable.Range(22,10).First(y=>Village.Open(new(Village.River(y)-2,y))&&Village.Open(new(Village.River(y)+2,y)));
P west=new(Village.River(row)-2,row),east=new(Village.River(row)+2,row),right=new(1,0);
P[] wet=[west+right,west+right+right,east+new P(-1,0)];
Village AtRiver(int wood){var x=Smithed();x.World.Hero.Wood=wood;x.Player=west;x.Facing=default;return x;}
v=AtRiver(0);
Check(wet.All(p=>v.TileAt(p)=='~'&&!v.Passable(p))&&v.Nearby()==wet[0]&&v.Verb(wet[0])=="Положить настил · 1 древесина","water shows cost before action");
Check(Refused(v,wet[0])&&v.Planks.Count==0,"no wood, no plank, no turn");
v=AtRiver(3);Check(Refused(v,wet[1])&&v.Planks.Count==0,"no plank from afar");
still=v.Turn;Check(v.Use(v.Nearby()!.Value)&&v.Turn==still+1&&v.World.Hero.Wood==2&&v.TileAt(wet[0])=='n'&&v.Passable(wet[0])&&v.Describe(wet[0])=="Настил"&&Village.Tile(wet[0])=='~',"plank costs one wood and one turn");
Check(Refused(v,wet[0])&&v.Planks.Count==1,"repeated click is free");
Check(v.Step(right)&&v.Nearby()==wet[1],"on plank E aims forward");
v.Step(new(0,-1));Check(v.Player==wet[0]&&v.Nearby()==wet[0]+new P(0,-1),"blocked step turns aim");
v.Step(right);Check(v.Use(v.Nearby()!.Value)&&v.Step(right)&&v.Use(wet[2])&&v.World.Hero.Wood==0&&v.Step(right)&&v.Step(right)&&v.Player==east,"bridge built from its own end");
v=AtRiver(3);v.Player=new(Village.River(18),18);v.Facing=right;
Check(v.Nearby()==null&&!v.Use(v.Player+right)&&v.TileAt(v.Player+right)=='+'&&v.World.Hero.Wood==3,"old bridge is not replaced");
Check(!v.Use(new(16,18))&&v.Planks.Count==0,"land is not replaced");
v=AtRiver(3);v.Folks[2].At=west+new P(0,1);v.Facing=right;Check(v.Nearby()==v.Folks[2].At,"person outranks water");
v.Folks[2].At=new(12,20);v.Sword=west;Check(v.Nearby()==west,"sword outranks water");
v=AtRiver(1);v.Use(wet[0]);v=Reload(v);
Check(v.Planks.SetEquals([wet[0]])&&v.TileAt(wet[0])=='n',"unfinished bridge survives reload");
// Полный путь одного героя: жила, горн, лес, река, другой берег.
v=Village.New();foreach(var n in v.Folks)if(n.Role=="wolf")n.Hp=0;
Check(Trek(v,p=>p.Dist(Village.Mine)==1)&&v.Use(Village.Mine)&&Lvl(v,Skills.Mining)==1&&Trek(v,p=>p.Dist(forge)==1)&&v.Use(forge)&&Lvl(v,Skills.Smithing)==1,"ore and axe teach own skills");
while(v.World.Hero.Wood<3&&Fell(v)){}
Check(v.Stumps.Count==3&&Lvl(v,Skills.Woodcutting)==1&&Trek(v,p=>p==west),"three trees load the bag");
v.Use(wet[0]);Check(Lvl(v,Skills.Athletics)==1&&v.Room==4&&Lvl(v,Skills.Carpentry)==0,"full load at river teaches athletics");
v.Step(right);v.Use(wet[1]);Check(v.World.Hero.Skills[Skills.Athletics].Exp==0,"half load teaches no athletics");
v.Step(right);v.Use(wet[2]);Check(Lvl(v,Skills.Carpentry)==1&&Trek(v,p=>p==east)&&v.World.Hero.Wood==0&&v.Planks.Count==3,"mine to far bank without old bridge");
v=Smithed();v.Player=Village.Spawn;
for(int i=0;i<3;i++){Fell(v);var next1=wet[i];Trek(v,p=>p.Dist(next1)==1);v.Use(next1);if(i<2)Trek(v,p=>p==Village.Spawn);}
Check(v.Planks.Count==3&&Trek(v,p=>p==east),"bridge finished in three trips without skill");
v.Next();v=Reload(v);
Check(v.Planks.SetEquals(wet)&&v.World.Hero.Wood==0&&Trek(v,p=>p==east),"heir crosses same bridge");
v=AtRiver(1);v.Use(wet[0]);v.HP=1;v.Folks[1].At=west+new P(0,1);v.Wanted=true;v.Wait();
Check(v.HP==0&&!v.Use(wet[1]),"dead hero builds nothing");
v.Next();Check(v.Planks.Contains(wet[0]),"plank survives death");
foreach(bool built in new[]{false,true}){
 v=AtRiver(0);if(built)foreach(var p in wet)v.Planks.Add(p);
 var beast=v.Folks.First(n=>n.Role=="wolf");beast.Hp=5;beast.At=east;v.Turn=0;v.Wait();
 Check((beast.At==wet[2])==built,built?"NPC path uses planks":"NPC path avoids water");
}
plainOld=System.Text.Json.Nodes.JsonNode.Parse(Json(Smithed()))!.AsObject();plainOld.Remove("Planks");plainOld.Remove("Facing");
v=FromJson(plainOld.ToJsonString());Check(v.Planks.Count==0&&wet.All(p=>v.TileAt(p)=='~'),"save before planks adds nothing");
// Развитие через практику.
string Grown(Village x)=>System.Text.Json.JsonSerializer.Serialize(x.World.Hero.Skills);
v=AtRiver(0);string calm=Grown(v);
v.Use(wet[0]);v.Use(wet[1]);v.Wait();v.Describe(wet[0]);v.Nearby();v.Step(new(-1,0));v.Ore=v.Room;v.Player=new(12,11);v.Use(forge);v.Player=new(6,20);v.Use(Village.Mine);v=Reload(v);
Check(Grown(v)==calm,"refusal, look, wait, walk and reload teach nothing");
v=AtRiver(3);v.Use(wet[0]);
Check(v.World.Hero.Skills.Keys.ToHashSet().SetEquals([Skills.Smithing,Skills.Carpentry,Skills.Athletics])&&v.World.Hero.Skills[Skills.Carpentry].Exp==4,"skills grow apart");
var plainer=new Progress();var reader=new Progress{Theory=2};
plainer.Train(4,3);reader.Train(4,3);Check(plainer.Exp==4&&reader.Exp==6&&reader.Practice==0,"theory ahead only speeds practice");
plainer.Train(6,3);Check(plainer is {Practice:1,Theory:1,Exp:0},"practice pulls theory up");
var scholar=new Life();scholar.Progress(Skills.Woodcutting).Learn(30);
Check(scholar.Skills[Skills.Woodcutting] is {Theory:2,Practice:0}&&scholar.Yield==1,"theory alone gives no bonus");
reader=new();for(int i=0;i<100;i++)reader.Train(10,2);
Check(reader is {Practice:2,Exp:0}&&reader.Train(10,2)==0&&reader.Train(30,3)==1,"simple work has ceiling, harder work continues");
reader=new();for(int i=0;i<1000;i++){reader.Train(10,99);reader.Learn(10);}
Check(reader is {Practice:10,Theory:10,Exp:0,Study:0},"levels stop at ten");
Check(new Progress().Train(0,3)==0&&new Progress().Learn(-5)==0,"empty lesson gives nothing");
Check(Skills.All.Select(k=>k.Id).Distinct().Count()==Skills.All.Length&&Skills.All.All(k=>k.Exp>0&&k.Cap is >0 and <=Progress.Max),"skill registry is sane");
Check(new Life{Stats=new(){Strength=12}}.Load==5&&new Life{Stats=new(){Strength=1}}.Load==1,"strength sets load");
// Сохранения с разовым выбором навыка: прежние поля вместо новых.
Village Chosen(string skill,int wood){
 var x=Smithed();x.Stumps.Add(trees[0]);x.Planks.Add(wet[0]);x.World.Hero.Wood=wood;
 var json=System.Text.Json.Nodes.JsonNode.Parse(Json(x))!.AsObject();var hero=json["World"]!["Lives"]![0]!.AsObject();
 hero.Remove("Skills");hero.Remove("Stats");hero["Felled"]=true;hero["Skill"]=skill;
 return FromJson(json.ToJsonString());
}
v=Chosen("strength",5);Check(v.World.Hero is {Load:5,Yield:1,Wood:5,Axe:true}&&v.Stumps.Count==1&&v.Planks.Count==1,"old strength keeps five places");
v=Chosen("carpentry",1);Check(v.World.Hero is {Load:3,Yield:2,Wood:1}&&Cut(v,trees[1])&&v.World.Hero.Wood==3,"old carpentry keeps two wood");
Check(!Json(v).Contains("Felled")&&!Json(v).Contains("\"Skill\"")&&Grown(Reload(Reload(v)))==Grown(v),"choice migrates once");
v.Next();v=Reload(v);Check(v.World.Hero.Yield==1&&v.World.Lives[0].Yield==2,"migrated skill stays with its life");
v=Chosen("",1);Check(v.World.Hero.Skills[Skills.Woodcutting] is {Practice:0,Exp:5},"unspent point becomes felling experience");
// Создание героя.
v=Village.New();v.World.Hero.Begin(new());
Check(Json(v)==Json(Village.New())&&v.World.Hero is {Job:"Странник",Skills.Count:0,Load:3,Boost:50,Traits.Count:0},"quick start is plain wanderer");
var sets=Enumerable.Range(0,16).Select(n=>Origins.Traits.Where((_,i)=>(n>>i&1)==1).Select(t=>t.Id).ToArray()).Where(Origins.Allowed).ToArray();
Check(sets.Length==3&&sets.Length==Origins.TraitSets.Length&&Origins.TraitSets.All(Origins.Allowed)&&Origins.Allowed([Origins.StrongBack,Origins.SlowLearner])&&Origins.Allowed([Origins.QuickLearner,Origins.WeakBack]),"only none or good with bad");
Check(!Origins.Allowed([Origins.StrongBack,Origins.WeakBack])&&!Origins.Allowed([Origins.QuickLearner,Origins.SlowLearner])&&!Origins.Allowed([Origins.StrongBack,Origins.StrongBack])&&!Origins.Allowed([Origins.StrongBack,"other"]),"opposites, doubles and unknown traits refused");
Check(Origins.Professions.Select(k=>k.Id).Concat(Origins.Backgrounds.Select(k=>k.Id)).Concat(Origins.Traits.Select(k=>k.Id)).Distinct().Count()==Origins.Professions.Length+Origins.Backgrounds.Length+Origins.Traits.Length,"origin ids are unique");
Life Born(Build k)=>Village.New(k).World.Hero;
Check(Born(new("smith","smithy")).Skills[Skills.Smithing] is {Practice:1,Theory:2,Exp:0}&&Born(new("smith")).Skills[Skills.Smithing] is {Practice:1,Theory:1},"background theory comes after profession");
var mixed=Born(new("miner","sawmill"));
Check(mixed.Skills.Count==2&&mixed.Skills[Skills.Mining] is {Practice:1,Theory:1}&&mixed.Skills[Skills.Carpentry] is {Practice:0,Theory:1}&&mixed.Load==3,"background gives no practice");
Check(Born(new("woodcutter")).Yield==2&&Born(new("wanderer","unknown",Origins.StrongBack,Origins.SlowLearner)) is {Load:4,Boost:25}&&Born(new("wanderer","unknown",Origins.QuickLearner,Origins.WeakBack)) is {Load:2,Boost:100},"origin effects are exact");
Progress Ahead(int boost,int exp){var k=new Progress{Theory=2};k.Train(exp,3,boost);return k;}
Check(Ahead(100,4).Exp==8&&Ahead(50,4).Exp==6&&Ahead(25,4).Exp==5&&Ahead(25,1).Exp==2&&Ahead(100,1).Exp==2,"traits change only speed-up, small gains stay");
var level=new Progress();level.Train(4,3,100);Check(level.Exp==4,"quick learner needs theory ahead");
// Недопустимый выбор и предпросмотр не трогают мир.
v=AtRiver(2);v.Use(wet[0]);string held=Json(v);
Check(!v.Next(new("king"))&&!v.Next(new("miner","unknown",Origins.StrongBack))&&Json(v)==held,"bad choice changes nothing");
var preview=new Life();preview.Begin(new("smith","smithy"));Check(v.Heir=="Мира"&&Json(v)==held,"preview changes nothing");
// Добровольная смена: два тёзки с разными биографиями и одна деревня.
string first=Grown(v);int clock=v.Turn;v.Stumps.Add(trees[0]);
Check(v.Next(new("miner","mining_town",Origins.StrongBack,Origins.SlowLearner))&&v.Turn==clock&&v.World.Lives.Count==2&&v.World.Hero.Name=="Мира","choice begins one life");
Check(v.Planks.Contains(wet[0])&&v.Stumps.Contains(trees[0])&&System.Text.Json.JsonSerializer.Serialize(v.World.Lives[0].Skills)==first&&v.World.Lives[0].Job=="Странник","village and former life stay");
string born=Grown(v);v=Reload(Reload(v));
Check(Grown(v)==born&&v.World.Hero is {Job:"Шахтёр",Background:"mining_town",Load:4,Boost:25}&&v.World.Hero.Skills[Skills.Mining] is {Practice:1,Theory:2},"reload adds no bonus");
v.Next(new("carpenter"));
Check(v.World.Hero is {Job:"Плотник",Load:3,Traits.Count:0}&&!v.World.Hero.Skills.ContainsKey(Skills.Mining)&&v.World.Lives[1].Job=="Шахтёр","two changes in a row keep biographies apart");
var elder=v.Folks.Last(n=>n.Role=="old");
Check(v.Describe(elder.At).EndsWith("прежний герой, шахтёр"),"former hero shows profession");
for(int i=0;i<6;i++)v.Next(new(i%2==0?"smith":"woodcutter"));
Check(v.World.Lives[0].Name=="Ивар"&&v.World.Hero.Name=="Ивар 2"&&v.World.Lives[0].Job=="Странник"&&v.World.Hero.Job=="Лесоруб","namesakes have own origins");
// Гибель: отмена выбора не воскрешает, новая жизнь одна.
v=AtRiver(0);v.HP=1;v.Folks[1].At=west+new P(0,1);v.Wanted=true;v.Wait();
Check(v.HP==0&&!v.Next(new("king"))&&v.HP==0&&v.World.Lives.Count==1&&v.Next(new("smith"))&&v.HP==10&&v.World.Lives.Count==2&&v.Graves.Count==1,"death ends in one chosen life");
// Старый JSON без биографии.
v=Smithed();plainOld=System.Text.Json.Nodes.JsonNode.Parse(Json(v))!.AsObject();
foreach(var life in plainOld["World"]!["Lives"]!.AsArray())foreach(var key in new[]{"Profession","Background","Traits"})life!.AsObject().Remove(key);
Check(Json(FromJson(plainOld.ToJsonString()))==Json(v),"save without biography stays neutral");
// Любой допустимый герой сам строит переправу.
foreach(var job in Origins.Professions)foreach(var past in Origins.Backgrounds)foreach(var set in Origins.TraitSets){
 v=Village.New(new(job.Id,past.Id,set));foreach(var n in v.Folks)if(n.Role=="wolf")n.Hp=0;
 bool done=Trek(v,p=>p.Dist(Village.Mine)==1)&&v.Use(Village.Mine)&&Trek(v,p=>p.Dist(forge)==1)&&v.Use(forge);
 for(int trip=0;done&&v.Planks.Count<3&&trip<3;trip++){
  while(v.World.Hero.Wood<v.Room&&v.World.Hero.Wood<3)if(!Fell(v)){done=false;break;}
  while(done&&v.World.Hero.Wood>0&&v.Planks.Count<3){var spot=wet[v.Planks.Count];done=Trek(v,p=>p.Dist(spot)==1)&&v.Use(spot);}
 }
 if(!done||!Trek(v,p=>p==east))throw new Exception($"no bridge: {job.Id} {past.Id} {string.Join("+",set)}");
}
Check(true,"all sixty origins cross the river");
// Южная слобода.
HashSet<P> Reach(Func<P,bool> open){
 var seen=new HashSet<P>{Village.Spawn};var todo=new Queue<P>(seen);
 while(todo.TryDequeue(out var p))foreach(var q in Village.Dir.Select(k=>p+k))if(open(q)&&seen.Add(q))todo.Enqueue(q);
 return seen;
}
bool By(HashSet<P> seen,P p)=>Village.Dir.Any(k=>seen.Contains(p+k));
Being Master(Village x)=>x.Folks.Single(n=>n.Role=="sawyer");
bool Lesson(Village x){var m=Master(x);Beside(x,m);return x.Use(m.At);}
Progress Craft(Village x)=>x.World.Hero.Progress(Skills.Carpentry);
var walk=Reach(Village.Open);var bank=Reach(p=>Village.Open(p)&&Village.Tile(p)!='+');
P roomA=new(21,38),roomB=new(21,42);
Check(By(walk,Village.New().Folks.Last().At)&&walk.Contains(roomA)&&walk.Contains(roomB)&&By(walk,Village.Gate)&&By(walk,Village.Saw)&&By(walk,Village.Sign),"start reaches master, both homes and gate");
Check(bank.Any(p=>p.Y>40)&&bank.All(p=>p.X<Village.River(p.Y)),"south gives no free river crossing");
Check(Enumerable.Range(0,Village.W).All(x=>Village.Edge(new(x,Village.H-1))&&!Village.Open(new(x,Village.H-1)))&&!Village.Open(Village.Gate)&&!Village.Edge(new(20,34)),"border moved south and gate is shut");
v=Village.New();foreach(var n in v.Folks)if(n.Role=="wolf")n.Hp=0;
Check(Trek(v,p=>p.Dist(Master(v).At)==1)&&v.HP==10&&!v.World.Hero.Axe&&v.Planks.Count==0,"walk to master without tools");
string load=v.World.Hero.Load+" "+v.HP+" "+v.Ore;still=v.Turn;
Check(v.Use(Master(v).At)&&v.Turn==still+1&&Craft(v) is {Theory:1,Practice:0,Exp:0,Study:0}&&load==v.World.Hero.Load+" "+v.HP+" "+v.Ore,"lesson gives one level of theory only");
v=Reload(Reload(v));string taught=Grown(v);
Check(Lesson(v)&&Grown(v)==taught&&v.Journal[^1].Contains("топор"),"second talk after reload gives a hint");
v.World.Hero.Axe=true;Lesson(v);Check(Grown(v)==taught&&v.Journal[^1].Contains("Настил"),"hint follows progress");
Check(Trek(v,p=>p==roomA)&&Trek(v,p=>p==roomB)&&Trek(v,p=>p.Dist(Village.Gate)==1)&&Trek(v,p=>p==Village.Spawn),"homes, gate and way back");
v.Player=Village.Sign+new P(0,1);Check(v.Nearby()==Village.Sign&&Refused(v,Village.Sign),"sign is free to read");
v.Player=Village.Saw+new P(-1,0);v.Folks[^1].At=new(10,40);Check(v.Nearby()==Village.Saw&&Refused(v,Village.Saw),"saw table is free to inspect");
for(int i=0;i<8;i++)v.Next();
Check(v.World.Hero.Name=="Ивар 2"&&Lesson(v)&&Craft(v).Theory==1&&Master(v).Memories.Count==2,"namesake learns on own account");
v=Village.New(new("carpenter","sawmill"));Lesson(v);Check(Craft(v) is {Theory:3,Practice:1},"lesson adds to origin");
v=Village.New();Craft(v).Theory=2;Craft(v).Study=7;Lesson(v);Check(Craft(v) is {Theory:3,Study:7},"lesson keeps unfinished study");
v=Village.New();Craft(v).Theory=Progress.Max;Lesson(v);Lesson(v);Check(Craft(v).Theory==Progress.Max,"lesson respects theory cap");
// Старое сохранение: те же координаты, один мастер, повторная загрузка ничего не добавляет.
v=AtRiver(2);v.Use(wet[0]);v.Next();v.Stumps.UnionWith([trees[0],new(16,28)]);v.Graves.Add(new(16,30));v.Sword=new(15,33);v.Player=new(16,33);
v.Folks[0].Remember("theft",0,3);
var prior=System.Text.Json.Nodes.JsonNode.Parse(Json(v))!.AsObject();prior.Remove("Version");
var folk=prior["Folks"]!.AsArray();folk.Remove(folk.First(n=>(string?)n!["Role"]=="sawyer"));
var moved=FromJson(prior.ToJsonString());var twice=Reload(moved);
Check(Json(moved)==Json(twice)&&moved.Folks.Count==v.Folks.Count&&Master(moved).At==new P(10,40),"old save gets one master once");
var after=System.Text.Json.Nodes.JsonNode.Parse(Json(moved))!.AsObject();after.Remove("Version");
folk=after["Folks"]!.AsArray();folk.Remove(folk.First(n=>(string?)n!["Role"]=="sawyer"));
Check(after.ToJsonString()==prior.ToJsonString(),"old save keeps everything else");
Check(moved.TileAt(new(16,28))=='s'&&moved.Passable(new(16,28))&&moved.Step(new(0,1))&&moved.Player==new P(16,34),"old stump stays on road, old border opens");
// Житель и погоня проходят через прежнюю границу.
v=Village.New();v.Thefts=1;v.Wanted=true;v.Folks[1].At=new(16,31);v.Player=new(16,37);v.Turn=0;v.Wait();v.Wait();v.Wait();v.Wait();
Check(v.Folks[1].At.Y>=34,"guard walks across old border");
v=Village.New();for(int i=0;i<300;i++){v.Wait();var m=Master(v);if(!Village.Open(m.At)||m.At.X>12||m.At.Y<37)throw new Exception("master left yard "+m.At);}
Check(v.HP==10,"master keeps to his yard");
// Железный перевал.
const string town=Regions.SolDol,pass=Regions.IronPass;
P atGate=Village.Gate+new P(0,-1),atSign=Regions.PassSign+new P(0,1);
Village Out(Village x){x.Player=atGate;x.Wanted=false;if(!x.Use(Village.Gate))throw new Exception("gate refused");return x;}
bool Home(Village x)=>Trek(x,p=>p.Dist(Regions.PassSign)==1)&&x.Use(Regions.PassSign);
bool ToLog(Village x)=>Trek(x,p=>p.Dist(Regions.Journal)==1);
Village Calm(Village x){foreach(var n in x.Folks)if(n.Role=="wolf")n.Hp=0;return x;}
Progress Ore(Village x)=>x.World.Hero.Progress(Skills.Mining);
string Local(Area a)=>System.Text.Json.JsonSerializer.Serialize(a);
int Way(Func<P,bool> open,P from,P to){
 var far=new Dictionary<P,int>{{from,0}};var todo=new Queue<P>([from]);
 while(todo.TryDequeue(out var p))foreach(var q in Village.Dir.Select(k=>p+k))if(open(q)&&far.TryAdd(q,far[p]+1))todo.Enqueue(q);
 return far.GetValueOrDefault(to,-1);
}
var hills=Regions.Get(pass);
bool Dry(P p)=>" dzem".Contains(hills.Tile(p));
P fork=new(16,7),exit=new(22,25);
int dry=Way(Dry,fork,exit),wetWay=Way(p=>Dry(p)||hills.Tile(p)=='~',fork,exit);
Check(dry>0&&wetWay>0&&wetWay*3<dry*2,$"creek is a real shortcut: {wetWay} against {dry}");
Check(Way(p=>Dry(p)&&p.X>12,fork,exit)<0,"only the western trail is dry");
Check(Enumerable.Range(0,51).All(x=>!Dry(new(x,0))&&!Dry(new(x,34)))&&Enumerable.Range(0,35).All(y=>!Dry(new(0,y))&&!Dry(new(50,y))),"pass is closed around");
// Дорога туда и обратно без топора, боя и рубки.
v=Calm(Village.New());
Check(Trek(v,p=>p==atGate)&&v.Nearby()==Village.Gate&&v.Verb(Village.Gate).Contains("перевал"),"gate names destination");
still=v.Turn;var local=v.Local;
Check(v.Use(Village.Gate)&&v.Turn==still+1&&v.Map==pass&&v.Player==atSign&&v.Local==0&&v.Away[town].Local==local,"crossing costs one shared turn");
Check(ToLog(v)&&v.HP>0&&v.Planks.Count==0&&!v.World.Hero.Axe&&v.Kills==0,$"dry trail to adit without axe or fight, hp {v.HP}");
string kept=v.World.Hero.Load+" "+v.Ore+" "+v.HP;still=v.Turn;
Check(v.Use(Regions.Journal)&&v.Turn==still+1&&Ore(v) is {Theory:1,Practice:0,Exp:0}&&kept==v.World.Hero.Load+" "+v.Ore+" "+v.HP,"log gives one level of theory only");
v=Reload(Reload(v));string known=Json(v);
Check(!v.Use(Regions.Journal)&&Ore(v).Theory==1&&v.Turn==still+1&&v.Read,"log teaches once, also after reload");
Check(Home(v)&&v.Town&&v.Player==atGate&&v.HP>0&&Trek(v,p=>p==Village.Spawn),$"free way home, hp {v.HP}");
v.Next();Out(v);Calm(v);
Check(ToLog(v)&&v.Use(Regions.Journal)&&Ore(v).Theory==1&&v.Readers.Count==2,"next life reads the log again");
v=Village.New();Ore(v).Theory=Progress.Max;Out(v);Calm(v);ToLog(v);
Check(v.Use(Regions.Journal)&&Ore(v).Theory==Progress.Max,"log respects theory cap");
// Восточный путь с настилом, начатым до сохранения.
v=Smithed();v.World.Hero.Axe=true;Out(v);Calm(v);
var grove=(from y in Enumerable.Range(2,13) from x in Enumerable.Range(13,28) where hills.Tile(new(x,y))=='T' select new P(x,y)).ToHashSet();
for(int i=0;i<2;i++)Check(Trek(v,p=>Village.Dir.Any(k=>grove.Contains(p+k)&&v.TileAt(p+k)=='T'))&&v.Use(Village.Dir.Select(k=>v.Player+k).First(p=>grove.Contains(p)&&v.TileAt(p)=='T')),"near bank gives wood "+i);
P ford=new(24,15),ford2=new(24,16);
Check(Trek(v,p=>p==new P(24,14))&&v.Use(ford)&&v.World.Hero.Wood==1&&v.Planks.Contains(ford),"first plank over the creek");
v=Reload(v);
Check(v.Map==pass&&v.Player==new P(24,14)&&v.TileAt(ford)=='n'&&v.TileAt(ford2)=='~'&&v.Stumps.Count==2,"unfinished crossing survives reload on the pass");
Check(v.Step(new(0,1))&&v.Use(ford2)&&v.Step(new(0,1))&&v.Step(new(0,1))&&ToLog(v),"second plank opens the short way");
var cut2=v.Stumps.ToArray();
Check(Home(v)&&v.Planks.Count==0&&v.Stumps.Count==0&&cut2.Concat([ford,ford2]).All(p=>v.TileAt(p)==Village.Tile(p)),"same coordinates in town stay as they were");
Out(v);Check(v.Planks.SetEquals([ford,ford2])&&v.Stumps.SetEquals(cut2),"pass keeps bridge and stumps");
// Время каждой местности идёт только при герое.
v=Out(Village.New());Calm(v);string frozen=Local(v.Away[town]);
for(int i=0;i<100;i++)v.Wait();
Check(Local(v.Away[town])==frozen&&v.Local==100&&v.Turn==101,"town is frozen for a hundred turns");
int seenLocal=v.Away[town].Local;var stood=v.Away[town].Folks.Select(n=>(n.At,n.Hp)).ToArray();
v.Player=atSign;Check(v.Use(Regions.PassSign)&&v.Local==seenLocal&&v.Folks.Select(n=>(n.At,n.Hp)).SequenceEqual(stood),"town resumes from the same moment");
frozen=Local(v.Away[pass]);for(int i=0;i<100;i++)v.Wait();
Check(Local(v.Away[pass])==frozen,"pass is frozen for a hundred turns");
v=Village.New();v.Turn=59;Out(v);int month=v.World.Month;var usual=Village.New();usual.Turn=59;usual.Wait();
Check(v.Turn==60&&month==usual.World.Month,"calendar ticks once on crossing");
v.Player=atSign;v.Use(Regions.PassSign);Check(v.World.Month==month&&Json(Reload(v))==Json(v),"no extra ticks on return and reload");
// Отказы у выхода бесплатны.
v=Village.New();v.Player=atGate;v.Wanted=true;Check(Refused(v,Village.Gate)&&v.Town&&v.Journal[^1].Contains("Стража"),"no escape from the guard");
v=Out(Village.New());v.Player=atSign;v.Away[town].Folks[2].At=atGate;v.Use(Regions.PassSign);
Check(v.Player!=atGate&&v.Player.Dist(atGate)==1&&v.Passable(v.Player)&&v.At(v.Player)==null,"busy entry gives nearest free cell");
v=Out(Village.New());v.Player=atSign;var crowd=v.Away[town].Folks;
for(int y=40;y<50;y++)for(int x=8;x<25;x++)crowd.Add(new(){Name="Толпа",Role="villager",At=new(x,y),Home=new(x,y)});
Check(Refused(v,Regions.PassSign)&&v.Map==pass,"crowded entry refuses for free");
// Волк на перевале живёт по местным правилам и не выходит в город.
v=Out(Village.New());for(int i=0;i<200&&v.HP>0;i++)v.Wait();
Check(v.HP==10&&v.Folks.Single().At==new P(11,16)&&!v.Away[town].Folks.Any(n=>n.Name=="Горный волк"),"wolf is away from the entry");
v=Out(Village.New());bool safe=ToLog(v);Check(safe&&v.HP>=5&&v.Kills==0,$"dry trail passes a living wolf without fight, hp {v.HP}");
// Меч: перенос, потеря и прежний герой.
Village Armed(){var x=Calm(Village.New());x.Sword=null;x.Legal=true;return Calm(Out(x));}
int Blades(Village x)=>(x.Sword==null?0:1)+(x.TakenBy>=0?1:0)+(x.Armed&&x.TakenBy<0?1:0);
v=Armed();Check(v.Armed&&v.Blade==null&&v.SwordAt==null,"sword crosses with the hero");
v.Player=fork;v.Drop();v.Player=atSign;v.Use(Regions.PassSign);
Check(!v.Armed&&v.Blade==null&&v.SwordAt==pass&&v.Describe(fork)!="Клинок"&&v.Goal.Contains("перевал"),"sword left outside is not in town");
v.Player=new(16,8);Check(!v.Use(fork)||!v.Armed,"no remote pickup by the same coordinates");
v=Reload(v);Out(v);v.Player=fork+new P(0,-2);v.Player=new(15,7);Check(v.Use(fork)&&v.Armed&&Blades(v)==1,"sword waits where it was left");
v.HP=1;v.Folks[0].Hp=5;v.Folks[0].At=new(15,8);v.Turn+=0;for(int i=0;i<3&&v.HP>0;i++)v.Wait();
Check(v.HP==0&&v.Map==pass&&v.SwordAt==pass&&v.Graves.Count==1,"death leaves sword on the pass");
P fell=v.Player;v=Reload(v);
Check(v.Next(new("smith"))&&v.Town&&v.HP==10&&v.Graves.Count==0&&v.SwordAt==pass&&v.Blade==null,"new life starts in town");
Out(v);Calm(v);
Check(v.Graves.Contains(fell)&&v.Blade==fell&&Trek(v,p=>p.Dist(fell)==1)&&v.Use(fell)&&v.Armed&&Blades(v)==1,"heir finds grave and sword");
v.Player=new(17,4);v.Next();
Check(v.Town&&v.TakenBy==1&&v.SwordAt==pass&&!v.Folks.Any(n=>n.Role=="old")&&v.Goal.Contains("Прежний герой"),"former hero stays on the pass with sword");
frozen=Local(v.Away[pass]);for(int i=0;i<30;i++)v.Wait();Check(Local(v.Away[pass])==frozen,"former hero waits outside");
v=Reload(v);Out(v);var kin=v.Folks.Single(n=>n.Role=="old");
Check(kin.At==new P(17,4)&&v.SwordAt==pass&&Trek(v,p=>p.Dist(kin.At)==1)&&v.Use(kin.At)&&v.Armed&&v.TakenBy<0&&Blades(v)==1,"former hero gives the sword away");
// Сердце: потеря за воротами и возврат к колоколу.
v=Calm(Village.New());v.Heart=null;v.World.Key.Owner=v.Id;Calm(Out(v));Check(v.Carry,"heart crosses with the hero");
v.Player=new(17,5);v.Next();
Check(v.Heart==new P(17,5)&&v.HeartAt==pass&&v.Relic==null&&v.Goal.Contains("Сердце")&&!v.Carry,"heart stays on the pass");
v=Reload(v);Calm(v);Out(v);
Check(Trek(v,p=>p.Dist(new(17,5))==1)&&v.Use(new(17,5))&&v.Carry&&Home(v)&&Trek(v,p=>p.Dist(Village.Altar)==1)&&v.Use(Village.Altar)&&v.Restored,"heart returns to the bell");
// Сохранения 0.4 и слободы без местности.
v=AtRiver(2);v.Use(wet[0]);v.Next();v.Stumps.Add(trees[0]);v.Turn=137;
var trained=Master(v);v.Folks.Remove(trained);v.Folks.Add(trained);
foreach(int version in new[]{0,1}){
 var early=System.Text.Json.Nodes.JsonNode.Parse(Json(v))!.AsObject();
 foreach(var key in new[]{"Map","Away","Paused","SwordIn","HeartIn","Readers"})early.Remove(key);
 if(version==0){early.Remove("Version");var list=early["Folks"]!.AsArray();list.Remove(list.First(n=>(string?)n!["Role"]=="sawyer"));}else early["Version"]=1;
 var lifted=FromJson(early.ToJsonString());
 Check(lifted.Upgraded&&lifted.Town&&lifted.Local==137&&lifted.Away.Count==0&&Json(lifted)==Json(v)&&!Reload(lifted).Upgraded,"old format opens in town, version "+version);
 Out(lifted);Check(lifted.Folks.Count==1&&Reload(lifted).Folks.Count==1&&lifted.Away.Count==1,"pass is made once, version "+version);
}
Check(!Village.New().Upgraded,"new world needs no backup");
// Прежние герои не закрывают дорогу домой и к журналу.
Being[] Olds(Village x)=>x.Folks.Where(n=>n.Role=="old").ToArray();
bool Clearway(Village x)=>ToLog(x)&&x.Use(Regions.Journal)&&Home(x);
v=Calm(Out(Village.New()));v.Next();Calm(Out(v));
Check(v.Player==atSign&&Olds(v).Single().At.Dist(atSign)<=2&&Olds(v)[0].At!=atSign,"former hero steps aside from the way home");
Check(Clearway(v),"heir reads the log and returns past former hero");
foreach(var spot in from y in Enumerable.Range(0,35) from x in Enumerable.Range(0,51) where Dry(new(x,y)) select new P(x,y)){
 v=Calm(Out(Village.New()));v.Player=spot;v.Next();Out(v);var at=Olds(v).Single().At;
 bool Way2(P to)=>Way(p=>Dry(p)&&p!=at,atSign,to)>=0;
 if(at==atSign||!Dry(at)||!Way2(new(24,29))||at!=exit&&!Way2(exit)||at.Dist(Regions.Journal)==1)throw new Exception($"former hero blocks from {spot} at {at}");
}
Check(true,"no cell of the pass lets a former hero block it");
v=Village.New();P[] narrow=[atSign,new(23,27),new(23,28),new(24,29),new(5,7),new(5,6),new(10,14),new(11,25),new(11,26),atSign,new(23,27),new(24,29)];
foreach(var spot in narrow){Calm(Out(v));v.Player=spot;v.Next();}
Calm(Out(v));
Check(Olds(v).Length==narrow.Length&&Olds(v).Select(n=>n.At).Distinct().Count()==narrow.Length&&Clearway(v),"twelve former heroes leave the way open");
v=Village.New();v.Player=atGate;v.Next();
Check(Olds(v)[0].At.Dist(Village.Gate)>1&&Village.Open(Olds(v)[0].At),"former hero leaves the gate free");
// Сохранение, где проход уже закрыт.
v=Calm(Out(Village.New()));v.Next();Calm(Out(v));v.Folks.Last().At=v.Folks.Last().Home=new(23,27);v.Player=new(23,28);
foreach(bool away in new[]{false,true}){
 if(away){v.Player=atSign;v.Folks.Last().At=v.Folks.Last().Home=atSign;v.Use(Regions.PassSign);}
 var stuck=System.Text.Json.Nodes.JsonNode.Parse(Json(v))!.AsObject();stuck["Version"]=2;
 var freed=FromJson(stuck.ToJsonString());
 Check(freed.Upgraded&&Json(Reload(freed))==Json(freed)&&freed.Folks.Count==v.Folks.Count,"blocked save is repaired once, away "+away);
 if(away)Calm(Out(freed));
 Check(Clearway(freed),"repaired save has a way home, away "+away);
}
// Инвентарь и вещи на земле.
int Total(Village x,string id)=>x.World.Lives.Sum(l=>l.Count(id))+x.Ground.Concat(x.Away.Values.SelectMany(a=>a.Ground)).Where(s=>s.Id==id).Sum(s=>s.Count);
int Here(Village x,P p,string id)=>x.Piles(p).Where(s=>s.Id==id).Sum(s=>s.Count);
bool Free(Village x,Func<bool> act){string was=Json(x);var lines=x.Journal.ToList();bool did=act();var log=x.Journal;x.Journal=lines;bool same=Json(x)==was;x.Journal=log;return !did&&same;}
P spotA=new(16,24),spotB=new(16,25);
v=Village.New();v.Player=spotA;v.Ore=3;still=v.Turn;
Check(v.PutDown(Items.Ore,0,1)&&v.Turn==still+1&&v.Ore==2&&Here(v,spotA,Items.Ore)==1&&v.PutDown(Items.Ore,0,2)&&v.Ore==0&&v.Ground.Count==1&&Here(v,spotA,Items.Ore)==3,"put one, then the rest into one pile");
Check(Free(v,()=>v.PutDown(Items.Ore,0,1))&&Free(v,()=>v.PutDown(Items.Wood,0,0))&&Free(v,()=>v.PickUp(spotA,Items.Wood,0,1))&&Free(v,()=>v.PickUp(spotA,Items.Ore,1,1))&&Free(v,()=>v.PickUp(spotA,Items.Ore,0,-1)),"wrong transfers change nothing");
Check(v.Passable(spotA)&&v.Step(new(0,1))&&v.PickUp(spotA,Items.Ore,0,1)&&v.Ore==1&&v.Player==spotB,"pile is walkable, one unit from beside");
Check(v.Step(new(0,1))&&Free(v,()=>v.PickUp(spotA,Items.Ore,0,1)),"no pickup from afar");
v.Player=spotA;v.World.Hero.Wood=1;v.PutDown(Items.Wood,0,1);
Check(v.Piles(spotA).Count()==2&&v.Describe(spotB)!=v.Describe(spotA),"two kinds share a cell");
v.World.Hero.Wood=1;Check(v.World.Hero.Fits(Items.Ore)==1&&v.PickUp(spotA,Items.Ore,0,9)&&v.Ore==2&&Here(v,spotA,Items.Ore)==1&&Free(v,()=>v.PickUp(spotA,Items.Ore,0,1)),"part of a pile fits, full bag refuses");
v.World.Hero.Wood=0;v.Ore=0;v.Player=new(16,23);Check(v.Nearby()==spotA&&v.Verb(spotA).StartsWith("Подобрать")&&v.Use(spotA)&&v.Ore==1&&v.Use(spotA)&&v.World.Hero.Wood==1&&v.Ground.Count==0,"E takes piles one by one");
// Вещи под ногами не закрывают прежние действия.
v=Smithed();v.Ore=1;v.PutDown(Items.Ore,0,1);Near(v,trees[0]);P by=v.Player;v.Ore=1;v.PutDown(Items.Ore,0,1);
Check(v.Nearby()==trees[0]&&v.Use(trees[0]),"tree beside a pile is still cut by E");
v=Village.New();v.Player=new(6,20);v.Ore=1;v.PutDown(Items.Ore,0,1);Check(v.Nearby()==Village.Mine&&v.Use(Village.Mine)&&v.Ore==1,"mine beside a pile still works");
// Топор: пояс, второй топор и передача через землю.
v=Smithed();Check(v.World.Hero.Used==0&&v.World.Hero.Fits(Items.Wood)==3,"belt axe takes no room");
v.World.Hero.Give(Items.Axe,1);Check(v.World.Hero.Used==2&&v.World.Hero.Fits(Items.Wood)==2&&v.World.Hero.Fits(Items.Axe)==2,"second axe takes a place");
v.World.Hero.Wood=2;v.Player=spotA;v.PutDown(Items.Axe,0,2);Check(!v.World.Hero.Axe&&v.World.Hero.Fits(Items.Axe)==2&&v.Next(),"both axes left for the heir");
v.Player=new(16,23);Check(v.At(spotA)?.Role=="old"&&v.PickUp(spotA,Items.Axe,0,1)&&v.World.Hero.Axe&&v.World.Lives[0] is {Axe:false,Wood:2}&&Total(v,Items.Axe)==2,"heir takes the axe, former life keeps wood");
// Меч и клад на одной клетке.
v=Village.New();v.Sword=null;v.Legal=true;v.Player=spotA;v.Ore=1;v.PutDown(Items.Ore,0,1);v.Drop();
Check(v.Use(spotA)&&v.Armed&&v.Ore==0&&v.Use(spotA)&&v.Ore==1&&Blades(v)==1,"blade is taken before the pile and stays single");
// Гибель: вещи и деньги у могилы. Добровольная смена: у прежнего героя.
v=Smithed();v.Ore=1;v.World.Hero.Wood=2;v.World.Hero.Money=7;v.HP=1;v.Folks[1].At=new(16,18);v.Player=new(16,19);v.Wanted=true;v.Wait();
Check(v.HP==0&&v.World.Hero is {Items.Count:0,Money:0}&&v.Piles(new(16,19)).Count()==4&&Free(v,()=>v.PickUp(new(16,19),Items.Ore,0,1)),"death leaves everything on the spot");
v=Reload(v);v.Next();v.Player=new(16,20);foreach(var n in v.Folks)if(n.Role=="guard")n.At=new(21,17);
for(int i=0;i<4;i++)v.Use(new(16,19));
Check(v.World.Hero is {Axe:true,Wood:2,Money:7}&&v.Ore==1&&v.Ground.Count==0&&v.Describe(new(16,19)).StartsWith("Могила"),"heir empties the grave pile by E");
v.Next();Check(v.Ground.Count==0&&v.World.Lives[1] is {Axe:true,Wood:2}&&v.World.Hero.Items.Count==0,"leaving a life keeps its bag");
v.World.Lives[1].Died=v.World.Month;v.Player=new(2,30);v.Wait();var tomb=v.Graves[^1];
Check(v.World.Lives[1].Items.Count==0&&Here(v,tomb,Items.Axe)==1&&Here(v,tomb,Items.Wood)==2,"former hero leaves his bag when he dies");
// Две местности: те же координаты независимы, время не меняет вещи.
v=Village.New();v.Player=new(16,3);v.Ore=2;P both=new(16,8);v.Player=new(16,7);
v=Calm(Out(v));v.Player=new(16,7);v.PutDown(Items.Ore,0,2);Check(Home(v)&&!v.Piles(new(16,7)).Any()&&v.Ground.Count==0,"pass pile is not in town");
v.World.Hero.Wood=1;v.Player=atGate;v.PutDown(Items.Wood,0,1);v=Reload(v);Check(v.Next(),"stash made on both maps");
Out(v);Check(Here(v,new(16,7),Items.Ore)==2&&v.Player==atSign&&Here(v,atSign,Items.Wood)==0,"heir finds the stash on the pass");
v.Use(Regions.PassSign);Check(v.Player==atGate&&v.Use(atGate)&&v.Nearby()==Village.Gate,"pile at the gate does not block the exit");
// Запас у ручья от прежнего героя.
v=Calm(Out(Village.New()));v.World.Hero.Wood=2;v.Player=new(24,14);v.PutDown(Items.Wood,0,2);v.Player=new(24,10);v.Next();
Calm(Out(v));Check(Trek(v,p=>p==new P(24,14))&&v.Use(new(24,14))&&v.World.Hero.Wood==2&&v.Use(ford)&&v.Step(new(0,1))&&v.Use(ford2)&&ToLog(v)&&!v.World.Hero.Axe,"stash of a former life bridges the creek without an axe");
// Слабый герой с полной сумкой не застревает.
v=Village.New(new("wanderer","unknown",Origins.QuickLearner,Origins.WeakBack));v.World.Hero.Wood=v.Room;v.Player=new(6,20);
Check(Refused(v,Village.Mine)&&v.PutDown(Items.Wood,0,1)&&v.Use(Village.Mine)&&v.Ore==1,"weak hero frees room for ore");
v.Player=new(12,11);Check(v.Use(forge)&&v.World.Hero.Axe,"weak hero forges an axe");
// Старый формат: прежние поля становятся стопками.
string Before(Village x){
 var o=System.Text.Json.Nodes.JsonNode.Parse(Json(x))!.AsObject();o["Version"]=3;o["Ore"]=x.Ore;o.Remove("Ground");
 foreach(var a in o["Away"]!.AsObject())a.Value!.AsObject().Remove("Ground");
 var lives=o["World"]!["Lives"]!.AsArray();
 for(int i=0;i<lives.Count;i++){var l=lives[i]!.AsObject();l.Remove("Items");l["Axe"]=x.World.Lives[i].Axe;l["Wood"]=x.World.Lives[i].Wood;}
 return o.ToJsonString();
}
v=Smithed();v.Ore=1;v.World.Hero.Wood=3;v.Next();v.World.Hero.Axe=true;v.Ore=1;var older3=FromJson(Before(v));
Check(older3.Upgraded&&older3.Ore==1&&older3.World.Hero.Axe&&older3.World.Lives[0] is {Axe:true,Wood:3}&&older3.Ground.Count==0,"old fields become stacks");
Check(!Json(older3).Contains("\"Wood\"")&&!Json(older3).Contains("\"Axe\"")&&!Json(older3).Contains("\"Ore\"")&&Json(Reload(older3))==Json(older3),"old fields migrate once");
v=Smithed();v.World.Hero.Wood=3;v.Ore=1;older3=FromJson(Before(v));
Check(older3.World.Hero.Used==8&&older3.World.Hero.Fits(Items.Ore)==0&&older3.PutDown(Items.Wood,0,3)&&older3.PickUp(older3.Player,Items.Wood,0,3)&&older3.World.Hero.Wood==2,"overfull old bag loses nothing");
// Погибшие в старом формате: вещи возвращаются к могилам.
v=Smithed();v.World.Hero.Wood=2;v.HP=0;v.Player=new(16,30);v.Graves.Add(v.Player);v.World.Hero.Died=0;var dead3=FromJson(Before(v));
Check(Here(dead3,new(16,30),Items.Wood)==2&&Here(dead3,new(16,30),Items.Axe)==1&&dead3.Next()&&Total(dead3,Items.Wood)==2,"save made at death gives things back");
v.Next();v.World.Lives[0].Axe=true;v.World.Lives[0].Wood=2;v.Ground.Clear();dead3=FromJson(Before(v));
Check(Here(dead3,new(16,30),Items.Wood)==2&&Total(dead3,Items.Axe)==1&&Json(Reload(dead3))==Json(dead3),"things of the fallen lie at their grave once");
// Несколько погибших в старом формате. Одинаковые клетки считаются отдельными смертями.
Village Fallen(P first,P second,bool apart){
 var x=Calm(Village.New());x.HP=0;x.World.Hero.Died=0;x.Player=first;x.Graves.Add(first);x.Next();
 if(apart)Calm(Out(x));
 x.HP=0;x.World.Hero.Died=0;x.Player=second;x.Graves.Add(second);x.Next();
 for(int i=0;i<2;i++){x.World.Lives[i].Axe=true;x.World.Lives[i].Wood=i+1;}
 return x;
}
P pit=new(35,17);var both3=FromJson(Before(Fallen(pit,pit,false)));
Check(Here(both3,pit,Items.Axe)==2&&Here(both3,pit,Items.Wood)==3&&!both3.Cached&&both3.World.Lives.All(l=>l.Items.Count==0),"two deaths on one cell give back both bags");
both3=FromJson(Before(Fallen(pit,new(35,18),false)));
Check(Here(both3,pit,Items.Wood)==1&&Here(both3,new(35,18),Items.Wood)==2&&!both3.Marked,"one land keeps the order of graves");
both3=FromJson(Before(Fallen(pit,new(11,15),true)));
Check(both3.Town&&both3.Marked&&Here(both3,Village.Cache,Items.Axe)==2&&Here(both3,Village.Cache,Items.Wood)==3&&!both3.Piles(pit).Any()&&both3.Away[pass].Ground.Count==0&&both3.Journal[^1].Contains("тайник"),"unclear graves of two lands go to a marked cache");
both3=Reload(both3);Check(both3.Marked&&Json(Reload(both3))==Json(both3)&&Total(both3,Items.Wood)==3&&Total(both3,Items.Axe)==2&&both3.Describe(Village.Cache).Contains("тайник"),"cache survives reload without copies");
Calm(both3);Check(Trek(both3,p=>p==Village.Cache)&&both3.PickUp(Village.Cache,Items.Axe,0,2)&&both3.PickUp(Village.Cache,Items.Wood,0,9)&&both3.World.Hero.Wood==2&&both3.Marked&&both3.PutDown(Items.Axe,0,1)&&both3.PickUp(Village.Cache,Items.Wood,0,1),"heir reaches the cache and takes everything");
both3.PickUp(Village.Cache,Items.Axe,0,1);both3.World.Hero.Wood=0;both3.PickUp(Village.Cache,Items.Axe,0,1);both3.PutDown(Items.Axe,0,1);
Check(!both3.Cached&&!Reload(both3).Marked&&Total(both3,Items.Axe)==2,"emptied cache is an ordinary cell again");
// Прежний герой, умерший на той же клетке, и текущая гибель вычитаются по одной.
var crypt=Fallen(pit,pit,false);crypt.Next();crypt.Folks.First(a=>a.Old==2).Hp=0;crypt.Folks.First(a=>a.Old==2).At=pit;crypt.Graves.Add(pit);crypt.World.Lives[2].Wood=1;
crypt.HP=0;crypt.Player=pit;crypt.Graves.Add(pit);crypt.World.Hero.Died=0;crypt.World.Hero.Wood=2;both3=FromJson(Before(crypt));
Check(Here(both3,pit,Items.Wood)==6&&Here(both3,pit,Items.Axe)==2&&!both3.Cached,"former hero and the current death are counted apart");
crypt=Fallen(pit,new(35,18),false);crypt.Next();crypt.Folks.First(a=>a.Old==2).Hp=0;crypt.Folks.First(a=>a.Old==2).At=pit;crypt.Graves.Add(pit);both3=FromJson(Before(crypt));
Check(both3.Marked&&Here(both3,Village.Cache,Items.Wood)==3,"grave shared with a former hero is not guessed");
// Ремесло.
P saw=Village.Saw+new P(0,-1),anvil=new(12,11);
int Bits(Village x,string id)=>x.World.Hero.Count(id);
Village With(string job,int wood,P at){var x=Calm(Village.New(new(job)));x.World.Hero.Wood=wood;x.Player=at;return x;}
Check(Crafts.All.Select(r=>r.Id).Distinct().Count()==Crafts.All.Length&&Crafts.All.All(r=>Items.Info(r.Item).Name!=""&&Items.Info(r.Input).Name!=""&&Skills.Info(r.Skill).Name!=""&&r.Cost>0&&r.Count>0),"recipes point at real things");
v=With("wanderer",1,saw);still=v.Turn;
Check(v.Craft("boards")&&v.Turn==still+1&&Bits(v,Items.Board)==2&&v.World.Hero.Wood==0&&v.World.Hero.Used==2,"wood becomes two boards in one turn");
Village novice=v,skilled=With("carpenter",1,saw);
Check(Crafts.Get("boards").Amount(skilled.World.Hero)==3&&skilled.Craft("boards")&&Bits(skilled,Items.Board)==3&&Bits(novice,Items.Board)==2,"carpenter saws three boards from the same wood");
// Без станка, материала, инструмента и места ничего не меняется.
v=With("wanderer",3,spotA);v.Ore=0;
Check(Free(v,()=>v.Craft("boards"))&&Free(v,()=>v.Craft("axe"))&&Free(v,()=>v.Craft("club"))&&v.Block(Crafts.Get("boards")).Contains("распилочный стол"),"no station and no tool: nothing changes");
v=With("wanderer",0,saw);Check(Free(v,()=>v.Craft("boards"))&&v.Block(Crafts.Get("boards")).Contains("древесина"),"no wood: nothing changes");
v=With("carpenter",3,saw);string skillsWas=Grown(v);
Check(v.World.Hero.Used==6&&Free(v,()=>v.Craft("boards"))&&Grown(v)==skillsWas&&v.Block(Crafts.Get("boards")).Contains("0,5"),"third board does not fit a full bag");
Check(v.PutDown(Items.Wood,0,1)&&v.Craft("boards")&&v.World.Hero.Used==5,"one unit down and the work goes on");
v=With("wanderer",3,saw);Check(v.Craft("boards")&&v.Craft("boards")&&v.Craft("boards")&&Bits(v,Items.Board)==6&&v.World.Hero.Used==6,"full bag of wood becomes a full bag of boards");
// Ковка: быстрая ковка бережёт руду, окно куёт ещё, опыт растёт до потолка.
v=Village.New();v.Player=anvil;v.Ore=3;
Check(v.Use(forge)&&v.World.Hero.Axe&&v.World.Hero.Count(Items.Axe,0)==1&&Refused(v,forge)&&v.Ore==2,"quick forging still keeps spare ore");
Check(v.Craft("axe")&&v.World.Hero.Count(Items.Axe,1)==1&&v.World.Hero.Items.Count(s=>s.Id==Items.Axe)==2&&v.World.Hero.Used==4,"second axe is fine and lies apart");
v.Craft("axe");Check(Lvl(v,Skills.Smithing)==2&&v.World.Hero.Count(Items.Axe,1)==2&&v.World.Hero.Used==4,"repeated forging teaches");
v.Ore=1;v.Craft("axe");Check(Lvl(v,Skills.Smithing)==2&&v.World.Hero.Progress(Skills.Smithing).Exp==0,"forging stops teaching at its cap");
v=Reload(v);v.Player=spotA;Check(v.World.Hero.Count(Items.Axe,1)==3&&v.PutDown(Items.Axe,1,2)&&v.PutDown(Items.Axe,0,1)&&v.Piles(spotA).Count()==2&&v.World.Hero.Count(Items.Axe,1)==1,"qualities stay apart on the ground");
v=Reload(v);Check(v.PickUp(spotA,Items.Axe,1,1)&&v.World.Hero.Count(Items.Axe,1)==2&&v.World.Hero.Count(Items.Axe,0)==0,"quality survives ground and reload");
// Кузнец и странник: одна руда, разный топор и разное дерево.
Village rough=With("wanderer",0,anvil),fine=With("smith",0,anvil);rough.Ore=fine.Ore=1;rough.Use(forge);fine.Use(forge);
foreach(var x in new[]{rough,fine}){Near(x,trees[0]);x.Use(trees[0]);}
Check(rough.World.Hero.Wood==1&&fine.World.Hero.Wood==2,"fine axe brings one more wood");
// Дубинка: место любое, нужен топор. Меч при смене оружия не теряется и не удваивается.
v=Smithed();v.World.Hero.Wood=2;v.Player=spotA;
Check(v.Damage==1&&v.Craft("club")&&v.World.Hero is {Wood:0,Axe:true}&&Bits(v,Items.Club)==1&&v.Damage==1,"club is made in the field with an axe");
Check(v.Wield(Items.Club)&&v.Damage==2&&v.Weapon=="Дубинка"&&Free(v,()=>v.Wield(Items.Club)),"club in hand beats fists");
v.Legal=true;v.Player=new(15,14);
Check(v.Use(Village.Table)&&v.Armed&&v.Damage==4&&Blades(v)==1,"taken blade goes to the hand");
Check(v.Wield(Items.Club)&&v.Damage==2&&v.Armed&&Blades(v)==1&&Reload(v).Damage==2&&v.Wield(null)&&v.Damage==4&&Blades(v)==1,"swapping weapons keeps the only blade");
v.Wield(Items.Club);v.Player=spotA;Check(v.PutDown(Items.Club,0,1)&&v.Damage==4&&v.PickUp(spotA,Items.Club,0,1)&&v.Damage==4&&Free(v,()=>v.Wield(Items.Ore)),"club put down frees the hand");
v.Wield(Items.Club);v.Next();Check(v.Damage==1&&v.World.Hero.Hand==null&&Blades(v)==1&&!v.Armed,"heir starts with bare hands, blade stays with the former hero");
v=Smithed();v.World.Hero.Give(Items.Club,1);v.Wield(Items.Club);var prey=v.Folks.First(n=>n.Role=="wolf");prey.Hp=8;prey.At=spotB;v.Player=spotA;v.Use(spotB);
Check(prey.Hp==6,"club takes two from a wolf");
v.HP=0;Check(Free(v,()=>v.Craft("club"))&&Free(v,()=>v.Wield(null)),"the dead do not work");
// Оба пути на перевал: доски через ручей без топора и древесины, сухая тропа остаётся.
v=With("wanderer",1,saw);v.Craft("boards");Calm(Out(v));
Check(Trek(v,p=>p==new P(24,14))&&v.Verb(ford).EndsWith("1 доска")&&v.Use(ford)&&v.Step(new(0,1))&&v.Use(ford2)&&ToLog(v)&&!v.World.Hero.Axe&&Bits(v,Items.Board)==0,"one sawn log bridges the creek");
v=AtRiver(1);v.World.Hero.Give(Items.Board,1);Check(v.Use(wet[0])&&v.World.Hero.Wood==1&&Bits(v,Items.Board)==0,"boards go before raw wood");
v=AtRiver(0);v.World.Hero.Give(Items.Board,6);v.Use(wet[0]);Check(Lvl(v,Skills.Athletics)==1,"full load of boards trains like wood");
v=Village.New();v.World.Hero.Give(Items.Board,2);v.World.Hero.Give(Items.Club,1);v.World.Hero.Give(Items.Axe,1,1);v.Player=spotA;v.HP=0;v.World.Hero.Died=0;v=FromJson(Json(v));
Check(Bits(v,Items.Board)==2&&v.World.Hero.Count(Items.Axe,1)==1&&Json(Reload(v))==Json(v),"new things survive reload");
// Разговоры.
Being Meet(Village x,string role){var a=x.Folks.First(n=>n.Role==role);x.Player=Village.Dir.Select(d=>a.At+d).First(q=>x.Passable(q)&&x.At(q)==null);return a;}
Reply? Ask(Village x,Being a,string id)=>x.Replies(a).FirstOrDefault(r=>r.Id==id);
bool Quiet(Village x,Being a,string id)=>Free(x,()=>x.Say(a,id).spent);
v=Village.New();v.World.Hero.Give(Items.Axe,1);v.Ore=2;string calmWorld=Json(v);
foreach(var role in new[]{"smith","guard","sawyer","villager"}){
 var who=v.Folks.FirstOrDefault(n=>n.Role==role)??v.Folks.First(n=>n.Role=="guide");Meet(v,who.Role);
 v.Greet(who);
 Check(v.Partner(who.At)==who&&v.Replies(who)[^1].Id==Village.Leave&&v.Replies(who).Where(r=>!r.Deed).All(r=>Quiet(v,who,r.Id)&&(r.Id==Village.Leave||v.Say(who,r.Id).line.Length>10))&&v.Turn==0&&v.Ore==2,"talk with "+role+" is free and can be left");
}
v.Player=Village.New().Player;Check(Json(v)==calmWorld,"questions leave no trace in the world");
// Обмен: только явный выбор, только с рудой, рядом и пока клинок на столе.
v=Village.New();var bran=Meet(v,"smith");
Check(Ask(v,bran,"trade") is {Deed:true,Ready:false}&&Quiet(v,bran,"trade"),"no ore, no deal");
v.Ore=1;v.Greet(bran);Check(v.Ore==1&&!v.Legal&&Ask(v,bran,"trade")!.Ready&&v.Say(bran,"trade").spent&&v.Ore==0&&v.Legal&&v.Turn==1,"deal happens only when chosen");
// Меч оплачивается один раз: в разговоре, быстрым действием и после загрузки.
foreach(bool quick in new[]{false,true}){
 v=Village.New();v.Ore=2;v.Player=new(13,14);bran=v.Folks.First(n=>n.Role=="smith");
 Check((quick?v.Use(bran.At):v.Say(bran,"trade").spent)&&v.Ore==1&&v.Legal&&v.Paid&&v.Turn==1,"blade is paid once "+quick);
 foreach(bool saved2 in new[]{false,true}){
  if(saved2)v=Reload(v);
  bran=v.Folks.First(n=>n.Role=="smith");v.Player=bran.At+new P(0,1);
  Check(!Ask(v,bran,"trade")!.Ready&&!v.Say(bran,"trade").spent&&!v.Use(bran.At)&&v.Ore==1&&v.Turn==1&&v.Sword==Village.Table&&v.Say(bran,"blade").line.Contains("Забирай"),$"no second payment {quick} {saved2}");
 }
 v.Player=new(15,14);Check(v.Use(Village.Table)&&v.Armed&&v.Ore==1&&!v.Wanted&&v.Thefts==0&&!v.Paid,"paid blade is taken from the table "+quick);
}
v=Village.New();v.Ore=1;bran=v.Folks.First(n=>n.Role=="smith");v.Player=spotB;
Check(v.Replies(bran).Single().Id==Village.Leave&&Quiet(v,bran,"trade"),"no deal from afar");
// Кража на глазах: Бран отказывает до возврата, Лев принимает клинок.
v=Thief();bran=v.Folks.First(n=>n.Role=="smith");Meet(v,"smith");v.Ore=1;
Check(v.Grudge&&Ask(v,bran,"trade") is {Ready:false}&&Quiet(v,bran,"trade")&&bran.Memories[0].Heard.Count==0,"robbed smith refuses the thief");
v.Heart=null;v.Player=Village.Altar+Village.Dir[3];v.Use(Village.Altar);Meet(v,"smith");
Check(!v.Wanted&&v.Grudge&&!Ask(v,bran,"trade")!.Ready,"pardon of the bell does not settle the debt");
Check(v.Say(bran,"return").spent&&!v.Grudge&&!v.Armed&&v.Sword==Village.Table&&Blades(v)==1,"blade returned to the smith himself");
Meet(v,"smith");v.Ore=1;Check(Ask(v,bran,"trade")!.Ready&&v.Say(bran,"trade").spent&&v.Legal,"deals resume after the return");
v=Thief();var lev=Meet(v,"guard");
Check(v.Greet(lev).Contains("клинок")&&v.Armed&&v.Say(lev,"return").spent&&!v.Wanted&&!v.Armed&&Mind(v,"guard").Single().Kind=="return"&&!v.Grudge,"guard takes the blade only when it is given");
// Тайная кража остаётся тайной и в разговоре.
v=Village.New();v.Player=new(15,14);for(int i=0;i<51;i++)v.Wait();v.Use(Village.Table);bran=Meet(v,"smith");
Check(!v.Grudge&&Ask(v,bran,"theft")==null&&Ask(v,bran,"return")==null&&v.Say(bran,"blade").line.Contains("не видел"),"smith does not know the secret thief");
// Наследника не обвиняют. Рассказанное отмечено без хода и переживает загрузку.
v=Thief();v.Next();bran=Meet(v,"smith");int hour=v.Turn;string hello=v.Greet(bran);
Check(hello.Contains("Ивар")&&hello.Contains("не ты")&&!v.Grudge&&v.Turn==hour,"heir hears the story, not the blame");
v=Reload(v);bran=Meet(v,"smith");Check(!v.Greet(bran).Contains("Ивар")&&v.Say(bran,"theft").line.Contains("Ивар"),"told once, still available on request");
// Урок один раз, лечение только раненым.
v=Village.New();var zhdan=Meet(v,"sawyer");
Check(v.Say(zhdan,"lesson").spent&&v.World.Hero.Progress(Skills.Carpentry).Theory==1,"lesson by choice");
Meet(v,"sawyer");Check(Ask(v,zhdan,"lesson") is {Ready:false}&&Quiet(v,zhdan,"lesson"),"no second lesson");
v=Reload(v);zhdan=Meet(v,"sawyer");Check(!Ask(v,zhdan,"lesson")!.Ready,"lesson is remembered after reload");
v=Village.New();var yara=v.Folks.First(n=>n.Name=="Яра");Meet(v,yara.Role);
Check(!Ask(v,yara,"heal")!.Ready&&Quiet(v,yara,"heal"),"healthy hero wastes no turn");
v.HP=3;Check(v.Say(yara,"heal").spent&&v.HP==7,"healing by choice");
v.Player=spotB;Check(Quiet(v,yara,"heal"),"no healing from afar");v.HP=0;v.Player=yara.At+new P(0,1);Check(!v.Near(yara)&&Quiet(v,yara,"heal"),"the dead do not talk");
// Урок не превращается в рассказ о краже меча.
v=Village.New();var tutor=v.Folks.First(n=>n.Role=="sawyer");v.Player=tutor.At+new P(0,1);v.Say(tutor,"lesson");v.Player=tutor.At+new P(0,1);
Check(v.Greet(tutor).Contains("увереннее")&&!v.Greet(tutor).Contains("краж"),"pupil is greeted as a pupil");
v.Next();v.Player=tutor.At+new P(0,1);Check(v.Greet(tutor).Contains("Дерево счёт любит"),"heir is not told about a theft that never was");
// Прежний герой: длинное имя, своя жизнь, меч только по просьбе.
v=Village.New(new("carpenter"));v.Sword=null;v.World.Hero.Habits[0]=2;v.World.Hero.Name="Велислав Железнобородый";v.Next();
var forebear=Meet(v,"old");v.Greet(forebear);
Check(!v.Armed&&v.Say(forebear,"life").line is var tale&&tale.Contains("плотник")&&tale.Contains("побеждено: 2")&&!v.Armed,"former hero tells his own life");
Check(v.Say(forebear,"gift").spent&&v.Armed&&v.TakenBy<0&&Blades(v)==1&&(!v.Near(forebear)||Ask(v,forebear,"gift")==null),"blade passes on request and once");
// Волк не собеседник, меч под ногами жителя важнее разговора.
v=Village.New();var wolf=v.Folks.First(n=>n.Role=="wolf");Check(v.Partner(wolf.At)==null,"wolves do not talk");
bran=v.Folks.First(n=>n.Role=="smith");v.Sword=bran.At;Check(v.Partner(bran.At)==null&&v.Verb(bran.At)=="Взять меч","blade under a person comes first");
// Торговля.
int Coins(Village x)=>x.World.Lives.Sum(l=>l.Money)+x.Folks.Concat(x.Away.Values.SelectMany(l=>l.Folks)).Sum(n=>n.Shop?.Money??0)+Total(x,Items.Coin);
Being Bran(Village x)=>x.Folks.First(n=>n.Role=="smith");
Being Zhdan(Village x)=>x.Folks.First(n=>n.Role=="sawyer");
bool Seek(Village x,Func<Being> who)=>Trek(x,p=>p.Dist(who().At)==1);
// Перепродажа без обработки не приносит денег ни у одного торговца и ни при каких отношениях.
var moods=new List<Village>();
foreach(bool thief in new[]{false,true})foreach(bool pupil in new[]{false,true}){
 var x=thief?Thief():Village.New();if(thief)Talk(x,"guard");
 if(pupil)Zhdan(x).Remember("lesson",x.Id,x.Turn);moods.Add(x);
}
Check(moods.All(x=>Market.All.Where(t=>t.Sells>0).All(b=>Market.All.Where(t=>t.Buys>0&&t.Id==b.Id&&t.Quality==b.Quality).All(t=>
 x.Price(x.Folks.First(n=>n.Role==b.Role),true,b.Id,b.Quality)>x.Price(x.Folks.First(n=>n.Role==t.Role),false,t.Id,t.Quality)))),"no profit from reselling the same thing");
// (1) Новый старт: руда Брану, доски у Ждана, ручей без топора.
v=Village.New();int purse=Coins(v);
Check(Trek(v,p=>p.Dist(Village.Mine)==1)&&v.Use(Village.Mine)&&v.Use(Village.Mine)&&Seek(v,()=>Bran(v)),"two ores brought to the smith");
Check(v.Deal(Bran(v),false,Items.Ore,0,2)&&v.World.Hero.Money==6&&Bran(v).Shop!.Money==14&&Bran(v).Shop!.Count(Items.Ore,0)==2,"smith buys ore for coins");
Check(Seek(v,()=>Zhdan(v))&&v.Deal(Zhdan(v),true,Items.Board,0,2)&&v.World.Hero.Money==2&&Bits(v,Items.Board)==2&&Zhdan(v).Shop!.Count(Items.Board,0)==4&&Coins(v)==purse,"two boards bought, no coin lost");
Check(Trek(v,p=>p.Dist(Village.Gate)==1)&&v.Use(Village.Gate)&&Trek(v,p=>p==new P(24,14))&&v.Use(ford)&&v.Step(new(0,1))&&v.Use(ford2)&&ToLog(v)&&!v.World.Hero.Axe&&v.World.Hero.Wood==0&&v.HP>0,$"bought boards bridge the creek, hp {v.HP}");
// (2) Выковать, продать, другим героем выкупить именно этот топор.
v=Village.New(new("smith"));v.World.Hero.Money=0;
Check(Trek(v,p=>p.Dist(Village.Mine)==1)&&v.Use(Village.Mine)&&v.Use(Village.Mine)&&v.Use(Village.Mine)&&Trek(v,p=>p.Dist(forge)==1)&&v.Use(forge)&&v.World.Hero.Count(Items.Axe,1)==1,"smith forges a fine axe");
Check(Seek(v,()=>Zhdan(v))&&v.Deal(Zhdan(v),false,Items.Axe,1,1)&&v.World.Hero.Money==9&&!v.World.Hero.Axe&&Zhdan(v).Shop!.Count(Items.Axe,1)==1,"fine axe hangs at the sawmill");
v.Next();v=Reload(v);purse=Coins(v);
Check(v.World.Hero.Money==0&&Trek(v,p=>p.Dist(Village.Mine)==1)&&Enumerable.Range(0,3).All(_=>v.Use(Village.Mine))&&Seek(v,()=>Bran(v))&&v.Deal(Bran(v),false,Items.Ore,0,3),"heir earns by ore");
Check(Trek(v,p=>p.Dist(Village.Mine)==1)&&Enumerable.Range(0,2).All(_=>v.Use(Village.Mine))&&Seek(v,()=>Bran(v))&&v.Deal(Bran(v),false,Items.Ore,0,2)&&v.World.Hero.Money==15,"second load of ore");
Check(Seek(v,()=>Zhdan(v))&&v.Deal(Zhdan(v),true,Items.Axe,1,1)&&v.World.Hero.Count(Items.Axe,1)==1&&v.World.Hero.Money==2&&Total(v,Items.Axe)==1&&Zhdan(v).Shop!.Count(Items.Axe,1)==0&&Coins(v)==purse,"heir buys back the very same axe");
// (4) Свидетель кражи отказывает, после возврата торгует хуже, наследника не касается.
v=Thief();v.Ore=2;Meet(v,"smith");Check(Free(v,()=>v.Deal(Bran(v),false,Items.Ore,0,1))&&v.Bar(Bran(v),false,Items.Ore,0,1).Contains("клинок")&&Ask(v,Bran(v),"shop") is {Ready:false},"robbed smith closes the shop");
v.Say(Bran(v),"return");Meet(v,"smith");Check(v.Price(Bran(v),false,Items.Ore,0)==2&&v.Price(Bran(v),true,Items.Axe,0)==13&&v.Terms(Bran(v)).Contains("кражу")&&v.Deal(Bran(v),false,Items.Ore,0,1)&&v.World.Hero.Money==2,"trade resumes on worse terms");
v.Next();Meet(v,"smith");Check(v.Price(Bran(v),false,Items.Ore,0)==3&&v.Terms(Bran(v))=="Обычная цена.","heir gets the usual price");
v=Village.New();v.World.Hero.Money=3;Meet(v,"sawyer");v.Say(Zhdan(v),"lesson");Meet(v,"sawyer");
Check(v.Price(Zhdan(v),true,Items.Board,0)==1&&v.Terms(Zhdan(v)).Contains("ученику")&&v.Price(Bran(v),false,Items.Ore,0)==3&&v.Deal(Zhdan(v),true,Items.Board,0,3)&&v.World.Hero.Money==0,"pupil pays less for boards, only at his teacher");
// Отказы ничего не списывают: расстояние, деньги, запас, место, количество, чужой товар.
v=Village.New();v.World.Hero.Money=100;var saws=Meet(v,"sawyer");
Check(Free(v,()=>v.Deal(saws,true,Items.Board,0,7))&&Free(v,()=>v.Deal(saws,true,Items.Board,0,0))&&Free(v,()=>v.Deal(saws,true,Items.Board,0,-2))&&Free(v,()=>v.Deal(saws,false,Items.Board,0,1))&&Free(v,()=>v.Deal(saws,true,Items.Ore,0,1))&&Free(v,()=>v.Deal(Bran(v),true,Items.Axe,0,1)),"wrong lots are refused whole");
v.World.Hero.Wood=3;Check(Free(v,()=>v.Deal(saws,true,Items.Board,0,1))&&v.Most(saws,true,Items.Board,0)==0,"no room, no purchase");
v.World.Hero.Wood=0;v.World.Hero.Money=3;Check(Free(v,()=>v.Deal(saws,true,Items.Board,0,2))&&v.Most(saws,true,Items.Board,0)==1,"no money, no purchase");
v.World.Hero.Give(Items.Axe,3);Check(v.Most(saws,false,Items.Axe,0)==2&&Free(v,()=>v.Deal(saws,false,Items.Axe,0,3))&&v.Deal(saws,false,Items.Axe,0,2)&&saws.Shop!.Money==4,"purse of a trader is finite");
v=Village.New();v.Sword=null;v.Heart=null;Meet(v,"smith");Check(v.Price(Bran(v),false,"sword",0)==0&&v.World.Hero.Items.Count==0&&Free(v,()=>v.Deal(Bran(v),false,"sword",0,1)),"unique things are not for sale");
v.HP=0;Check(Free(v,()=>v.Deal(Bran(v),true,Items.Axe,0,1)),"the dead do not trade");
// Дубинка из руки продаётся, запас не пополняется загрузкой, старые сохранения получают его один раз.
v=Village.New();v.World.Hero.Give(Items.Club,1);v.Wield(Items.Club);saws=Meet(v,"sawyer");Check(v.Deal(saws,false,Items.Club,0,1)&&v.Damage==1&&v.World.Hero.Money==5,"sold club leaves the hand");
v.World.Hero.Money=100;Meet(v,"sawyer");v.Deal(saws,true,Items.Board,0,6);v=Reload(Reload(v));Check(Zhdan(v).Shop!.Count(Items.Board,0)==0&&Json(Reload(v))==Json(v),"empty shelf stays empty after reload");
var closedShop=System.Text.Json.Nodes.JsonNode.Parse(Before(Village.New()))!.AsObject();foreach(var n in closedShop["Folks"]!.AsArray())n!.AsObject().Remove("Shop");
v=FromJson(closedShop.ToJsonString());Check(Bran(v).Shop is {Money:20}&&Zhdan(v).Shop!.Count(Items.Board,0)==6,"old world opens its shops once");

// Снаряжение: три слота, одна и та же вещь в сумке и на герое.
Village Geared(int wood=0){var x=Village.New();x.Player=spotA;x.World.Hero.Give(Items.Vest,1);x.World.Hero.Give(Items.Pack,1);x.World.Hero.Axe=true;x.World.Hero.Wood=wood;return x;}
v=Geared();var gear=v.World.Hero;
Check(gear.Used==4&&v.Compare(Items.OnBack,Items.Pack)=="мест 3 → 5"&&v.Compare(Items.OnBody,Items.Vest)=="защита 0 → 1"&&v.Compare(Items.InHand,Items.Axe)=="урон 1 → 3"&&v.Turn==0&&gear.Back==null,"gear is compared before it is worn");
Check(v.Wear(Items.Pack)&&v.Room==5&&gear.Used==2&&v.Wear(Items.Vest)&&gear.Armor==1&&gear.Used==0&&v.Wield(Items.Axe)&&v.Damage==3&&v.Weapon=="Топор"&&v.Turn==3,"three slots change the numbers");
Check(Free(v,()=>v.Wear(Items.Pack))&&Free(v,()=>v.Wear(Items.Axe))&&Free(v,()=>v.Wield(Items.Vest))&&Bits(v,Items.Pack)==1&&Bits(v,Items.Vest)==1&&Bits(v,Items.Axe)==1,"worn twice or in a wrong slot is refused");
Near(v,trees[0]);Check(v.Use(trees[0])&&v.World.Hero.Wood==1,"axe in hand still cuts trees");
var dressed=Reload(v);Check(Json(dressed)==Json(v)&&dressed.Room==5&&dressed.World.Hero is {Armor:1,Hand:Items.Axe},"gear survives reload");
// Полную сумку без мешка не унести: сначала разгрузка, либо лишнее сразу под ноги.
v=Geared();v.Wear(Items.Pack);v.Wear(Items.Vest);v.Player=spotA;v.World.Hero.Wood=5;
Check(v.World.Hero.Used==10&&Free(v,()=>v.Doff(Items.OnBack))&&Free(v,()=>v.PutDown(Items.Pack,0,1))&&v.Bound(Items.Pack,0,1).Contains("Разгрузись"),"full bag holds the pack on the back");
Check(v.Excess(Items.OnBack).Single() is {Id:Items.Wood,Count:3}&&v.World.Hero.Wood==5&&v.Doff(Items.OnBack,true)&&v.World.Hero is {Wood:2,Back:null}&&v.World.Hero.Used==6&&Total(v,Items.Wood)==5&&Total(v,Items.Pack)==1&&v.Piles(spotA).Single().Count==3,"excess goes to the ground, nothing is lost");
v=Geared(5);v.World.Hero.Back=Items.Pack;v.World.Hero.Body=Items.Vest;Meet(v,"sawyer");
Check(Free(v,()=>v.Deal(Zhdan(v),false,Items.Pack,0,1))&&v.Deal(Zhdan(v),false,Items.Wood,0,2)&&v.World.Hero.Money==4,"loaded pack is not sold");
Meet(v,"sawyer");Check(v.Deal(Zhdan(v),false,Items.Pack,0,1)&&v.World.Hero is {Back:null,Money:9}&&v.Room==3&&Zhdan(v).Shop!.Count(Items.Pack,0)==2,"empty pack is sold off the back");
// Подбор лишнего не снимает стёганку, порядок получения вещей не важен.
foreach(bool vestFirst in new[]{false,true})foreach(int clubs in new[]{3,5}){
 v=Village.New();v.Player=spotA;var bearer=v.World.Hero;
 foreach(var id in vestFirst?new[]{Items.Vest,Items.Pack}:new[]{Items.Pack,Items.Vest}){bearer.Give(id,1);v.Wear(id);v.Player=spotA;}
 bearer.Give(Items.Club,clubs);string tag=$"{vestFirst} {clubs}";
 var spare=v.Excess(Items.OnBack);
 Check(spare.Count>0&&Free(v,()=>v.Doff(Items.OnBack))&&bearer is {Body:Items.Vest,Back:Items.Pack},"plain removal is refused "+tag);
 Check(v.Doff(Items.OnBack,true)&&bearer is {Body:Items.Vest,Back:null}&&bearer.Used<=bearer.Load*2,"unloading fits the bag, vest stays on "+tag);
 Check(spare.All(s=>v.Piles(spotA).Any(l=>l.Same(s.Id,s.Quality)&&l.Count==s.Count))&&v.Piles(spotA).Count()==spare.Count,"preview equals what is dropped "+tag);
 v=Reload(v);Check(Total(v,Items.Club)==clubs&&Total(v,Items.Vest)==1&&Total(v,Items.Pack)==1&&v.World.Hero.Body==Items.Vest,"nothing lost after reload "+tag);
}
// Два комплекта одного героя: защита в бою против груза.
(int hp,int load) Trip(bool vest){
 var x=Geared();x.World.Hero.Lose(vest?Items.Pack:Items.Vest,1,0);x.Wear(vest?Items.Vest:Items.Pack);x.Wield(Items.Axe);
 foreach(var n in x.Folks.Where(n=>n.Role=="wolf").Skip(1))n.Hp=0;
 var w=x.Folks.First(n=>n.Role=="wolf");w.Hp=12;x.Player=w.At+Village.Dir.First(d=>x.Passable(w.At+d));
 while(w.Hp>0)x.Use(w.At);
 return (x.HP,x.World.Hero.Load*2-x.World.Hero.Used);
}
var armed2=Trip(true);var laden=Trip(false);
Check(armed2.hp>laden.hp&&laden.load>armed2.load,$"vest saves blood {armed2.hp}>{laden.hp}, pack carries more {laden.load}>{armed2.load}");
// Покупка у разных торговцев из честного заработка: вещь в мире одна.
v=Village.New();v.World.Hero.Money=18;Meet(v,"smith");Check(v.Deal(Bran(v),true,Items.Vest,0,1)&&Free(v,()=>v.Deal(Bran(v),true,Items.Vest,0,1))&&v.Wear(Items.Vest),"vest is bought from the smith");
Meet(v,"sawyer");Check(v.Deal(Zhdan(v),true,Items.Pack,0,1)&&v.Wear(Items.Pack)&&v.World.Hero.Money==0,"pack is bought from the sawyer");
// Гибель и смена жизни: снаряжение остаётся одно и достаётся следующему.
var perished=Reload(v);perished.Wanted=true;perished.HP=1;perished.World.Hero.Struck=1;var hound=perished.Folks.First(n=>n.Role=="guard");hound.At=perished.Player+Village.Dir.First(d=>perished.Passable(perished.Player+d)&&perished.At(perished.Player+d)==null);perished.Wait();
Check(perished.HP==0&&perished.World.Hero is {Body:null,Back:null,Items.Count:0}&&Total(perished,Items.Vest)==1&&Total(perished,Items.Pack)==1,"the fallen leave their gear on the ground");
v.Next();Check(v.World.Hero is {Body:null,Back:null}&&v.Room==3&&v.World.Lives[0].Body==Items.Vest&&Total(v,Items.Vest)==1&&Total(v,Items.Pack)==1,"former hero keeps the gear, heir starts plain");
// «Заря» и другое оружие в руке: загрузка и возврат меча.
v=Thief();v.World.Hero.Axe=true;v.Wield(Items.Axe);v=Reload(v);Check(v.Armed&&v.Damage==3&&Blades(v)==1&&v.Wield(null)&&v.Damage==4&&v.Weapon=="Заря","blade waits while the axe is in hand");
v.Wield(Items.Axe);v=Reload(v);Meet(v,"guard");Check(v.Say(v.Folks.First(n=>n.Role=="guard"),"return").spent&&!v.Armed&&v.Damage==3&&Blades(v)==1&&!v.Wanted,"blade is returned even with the axe in hand");
// Лавка версии 0.6 получает снаряжение один раз.
v=Village.New();foreach(var n in v.Folks.Where(n=>n.Shop!=null)){n.Shop!.Goods.RemoveAll(s=>s.Id is Items.Vest or Items.Pack);n.Shop.Money=7;}
var stall=System.Text.Json.Nodes.JsonNode.Parse(Json(v))!.AsObject();stall["Version"]=4;v=FromJson(stall.ToJsonString());
Check(v.Upgraded&&Bran(v).Shop is {Money:7}&&Bran(v).Shop!.Count(Items.Vest,0)==1&&Zhdan(v).Shop!.Count(Items.Pack,0)==1&&Json(Reload(v))==Json(v),"shops of 0.6 get gear once");
// Характеристики, бой, уклонение и торговля.
Village Natured(string nature,params string[] traits)=>Village.New(new("wanderer","unknown",traits){Nature=nature});
Check(!new Build(){Nature="other"}.Valid&&Origins.Natures.All(n=>new Build(){Nature=n.Id}.Valid)&&Origins.Natures.Select(n=>n.Id).Distinct().Count()==Origins.Natures.Length,"nature is chosen from the list");
Check(Natured("strong").World.Hero is {Load:4,Sense:3,Evasion:0,Boost:50}&&Natured("nimble").World.Hero is {Load:2,Evasion:20,Sense:5}&&Natured("keen").World.Hero is {Load:3,Sense:9,Boost:30}&&Natured("bookish").World.Hero is {Load:2,Boost:100}&&Natured("even").World.Hero is {Load:3,Sense:5,Evasion:0,Boost:50},"every stat has an exact effect");
Check(Json(Natured("even"))==Json(Village.New())&&Json(Reload(Natured("nimble")))==Json(Natured("nimble"))&&Reload(Natured("nimble")).World.Hero.Evasion==20,"plain hero is unchanged, stats survive reload");
v=Natured("nimble");v.Next();Check(v.World.Hero.Stats is {Dexterity:8,Strength:8},"heir has his own nature");
// Восприятие: внимательный замечает волка раньше, чем тот его, обычный — позже.
Village Spy(string nature){var x=Natured(nature);var w=x.Folks.First(n=>n.Role=="wolf");foreach(var n in x.Folks.Where(n=>n.Role=="wolf"&&n!=w))n.Hp=0;x.Player=w.At+new P(-8,0);return x;}
Check(Spy("keen").Threats.Count==1&&Spy("keen").Warning.Contains("восток, шагов 8")&&Spy("keen").Warning.Contains("ещё не чует")&&Spy("even").Threats.Count==0&&Spy("even").Warning=="","keen eye warns before the wolf wakes");
// Схватка на одном месте: опыт только за настоящую победу и пережитое нападение.
Village Duel(Village x,int hp,int turn=0){
 foreach(var n in x.Folks.Where(n=>n.Role=="wolf").Skip(1))n.Hp=0;
 var w=x.Folks.First(n=>n.Role=="wolf");w.Hp=hp;x.Player=w.At+Village.Dir.First(d=>x.Passable(w.At+d));x.Turn=turn;return x;
}
void Fight(Village x){var w=x.Folks.First(n=>n.Role=="wolf");while(w.Hp>0&&x.HP>0)x.Use(w.At);}
v=Duel(Village.New(),2);Fight(v);
Check(v.HP==9&&Lvl(v,Skills.Melee)==1&&v.Damage==2&&v.World.Hero.Skills[Skills.Dodge] is {Practice:0,Exp:5},"one real fight teaches to strike");
string wise=Grown(v);v.Player=spotA;for(int i=0;i<5;i++)v.Wait();v.Use(spotA+new P(1,0));v.Step(new(5,5));Check(Grown(v)==wise,"empty blows and waiting teach nothing");
v=Duel(Village.New(),99);v.World.Hero.Give(Items.Axe,1);for(int i=0;i<3;i++)v.Wait();
Check(Lvl(v,Skills.Dodge)==1&&v.World.Hero.Evasion==10&&Lvl(v,Skills.Melee)==0,"survived bites teach to dodge");
v=Village.New();for(int i=0;i<40;i++){v.World.Hero.Progress(Skills.Melee).Train(10,Skills.Info(Skills.Melee).Cap);v.World.Hero.Progress(Skills.Dodge).Train(5,Skills.Info(Skills.Dodge).Cap);v.World.Hero.Progress(Skills.Trading).Train(5,Skills.Info(Skills.Trading).Cap);}
Check(v.Damage==3&&v.World.Hero.Evasion==20&&Lvl(v,Skills.Trading)==2,"field skills stop at their caps");
// Случай повторяется после загрузки и близок к обещанной доле.
v=Duel(Natured("nimble"),99);var rerun=Reload(v);v.HP=rerun.HP=10;
for(int i=0;i<9;i++){v.Wait();rerun.Wait();}
Check(Json(v)==Json(rerun)&&v.HP is >0 and <10,"luck is the same after reload");
int slips=0;for(int t=0;t<500;t++){var x=Duel(Natured("nimble"),99,t*2);x.Wait();if(x.HP==10)slips++;}
Check(slips is >=70 and <=130,$"twenty percent is close to twenty: {slips} of 500");
// Новичок и специалист на одном отрезке: волк на пути, одинаковое оружие.
(double hp,double turns) Average(Func<Village> who){double sum=0,time=0;for(int t=0;t<40;t++){var x=Duel(who(),12,t*7);x.World.Hero.Give(Items.Club,1);x.World.Hero.Hand=Items.Club;Fight(x);sum+=x.HP;time+=x.Turn-t*7;}return (sum/40,time/40);}
Village Veteran(){var x=Natured("nimble");x.World.Hero.Progress(Skills.Melee).Practice=2;x.World.Hero.Progress(Skills.Dodge).Practice=2;return x;}
var green=Average(()=>Village.New());var expert=Average(Veteran);
Check(expert.hp>green.hp+1.5&&expert.turns<green.turns,$"same fight: novice keeps {green.hp:0.0} hp in {green.turns:0.0} turns, veteran {expert.hp:0.0} in {expert.turns:0.0}");
// Торговля: опыт за первую значимую сделку с товаром, обратная продажа и мелочь не учат.
v=Village.New();v.World.Hero.Money=40;v.World.Hero.Wood=2;Meet(v,"smith");v.Deal(Bran(v),true,Items.Vest,0,1);
Check(v.World.Hero.Skills[Skills.Trading].Exp==5,"first big deal teaches");
Meet(v,"smith");v.Deal(Bran(v),false,Items.Vest,0,1);Meet(v,"smith");v.Deal(Bran(v),true,Items.Vest,0,1);v=Reload(v);
Meet(v,"sawyer");v.Deal(Zhdan(v),false,Items.Wood,0,1);Check(v.World.Hero.Skills[Skills.Trading] is {Practice:0,Exp:5},"reselling the same thing and small change teach nothing");
Meet(v,"sawyer");v.Deal(Zhdan(v),true,Items.Pack,0,1);
Check(Lvl(v,Skills.Trading)==1&&v.Price(Bran(v),true,Items.Axe,1)==13&&v.Price(Zhdan(v),true,Items.Board,0)==2&&v.Price(Bran(v),false,Items.Ore,0)==3&&v.Terms(Bran(v)).Contains("дешевле на 1"),"trader pays less for dear goods only");
foreach(var x in moods)x.World.Hero.Progress(Skills.Trading).Practice=2;
Check(moods.All(x=>Market.All.Where(t=>t.Sells>0).All(b=>Market.All.Where(t=>t.Buys>0&&t.Id==b.Id&&t.Quality==b.Quality).All(t=>
 x.Price(x.Folks.First(n=>n.Role==b.Role),true,b.Id,b.Quality)>x.Price(x.Folks.First(n=>n.Role==t.Role),false,t.Id,t.Quality)))),"skilled trader has no endless profit");
// Раны и помощь.
Village Bitten(params string[] gear){
 for(int t=0;;t+=7){
  var x=Duel(Village.New(),99,t);foreach(var id in gear){x.World.Hero.Give(id,1);x.World.Hero.Fill(Items.Info(id).Slot,id);}
  while(x.HP>6)x.Wait();
  if(x.HP==6)return x;
 }
}
v=Bitten();Check(v.World.Hero.Wound&&v.Journal.Any(l=>l.StartsWith("Тяжёлый укус!")&&l.Contains("урон -1")&&l.Contains("Яра"))&&!v.Healthy,"deep bite leaves a wound and says how to heal");
int before29=v.HP;v.Folks.RemoveAll(n=>n.Role=="wolf");for(int i=0;i<30;i++)v.Wait();Check(v.HP==before29&&v.World.Hero.Wound,"wound does not drain health and does not vanish");
v.World.Hero.Give(Items.Axe,1);v.World.Hero.Hand=Items.Axe;Check(v.Damage==2+Lvl(v,Skills.Melee)&&v.Scent==9&&Reload(v).World.Hero.Wound&&Json(Reload(v))==Json(v),"wound weakens blows, draws beasts and survives reload");
v.World.Hero.Hand=null;Check(v.Damage==1,"bare hands never fall below one");
// Зверь за 8 клеток спит, пока крови нет.
foreach(bool blood in new[]{false,true}){
 v=Village.New();var scent=v.Folks.First(n=>n.Role=="wolf");foreach(var n in v.Folks.Where(n=>n.Role=="wolf"&&n!=scent))n.Hp=0;
 v.Player=scent.At+new P(-8,0);v.World.Hero.Wound=blood;P den=scent.At;for(int i=0;i<4;i++)v.Wait();
 Check((scent.At!=den)==blood,"blood wakes the beast at eight steps: "+blood);
}
// Перевязь: здоровому не тратится, раненому один расход и один ход, учит только рана.
v=Village.New();v.World.Hero.Give(Items.Bandage,2);Check(Free(v,()=>v.Treat())&&v.World.Hero.Count(Items.Bandage)==2,"healthy hero spends no bandage");
v.HP=9;Check(v.Treat()&&v.HP==10&&v.World.Hero.Count(Items.Bandage)==1&&v.Turn==1&&Lvl(v,Skills.Aid)==0&&!v.World.Hero.Skills.ContainsKey(Skills.Aid),"scratches heal but teach nothing");
v.HP=5;v.World.Hero.Wound=true;Check(v.Treat()&&v.HP==7&&!v.World.Hero.Wound&&Lvl(v,Skills.Aid)==1&&v.World.Hero.Care==3&&v.World.Hero.Count(Items.Bandage)==0,"real wound teaches first aid");
v.HP=5;Check(Free(v,()=>v.Treat()),"no bandage, no treatment");v.World.Hero.Give(Items.Bandage,1);Check(v.Treat()&&v.HP==8,"skill heals more");
v.HP=0;v.World.Hero.Give(Items.Bandage,1);Check(Free(v,()=>v.Treat()),"the dead are not healed");
// Ткань и перевязь: покупка у Яры, шитьё не учит.
Being Healer(Village x)=>x.Folks.First(n=>n.Name=="Яра");
v=Village.New();v.World.Hero.Money=5;Meet(v,"villager");Check(v.Deal(Healer(v),true,Items.Cloth,0,1)&&v.World.Hero.Money==3,"cloth is bought from the healer");
Meet(v,"villager");Check(v.Deal(Healer(v),true,Items.Bandage,0,1)&&v.World.Hero.Money==0&&Healer(v).Shop!.Count(Items.Bandage,0)==1,"bandage is bought from the healer");
v.Player=spotA;Check(v.Craft("bandage")&&v.World.Hero.Count(Items.Bandage)==3&&v.World.Hero.Count(Items.Cloth)==0&&!v.World.Hero.Skills.ContainsKey(Skills.Aid)&&Free(v,()=>v.Craft("bandage")),"sewing gives two bandages and no skill");
// Рана в бою на перевале, перевязь на месте. Без расходников помогает Яра.
v=Out(Village.New());foreach(var n in v.Folks)n.Hp=n.Role=="wolf"?30:n.Hp;var ridge=v.Folks.First(n=>n.Role=="wolf");v.World.Hero.Give(Items.Bandage,1);
v.Player=ridge.At+Village.Dir.First(d=>v.Passable(ridge.At+d));while(!v.World.Hero.Wound&&v.HP>0)v.Use(ridge.At);
ridge.Hp=0;Check(!v.Town&&v.World.Hero.Wound&&v.Treat()&&!v.World.Hero.Wound&&v.HP>=6,"wound is dressed on the pass");
v=Bitten();foreach(var n in v.Folks.Where(n=>n.Role=="wolf"))n.Hp=0;Meet(v,"villager");
Check(Ask(v,Healer(v),"heal") is {Ready:true} help&&help.Text.Contains("рану")&&v.Say(Healer(v),"heal").spent&&v.Healthy&&v.HP==10,"healer closes the wound without supplies");
Meet(v,"villager");Check(!Ask(v,Healer(v),"heal")!.Ready&&!v.Greet(Healer(v)).Contains("живого места")&&Quiet(v,Healer(v),"heal"),"healer sees that nothing hurts");
v.HP=10;v.World.Hero.Wound=true;Meet(v,"villager");Check(Ask(v,Healer(v),"heal")!.Ready&&v.Use(Healer(v).At)&&!v.World.Hero.Wound,"wound is treated even at full health");
// Стёганка спасает от раны, когда смягчает укус, а наследник приходит здоровым.
v=Duel(Village.New(),99);v.World.Hero.Give(Items.Vest,1);v.World.Hero.Body=Items.Vest;v.HP=7;v.World.Hero.Struck=0;int bites=v.World.Hero.Struck;v.Wait();Check(v.HP==7&&!v.World.Hero.Wound&&v.World.Hero.Struck==bites+1,"softened bite leaves no wound");
v=Bitten();v.Next();Check(v.HP==10&&!v.World.Hero.Wound&&v.World.Lives[0].Wound&&v.Healthy,"heir comes healthy");
// Износ и починка.
v=Village.New();var smith30=v.World.Hero;smith30.Give(Items.Axe,1);smith30.Give(Items.Axe,1,1);
Check(!Json(v).Contains("\"Wear\"")&&Items.Full(Items.Axe,1)==2*Items.Full(Items.Axe,0)&&new[]{Items.Vest,Items.Pack,Items.Ore,Items.Board}.All(id=>Items.Full(id,0)==0),"new things carry no wear, only tools and weapons have limits");
// Срок службы: рубим, пока топор цел. Добротный служит вдвое дольше и продаётся дороже.
int Lasts(int quality){
 var w=Village.New();w.World.Hero.Give(Items.Axe,1,quality);int n=0;
 for(;n<200;n++){
  w.Stumps.Clear();w.World.Hero.Wood=0;var tree=Enumerable.Range(0,Village.W*Village.H).Select(i=>new P(i%Village.W,i/Village.W)).First(q=>w.TileAt(q)=='T'&&!w.Rim(q)&&w.Passable(q+new P(1,0)));
  w.Player=tree+new P(1,0);if(!w.Use(tree))break;
 }
 Check(w.World.Hero.Count(Items.Axe)==1&&w.World.Hero.Working(Items.Axe)==null&&w.Journal.Count(l=>l.Contains("осталось 5"))==1&&w.Journal.Any(l=>l.Contains("сломана")),"axe warns, breaks and stays in the bag "+quality);
 return n;
}
int plain30=Lasts(0),fine30=Lasts(1);Check(plain30==30&&fine30==60,$"fine axe lasts longer: {plain30} and {fine30}");
Being Zhd(Village x)=>x.Folks.First(n=>n.Role=="sawyer");Being Brn(Village x)=>x.Folks.First(n=>n.Role=="smith");
Check(v.Price(Zhd(v),false,Items.Axe,1)>v.Price(Zhd(v),false,Items.Axe,0)&&v.Price(Zhd(v),false,Items.Axe,1,30)<v.Price(Zhd(v),false,Items.Axe,1),"quality and wear set the price");
// Изнашивает только работа: ожидание, ходьба, осмотр и отказ — нет.
v=Village.New();smith30=v.World.Hero;smith30.Give(Items.Club,1);v.Wield(Items.Club);v.Player=spotA;for(int i=0;i<20;i++){v.Wait();v.Step(Village.Dir[i%4]);}
Check(smith30.Count(Items.Club,0)==1,"waiting and walking wear nothing");
v=Duel(Village.New(),99);smith30=v.World.Hero;smith30.Give(Items.Club,1);smith30.Hand=Items.Club;var foe30=v.Folks.First(n=>n.Role=="wolf"&&n.At.Dist(v.Player)==1);v.Use(foe30.At);
Check(smith30.Count(Items.Club,0,1)==1&&smith30.Hand==Items.Club,"one blow is one wear");
v.HP=10;smith30.Reset(smith30.Items.First(s=>s.Id==Items.Club),23);v.Use(foe30.At);Check(smith30.Hand==null&&smith30.Count(Items.Club)==1&&v.Weapon=="Кулаки"&&!v.Wield(Items.Club),"broken weapon leaves the hand and cannot be wielded");
v=Duel(Village.New(),99);v.Sword=null;v.Use(v.Folks.First(n=>n.Role=="wolf"&&n.At.Dist(v.Player)==1).At);Check(v.Armed&&!Json(v).Contains("\"Wear\""),"unique blade never wears");
// Сломанный топор не рубит и не мастерит, в дело идёт целый.
v=Village.New();smith30=v.World.Hero;smith30.Give(Items.Axe,1,1,60);smith30.Wood=2;Check(v.Block(Crafts.Get("club")).Contains("сломан")&&smith30.Yield==1,"broken axe gives no bonus and makes nothing");
smith30.Give(Items.Axe,1);v.Player=spotA;Check(v.Craft("club")&&smith30.Count(Items.Axe,0,1)==1&&smith30.Count(Items.Axe,1,60)==1,"the working axe does the job");
// Состояние экземпляра: земля, подъём, загрузка, смена жизни, гибель.
v=Village.New();smith30=v.World.Hero;smith30.Give(Items.Axe,1,0,7);smith30.Give(Items.Axe,1,0,19);v.Player=spotA;
Check(v.PutDown(Items.Axe,0,1,19)&&v.Piles(spotA).Single() is {Wear:19}&&smith30.Count(Items.Axe,0,7)==1,"wear lies on the ground with its axe");
v=Reload(v);Check(v.Piles(spotA).Single().Wear==19&&v.World.Hero.Count(Items.Axe,0,7)==1&&Json(Reload(v))==Json(v),"wear survives reload");
Check(v.Use(v.Player)&&v.World.Hero.Count(Items.Axe,0,19)==1&&v.World.Hero.Count(Items.Axe)==2,"wear is picked up as it was");
v.HP=1;v.Player=v.Folks.First(n=>n.Role=="wolf").At+new P(-1,0);P end30=v.Player;while(v.HP>0)v.Wait();Check(v.Piles(end30).Where(s=>s.Id==Items.Axe).Select(s=>s.Wear).SequenceEqual(new[]{7,19}),"wear lies at the grave");
// Починка у горна: новичок поднимает добротный топор до половины, мастер полностью.
Village Hearth(){var x=Village.New();x.Player=new(12,11);Brn(x).At=new(13,11);return x;}
v=Hearth();smith30=v.World.Hero;smith30.Give(Items.Axe,1,1,50);var worn30=smith30.Items.Single();
Check(Free(v,()=>v.Mend(Items.Axe,1,50,false))&&smith30.Count(Items.Axe,1,50)==1,"no ore, no repair");
v.Ore=2;Check(v.Quote(worn30,false).Contains("17% → 50%")&&v.Mend(Items.Axe,1,50,false)&&smith30.Count(Items.Axe,1,30)==1&&v.Ore==1&&Lvl(v,Skills.Smithing)==1,"novice restores a half and learns");
smith30.Skills.Clear();smith30.Reset(smith30.Items.First(s=>s.Id==Items.Axe),30);
Check(Free(v,()=>v.Mend(Items.Axe,1,30,false))&&v.Ore==1&&smith30.Skills.Count==0,"useless repair costs and teaches nothing");
Check(Free(v,()=>v.Mend(Items.Axe,0,0,false))&&Free(v,()=>v.Mend(Items.Axe,1,0,true))&&smith30.Skills.Count==0&&smith30.Money==0,"whole or missing thing is not repaired");
smith30.Progress(Skills.Smithing).Practice=1;Check(v.Mend(Items.Axe,1,30,false)&&smith30.Count(Items.Axe,1)==1&&v.Ore==0,"smith restores it whole");
v=Hearth();v.Ore=1;v.World.Hero.Give(Items.Axe,1,0,3);v.Mend(Items.Axe,0,3,false);Check(v.World.Hero.Count(Items.Axe,0)==1&&v.World.Hero.Skills.Count==0,"small fix teaches nothing");
// Бран чинит за деньги, они остаются у него. Оружие остаётся в руке.
v=Hearth();smith30=v.World.Hero;smith30.Give(Items.Club,1,0,12);smith30.Hand=Items.Club;smith30.Money=2;int fee30=Village.Fee(smith30.Items.Single());
Check(fee30==3&&Free(v,()=>v.Mend(Items.Club,0,12,true)),"not enough money for the smith");
smith30.Money=5;int till30=Brn(v).Shop!.Money;Brn(v).At=v.Player+new P(1,0);Check(Ask(v,Brn(v),"mend") is {Ready:true} offer30&&offer30.Text.Contains("монет 3")&&v.Say(Brn(v),"mend").spent&&smith30.Money==2&&Brn(v).Shop!.Money==till30+3&&smith30.Count(Items.Club,0)==1&&smith30.Hand==Items.Club&&smith30.Skills.Count==0,"smith repairs for money kept in his till");
Brn(v).At=v.Player+new P(1,0);Check(Ask(v,Brn(v),"mend")==null,"nothing worn, nothing offered");
v.World.Hero.Give(Items.Axe,1,0,9);smith30.Money=9;v.Wanted=true;Check(Free(v,()=>v.Mend(Items.Axe,0,9,true)),"smith does not serve a wanted thief");
// Полный перебор: купить изношенное, починить у Брана и продать невыгодно при любой торговле.
bool dry30=true;
foreach(int trade in new[]{0,1,2})foreach(var t in Market.All.Where(t=>t.Sells>0&&Items.Full(t.Id,t.Quality)>0))for(int w=0;w<=Items.Full(t.Id,t.Quality);w++){
 var x=Village.New();x.World.Hero.Progress(Skills.Trading).Practice=trade;var seller=x.Folks.First(n=>n.Role==t.Role);
 int cost=x.Price(seller,true,t.Id,t.Quality,w)+Village.Fee(new Stack{Id=t.Id,Quality=t.Quality,Wear=w});
 foreach(var u in x.Folks.Where(n=>n.Shop!=null))dry30&=x.Price(u,false,t.Id,t.Quality)<cost&&x.Price(u,false,t.Id,t.Quality,w)<x.Price(seller,true,t.Id,t.Quality,w);
 foreach(var u in x.Folks.Where(n=>n.Shop!=null&&x.Price(n,false,t.Id,t.Quality)>0))dry30&=x.Price(u,false,t.Id,t.Quality)-x.Price(u,false,t.Id,t.Quality,w)<=Village.Fee(new Stack{Id=t.Id,Quality=t.Quality,Wear=w});
}
Check(dry30,"repair and resale never print money");
// Приёмка: два топора разного качества, один продан изношенным, наследник выкупает и чинит.
v=Hearth();smith30=v.World.Hero;v.Ore=2;Check(v.Craft("axe")&&v.Craft("axe")&&smith30.Count(Items.Axe,0)==1&&smith30.Count(Items.Axe,1)==1,"plain and fine axes from one forge");
for(int i=0;i<24;i++)smith30.Reset(smith30.Working(Items.Axe)!,smith30.Working(Items.Axe)!.Wear+1);
Meet(v,"sawyer");Check(v.Deal(Zhd(v),false,Items.Axe,1,1,24)&&smith30.Money==5&&Zhd(v).Shop!.Count(Items.Axe,1,24)==1,"worn axe is sold as worn");
v=Reload(v);v.Next();var heir30=v.World.Hero;heir30.Money=8;Meet(v,"sawyer");Check(v.Deal(Zhd(v),true,Items.Axe,1,1,24)&&heir30.Count(Items.Axe,1,24)==1&&heir30.Money==0,"heir buys back the same axe");
v.Ore=1;heir30.Progress(Skills.Smithing).Practice=1;v.Player=new(12,11);Check(v.Mend(Items.Axe,1,24,false)&&heir30.Count(Items.Axe,1)==1&&heir30.Yield==2,"heir makes it whole");
// Сундуки и собственность.
Box chest31=Property.Boxes[0],store31=Property.Boxes[1],free31=Property.Boxes[2];
int Every(Village x,string id)=>x.World.Lives.Sum(l=>l.Count(id))+x.Ground.Concat(x.Away.Values.SelectMany(a=>a.Ground)).Concat(x.Boxes!.Values.SelectMany(b=>b)).Concat(x.Folks.Concat(x.Away.Values.SelectMany(a=>a.Folks)).Where(n=>n.Shop!=null).SelectMany(n=>n.Shop!.Goods)).Where(s=>s.Id==id).Sum(s=>s.Count);
Stack Lie(Village x,Box b,string id)=>x.Inside(b).First(s=>s.Id==id);
v=Village.New();Check(Property.Boxes.All(b=>v.TileAt(b.At)=='C'&&!v.Passable(b.At)&&Village.Dir.Any(d=>v.Passable(b.At+d)))&&v.Inside(chest31).All(s=>s.Owner=="smith")&&v.Inside(store31).All(s=>s.Owner=="sawyer")&&!v.Inside(free31).Any(),"three boxes with their owners");
v.Player=chest31.At+new P(-1,0);int goods31=v.Folks.Where(n=>n.Shop!=null).Sum(n=>n.Shop!.Goods.Sum(s=>s.Count));v.Fetch(chest31,Lie(v,chest31,Items.Club),1);
Check(v.Folks.Where(n=>n.Shop!=null).Sum(n=>n.Shop!.Goods.Sum(s=>s.Count))==goods31&&v.Folks.Where(n=>n.Shop!=null).All(n=>n.Shop!.Goods.All(s=>s.Owner==null)),"shop stock is not the chest");v=Village.New();
// E открывает, но ничего не берёт.
v.Player=chest31.At+new P(-1,0);Check(v.Nearby()==chest31.At&&v.Verb(chest31.At)=="Открыть"&&Free(v,()=>v.Use(chest31.At))&&v.World.Hero.Items.Count==0,"plain use of a chest steals nothing");
var ore31=Lie(v,chest31,Items.Ore);int all31=Every(v,Items.Ore);
Check(v.Fetch(chest31,ore31,1)&&v.World.Hero.Count(Items.Ore,0,0,"smith")==1&&Lie(v,chest31,Items.Ore).Count==1&&v.Turn==1&&Every(v,Items.Ore)==all31&&v.Journal[^1].Contains("Брана"),"part of a stack is taken and stays foreign");
v.World.Hero.Give(Items.Ore,1);Check(v.World.Hero.Items.Count(s=>s.Id==Items.Ore)==2&&v.Fair==1,"own and foreign ore do not mix");
Check(Free(v,()=>v.Stow(chest31,v.World.Hero.Items.First(s=>s.Owner==null),1))&&Free(v,()=>v.Fetch(store31,Lie(v,store31,Items.Wood),1)),"no gifts to the owner's chest, no reach from afar");
Check(v.Stow(chest31,v.World.Hero.Items.First(s=>s.Owner=="smith"),1)&&Lie(v,chest31,Items.Ore).Count==2&&v.Inside(chest31).Count()==2,"returned thing joins its stack");
// Земля: чужое остаётся чужим и обычным E не поднимается.
v=Village.New();v.Player=chest31.At+new P(-1,0);v.Fetch(chest31,Lie(v,chest31,Items.Ore),2);v.Player=spotA;Check(v.PutDown(Items.Ore,0,2,0,"smith")&&v.Piles(spotA).Single().Owner=="smith"&&v.Describe(spotA+new P(9,9))!=""&&Free(v,()=>v.Use(spotA))&&v.Piles(spotA).Single().Count==2,"plain use never lifts a foreign thing");
v.World.Hero.Wood=1;v.PutDown(Items.Wood,0,1);Check(v.Use(spotA)&&v.World.Hero.Wood==1&&v.Ore==0,"plain use picks the free thing from the same place");
Check(v.PickUp(spotA,Items.Ore,0,1,0,"smith")&&v.World.Hero.Count(Items.Ore,0,0,"smith")==1&&v.Piles(spotA).Single() is {Count:1,Owner:"smith"}&&Json(Reload(v))==Json(v),"explicit choice lifts part, owner survives reload");
// Общий ящик: частичная стопка, чужая вещь внутри, наследник.
v.Player=free31.At+new P(-1,0);v.World.Hero.Give(Items.Board,4);int boards31=Every(v,Items.Board);
Check(v.Stow(free31,v.World.Hero.Items.First(s=>s.Id==Items.Board),3)&&v.Stow(free31,v.World.Hero.Items.First(s=>s.Owner=="smith"),1)&&v.Inside(free31).Count()==2&&v.World.Hero.Count(Items.Board)==1&&Every(v,Items.Board)==boards31,"common box keeps stacks and owners apart");
v=Reload(v);v.Next();v.Player=free31.At+new P(-1,0);Check(v.Fetch(free31,Lie(v,free31,Items.Board),9)&&v.World.Hero.Count(Items.Board,0)==3&&Lie(v,free31,Items.Ore).Owner=="smith","heir takes the stock, foreign ore is still foreign");
// Торговля: хозяин своё не покупает, другой торговец покупает, выкупленное становится своим.
v=Village.New();v.World.Hero.Give(Items.Ore,1,0,0,"smith");Meet(v,"smith");Check(v.Fair==0&&Free(v,()=>v.Deal(Bran(v),false,Items.Ore,0,1,0,"smith"))&&v.Unsold!="","owner neither buys his ore nor takes it for the blade");
v=Village.New();v.World.Hero.Give(Items.Club,1,0,0,"smith");v.World.Hero.Money=5;Meet(v,"sawyer");
Check(v.Deal(Zhdan(v),false,Items.Club,0,1,0,"smith")&&v.World.Hero.Money==10&&Zhdan(v).Shop!.Goods.Single(s=>s.Id==Items.Club).Owner==null,"another trader becomes the owner");
Meet(v,"sawyer");Check(v.Deal(Zhdan(v),true,Items.Club,0,1)&&v.World.Hero.Items.Single().Owner==null&&v.World.Hero.Money==2,"bought thing is the hero's own, at a loss");
v.World.Hero.Give(Items.Axe,1,0,9,"smith");v.World.Hero.Money=9;Meet(v,"smith");Check(Free(v,()=>v.Mend(Items.Axe,0,9,true,"smith"))&&v.Shabby==null,"owner does not repair his stolen thing for money");
// Обе местности: чужая вещь лежит на перевале, сундуков там нет.
v=Village.New();v.World.Hero.Give(Items.Wood,1,0,0,"sawyer");v=Out(v);Check(Property.Boxes.All(b=>v.BoxAt(b.At)==null),"no town boxes on the pass");
v.PutDown(Items.Wood,0,1,0,"sawyer");P lay31=v.Player;v=Reload(v);Check(v.Piles(lay31).Single().Owner=="sawyer"&&Json(Reload(v))==Json(v),"owner is kept on the pass after reload");
v=Village.New();v.World.Hero.Give(Items.Axe,1,0,0,"sawyer");v.HP=1;v.Player=v.Folks.First(n=>n.Role=="wolf").At+new P(-1,0);P rip31=v.Player;while(v.HP>0)v.Wait();Check(v.Piles(rip31).Single().Owner=="sawyer","death does not change the owner");
// Старые миры: сундуки появляются один раз, прежние вещи не краденые.
v=Village.New();v.World.Hero.Give(Items.Axe,1);v.World.Hero.Wood=2;var old31=System.Text.Json.Nodes.JsonNode.Parse(Json(v))!.AsObject();old31["Version"]=5;old31.Remove("Boxes");v=FromJson(old31.ToJsonString());
Check(v.Upgraded&&v.World.Hero.Items.All(s=>s.Owner==null)&&v.Inside(chest31).Count()==2,"old world gets boxes and no stolen things");
v.Player=chest31.At+new P(-1,0);v.Fetch(chest31,Lie(v,chest31,Items.Ore),1);v=Reload(v);Check(!v.Upgraded&&Lie(v,chest31,Items.Ore).Count==1&&Json(Reload(v))==Json(v),"boxes are not refilled");
// Свидетели и возмещение.
Being Role32(Village x,string role)=>x.Folks.First(n=>n.Role==role);
Village Steal32(P bran,int ore,int club=0){var x=Village.New();Role32(x,"smith").At=bran;x.Player=chest31.At+new P(-1,0);if(ore>0&&!x.Fetch(chest31,Lie(x,chest31,Items.Ore),ore)||club>0&&!x.Fetch(chest31,Lie(x,chest31,Items.Club),club))throw new Exception("not stolen");return x;}
Memory? Case32(Village x)=>x.Claim(Role32(x,"smith"));
P facing32=new(13,12),behind32=new(18,8),far32=new(22,18);
// Перед Браном, за стеной и в его отсутствие.
v=Steal32(facing32,1);Check(v.Sees(facing32,v.Player)&&Case32(v) is {Life:0,Owner:"smith",Closed:<0} c32&&c32.Goods!.Single() is {Id:Items.Ore,Count:1}&&v.Journal[^1].Contains("видит Бран"),"smith sees the theft in front of him");
v=Steal32(behind32,1);Check(behind32.Dist(v.Player)<5&&!v.Sees(behind32,v.Player)&&Case32(v)==null&&v.Journal[^1].Contains("Никто не видел"),"wall hides the theft");
v=Steal32(far32,1);Meet(v,"smith");Check(Case32(v)==null&&v.Closed(Bran(v))==""&&!v.Greet(Bran(v)).Contains("украли")&&Ask(v,Bran(v),Village.Taken)==null,"absent owner knows nothing and trades");
Check(v.Sees(new(17,10),new(13,12))&&v.Sees(new(13,12),new(17,10))&&!v.Sees(new(11,10),new(18,11))&&Enumerable.Range(0,400).All(i=>{P a=new(5+i%20,5+i/20),b=new(14,12);return v.Sees(a,b)==v.Sees(b,a);}),"sight has range and is mutual");
// Подсказка до кражи совпадает с исходом и ничего не тратит.
v=Village.New();v.Player=chest31.At+new P(-1,0);string hint32=v.Watch;Check(v.Turn==0&&hint32.Contains("Бран")&&v.Folks.All(n=>n.Memories.Count==0),"looking around is free");
// Свидетель помнит сам и хозяину не рассказывает.
v=Village.New();Role32(v,"smith").At=far32;var yara32=Role32(v,"villager");yara32.At=new(13,12);v.Player=chest31.At+new P(-1,0);v.Fetch(chest31,Lie(v,chest31,Items.Ore),1);
Check(yara32.Memories.Single() is {Kind:Village.Taken,Life:0,Owner:"smith"}&&Case32(v)==null,"bystander remembers, no rumours");
Meet(v,"villager");Check(v.Closed(yara32)==""&&v.Greet(yara32).Contains("вещи Брана")&&!v.Greet(yara32).Contains("вещи Брана"),"bystander says it once and still trades");
// Отказ понятен, бесплатен и не мешает выйти из города.
v=Steal32(facing32,2,1);Meet(v,"smith");Check(v.Greet(Bran(v)).Contains("без спроса")&&v.Greet(Bran(v)).Contains("За тобой железная руда ×2, дубинка ×1")&&v.Closed(Bran(v))!=""&&Free(v,()=>v.Deal(Bran(v),true,Items.Axe,0,1))&&!v.Wanted,"owner refuses and says why");
Meet(v,"sawyer");Check(v.Closed(Zhdan(v))=="","other trader still deals");
v=Out(v);Check(!v.Town,"theft from a chest never locks the gate");
// Частичный возврат, загрузка, остаток.
v=Steal32(facing32,2,1);v.Player=chest31.At+new P(-1,0);v.Stow(chest31,v.World.Hero.Items.First(s=>s.Id==Items.Ore),1);
Check(Case32(v)!.Goods!.Sum(s=>s.Count)==2&&v.Closed(Bran(v))!="","partial return keeps the case open");
v=Reload(v);Check(Json(Reload(v))==Json(v)&&Case32(v)!.Goods!.Count==2,"case survives reload");
Meet(v,"smith");Check(v.Due(Bran(v))==0&&Ask(v,Bran(v),"pay")==null&&v.Say(Bran(v),"back").spent&&Case32(v)==null&&v.World.Hero.Items.Count==0&&v.Inside(chest31).Sum(s=>s.Count)==3,"return in person closes the case");
Meet(v,"smith");Check(v.Greet(Bran(v)).Contains("улажено")&&Ask(v,Bran(v),"back")==null&&Ask(v,Bran(v),"pay")==null,"nothing is claimed twice");
// Утраченное возмещают монетами. Оплаченная вещь больше не чужая.
v=Steal32(facing32,2);v.Player=spotA;v.PutDown(Items.Ore,0,1,0,"smith");Meet(v,"smith");int purse32=Bran(v).Shop!.Money,due32=v.Due(Bran(v));
Check(due32==Village.Worth(Items.Ore,0)&&Free(v,()=>v.Say(Bran(v),"pay").spent),"no money, no deal, nothing changes");
v.World.Hero.Money=due32+1;Check(v.Say(Bran(v),"pay").spent&&v.World.Hero.Money==1&&Bran(v).Shop!.Money==purse32+due32&&Case32(v)!.Goods!.Single().Count==1&&v.Piles(spotA).Single().Owner==null,"lost part is paid for");
Meet(v,"smith");Check(v.Say(Bran(v),"back").spent&&Case32(v)==null,"payment and return close one case");
Bran(v).At=spotA+new P(2,0);v.Player=spotA;Check(v.Use(spotA)&&v.World.Hero.Items.Single().Owner==null&&Case32(v)==null,"paid thing is the hero's own");
// Ту же вещь подняли с земли на глазах: второй раз не считается. Новая кража — новое дело.
v=Steal32(facing32,1);v.Player=chest31.At+new P(-1,0);v.PutDown(Items.Ore,0,1,0,"smith");Bran(v).At=facing32;v.PickUp(v.Player,Items.Ore,0,1,0,"smith");Check(Case32(v)!.Goods!.Single().Count==1&&Bran(v).Memories.Count==1,"same thing is not charged twice");
v.Stow(chest31,v.World.Hero.Items.Single(),1);Bran(v).At=facing32;v.Fetch(chest31,Lie(v,chest31,Items.Ore),1);Meet(v,"smith");Check(Bran(v).Memories.Count==2&&v.Greet(Bran(v)).Contains("снова"),"new theft is a new case");
// Наследник не виноват, может вернуть вещь прежнего героя.
v.World.Hero.Lose(Items.Ore,1,0,0,"smith");v=Reload(v);v.Next();Meet(v,"smith");Check(Case32(v)==null&&v.Closed(Bran(v))==""&&v.Greet(Bran(v)).Contains("не ты"),"heir is not guilty");
v.World.Hero.Give(Items.Ore,1,0,0,"smith");Check(v.Say(Bran(v),"back").spent&&Bran(v).Memories.All(m=>m.Closed>=0),"heir returns it and the old case is closed");
// Хозяин узнаёт вещь в руке, но вора не знает.
v=Steal32(far32,0,1);v.Wield(Items.Club);Meet(v,"smith");string known32=v.Greet(Bran(v));Check(known32.Contains("вещь моя")&&known32.Contains("не знаю")&&v.Closed(Bran(v))==""&&Bran(v).Memories.Count==0,"owner knows the thing, not the thief");
Check(v.Say(Bran(v),"back").line.Contains("не знаю")&&v.World.Hero.Hand==null&&v.World.Hero.Items.Count==0&&Bran(v).Memories.Count==0,"quiet return raises no case");
// Ждан: у склада есть место, которого не видно от штабеля.
v=Village.New();Zhdan(v).At=new(8,42);v.Player=store31.At+new P(1,0);bool blind32=v.Watchers.All(n=>n.Role!="sawyer");Zhdan(v).At=new(10,40);Check(blind32&&v.Watchers.Any(n=>n.Role=="sawyer"),"sawyer can be robbed only from his blind side");
v.Fetch(store31,Lie(v,store31,Items.Wood),2);v.World.Hero.Spend(Items.Wood,2);v.World.Hero.Money=9;Meet(v,"sawyer");Check(v.Closed(Zhdan(v))!=""&&Ask(v,Zhdan(v),"lesson")!.Ready&&v.Due(Zhdan(v))==4&&v.Say(Zhdan(v),"pay").spent&&v.Claim(Zhdan(v))==null&&v.World.Hero.Money==5,"sawyer is repaid for used timber");
// Рабочий день мастеров.
Trade forge33=Trades.Of("smith")!,saw33=Trades.Of("sawyer")!;
Village Supply33(string role,int raw){var x=Village.New();x.Player=new(16,24);x.Folks.First(n=>n.Role==role).Shop!.Change(Trades.Of(role)!.Input,0,raw);return x;}
void Pass33(Village x,int turns){for(int i=0;i<turns;i++)x.Wait();}
int Shelf33(Village x,Trade t)=>x.Folks.First(n=>n.Role==t.Role).Shop!.Count(t.Output,0);
int Raw33(Village x,Trade t)=>x.Folks.First(n=>n.Role==t.Role).Shop!.Count(t.Input,0);
// Продать руду, дождаться работы, купить топор.
v=Village.New();v.World.Hero.Give(Items.Ore,1);int coins33=Coins(v);Meet(v,"smith");Check(v.Deal(Bran(v),false,Items.Ore,0,1),"ore is sold to the smith");
v.Player=new(16,24);Pass33(v,30);Check(Raw33(v,forge33)==0&&Shelf33(v,forge33)==2,"smith turns ore into an axe");
v.World.Hero.Money+=10;Meet(v,"smith");Check(v.Deal(Bran(v),true,Items.Axe,0,1)&&v.World.Hero.Axe&&Shelf33(v,forge33)==1&&Coins(v)==coins33+10,"the result is bought, no coin lost");
v=Supply33("sawyer",1);Pass33(v,20);Check(Raw33(v,saw33)==0&&Shelf33(v,saw33)==8,"sawyer turns a log into two boards");
// Пустой склад: маршруты и мир прежние, мастер объясняет нужду.
v=Village.New();v.Player=new(16,24);var seen33=new HashSet<P>();for(int i=0;i<200;i++){v.Wait();seen33.Add(Bran(v).At);}
Check(!seen33.Contains(forge33.Place)&&Shelf33(v,forge33)==1&&Shelf33(v,saw33)==6&&!Json(v).Contains("\"Work\""),"nothing is made of nothing");
v=Village.New();Meet(v,"smith");Check(Quiet(v,Bran(v),"work")&&v.Say(Bran(v),"work").line is var need33&&need33.Contains("Нужна железная руда")&&need33.Contains("у горна"),"smith says what he needs and where he works");
Meet(v,"sawyer");Check(v.Say(Zhdan(v),"work").line.Contains("Нужна древесина")&&v.Closed(Zhdan(v))=="","sawyer too, and still trades");
// Полка ограничена, лишнее сырьё не тратится.
v=Supply33("smith",6);Pass33(v,400);Check(Shelf33(v,forge33)==forge33.Cap&&Raw33(v,forge33)==4&&Bran(v).Shop!.Work==0,"shelf of the smith is finite");
Bran(v).Shop!.Change(Items.Axe,0,-1);Pass33(v,130);Check(Shelf33(v,forge33)==forge33.Cap&&Raw33(v,forge33)==3,"work goes on after a sale");
v=Supply33("sawyer",9);Pass33(v,400);Check(Shelf33(v,saw33)==saw33.Cap&&Raw33(v,saw33)==6,"shelf of the sawyer is finite");
// С загрузкой на каждом ходу и без неё — один и тот же мир.
Village plain33=Supply33("smith",2),saved33=Supply33("smith",2);foreach(var x in new[]{plain33,saved33})Zhdan(x).Shop!.Change(Items.Wood,0,3);
bool even33=true;for(int i=0;i<150;i++){plain33.Wait();saved33.Wait();saved33=Reload(saved33);if(i%10==0)even33&=Json(plain33)==Json(saved33);}
Check(even33&&Json(plain33)==Json(saved33)&&Shelf33(saved33,forge33)==3&&Shelf33(saved33,saw33)==12,"reload neither repeats nor loses work");
// Занятый станок: работа ждёт, начатое не пропадает.
v=Supply33("smith",1);while(Bran(v).Shop!.Work<5)v.Wait();Bran(v).At=new(13,12);v.Player=forge33.Place;Pass33(v,8);
Check(Bran(v).Shop!.Work==5&&Raw33(v,forge33)==1&&v.Near(Bran(v))&&v.Say(Bran(v),"work").line.Contains("на моём рабочем месте"),"hero in the way stops the work");
v.Player=new(16,24);Pass33(v,20);Check(Shelf33(v,forge33)==2&&Raw33(v,forge33)==0,"work resumes from the same point");
// Уход на перевал: город заморожен.
v=Supply33("smith",2);while(Bran(v).Shop!.Work<5)v.Wait();v=Out(v);Calm(v);v.Player=new(16,4);string town33=System.Text.Json.JsonSerializer.Serialize(v.Away[Regions.SolDol]);Pass33(v,120);
Check(System.Text.Json.JsonSerializer.Serialize(v.Away[Regions.SolDol])==town33&&!v.Town,"frozen town makes nothing");
Check(Home(v)&&Shelf33(v,forge33)==1&&Raw33(v,forge33)==2,"no goods appear on return");
// Чужое, личное и уникальное мастер не трогает.
v=Village.New();v.World.Hero.Give(Items.Ore,2);v.Player=spotA;v.PutDown(Items.Ore,0,1);v.Player=new(16,24);Pass33(v,150);
Check(v.World.Hero.Count(Items.Ore)==1&&v.Piles(spotA).Single().Count==1&&v.Inside(chest31).Count()==2&&v.Inside(store31).Count()==2&&v.Blade==Village.Table&&Shelf33(v,forge33)==1,"master uses only his own shop stock");
// Проходы открыты: до станков и мастеров можно дойти в любую смену.
v=Supply33("smith",3);Zhdan(v).Shop!.Change(Items.Wood,0,3);bool free33=true;var step33=Village.Dir;
for(int i=0;i<96;i++){v.Wait();foreach(var goal in new[]{Village.Table,new P(12,10),Village.Saw,new P(16,48),chest31.At,store31.At}){
 var reach33=new HashSet<P>{v.Player};var todo33=new Queue<P>(reach33);while(todo33.TryDequeue(out var p))foreach(var s33 in step33)if(v.Passable(p+s33)&&v.At(p+s33)==null&&reach33.Add(p+s33))todo33.Enqueue(p+s33);
 free33&=step33.Append(new P(0,0)).Any(s33=>reach33.Contains(goal+s33));}}
Check(free33,"working masters do not block the way");
// Подпись станка и кража под присмотром занятого мастера.
v=Supply33("smith",1);while(Bran(v).Shop!.Work<3)v.Wait();Check(v.Describe(new(12,10)).Contains("куёт топор")&&v.Describe(Bran(v).At).Contains("куёт топор"),"forge shows who is at work");
v.Player=chest31.At+new P(-1,0);Check(v.Watchers.Contains(Bran(v)),"busy smith still watches his chest");
v=Village.New();v.Player=new(16,24);Pass33(v,50);Check(v.Describe(new(12,10)).Contains("смена через 14"),"forge tells when the smith is back");
// Заказы мастерских.
int Purse34(Village x)=>Coins(x)+x.Folks.Concat(x.Away.Values.SelectMany(l=>l.Folks)).Sum(n=>n.Shop?.Order?.Reserve??0);
bool Do34(Village x,string role,string id){Meet(x,role);var a=x.Folks.First(n=>n.Role==role);return Ask(x,a,id) is {Ready:true}&&x.Say(a,id).spent;}
// Дефицит нового мира, заказ по частям, деньги, товар в продаже.
v=Village.New();v.World.Hero.Give(Items.Ore,1);int all34=Purse34(v);Meet(v,"smith");
Check(v.Offer(Bran(v)) is {Count:2,Price:4,Id:Items.Ore}&&v.Offer(Zhdan(v)) is {Count:3,Price:3,Id:Items.Wood}&&v.Turn==0&&!Json(v).Contains("Reserve"),"shortage makes offers, looking is free");
Check(Do34(v,"smith","take")&&Bran(v).Shop is {Money:12,Order:{Reserve:8,Life:0,Count:2}}&&Purse34(v)==all34&&v.Offer(Bran(v))==null,"payment is put aside");
Check(Do34(v,"smith","deliver")&&v.World.Hero.Money==4&&v.Ore==0&&Bran(v).Shop is {Money:12,Order:{Reserve:4,Count:1,Done:1}}&&Raw33(v,forge33)==1&&Purse34(v)==all34,"part is paid at once");
Meet(v,"smith");Check(Ask(v,Bran(v),"deliver") is {Ready:false}&&Free(v,()=>v.Say(Bran(v),"deliver").spent),"nothing to deliver, nothing paid");
v=Reload(v);Check(Json(Reload(v))==Json(v)&&v.Job(Bran(v)) is {Count:1,Reserve:4},"order is kept between deliveries");
v=Out(v);v=Reload(v);Calm(v);Check(Home(v)&&v.Job(Bran(v)) is {Count:1},"order waits while the hero is away");
v.World.Hero.Give(Items.Ore,1);Check(Do34(v,"smith","deliver")&&v.World.Hero.Money==8&&Bran(v).Shop is {Order:null,Money:12}&&Purse34(v)==all34,"order is finished and paid");
Meet(v,"smith");Check(v.Offer(Bran(v))==null&&Ask(v,Bran(v),"take")==null&&Ask(v,Bran(v),"deliver")==null&&v.Greet(Bran(v)).Contains("железная руда ×2")&&!v.Greet(Bran(v)).Contains("заказ выполнен"),"enough stock, no new order, customer remembers");
v.Player=new(16,24);Pass33(v,200);v.World.Hero.Money+=2;Meet(v,"smith");Check(Shelf33(v,forge33)==3&&Raw33(v,forge33)==0&&v.Deal(Bran(v),true,Items.Axe,0,1),"delivered ore becomes goods for sale");
v.Next();Meet(v,"smith");Check(v.Greet(Bran(v)).Contains("Имя помню — Ивар"),"heir hears who helped");
// Обычная продажа и заказ: каждая вещь оплачена один раз.
v=Village.New();v.World.Hero.Give(Items.Ore,3);all34=Purse34(v);Do34(v,"smith","take");Meet(v,"smith");
Check(v.Deal(Bran(v),false,Items.Ore,0,1)&&v.World.Hero.Money==3&&v.Job(Bran(v)) is {Count:2,Done:0}&&Do34(v,"smith","deliver")&&v.World.Hero.Money==11&&v.Ore==0&&Raw33(v,forge33)==3&&Purse34(v)==all34,"plain sale is not a delivery");
v=Village.New();v.World.Hero.Give(Items.Ore,2);Meet(v,"smith");v.Deal(Bran(v),false,Items.Ore,0,2);Check(v.Offer(Bran(v))==null,"plain sale removes the shortage");
v=Village.New();v.World.Hero.Give(Items.Ore,1);Meet(v,"smith");v.Deal(Bran(v),false,Items.Ore,0,1);Check(v.Offer(Bran(v)) is {Count:1},"order asks only for what is missing");
// Отложенные монеты недоступны обычной торговле.
v=Village.New();Bran(v).Shop!.Money=8;Do34(v,"smith","take");v.World.Hero.Give(Items.Ore,2);Meet(v,"smith");Check(Bran(v).Shop!.Money==0&&Free(v,()=>v.Deal(Bran(v),false,Items.Ore,0,1))&&Do34(v,"smith","deliver")&&v.World.Hero.Money==8,"reserve is not spent on plain trade");
v=Village.New();Bran(v).Shop!.Money=5;bool poor34=v.Offer(Bran(v)) is {Count:1};Bran(v).Shop!.Money=3;Check(poor34&&v.Offer(Bran(v))==null,"poor customer orders what he can pay");
// Отказ, смерть и смена жизни возвращают остаток.
v=Village.New();v.World.Hero.Give(Items.Ore,1);all34=Purse34(v);Do34(v,"smith","take");Do34(v,"smith","deliver");Check(Do34(v,"smith","quit")&&Bran(v).Shop is {Order:null,Money:16}&&Purse34(v)==all34&&Bran(v).Memories.Count==0,"refusal frees the rest");
v=Village.New();Do34(v,"smith","take");Do34(v,"sawyer","take");v=Out(v);v.HP=1;var beast34=v.Folks.First(n=>n.Role=="wolf");beast34.At=v.Player+new P(0,1);while(v.HP>0)v.Wait();
Check(v.Away[Regions.SolDol].Folks.All(n=>n.Shop?.Order==null)&&v.Away[Regions.SolDol].Folks.Sum(n=>n.Shop?.Money??0)==44,"death frees orders in another land");
v=Village.New();Do34(v,"sawyer","take");v.Next();Check(Zhdan(v).Shop is {Order:null,Money:16}&&v.Offer(Zhdan(v)) is {Life:1,Count:3},"new life starts without old orders");
// Чужое: хозяину его руду не сдать, при открытом деле заказов нет.
v=Village.New();Do34(v,"smith","take");v.World.Hero.Give(Items.Ore,1,0,0,"smith");Meet(v,"smith");Check(Ask(v,Bran(v),"deliver") is {Ready:false},"owner does not pay for his own ore");
v=Steal32(facing32,1);Meet(v,"smith");Check(Ask(v,Bran(v),"take")==null&&v.Offer(Bran(v))!=null,"no orders for a known thief");
// Качество в заказе: видно до принятия, другое качество не принимается.
v=Village.New();Meet(v,"smith");Check(Ask(v,Bran(v),"take") is {Terms:"обычное качество",Ready:true} offer34&&offer34.Text.Contains("×2 по 4")&&v.Turn==0&&Bran(v).Shop!.Order==null,"offer shows count, price and quality before the deal");
Do34(v,"smith","take");v.World.Hero.Give(Items.Ore,1,1);Meet(v,"smith");
Check(Ask(v,Bran(v),"deliver") is {Ready:false,Reason:"Нужно обычное качество."}&&Free(v,()=>v.Say(Bran(v),"deliver").spent)&&v.World.Hero.Count(Items.Ore,1)==1&&v.World.Hero.Money==0&&v.Job(Bran(v)) is {Count:2,Reserve:8,Done:0},"wrong quality costs nothing and is not taken");
v.World.Hero.Give(Items.Ore,1);all34=Purse34(v);Meet(v,"smith");Check(Ask(v,Bran(v),"deliver") is {Ready:true} part34&&part34.Text.Contains("×1 за 4")&&Do34(v,"smith","deliver")&&v.World.Hero.Count(Items.Ore,1)==1&&v.World.Hero.Count(Items.Ore,0)==0&&v.World.Hero.Money==4&&v.Job(Bran(v)) is {Count:1,Reserve:4,Done:1}&&Raw33(v,forge33)==1&&Purse34(v)==all34,"mixed bag gives only plain ore");
// Строительство на местности.
P yard35=new(17,24);
Village Site35(int boards){var x=Village.New();x.Player=new(16,24);x.World.Hero.Give(Items.Board,boards);return x;}
v=Site35(3);Check(v.Unbuildable(Plans.Get("crate"),yard35)==""&&v.Turn==0&&!Json(v).Contains("Built"),"looking at a site is free");
Check(Free(v,()=>v.Build("bench",yard35))&&Free(v,()=>v.Build("crate",new(18,24)))&&Free(v,()=>v.Build("crate",v.Player))&&Free(v,()=>v.Build("crate",new(16,23))),"no boards, far cell, own cell and road are refused for free");
Check(v.Build("crate",yard35)&&v.Turn==1&&v.World.Hero.Count(Items.Board)==1&&v.TileAt(yard35)=='K'&&v.GroundAt(yard35)==Village.Tile(yard35)&&!v.Passable(yard35)&&v.Describe(yard35)=="Ящик · построено тобой","crate stands and ground is kept");
Check(Free(v,()=>v.Build("crate",yard35))&&Free(v,()=>v.Use(yard35))&&!v.Step(new(1,0))&&v.Turn==1,"taken site is refused");
v=Reload(v);Check(Json(Reload(v))==Json(v)&&v.BuiltAt(yard35) is {Id:"crate",Life:0},"building survives reload");
// Вторая местность: те же координаты независимы.
v=Out(v);v.HP=10;P camp35=new(26,12);v.Player=camp35;v.World.Hero.Give(Items.Board,4);var place35=Village.Dir.Select(q=>camp35+q).First(q=>v.Unsuited(q)=="");
Check(v.BuiltAt(yard35)==null&&v.Build("bench",place35)&&v.TileAt(place35)=='V'&&v.Built!.Count==1&&v.Away[Regions.SolDol].Built!.Single().At==yard35,"each land has its own buildings");
v=Reload(v);v.Player=Regions.PassSign+new P(0,1);Check(v.Use(Regions.PassSign)&&v.BuiltAt(yard35)!=null&&v.BuiltAt(place35)==null&&v.Away[pass].Built!.Single().At==place35,"camp waits on the pass");
// Разборка: половина досок, лишнее на земле, постройка другой жизни не разбирается.
v.Player=new(16,24);int boards35=v.World.Hero.Count(Items.Board);Check(Free(v,()=>v.Raze(new(15,24)))&&v.Raze(yard35)&&v.World.Hero.Count(Items.Board)==boards35+1&&v.Built==null&&v.Passable(yard35)&&v.TileAt(yard35)==Village.Tile(yard35),"dismantling returns half and frees the cell");
v=Site35(4);v.Build("bench",yard35);v.World.Hero.Give(Items.Board,v.Room*2-1);Check(v.Raze(yard35)&&v.World.Hero.Count(Items.Board)==v.Room*2&&v.Piles(yard35).Single() is {Id:Items.Board,Count:1},"full bag leaves boards on the ground");
Check(Free(v,()=>v.Build("crate",yard35)),"things on the ground are not covered");
v=Site35(2);v.Build("crate",yard35);v.Player=new(16,30);v.Next();v.Player=new(16,24);Check(Free(v,()=>v.Raze(yard35))&&v.Describe(yard35).Contains("Ивар"),"heir does not dismantle what is not his");
// Чужое, проходы и настил.
string Why35(Village x,P from,P to){x.Player=from;return x.Unsuited(to);}
v=Village.New();Check(Why35(v,new(15,12),new(16,12))=="Это чужой двор."&&Why35(v,new(8,42),new(8,41))=="Это чужой двор."&&Why35(v,new(16,17),new(17,17))==""&&Why35(v,Village.Gate+new P(0,-1),new(15,48))=="Дорогу не застраивают."&&Why35(v,new(17,16),new(18,16))=="Здесь ходят жители и путники.","houses, roads and usual places stay free");
v=Out(Village.New());Check(Why35(v,new(23,26),new(23,27))=="Так перекроется проход."&&Why35(v,new(23,27),new(23,28))=="Так перекроется проход.","adit entrance stays open");
var step35=wet[0];v=Village.New();v.Planks.Add(step35);Check(Why35(v,step35+new P(-1,0),step35)=="На мосту и настиле не строят."&&v.Planks.Contains(step35),"planks are kept");
// Застроить всё, что разрешено, в обеих местностях: каждое место остаётся доступным.
HashSet<P> Around35(Village x,P from){var seen=new HashSet<P>{from};var todo=new Queue<P>(seen);while(todo.TryDequeue(out var p))foreach(var k in Village.Dir)if(x.Passable(p+k)&&seen.Add(p+k))todo.Enqueue(p+k);return seen;}
HashSet<P> Near35(Village x,HashSet<P> zone)=>[..Enumerable.Range(0,x.Land.W*x.Land.H).Select(i=>new P(i%x.Land.W,i/x.Land.W)).Where(p=>"GUjFW=OACS".Contains(x.GroundAt(p))||x.At(p)?.Role=="old").Where(p=>Village.Dir.Any(k=>zone.Contains(p+k)))];
int Fill35(Village x,P home,int order){
 int count=0;var zone=Around35(x,home).OrderBy(p=>Village.Noise(p.X,p.Y,order)).ToList();
 foreach(var p in zone){
  if(Village.Dir.Select(k=>p+k).Where(q=>x.Passable(q)&&x.At(q)==null).Cast<P?>().FirstOrDefault() is not P from)continue;
  x.Player=from;if(x.Unsuited(p)!="")continue;(x.Built??=[]).Add(new(){At=p,Id="crate"});count++;
 }
 x.Player=home;return count;
}
v=Village.New();P home35=new(16,24);v.Player=home35;var had35=Near35(v,Around35(v,home35));int many35=Fill35(v,home35,5);var left35=Around35(v,home35);
Check(many35>100&&Near35(v,left35).SetEquals(had35)&&v.Built!.All(s=>Village.Dir.Any(k=>left35.Contains(s.At+k)))&&left35.Contains(Village.Ruins)&&left35.Contains(Village.Table+new P(0,1)),$"town full of {many35} crates keeps every way");
var seen35=new HashSet<P>();for(int i=0;i<400;i++){v.Wait();foreach(var n in v.Folks.Where(n=>n.Role!="wolf"))seen35.Add(n.At);}
Check(new P[]{new(22,18),new(21,17),new(12,17),new(11,22),new(18,19),new(8,42),new(10,40)}.All(seen35.Contains),"people still walk their rounds");
v=Out(Village.New());v.HP=10;v.Folks.Add(new(){Name="Рада",Role="old",Old=0,At=new(26,20),Home=new(26,20)});var top35=v.Player;had35=Near35(v,Around35(v,top35));many35=Fill35(v,top35,9);left35=Around35(v,top35);
Check(many35>50&&Near35(v,left35).SetEquals(had35)&&had35.Any(p=>v.GroundAt(p)=='j')&&v.Built!.All(s=>Village.Dir.Any(k=>left35.Contains(s.At+k))),$"pass full of {many35} crates keeps every way");
// Прежний герой остаётся среди построек и ничего не закрывает.
v.Folks.RemoveAll(n=>n.Role=="old");v.Next();var old35=v.Away[pass].Folks.Single(n=>n.Role=="old").At;Check(v.Away[pass].Built!.All(s=>s.At!=old35),"former hero does not stand in a building");
Out(v);left35=Around35(v,v.Player);Check(v.BuiltAt(v.Player)==null&&Near35(v,left35).Any(p=>v.GroundAt(p)=='j'),"heir enters the built pass");
// Личный склад и походная мастерская.
Village Camp36(){var x=Out(Village.New());x.HP=10;x.Player=camp35;x.World.Hero.Give(Items.Board,6);foreach(var id in new[]{"crate","bench"})if(!x.Build(id,Village.Dir.Select(q=>camp35+q).First(q=>x.Unsuited(q)=="")))throw new Exception("camp");return x;}
Box Crate36(Village x)=>x.BoxAt(x.Built!.First(s=>s.Id=="crate").At)!;
Stack Own36(Village x,string id)=>x.World.Hero.Items.First(s=>s.Id==id);
v=Camp36();v.World.Hero.Wood=3;v.World.Hero.Give(Items.Ore,1,0,0,"smith");int goods36=v.Turn;
Check(v.Stow(Crate36(v),Own36(v,Items.Wood),2)&&v.Turn==goods36+1&&v.World.Hero.Wood==1&&v.Inside(Crate36(v)).Single() is {Id:Items.Wood,Count:2,Owner:null}&&Free(v,()=>v.Raze(Crate36(v).At))&&v.Unrazable(Crate36(v).At)=="Сначала освободи ящик.","crate stores goods and is not dismantled when full");
Check(v.Stow(Crate36(v),Own36(v,Items.Ore),1)&&v.Inside(Crate36(v)).Any(s=>s.Owner=="smith"),"stolen thing stays stolen in the crate");
v=Reload(v);Check(Json(Reload(v))==Json(v)&&v.Inside(Crate36(v)).Sum(s=>s.Count)==3,"goods survive reload");
// Два источника: одна древесина из сумки, одна из ящика, без топора на верстаке.
var club36=Crafts.Get("club");Check(v.Bench&&!v.World.Hero.Axe&&v.Sources(club36).Select(s=>s.Stored).SequenceEqual([0,1,2])&&v.Block(club36)!=""&&Free(v,()=>v.Craft("club")),"bag alone is not enough and nothing is taken silently");
Check(Free(v,()=>v.Craft("club",Crate36(v),3))&&Free(v,()=>v.Craft("club",Crate36(v),-1))&&Free(v,()=>v.Craft("club",null,1)),"wrong shares are refused for free");
int turn36=v.Turn;Check(v.Craft("club",Crate36(v),1)&&v.Turn==turn36+1&&v.World.Hero.Wood==0&&v.World.Hero.Count(Items.Club)==1&&v.Supply(Crate36(v),Items.Wood)==1,"club from two sources spends each unit once");
Check(Free(v,()=>v.Craft("club",Crate36(v),2))&&v.Supply(Crate36(v),Items.Ore)==0,"empty stock and stolen goods do not go to work");
// Удалённого доступа нет, одинаковые координаты на разных картах независимы.
var far36=Crate36(v);v.Player=Regions.PassSign+new P(0,1);Check(Free(v,()=>v.Fetch(far36,v.Inside(far36).First(),1))&&Free(v,()=>v.Craft("club",far36,1))&&v.Sources(club36).Count==1,"no access from afar");
v.Use(Regions.PassSign);v.Player=far36.At;Check(v.BoxAt(far36.At)==null&&!v.Reach(far36)&&Free(v,()=>v.Fetch(far36,v.Inside(far36).First(),1)),"no access from another land");
v=Village.New();v.Player=new(16,24);v.World.Hero.Give(Items.Board,2);v.Build("crate",yard35);v.World.Hero.Give(Items.Cloth,1);v.Stow(Crate36(v),Own36(v,Items.Cloth),1);v=Out(v);(v.Built??=[]).Add(new(){At=yard35,Id="crate"});
Check(!v.Inside(v.BoxAt(yard35)!).Any()&&v.Away[Regions.SolDol].Built!.Single().Items!.Single().Id==Items.Cloth,"same cell on two maps holds different goods");
// Возвращение из города и нехватка места.
v=Camp36();v.World.Hero.Wood=2;v.Stow(Crate36(v),Own36(v,Items.Wood),2);v.Player=Regions.PassSign+new P(0,1);v.Use(Regions.PassSign);v=Reload(v);Out(v);v.HP=10;v.Player=camp35;Check(v.Supply(Crate36(v),Items.Wood)==2,"goods wait for return from town");
v.World.Hero.Give(Items.Ore,v.Room);Check(Free(v,()=>v.Craft("club",Crate36(v),2))&&v.Block(club36,Crate36(v),2).Contains("не поместится")&&Free(v,()=>v.Fetch(Crate36(v),v.Inside(Crate36(v)).First(),1)),"no room: nothing is spent");
v.World.Hero.Lose(Items.Ore,1,0);Check(v.Craft("club",Crate36(v),2)&&Crate36(v).Site!.Items==null&&!Json(v).Contains("\"Items\":[]}"),"both units from the crate");
// Общий ящик города тоже доступен, сундук хозяина — нет.
v=Village.New();v.Player=new(23,40);v.World.Hero.Wood=2;v.World.Hero.Axe=true;v.Stow(free31,Own36(v,Items.Wood),2);Check(v.Sources(club36).Count==2&&v.Craft("club",free31,2)&&!v.Inside(free31).Any()&&Own36(v,Items.Axe).Wear==1,"common box feeds work, axe wears without a bench");
v=Village.New();v.Player=chest31.At+new P(-1,0);Check(v.Sources(Crafts.Get("axe")).Count==1,"owner's chest is not a source");
// Починка дерева у верстака, железо — только у горна.
v=Camp36();v.World.Hero.Wood=1;v.World.Hero.Give(Items.Club,1,0,20);v.World.Hero.Give(Items.Axe,1,0,20);v.World.Hero.Give(Items.Ore,1);
Check(Free(v,()=>v.Mend(Items.Axe,0,20,false))&&v.Mend(Items.Club,0,20,false)&&v.World.Hero.Count(Items.Club,0,0)==1&&v.World.Hero.Wood==0,"bench mends wood, not iron");
// Метка лагеря: одна на карту, бесплатно, сохраняется.
v=Camp36();P mark36=Crate36(v).At;turn36=v.Turn;Check(v.Camps.Count==0&&v.Name(mark36)&&v.Name(mark36)&&v.Turn==turn36&&v.Camps.Single() is {Map:pass} c36&&c36.Site.Mark=="Привал"&&v.Describe(mark36).StartsWith("Ящик «Привал»"),"camp gets a name for free");
v.Name(v.Built!.First(s=>s.Id=="bench").At);Check(v.Camps.Single().Site.Id=="bench"&&Reload(v).Camps.Count==1,"one mark per map");
v.Player=Regions.PassSign+new P(0,1);Check(!v.Name(mark36),"no renaming from afar");v.Use(Regions.PassSign);Check(v.Camps.Single().Map==pass,"camp is known from town");
// Склад прежней жизни можно осмотреть, но не взять.
v=Camp36();v.World.Hero.Wood=2;v.Stow(Crate36(v),Own36(v,Items.Wood),2);v.Next();Out(v);v.HP=10;v.Player=camp35;v.Folks.RemoveAll(n=>n.At==camp35);
Check(v.Inside(Crate36(v)).Any()&&v.Reach(Crate36(v))&&Free(v,()=>v.Fetch(Crate36(v),v.Inside(Crate36(v)).First(),1))&&v.Sources(club36).Count==1&&!v.Bench&&v.Camps.Count==0&&v.Barred(Crate36(v))=="Это склад прежнего героя.","heir sees the old store but has no right to it");
// Возмещённая вещь в ящике лагеря больше не чужая, даже если лагерь на другой карте.
v=Camp36();v.World.Hero.Give(Items.Ore,1,0,0,"smith");v.Stow(Crate36(v),Own36(v,Items.Ore),1);v.Player=Regions.PassSign+new P(0,1);v.Use(Regions.PassSign);
var smith36=v.Folks.First(a=>a.Role=="smith");smith36.Memories.Add(new(){Kind=Village.Taken,Life=v.Id,Turn=v.Turn,Owner="smith",Goods=[new(){Id=Items.Ore,Count=1}]});v.Player=smith36.At+new P(0,1);v.World.Hero.Money=20;
Check(v.Say(smith36,"pay").spent&&v.Claim(smith36)==null&&v.Away[pass].Built!.First(s=>s.Id=="crate").Items!.Single() is {Id:Items.Ore,Count:1,Owner:null},"paid goods in the camp crate are no longer stolen");
// Отказ на пустом складе ничего не меняет, разборка доступна и после загрузки.
v=Camp36();v.World.Hero.Give(Items.Ore,1);v.Stow(Crate36(v),Own36(v,Items.Ore),1);var last36=v.Inside(Crate36(v)).Single();v.Fetch(Crate36(v),last36,1);string calm36=Json(v);
Check(!v.Fetch(Crate36(v),new Stack{Id=Items.Ore,Count=1},1)&&!v.Fetch(Crate36(v),last36,1)&&Json(v)==calm36&&v.Unrazable(Crate36(v).At)=="","failed fetch leaves the empty crate as it was");
v=Reload(v);Check(v.Raze(Crate36(v).At),"empty crate is dismantled after reload");
v=Camp36();Crate36(v).Site!.Items=[];v=Reload(v);Check(v.Raze(Crate36(v).At),"crate saved with an empty list is dismantled too");
// Возмещение одной штуки из двух освобождает только одну. После загрузки её можно взять при хозяине.
v=Village.New();v.Player=new(16,24);v.World.Hero.Give(Items.Board,2);v.Build("crate",yard35);v.World.Hero.Give(Items.Ore,2,0,0,"smith");v.Stow(Crate36(v),Own36(v,Items.Ore),2);
smith36=v.Folks.First(a=>a.Role=="smith");smith36.Memories.Add(new(){Kind=Village.Taken,Life=v.Id,Turn=v.Turn,Owner="smith",Goods=[new(){Id=Items.Ore,Count=1}]});v.World.Hero.Money=20;v.Player=smith36.At+new P(0,1);v.Say(smith36,"pay");v=Reload(v);
smith36=v.Folks.First(a=>a.Role=="smith");v.Player=new(16,24);smith36.At=new(16,22);var paid36=v.Inside(Crate36(v)).ToList();
Check(paid36.Count==2&&paid36.All(s=>s.Count==1)&&v.Sees(smith36.At,v.Player)&&v.Fetch(Crate36(v),paid36.Single(s=>s.Owner==null),1)&&v.Claim(smith36)==null,"one paid unit is free, the other stays stolen");
// Наследство: право на лагерь переходит без копирования, чужое остаётся чужим.
Village Heir37(bool dead,string name="Ивар"){
 var x=Camp36();x.World.Hero.Wood=2;x.World.Hero.Give(Items.Ore,1,0,0,"smith");x.Stow(Crate36(x),Own36(x,Items.Wood),2);x.Stow(Crate36(x),Own36(x,Items.Ore),1);x.Name(Crate36(x).At);
 if(dead){x.HP=1;var beast=new Being{Name="Волк",Role="wolf",Hp=99,At=x.Player+Village.Dir.First(q=>x.Passable(x.Player+q)&&x.At(x.Player+q)==null)};beast.Home=beast.At;x.Folks.Add(beast);while(x.HP>0)x.Wait();x.Folks.Remove(beast);}
 x.Next();x.World.Hero.Name=name;return x;
}
void Visit37(Village x){x.Player=Village.Gate+new P(0,-1);x.Use(Village.Gate);x.HP=10;x.Player=camp35;}
// Добровольный уход: прежний герой жив, без разговора права нет.
v=Heir37(false);Check(v.Traces.Count==0&&v.Camps.Count==0,"living owner's camp is not offered from afar");
Visit37(v);P crate37=v.Built!.First(s=>s.Id=="crate").At;string sites37=System.Text.Json.JsonSerializer.Serialize(v.Built!.Select(s=>s.Items));
Check(v.Traces.Count==1&&Free(v,()=>v.TakeOver(crate37))&&Free(v,()=>v.Raze(crate37))&&!v.Name(crate37),"camp of a living owner is not free to take");
v=Reload(v);var old37=v.Folks.First(n=>n.Role=="old");v.Player=Village.Dir.Select(q=>old37.At+q).First(q=>v.Passable(q)&&v.At(q)==null);int turn37=v.Turn;
Check(v.Replies(old37).Single(r=>r.Id=="camp") is {Ready:true,Deed:true}&&v.Turn==turn37&&v.Say(old37,"camp").spent&&v.Turn==turn37+1,"former hero hands the camp over after reload");
Check(v.Built!.Count==2&&v.Built.All(s=>s.Holder==1&&s.Life==0)&&System.Text.Json.JsonSerializer.Serialize(v.Built.Select(s=>s.Items))==sites37&&v.Camps.Single().Site.Mark=="Лагерь","rights change, things are not copied");
Check(v.Replies(old37).Single(r=>r.Id=="camp") is {Ready:false}&&!v.Say(old37,"camp").spent&&v.Built.All(s=>s.Past!.Count==1),"second request changes nothing");
v.Player=camp35;Check(v.Bench&&v.Inside(Crate36(v)).Single(s=>s.Id==Items.Ore).Owner=="smith"&&v.Supply(Crate36(v),Items.Wood)==2&&v.Fetch(Crate36(v),v.Inside(Crate36(v)).First(s=>s.Id==Items.Wood),1),"heir uses the camp, stolen ore stays stolen");
Check(Json(Reload(v))==Json(v)&&v.Describe(crate37).EndsWith("теперь твоё"),"handed camp survives reload");
// Гибель: лагерь ничей, право берут у метки и только раз. Тёзка различается номером жизни.
v=Heir37(true);Check(v.World.Hero.Name==v.World.Lives[0].Name&&v.Traces.Single().Site.Mark=="Лагерь"&&v.Camps.Count==0,"ownerless camp can be found from town");
Visit37(v);v=Reload(v);P bench37=v.Built!.First(s=>s.Id=="bench").At;
Check(Free(v,()=>v.TakeOver(bench37))&&v.Unheired(bench37).Contains("Лагерь")&&v.Barred(Crate36(v)).Contains("унаследуй")&&!v.Bench,"right is taken only at the mark");
turn37=v.Turn;Check(v.Verb(crate37)=="Унаследовать лагерь"&&v.Use(crate37)&&v.Turn==turn37+1&&v.Built!.All(s=>s.Holder==1)&&Free(v,()=>v.TakeOver(crate37)),"ownerless camp is inherited once");
Check(v.History(v.BuiltAt(crate37)!).Single().Contains("Ивар, жизнь 1 → Ивар, жизнь 2")&&v.Barred(Crate36(v))==""&&v.Inside(Crate36(v)).Any(s=>s.Owner=="smith"),"namesakes differ, third party goods stay foreign");
// Вторая смена: право идёт по цепочке, первый владелец его уже не раздаёт.
v.HP=10;v.Next();v.World.Hero.Name="Ивар";Visit37(v);old37=v.Folks.First(n=>n.Role=="old"&&n.Old==1);v.Player=Village.Dir.Select(q=>old37.At+q).First(q=>v.Passable(q)&&v.At(q)==null);
Check(v.Say(old37,"camp").spent&&v.Built!.All(s=>s.Holder==2&&s.Past!.Count==2)&&v.History(v.BuiltAt(crate37)!)[1].Contains("жизнь 2 → Ивар, жизнь 3"),"three namesakes keep the chain");
// Прежний герой умер до разговора: просьба не проходит, право ждёт у метки.
v=Heir37(false);Visit37(v);old37=v.Folks.First(n=>n.Role=="old");v.Player=Village.Dir.Select(q=>old37.At+q).First(q=>v.Passable(q)&&v.At(q)==null);v.World.Lives[0].Died=v.World.Month;
Check(Free(v,()=>v.Say(old37,"camp").spent)&&v.Built!.All(s=>s.Holder==0),"dead owner gives nothing in talk");
v.Player=camp35;v.Wait();Check(old37.Hp==0&&v.TakeOver(crate37)&&v.Bench,"camp of the dead is inherited at the mark");
// Своя метка на карте важнее полученной.
v=Heir37(true);Visit37(v);(v.Built??=[]).Add(new(){At=new(27,30),Id="crate",Life=1,Mark="Склад"});v.TakeOver(crate37);Check(v.Camps.Single().Site.Mark=="Склад","one own mark after inheritance");
// Лагерь без метки берут у любой постройки.
v=Heir37(true);Visit37(v);foreach(var s in v.Built!)s.Mark=null;Check(v.TakeOver(bench37),"unmarked camp is inherited at any building");
// Умерший без лагеря ничего не предлагает.
v=Village.New();v.Next();old37=v.Folks.First(n=>n.Role=="old");v.Player=old37.At+Village.Dir.First(q=>v.Passable(old37.At+q)&&v.At(old37.At+q)==null);Check(v.Replies(old37).All(r=>r.Id!="camp"),"no camp, no question");
// История вещи: мастер, починка, передача, продажа. Одна запись на вещь.
v=Village.New();v.World.Hero.Axe=true;Check(v.World.Hero.Items.Single().Tale==null&&v.History(v.World.Hero.Items.Single()).Count==0&&v.Maker(v.World.Hero.Items.Single())=="Мастер неизвестен"&&!Json(v).Contains("Tale"),"old things get no invented origin");
v.World.Hero.Items.Clear();v.Player=new(12,11);v.Ore=1;v.Craft("axe");var axe37=v.World.Hero.Items.Single();Check(axe37.Tale!=null&&v.Maker(axe37)=="Мастер: Ивар, жизнь 1","crafted axe remembers its maker");
v.World.Hero.Reset(axe37,20);v.Ore=1;Check(v.Mend(Items.Axe,0,20,false)&&v.History(v.World.Hero.Items.Single()).Count==2,"repair is written down");
v.World.Hero.Items.Add(new(){Id=Items.Axe,Count=1});Check(v.World.Hero.Items.Count==2&&v.World.Hero.Count(Items.Axe,0)==2,"things with different past do not merge");
v.World.Hero.Lose(Items.Axe,1,0,0,null,Tale.None);v.Player=new(16,24);v.PutDown(Items.Axe,0,1);Check(v.Ground.Single().Tale!=null&&v.PickUp(v.Player,Items.Axe,0,1)&&v.History(v.World.Hero.Items.Single()).Count==2,"own thing picked up again is not an event");
v.PutDown(Items.Axe,0,1);v.Next();v.World.Hero.Name="Ивар";v.Player=new(16,24);v=Reload(v);v.PickUp(v.Player,Items.Axe,0,1);axe37=v.World.Hero.Items.Single();
Check(v.History(axe37)[^1].EndsWith("Ивар, жизнь 1 → Ивар, жизнь 2.")&&v.Maker(axe37)=="Мастер: Ивар, жизнь 1","next life sees who made and owned it");
var saw37=Zhdan(v);v.Player=saw37.At+new P(0,1);v.Deal(saw37,false,Items.Axe,0,1);var goods37=saw37.Shop!.Goods.Single(s=>s.Id==Items.Axe);v.World.Hero.Money=20;
Check(v.Maker(goods37).Contains("Ивар")&&v.Near(saw37)&&v.Deal(saw37,true,Items.Axe,0,1)&&v.History(v.World.Hero.Items.Single()).Count==5&&Total(v,Items.Axe)==1,"sale and purchase keep one story");
for(int i=0;i<40;i++){v.World.Hero.Reset(v.World.Hero.Items.Single(s=>s.Id==Items.Axe),20);v.Ore=1;v.Player=new(12,11);v.Mend(Items.Axe,0,20,i%2==0&&v.Folks.First(n=>n.Role=="smith").At.Dist(v.Player)<=1);}
var past37=v.World.Hero.Items.Single(s=>s.Id==Items.Axe).Tale!.Past!;Check(past37.Count<=10&&past37.Any(e=>e.Kind=="passed")&&Json(Reload(v))==Json(v),"story stays short and keeps the owners");
// Мастер куёт топор: его имя в истории.
v=Village.New();var smith37=v.Folks.First(a=>a.Role=="smith");smith37.Shop!.Change(Items.Ore,0,1);v.Player=new(2,30);for(int i=0;i<200&&smith37.Shop.Count(Items.Axe,0)<2;i++)v.Wait();
Check(v.Maker(smith37.Shop.Goods.Single(s=>s.Tale!=null))=="Мастер: Бран"&&smith37.Shop.Count(Items.Axe,0)==2,"smith signs his work, first stock stays unsigned");
// Выбор цели: только известное, бесплатно, у каждой жизни свой.
v=Village.New();string bell38=v.Goal;Check(v.Chosen==null&&bell38.Contains("меч")&&!Json(v).Contains("Chosen"),"bell stays the first hint, old saves get no extra field");
Check(v.Aims.Count==4&&!v.Track("order")&&!v.Track("camp")&&!v.Track("nothing")&&v.Aims.Where(a=>a.Id is "order" or "camp").All(a=>a.Reason!=""&&a.Text=="")&&v.Turn==0,"unknown work cannot be tracked");
int turn38=v.Turn;string same38=Json(v);Check(v.Track("free")&&v.Turn==turn38&&v.Goal!=bell38&&Json(Reload(v))==Json(v)&&Reload(v).Chosen=="free","choice is free and survives reload");
v.Track("bell");Check(v.Goal==bell38,"bell can be chosen back");v.Chosen=null;Check(Json(v)==same38,"choice changes only the hint");
_=(v.Duties,v.Landmarks,v.Keepsakes,v.Aims);Check(Json(v)==same38,"journal is read for free");
v=Camp36();v.Name(Crate36(v).At);Check(v.Track("camp")&&v.Goal.Contains("рядом"),"own camp can be tracked");v.Player=Regions.PassSign+new P(0,1);v.Use(Regions.PassSign);Check(v.Goal.Contains("на Железном перевале")&&v.Goal.Contains("южные ворота")&&v.Landmarks.Count==1,"camp goal knows the way from town");
v.Next();Check(v.Chosen==null&&v.Landmarks.Count==0&&!v.Track("camp"),"heir chooses for himself and does not know a living owner's camp");
v=Heir37(true);Check(v.Track("camp")&&v.Goal.Contains("без хозяина"),"ownerless camp is a goal");
v=Village.New();saw37=Zhdan(v);v.Player=saw37.At+new P(0,1);v.World.Hero.Wood=1;v.Say(saw37,"take");Check(v.Track("order")&&v.Goal.Contains("При себе: 1")&&v.Duties.Count==1,"accepted order can be tracked");
v.Say(saw37,"quit");Check(v.Chosen=="order"&&v.Goal.Contains("Заказа нет")&&v.Duties.Count==0,"closed order says so");v.HP=0;Check(!v.Track("free"),"the dead choose nothing");
// Мир 0.8 (устройство 6) копируется перед переходом, содержимое прежнее.
v=FromJson(Json(Village.New()).Replace("\"Version\":"+Village.Layout,"\"Version\":6"));Check(v.Upgraded&&Json(v)==Json(Village.New())&&!Reload(v).Upgraded,"world 0.8 asks for a backup and keeps its content");
// Сквозной прогон: герой только ходит и действует, никто его не переставляет.
P Saw38()=>Enumerable.Range(0,Village.W).SelectMany(a=>Enumerable.Range(0,Village.H).Select(b=>new P(a,b))).First(p=>Village.Tile(p)=='W');
P? Hop38(Village x,Func<P,bool> goal){
 var from=new Dictionary<P,P>{[x.Player]=x.Player};var q=new Queue<P>([x.Player]);
 while(q.Count>0){var p=q.Dequeue();if(goal(p)){if(p==x.Player)return null;while(from[p]!=x.Player)p=from[p];return p;}
  foreach(var d in Village.Dir){var n=p+d;if(!from.ContainsKey(n)&&x.Passable(n)&&x.At(n)==null){from[n]=p;q.Enqueue(n);}}}
 throw new Exception("no way from "+x.Player+" on "+x.Map);
}
void Near38(Village x,Func<P> to){for(int i=0;x.Player.Dist(to())>1;i++){
 if(i>400||x.HP<=0)throw new Exception("lost at "+x.Player+" hp "+x.HP);
 P t=to();var hop=Hop38(x,p=>p.Dist(t)<=1);if(hop is P h)x.Step(new(h.X-x.Player.X,h.Y-x.Player.Y));}}
void Fell38(Village x){P t=default;Near38(x,()=>t=Trees38(x));if(!x.Use(t))throw new Exception("tree "+x.Journal[^1]);}
P Trees38(Village x){var near=Flood38(x);return near.SelectMany(p=>Village.Dir.Select(d=>p+d)).Where(p=>x.TileAt(p)=='T'&&!x.Rim(p)).Distinct().OrderBy(p=>p.Dist(x.Player)).ThenBy(p=>p.Y).ThenBy(p=>p.X).First();}
HashSet<P> Flood38(Village x){var seen=new HashSet<P>{x.Player};var q=new Queue<P>(seen);while(q.Count>0){var p=q.Dequeue();foreach(var d in Village.Dir)if(x.Passable(p+d)&&x.At(p+d)==null&&seen.Add(p+d))q.Enqueue(p+d);}return seen;}
void Must38(bool ok,Village x,string what){if(!ok)throw new Exception(what+": "+x.Journal[^1]+" at "+x.Player+" turn "+x.Turn);}
(Village world,List<string> log) Saga38(bool reload){
 var x=Village.New();var log=new List<string>();
 void Mark(string s){log.Add($"{s} · ход {x.Turn}, жизнь {x.Id+1}, монет {x.World.Hero.Money}");if(reload)x=Reload(x);}
 Being Who(string role)=>x.Folks.First(n=>n.Role==role);
 void Gate(){Near38(x,()=>Village.Gate);Must38(x.Use(Village.Gate)&&!x.Town,x,"gate");}
 void Home(){Near38(x,()=>Regions.PassSign);Must38(x.Use(Regions.PassSign)&&x.Town,x,"home");}
 // Первая жизнь: руда, топор, доски, лагерь.
 Near38(x,()=>Village.Mine);Must38(x.Use(Village.Mine),x,"ore");Near38(x,()=>new P(12,10));Must38(x.Craft("axe"),x,"axe");Mark("топор");
 Fell38(x);Near38(x,()=>Saw38());Must38(x.Craft("boards"),x,"boards");Mark("доски");
 Gate();Near38(x,()=>new P(17,4));P spot=Village.Dir.Select(d=>x.Player+d).First(p=>x.Unsuited(p)=="");Must38(x.Build("crate",spot),x,"crate");x.Name(spot);
 Must38(x.Track("camp"),x,"goal camp");Must38(x.Stow(Crate36(x),Own36(x,Items.Axe),1),x,"stow");Mark("лагерь");
 Home();x.Next();Mark("смена");
 // Вторая жизнь: просьба, топор, заказ, гибель у волка.
 Near38(x,()=>Who("old").At);Must38(x.Say(Who("old"),"camp").spent,x,"ask");Mark("право на лагерь");
 Gate();Near38(x,()=>spot);Must38(x.Fetch(Crate36(x),x.Inside(Crate36(x)).Single(),1),x,"fetch");Mark("топор у наследника");
 Home();Near38(x,()=>Who("sawyer").At);int shelf=Who("sawyer").Shop!.Count(Items.Board,0);Must38(x.Say(Who("sawyer"),"take").spent&&x.Track("order"),x,"order");
 int need=x.Job(Who("sawyer"))!.Count;for(int i=0;i<need;i++)Fell38(x);Near38(x,()=>Who("sawyer").At);Must38(x.Say(Who("sawyer"),"deliver").spent&&x.Job(Who("sawyer"))==null,x,"deliver");Mark("заказ сдан");
 Gate();Near38(x,()=>spot);Must38(x.Stow(Crate36(x),Own36(x,Items.Axe),1),x,"stow again");
 for(int i=0;x.HP>0;i++){Must38(i<900,x,"wolf");var beast=Who("wolf");if(beast.At.Dist(x.Player)<=1){x.Wait();continue;}if(Hop38(x,p=>p.Dist(beast.At)<=1) is P h)x.Step(new(h.X-x.Player.X,h.Y-x.Player.Y));}
 Mark("гибель");x.Next();Must38(x.Track("free"),x,"goal free");Mark("смена");
 // Третья жизнь: мастерская изменилась, лагерь унаследован, путь домой.
 Near38(x,()=>Who("sawyer").At);for(int i=0;i<60&&Who("sawyer").Shop!.Count(Items.Board,0)<=shelf;i++)x.Wait();
 Must38(Who("sawyer").Shop!.Count(Items.Board,0)>shelf,x,"workshop is the same");Mark($"досок у Ждана {shelf} → {Who("sawyer").Shop!.Count(Items.Board,0)}");
 Gate();Near38(x,()=>spot);Must38(x.Use(spot),x,"inherit");Must38(x.Fetch(Crate36(x),x.Inside(Crate36(x)).Single(),1),x,"axe again");Mark("топор у третьего");
 Home();Mark("дома");return (x,log);
}
var (saga38,log38)=Saga38(false);var (again38,_)=Saga38(true);
foreach(var s in log38)Console.WriteLine("    "+s);
Check(Json(saga38)==Json(again38),"three lives give the same world with and without reload");
var axe38=saga38.World.Hero.Items.Single(s=>s.Id==Items.Axe);foreach(var s in saga38.History(axe38))Console.WriteLine("    "+s);
Check(saga38.Town&&saga38.Id==2&&saga38.Maker(axe38)=="Мастер: Ивар, жизнь 1"&&saga38.History(axe38).Count==3&&Total(saga38,Items.Axe)==1&&saga38.Away[pass].Built!.All(b=>b.Items is not {Count:>0})&&saga38.Folks.Sum(n=>n.Shop?.Goods.Where(g=>g.Id==Items.Axe).Sum(g=>g.Count)??0)==1,"the first hero's axe came to the third one, no copies");
Check(!saga38.Restored&&saga38.Heart!=null&&saga38.Camps.Count==1&&saga38.Keepsakes.Single().Contains("Ивар"),"camp, order and axe need no bell");
// Свободная игра без колокола: заработок трудом и срок службы одного топора.
v=Village.New();v.Track("free");Near38(v,()=>Village.Mine);v.Use(Village.Mine);Near38(v,()=>new P(12,10));v.Craft("axe");int earned38=0,felled38=0,sold38=0;
while(v.Turn<400&&v.World.Hero.Working(Items.Axe)!=null){
 while(v.Take>0&&v.World.Hero.Working(Items.Axe)!=null){Fell38(v);felled38++;}
 Near38(v,()=>Zhdan(v).At);int had38=v.World.Hero.Money,logs38=v.World.Hero.Wood;
 if(Zhdan(v).Shop!.Money<2)break;v.Deal(Zhdan(v),false,Items.Wood,0,Math.Min(logs38,Zhdan(v).Shop!.Money/2));earned38+=v.World.Hero.Money-had38;sold38+=logs38-v.World.Hero.Wood;
}
Console.WriteLine($"    вольный дровосек: ход {v.Turn}, срублено {felled38}, продано {sold38}, заработано {earned38}, осталось у Ждана {Zhdan(v).Shop!.Money}");
Check(earned38>=10&&v.HP==10&&!v.Restored&&v.Thefts==0,"free life can earn a new axe by honest work");
// Дорога домой: от штольни до указателя без настила и вещей.
v=Out(Village.New());v.Folks.Clear();v.Player=Village.Dir.Select(d=>Regions.Journal+d).First(p=>v.Passable(p));Check(Flood38(v).Contains(Regions.PassSign+new P(0,1))&&v.World.Hero.Items.Count==0,"way home is dry and needs no things");
// Повтор команды с устаревшим выбором: вещь уже не та, расходов быть не должно.
Village Twin54(){var x=Village.New();x.Player=new(12,11);x.Ore=1;x.Craft("axe");x.World.Hero.Reset(x.World.Hero.Items.Single(),20);x.World.Hero.Give(Items.Axe,1,0,20);return x;}
v=Twin54();v.Ore=2;Check(v.Mend(Items.Axe,0,20,false,null,Tale.None)&&v.Ore==1&&Free(v,()=>v.Mend(Items.Axe,0,20,false,null,Tale.None))&&v.World.Hero.Items.Where(s=>s.Id==Items.Axe).Select(s=>s.Wear).Order().SequenceEqual([0,20]),"stale repair of an unsigned thing costs nothing");
v=Twin54();v.Ore=2;var tale54=v.World.Hero.Items.First(s=>s.Tale!=null).Past;Check(v.Mend(Items.Axe,0,20,false,null,tale54)&&Free(v,()=>v.Mend(Items.Axe,0,20,false,null,tale54))&&v.Ore==1,"stale repair with a known story costs nothing");
v=Twin54();v.World.Hero.Money=20;var bran54=v.Folks.First(a=>a.Role=="smith");bran54.At=new(13,11);tale54=v.World.Hero.Items.First(s=>s.Tale!=null).Past;
Check(v.Mend(Items.Axe,0,20,true,null,tale54)&&v.World.Hero.Money<20,"paid repair of the chosen thing");bran54.At=new(13,11);
Check(v.Near(bran54)&&Free(v,()=>v.Mend(Items.Axe,0,20,true,null,tale54)),"stale paid repair takes no coins");
Check(v.Mend(Items.Axe,0,20,true)&&v.World.Hero.Items.Single(s=>s.Id==Items.Axe&&s.Tale==null).Wear==0,"repair without a named story still finds the thing");
v=Twin54();Check(Free(v,()=>v.PutDown(Items.Axe,0,1,20,null,new Tale{Maker=7})),"stale thing cannot be put down");
v=Twin54();saw37=Zhdan(v);v.Player=saw37.At+new P(0,1);Check(Free(v,()=>v.Deal(saw37,false,Items.Axe,0,1,20,null,new Tale{Maker=7})),"stale thing cannot be sold");
