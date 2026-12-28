using System.Text.Json.Serialization;
namespace Legacy;
public readonly record struct P(int X,int Y){
 public static P operator +(P a,P b)=>new(a.X+b.X,a.Y+b.Y);
 public int Dist(P p)=>Math.Abs(p.X-X)+Math.Abs(p.Y-Y);
}
public sealed class Being {
 public string Name {get;set;}="";
 public string Role {get;set;}="";
 public P At {get;set;}
 public P Home {get;set;}
 public int Hp {get;set;}=5;
 public int Old {get;set;}=-1;
 public List<Memory> Memories {get;set;}=[];
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Shop? Shop {get;set;}
 public void Remember(string kind,int life,int turn,int closed=-1)=>Memories.Add(new(){Kind=kind,Life=life,Turn=turn,Closed=closed});
 // Событие завершилось: обновлённую историю снова можно рассказать каждому.
 public void Close(string kind,int life,int turn){
  if(Memories.LastOrDefault(m=>m.Kind==kind&&m.Life==life) is Memory m){m.Closed=turn;m.Heard.Clear();}
 }
 // Урок — не история для рассказа: о нём говорит обычное приветствие мастера.
 // Только последнее событие и один раз на жизнь. Поступок самого собеседника всегда новее чужих: его жизнь последняя.
 public Memory? Recall(int listener){
  if(Memories.LastOrDefault(m=>m.Kind!="lesson") is not Memory m||m.Heard.Contains(listener))return null;
  m.Heard.Add(listener);return m;
 }
}
// Личное воспоминание жителя. Life и Heard — индексы в World.Lives, они не меняются при смене героя.
public sealed class Memory {
 public string Kind {get;set;}="";
 public int Life {get;set;}
 public int Turn {get;set;}
 public int Closed {get;set;}=-1;
 public List<int> Heard {get;set;}=[];
 // Для взятого без спроса: чьи вещи и что ещё не возвращено.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Owner {get;set;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Stack>? Goods {get;set;}
}
// Прежний формат памяти Брана. Нужен только для чтения старых сохранений.
public sealed class Theft {
 public int Life {get;set;}
 public int Turn {get;set;}
 public int Returned {get;set;}=-1;
 public List<int>? Heard {get;set;}
}
public sealed partial class Village : IJsonOnDeserialized {
 // Прежний город занимает y 0–33. Карта растёт только на юг, поэтому старые координаты верны.
 public const int W=51,H=51;
 public static readonly P Spawn=new(16,18),Table=new(15,13),Mine=new(6,21),Ruins=new(42,16),Altar=new(20,20);
 public static readonly P Saw=new(9,39),Sign=new(17,39),Gate=new(16,49);
 public static readonly P[] Dir=[new(0,-1),new(-1,0),new(1,0),new(0,1)];
 public static readonly string[] Names=["Ивар","Мира","Велес","Рада","Горан","Лада","Эрик","Злата"];
 // Версия устройства мира: 0 — сохранения 0.4, 1 — появилась слобода, 2 — вторая местность,
 // 3 — прежние герои не перекрывают проходы, 4 — вещи лежат стопками, 5 — у торговцев появилось снаряжение, 6 — сундуки и чужие вещи,
 // 7 — постройки, история вещей и выбор цели: содержимое мира прежнее, но файл нужно скопировать до перезаписи.
 public const int Layout=7;
 public int Version {get;set;}
 // Местность героя. Жители, могилы, пни и настил ниже относятся к ней, остальные местности лежат в Away.
 public string Map {get;set;}=Regions.SolDol;
 public Dictionary<string,Area> Away {get;set;}=[];
 // Сколько ходов прошло вне этой местности. По местному времени живут жители и волки.
 public int Paused {get;set;}
 // Где лежат меч и сердце, если они на земле.
 public string SwordIn {get;set;}=Regions.SolDol;
 public string HeartIn {get;set;}=Regions.SolDol;
 // Номера жизней, прочитавших журнал горняка.
 public List<int> Readers {get;set;}=[];
 public World World {get;set;}=World.New(1701,4,0);
 public P Player {get;set;}=Spawn;
 public P? Sword {get;set;}=Table;
 public P? Heart {get;set;}=Ruins;
 public List<Being> Folks {get;set;}=[];
 public List<string> Journal {get;set;}=[];
 public List<P> Graves {get;set;}=[];
 public HashSet<P> Stumps {get;set;}=[];
 public HashSet<P> Planks {get;set;}=[];
 public List<Loot> Ground {get;set;}=[];
 // Куда герой шагнул или попытался шагнуть последним. Направляет E, когда рядом несколько клеток воды.
 public P Facing {get;set;}
 public int Turn {get;set;}
 public int HP {get;set;}=10;
 [JsonIgnore] public int Ore {get=>World.Hero.Count(Items.Ore);set=>World.Hero.Set(Items.Ore,value);}
 // Руда, которую Бран примет: не его собственная.
 [JsonIgnore] public int Fair=>World.Hero.Items.Where(s=>s.Id==Items.Ore&&s.Owner!="smith").Sum(s=>s.Count);
 // Прежнее поле руды. После загрузки руда переходит к герою.
 [JsonInclude,JsonPropertyName("Ore"),JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] internal int? OldOre {get;set;}
 public bool Legal {get;set;}
 public bool Wanted {get;set;}
 public bool Restored {get;set;}
 public bool Locked {get;set;}
 public int Thefts {get;set;}
 public int Kills {get;set;}
 public int Waits {get;set;}
 public string Origin {get;set;}="Кузнец Бран · Соль-Дол";
 public int TakenBy {get;set;}=-1;
 // Только для старых сохранений: после загрузки записи переходят к Брану, в новый JSON поле не попадает.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Theft>? SmithMemory {get;set;}
 void IJsonOnDeserialized.OnDeserialized(){
  if(SmithMemory!=null&&Folks.FirstOrDefault(a=>a.Role=="smith") is Being smith&&smith.Memories.Count==0)
   foreach(var t in SmithMemory)smith.Memories.Add(new(){Kind="theft",Life=t.Life,Turn=t.Turn,Closed=t.Returned,Heard=t.Heard??[]});
  SmithMemory=null;
  World.Hero.Give(Items.Ore,OldOre??0);OldOre=null;
  Upgraded=Version<Layout;
  Expand();
 }
 // Однократно заселяет южную слободу. Остальное состояние мира не меняется.
 void Expand(){
  if(Version<1)Folks.Add(new(){Name="Ждан",Role="sawyer",At=new(10,40),Home=new(10,40)});
  if(Version==2){
   Clear(Map,Folks,Stumps,Planks,Player);
   foreach(var (id,a) in Away)Clear(id,a.Folks,a.Stumps,a.Planks,null);
  }
  if(Version<4)Inherit();
  if(Version==4)Restock();
  OpenShops();Furnish();
  Version=Layout;
 }
 // Клетка тайника у тракта в Соль-Доле. Отмечена, пока в ней лежат вещи из старого сохранения.
 public static readonly P Cache=new(14,20);
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Cached {get;set;}
 // Раньше вещи погибших оставались недоступны. Теперь они лежат у могил.
 void Inherit(){
  (string Id,List<Being> Folks,List<P> Graves,List<Loot> Ground)[] lands=[(Map,Folks,Graves,Ground),..Away.Select(a=>(a.Key,a.Value.Folks,a.Value.Graves,a.Value.Ground))];
  // Одна запись в Graves — одна смерть, координаты могут повторяться. Известные смерти вычитаются по одной.
  var rest=lands.Select(l=>l.Graves.ToList()).ToArray();bool clear=true;
  if(HP<=0){
   Spill(World.Hero,Ground,Player);
   if(rest[0].LastIndexOf(Player) is >=0 and int last)rest[0].RemoveAt(last);
  }
  for(int i=0;i<lands.Length;i++)foreach(var a in lands[i].Folks.Where(a=>a.Role=="old"&&a.Hp<=0)){
   Spill(World.Lives[a.Old],lands[i].Ground,a.At);rest[i].Remove(a.At);
   // Из нескольких могил на клетке неизвестно, какая чужая: порядок остальных уже не восстановить.
   if(rest[i].Contains(a.At)&&rest[i].Distinct().Count()>1)clear=false;
  }
  var fallen=World.Lives.SkipLast(1).Where((l,i)=>l.Died>=0&&!lands.Any(k=>k.Folks.Any(a=>a.Old==i))).ToList();
  // Порядок могил совпадает с порядком жизней только внутри одной местности.
  int land=Array.FindIndex(rest,g=>g.Count>0);
  if(clear&&land>=0&&rest.Count(g=>g.Count>0)==1&&rest[land].Count==fallen.Count){
   for(int i=0;i<fallen.Count;i++)Spill(fallen[i],lands[land].Ground,rest[land][i]);
   return;
  }
  var town=lands.First(l=>l.Id==Regions.SolDol).Ground;
  foreach(var l in fallen){Cached|=l.Items.Count>0||l.Money>0;Spill(l,town,Cache);}
  if(Cached)Add("Старые записи не говорят, где чья могила. Вещи погибших собраны в тайнике у тракта в Соль-Доле. M — карта.");
 }
 [JsonIgnore] public bool Marked=>Cached&&Town&&Piles(Cache).Any();
 static void Drop(List<Loot> ground,P at,string id,int count,int quality,int wear=0,string? owner=null,Tale? tale=null){
  if(count<=0)return;
  if(ground.FirstOrDefault(s=>s.At==at&&s.Same(id,quality,wear,owner,tale??Tale.None)) is Loot pile)pile.Count+=count;
  else ground.Add(new(){At=at,Id=id,Count=count,Quality=quality,Wear=wear,Owner=owner,Tale=tale});
 }
 // Все обычные вещи и деньги жизни остаются на земле. Меч и сердце живут по своим правилам.
 static void Spill(Life who,List<Loot> ground,P at){
  foreach(var s in who.Items)Drop(ground,at,s.Id,s.Count,s.Quality,s.Wear,s.Owner,s.Tale);
  Drop(ground,at,Items.Coin,who.Money,0);
  who.Items.Clear();who.Money=0;who.Hand=who.Body=who.Back=null;
 }
 public IEnumerable<Loot> Piles(P p)=>Ground.Where(s=>s.At==p).OrderBy(s=>Items.Order(s.Id)).ThenByDescending(s=>s.Quality).ThenBy(s=>s.Wear).ThenBy(s=>s.Owner);
 string Burden=>$"Груз: {Items.Places(World.Hero.Used)} из {Room}.";
 // Кладёт вещи под ноги. Неверное количество ничего не меняет.
 public bool PutDown(string id,int quality,int count,int wear=0,string? owner=null,Tale? tale=null){
  if(HP<=0)return false;
  if(Bound(id,quality,count,wear,owner) is var why&&why!=""){Add(why);return false;}
  var items=World.Hero.Take(id,count,quality,wear,owner,tale);if(items.Count==0)return false;
  foreach(var s in items)Drop(Ground,Player,id,s.Count,quality,wear,owner,s.Tale);
  Add($"На земле: {Items.Title(id,quality,wear).ToLower()} ×{count}. {Burden}");Advance();return true;
 }
 // Берёт сколько помещается, но не больше count.
 public bool PickUp(P from,string id,int quality,int count,int wear=0,string? owner=null,Tale? tale=null){
  if(HP<=0||count<=0||from.Dist(Player)>1||Ground.FirstOrDefault(s=>s.At==from&&s.Same(id,quality,wear,owner,tale)) is not Loot pile)return false;
  int take=Math.Min(Math.Min(count,pile.Count),World.Hero.Fits(id));
  if(take==0){Add("Больше не унести. I — вещи: что-нибудь можно положить.");return false;}
  pile.Count-=take;if(pile.Count==0)Ground.Remove(pile);
  if(Town&&from==Cache&&!Piles(Cache).Any())Cached=false;
  if(id==Items.Coin)World.Hero.Money+=take;else World.Hero.Give(id,take,quality,wear,owner,Owned(pile.Tale));
  string seen=owner==null?"":Property.Whose(owner)+" "+Witnessed(owner,id,quality,take,true);
  Add($"Поднято: {Items.Title(id,quality,wear).ToLower()} ×{take}. {seen}{Burden}");Advance();return true;
 }
 // Что возьмёт E: первая стопка, для которой есть место. Чужое так не берут, для него нужен явный выбор.
 Loot? Handy(P p)=>Piles(p).Where(s=>s.Owner==null) is var free&&free.FirstOrDefault(s=>World.Hero.Fits(s.Id)>0) is Loot fit?fit:free.FirstOrDefault();
 Loot? Alien(P p)=>Piles(p).FirstOrDefault(s=>s.Owner!=null);
 // Сохранение прочитано в старом формате: перед перезаписью нужна копия файла.
 [JsonIgnore] public bool Upgraded {get;set;}
 [JsonIgnore] public Region Land=>Regions.Get(Map);
 [JsonIgnore] public bool Town=>Map==Regions.SolDol;
 [JsonIgnore] public int Local=>Turn-Paused;
 [JsonIgnore] public P? Blade=>SwordIn==Map?Sword:null;
 [JsonIgnore] public P? Relic=>HeartIn==Map?Heart:null;
 // Именованные места города. На других картах с теми же координатами их нет.
 public bool Spot(P p,P named)=>Town&&p==named;
 bool Stocked=>Sword==Table&&SwordIn==Regions.SolDol;
 [JsonIgnore] public bool Armed=>Sword==null&&TakenBy<0;
 // Оружие: вещь в руке, иначе «Заря», иначе кулаки.
 [JsonIgnore] public string Weapon=>World.Hero.Hand is string id?Items.Info(id).Name:Armed?"Заря":"Кулаки";
 [JsonIgnore] public int Damage=>Might(World.Hero);
 int Might(Life who)=>Math.Max(1,(who.Hand is string id?Items.Info(id).Damage:Armed?4:1)+Math.Min(2,who.Level(Skills.Melee))-(who.Wound?1:0));
 // За сколько клеток зверь чует героя. Кровь слышно дальше.
 [JsonIgnore] public int Scent=>World.Hero.Wound?9:6;
 public const string Hurt="Рана: урон -1, звери чуют за 9 клеток.";
 [JsonIgnore] public bool Healthy=>HP>=10&&!World.Hero.Wound;
 // Хищники, которых герой заметил, ближние первыми.
 [JsonIgnore] public List<Being> Threats=>HP<=0?[]:Folks.Where(a=>a.Role=="wolf"&&a.Hp>0&&a.At.Dist(Player)<=World.Hero.Sense).OrderBy(a=>a.At.Dist(Player)).ToList();
 [JsonIgnore] public string Warning{get{
  if(Threats.FirstOrDefault() is not Being a)return "";
  int dx=a.At.X-Player.X,dy=a.At.Y-Player.Y,far=a.At.Dist(Player);
  string side=Math.Abs(dx)>=Math.Abs(dy)?dx>0?"восток":"запад":dy>0?"юг":"север";
  return $"{a.Name}: {side}, шагов {far}{(far<=Scent?". Он тебя чует":". Он тебя ещё не чует")}";
 }}
 // Случай зависит только от хода, жизни и места нападающего, поэтому загрузка его не меняет.
 bool Lucky(Being a,int percent)=>Noise(Turn*13+a.At.X,a.At.Y*17+Id,28)%100<percent;
 [JsonIgnore] public bool Carry=>Heart==null&&!Restored;
 [JsonIgnore] public int Id=>World.Lives.Count-1;
 [JsonIgnore] public int Room=>World.Hero.Load;
 // Сколько древесины герой возьмёт со следующего дерева с учётом места.
 [JsonIgnore] public int Take=>Math.Min(World.Hero.Fits(Items.Wood),World.Hero.Yield);
 // Местность, где остался меч: на земле или у прежнего героя. null — меч при герое.
 [JsonIgnore] public string? SwordAt=>TakenBy>=0?(Folks.Any(a=>a.Old==TakenBy)?Map:Away.FirstOrDefault(k=>k.Value.Folks.Any(a=>a.Old==TakenBy)).Key??Map):Sword==null?null:SwordIn;
 [JsonIgnore] public string? HeartAt=>Heart==null?null:HeartIn;
 // Подсказка о колоколе.
 string Quest{get{
  if(!Town)return Carry?"Верни сердце к колоколу в Соль-Доле. Выход на севере.":!Read?"Найди заброшенную штольню на юге. Выход на севере.":"Возвращайся в Соль-Дол. Выход на севере.";
  if(Restored)return "Колокол снова звучит. Другую цель можно выбрать в журнале.";
  if(Carry)return "Верни сердце к колоколу в деревне.";
  if(HeartAt is string h&&h!=Map)return $"Сердце осталось {Regions.Get(h).Where}. Выход — южные ворота.";
  if(Armed)return "За мостом на востоке найди сердце в руинах.";
  if(SwordAt is string s&&s!=Map)return (TakenBy>=0?"Прежний герой с мечом остался ":"Меч остался ")+Regions.Get(s).Where+". Выход — южные ворота.";
  return TakenBy>=0?"Прежний герой носит меч. Поговори с ним.":Sword!=Table?"Меч остался на земле. М — карта.":Paid?"Меч оплачен. Забери его со стола в кузнице.":Fair>0?"Отдай руду кузнецу или обменяй у стола.":"Найди меч в кузнице к северу. Руда лежит на западе.";
 }}
 public static Village New(Build? build=null){
  build??=new();if(!build.Valid)throw new ArgumentException("build");
  var v=new Village();v.World.Hero.Begin(build);
  v.World.Key.Place=0;v.World.Key.History=["Сердце покоится за рекой."];
  void Add(string name,string role,int x,int y)=>v.Folks.Add(new(){Name=name,Role=role,At=new(x,y),Home=new(x,y)});
  Add("Бран","smith",13,13);Add("Лев","guard",21,17);Add("Яра","villager",12,20);
  Add("Серый волк","wolf",35,18);Add("Белый волк","wolf",42,17);Add("Лесной волк","wolf",37,9);
  v.Expand();v.OpenShops();
  v.Add("У колокола нет сердца. Его видели в руинах за рекой.");
  v.Add("Подойди к столу в кузнице. Нажми E рядом с мечом.");
  return v;
 }
 public void Add(string s){Journal.Add(s);if(Journal.Count>160)Journal.RemoveAt(0);}
 public static int Noise(int x,int y,int k=0){unchecked{uint h=(uint)(x*73471+y*719333+k*9127);h=(h^(h>>16))*2246822519u;return (int)((h^(h>>13))%1000);}}
 public static bool House(P p)=>p.X>=10&&p.X<=19&&p.Y>=9&&p.Y<=15;
 public static int River(int y)=>28+(int)Math.Round(1.65*Math.Sin(y*.27));
 static bool In(P p,int x,int y,int right,int bottom)=>p.X>=x&&p.X<=right&&p.Y>=y&&p.Y<=bottom;
 static bool Homes(P p)=>In(p,19,36,24,39)||In(p,19,41,24,44);
 // Дощатый пол: кузница, дома слободы и настил лесопилки.
 public static bool Floor(P p)=>House(p)||Homes(p)||In(p,7,38,11,41);
 // Тракт и слобода южнее прежнего города. null — обычная местность.
 static char? South(P p){
  var (x,y)=p;
  if(y==49&&x>=8&&x<=23)return x is 15 or 16?'G':'#';
  if(p==Sign)return 'S';
  if(p==new P(17,43))return 'w';
  if(p==new P(14,37))return 'l';
  if(x is 15 or 16&&y>=27||In(p,14,36,18,45))return ',';
  if(Homes(p)){
   if(x==21&&y is 39 or 41)return '.';
   if(x is 19 or 24||y is 36 or 39 or 41 or 44)return '#';
   return p switch{(20,37) or (23,37) or (23,43)=>'b',(22,37)=>'t',(20,42)=>'h',(23,42)=>'B',_=>'.'};
  }
  if(y==40&&x>=19&&x<=24)return x==24?'f':',';
  if(In(p,5,36,13,44)){
   if(p==Saw)return 'W';
   if(p==new P(6,38))return 'k';
   if(p==new P(11,43))return 'x';
   if(x==13&&y is 39 or 40 or 41)return y==40?',':' ';
   if(x is 5 or 13||y is 36 or 44)return 'f';
   if(Floor(p))return '.';
   return y==43&&x is 7 or 8 or 9||y==37&&x==10?'L':y==40&&x==12?',':' ';
  }
  return null;
 }
 public static char Tile(P p){
  var (x,y)=p;
  if(x<1||y<1||x>=W-1||y>=H-1)return 'T';
  if(Property.Boxes.Any(b=>b.At==p))return 'C';
  if(House(p)){
   if(y==15&&x is 15 or 16)return '.';
   if(x==10||x==19||y==9||y==15)return '#';
   if(p==Table)return '=';
   if(y==10&&x==12)return 'F';
   if(x==18&&y is 10 or 11 or 12)return 'B';
   return '.';
  }
  if(South(p) is char south)return south;
  if(p==Altar)return 'A';
  if(p==Mine)return 'O';
  if(Math.Abs(x-River(y))<=1)return y is 18 or 19?'+':'~';
  if(x>=39&&x<=46&&y>=12&&y<=20){
   if((x==39||x==46||y==12||y==20)&&y!=18&&x!=42&&Noise(x,y)>210)return '#';
   return ':';
  }
  if((y is 18 or 19 && x>=4&&x<=44)||(x is 15 or 16&&y>=16&&y<=26)||(x==6&&y==20))return ',';
  if(x>=6&&x<=23&&y>=9&&y<=24){
   if(x==8&&y is 14 or 15 or 16||y==23&&x>=18&&x<=22)return 'f';
   if(x>=9&&x<=12&&y>=21&&y<=23)return 'c';
   return ' ';
  }
  if(p.Dist(Mine)<=2||x==37&&y==9)return ' ';
  int n=Noise(x,y);
  return n<159?'T':n<201?'o':' ';
 }
 public static bool Open(P p)=>Walkable(Tile(p));
 static bool Walkable(char t)=>" .+:,cdzem".Contains(t);
 // Tile и Open описывают исходную карту. Игра, осмотр и отрисовка берут клетку с учётом изменений мира.
 public char TileAt(P p)=>BuiltAt(p)?.Plan.Tile??GroundAt(p);
 // Покрытие без построек героя.
 public char GroundAt(P p)=>Stumps.Contains(p)?'s':Planks.Contains(p)?'n':Land.Tile(p);
 public bool Passable(P p)=>TileAt(p) is char t&&(t is 's' or 'n'||Walkable(t));
 public static bool Edge(P p)=>p.X<1||p.Y<1||p.X>=W-1||p.Y>=H-1;
 public bool Rim(P p)=>p.X<1||p.Y<1||p.X>=Land.W-1||p.Y>=Land.H-1;
 public bool Workable(P p)=>TileAt(p) is 'F' or 'T' or '~'&&!Rim(p);
 public Being? At(P p)=>Folks.FirstOrDefault(a=>a.At==p&&a.Hp>0);
 public string Describe(P p){
  if(p==Player)return World.Hero.Name+" · ты"+(World.Hero.Wound?" · "+Hurt:"");
  if(At(p) is Being a)return a.Name+" · "+(a.Role switch{"guard"=>Wanted?"преследует тебя":"стражник","wolf"=>"хищник","smith"=>"кузнец","sawyer"=>"мастер лесопилки","old"=>"прежний герой, "+World.Lives[a.Old].Job.ToLower(),"guide"=>"травница",_=>"жительница"})+(Doing(a) is var doing&&doing!=""?" · "+doing:"")+(Job(a) is Order job?" · ждёт по заказу: "+Lot(job.Id,job.Count):"");
  if(p==Blade)return "Клинок «Заря» · урон 4";
  if(p==Relic)return "Сердце шагохода";
  if(Piles(p).FirstOrDefault() is Loot s)return $"{s.Title} ×{s.Count}"+(Piles(p).All(l=>l.Owner!=null)?" · чужое, хозяин "+Property.Name(s.Owner!):"")+(Piles(p).Count() is >1 and int kinds?$" · видов вещей: {kinds}":"")+(Marked&&p==Cache?" · тайник погибших":Graves.Contains(p)?" · у могилы":" · на земле");
  if(Graves.Contains(p))return "Могила · след прежней жизни";
  if(BoxAt(p) is {Site:null} box)return box.Name+(box.Owner!=""?" · чужое имущество":" · для всех");
  if(BuiltAt(p) is Site site)return Label(site)+(site.Life==Id?" · построено тобой":" · строил прежний герой, "+Who(site.Life)+(site.Holder==Id?" · теперь твоё":Ownerless(site)?" · без хозяина":""));
  return TileAt(p) switch{'T'=>(Noise(p.X,p.Y)%3==0?"Старый дуб":"Старая ель")+(Rim(p)?" · край леса":World.Hero.Working(Items.Axe)!=null?Take==0?" · сумка полна":" · древесина +"+Take+(Take<World.Hero.Yield?", места только на "+Take:""):World.Hero.Axe?" · топор сломан":" · нужен топор из горна"),'s'=>"Низкий пень",'='=>"Верстак",'O'=>"Железная жила",'A'=>"Колокол",'F'=>(World.Hero.Axe?"Горн · топор уже есть":"Горн · топор за 1 руду, чтобы рубить деревья")+Keeper('F'),'B'=>"Бочка",'#'=>"Каменная стена",'~'=>Town?"Быстрая река":"Горный ручей",'n'=>"Настил",'+'=>"Мост",'.'=>"Доски",','=>"Тракт",'c'=>"Грядки",':'=>"Камни руин",'o'=>"Валун",'f'=>"Ограда",'W'=>"Распилочный стол"+Keeper('W'),'L'=>"Поленница",'S'=>Town?"Указатель слободы":"Указатель",'G'=>"Южные ворота · путь на Железный перевал",'U'=>"Указатель · дорога в Соль-Дол",'r'=>"Скала",'d'=>"Горная тропа",'z'=>"Осыпь",'e'=>"Вход в штольню",'m'=>"Пол штольни",'j'=>"Журнал горняка",'v'=>"Вагонетка",'b'=>"Кровать",'t'=>"Обеденный стол",'h'=>"Домашний очаг",'w'=>"Колодец",'l'=>"Фонарь",'k'=>"Тележка с дровами",'x'=>"Козлы с топором",_=>"Трава"};
 }
 public P? Nearby(){
  P[] spots=[Player,..Dir.Select(d=>Player+d)];
  foreach(var p in spots)if(p==Blade||p==Relic||Spot(p,Altar)||Spot(p,Mine))return p;
  foreach(var p in spots)if(At(p)!=null||Graves.Contains(p))return p;
  foreach(var p in spots)if(Sight(p)!=null||Exit(p)!=null||BoxAt(p) is {Site:null})return p;
  if(BuiltAt(Player+Facing)!=null)return Player+Facing;
  if(Workable(Player+Facing))return Player+Facing;
  foreach(var p in spots)if(Workable(p)&&TileAt(p)!='~')return p;
  // На мосту и настиле вода с нескольких сторон, поэтому там нужна сторона взгляда.
  if(TileAt(Player) is not ('+' or 'n'))foreach(var p in spots)if(Workable(p))return p;
  foreach(var p in spots)if(Handy(p)!=null)return p;
  foreach(var p in spots)if(Alien(p)!=null)return p;
  foreach(var p in spots)if(BuiltAt(p)!=null)return p;
  return null;
 }
 // Что можно прочесть или осмотреть без расхода хода.
 public string? Sight(P p)=>TileAt(p) switch{
  'S' when !Town=>p==Regions.Fork?"Развилка. Запад — долгая сухая тропа через осыпь, там бродит волк. Восток — короче, но ручей без моста: нужны топор и 2 древесины либо 2 готовые доски.":"Указатель: к югу заброшенная штольня. Внутри остался журнал.",
  'U'=>"Дорога на север ведёт в Соль-Дол.",
  'j'=>Read?"Журнал горняка. Эти записи ты уже знаешь.":"Журнал горняка. В нём записи о породе и жилах.",
  'S'=>"Указатель: север — кузница, запад — лесопилка, восток — жилой ряд, юг — ворота.",
  'W'=>"Распилочный стол. Здесь бревно становится доской. C — ремесло.",
  'G'=>"За воротами тракт уходит к Железному перевалу.",_=>null};
 // Куда ведёт клетка перехода.
 public string? Exit(P p)=>TileAt(p) switch{'G'=>Regions.IronPass,'U'=>Regions.SolDol,_=>null};
 [JsonIgnore] public bool Read=>Readers.Contains(Id);
 public string Verb(P p)=>p==Blade?(Spot(p,Table)&&!Legal?(Fair>0?"Обменять руду на меч":"Украсть меч"):"Взять меч"):p==Relic?"Забрать сердце":Spot(p,Mine)?"Добыть руду":Spot(p,Altar)?(Carry?"Установить сердце":"Осмотреть колокол"):At(p)?.Role=="wolf"?"Ударить":At(p)!=null?"Говорить":Handy(p) is Loot s?"Подобрать · "+s.Title.ToLower()+" ×"+Math.Max(1,Math.Min(s.Count,World.Hero.Fits(s.Id))):Unheired(p)==""?"Унаследовать лагерь":BoxAt(p)!=null?"Открыть":Graves.Contains(p)?"Осмотреть":Exit(p) is string to?(to==Regions.SolDol?"Вернуться в Соль-Дол":"Выйти на Железный перевал"):TileAt(p)=='j'&&!Read?"Прочитать журнал":TileAt(p)=='F'?"Сковать топор":TileAt(p)=='T'?"Срубить":TileAt(p)=='~'?World.Hero.Count(Items.Board)>0?"Положить настил · 1 доска":"Положить настил · 1 древесина":"Осмотреть";
 public bool Step(P d){
  if(HP<=0||!Dir.Contains(d))return false;
  var next=Player+d;Facing=d;
  if(At(next) is Being a){
   if(a.Role=="wolf")return Use(next);
   Add(a.Name+" рядом. Нажми E или щёлкни по персонажу.");return false;
  }
  if(!Passable(next))return false;
  Player=next;Advance();return true;
 }
 public bool Use(P p){
  if(HP<=0)return false;
  if(p.Dist(Player)>1){if(TileAt(p)=='~')Add("Настил кладут на соседнюю клетку воды, по прямой.");return false;}
  if(p==Blade){
   if(Spot(p,Table)&&!Legal&&Fair>0){Ore--;Legal=true;World.Hero.Habits[3]++;Add("Бран принял руду. Меч теперь твой.");}
   if(Spot(p,Table)&&!Legal){
    var smith=Folks.First(a=>a.Role=="smith");
    Wanted=House(smith.At)&&smith.At.Dist(Table)<=5;
    World.Hero.Habits[1]++;
    if(Wanted){smith.Remember("theft",Id,Turn);Thefts++;World.Here.Trust--;if(Thefts==2)Add("После второй кражи стража охраняет вход в кузницу.");Add("Бран заметил кражу и позвал стражника!");}
    else Add("Меч исчез со стола. Кузнец ничего не видел.");
   }else Add("В руках клинок «Заря». Урон 4.");
   Origin=World.Hero.Name+" · ход "+Turn;Sword=null;World.Hero.Hand=null;
  }else if(Spot(p,Mine)){
   if(World.Hero.Fits(Items.Ore)==0){Add("Для руды нет места. I — вещи: что-нибудь можно положить.");return false;}
   World.Hero.Give(Items.Ore,1);Add("Ты добыл руду. Отнеси её на верстак кузнеца или к горну.");Practice(Skills.Mining);
  }else if(p==Relic){
   Heart=null;World.Key.Owner=Id;World.Key.History.Add(World.Hero.Name+" забирает сердце.");
   Add("В груди машины ещё есть тепло. Возвращайся к колоколу.");
  }else if(Spot(p,Altar)){
   if(Carry){Restored=true;World.Key.Owner=-1;World.Key.History.Add("Колокол восстановлен. "+World.Hero.Name);
    World.Here.Trust+=3;Wanted=false;Add("Колокол ожил. Стража простила тебя. Деревня запомнит это.");}
   else{Add(Restored?"На бронзе высечено имя спасителя.":"Гнездо пусто. Следы волокуши ведут на восток.");return false;}
  }else if(At(p) is Being a){
   // Повторная просьба о купленном клинке ничего не стоит.
   if(a.Role=="smith"&&Paid&&Fair>0){Add("Бран: «Клинок уже твой. Забирай его со стола».");return false;}
   Meet(a);
  }else if(Handy(p) is Loot pile)return PickUp(p,pile.Id,pile.Quality,pile.Count,pile.Wear,tale:pile.Past);
  else if(Unheired(p)=="")return TakeOver(p);
  else if(BoxAt(p) is Box box){Add(box.Name+". Открой его: E, щелчок или ПКМ.");return false;}
  else if(Alien(p) is Loot alien){Add(Property.Whose(alien.Owner!)+" Взять её можно только нарочно: I или ПКМ.");return false;}
  else if(BuiltAt(p) is Site site){Add(Label(site)+". "+site.Plan.Text);return false;}
  else if(Graves.Contains(p)){Add("В камне вырезана метка прежнего героя.");return false;}
  else if(Exit(p) is string to)return Travel(to);
  else if(TileAt(p)=='j'&&!Read)Study();
  else if(Sight(p) is string sight){Add(sight);return false;}
  else if(TileAt(p)=='F'){if(!Forge())return false;}
  else if(TileAt(p)=='T'){if(!Chop(p))return false;}
  else if(TileAt(p)=='~'){if(!Lay(p))return false;}
  else{if(TileAt(p)=='n'&&p!=Player)Add("Настил здесь уже лежит.");return false;}
  Advance();return true;
 }
 // Быстрое действие с соседом: удар, сделка, возврат, урок, лечение.
 void Meet(Being a){
  switch(a.Role){
   case "wolf":
    a.Hp-=Damage;Add("Удар · "+a.Name+" · осталось сил: "+Math.Max(0,a.Hp));
    if(World.Hero.Hand is string arm)Erode(arm);
    if(a.Hp<=0){Kills++;World.Hero.Habits[0]++;Add("Зверь повержен.");Practice(Skills.Melee);}break;
   case "guard":
    if(Wanted&&Armed){
     GiveBack(a);
    }else{Add("Лев: «Есть руда — бери клинок. Без неё я тебя задержу».");Reminisce(a);}break;
   case "smith":
    if(Unsold==""){Legal=true;Ore--;Add("Бран: «Забирай клинок со стола. Мы в расчёте».");}
    else if(Paid)Add("Бран: «Клинок уже твой. Забирай его со стола».");
    else Add("Бран: «Принеси руду с запада. Иногда я ухожу к реке».");
    Reminisce(a);break;
   case "old":
    Add(a.Name+" вспоминает прежнюю жизнь. "+(TakenBy==a.Old?"Дарит тебе «Зарю».":"Указывает путь к старой кузнице."));
    if(TakenBy==a.Old){TakenBy=-1;Sword=null;Legal=true;World.Hero.Hand=null;Origin=a.Name+" → "+World.Hero.Name;}break;
   case "sawyer":Teach(a);break;
   default:
    if(Healthy){Add("Яра: «Раны нет, силы при тебе. За переправой водятся волки».");break;}
    HP=Math.Min(10,HP+4);Add("Яра перевязала раны."+(World.Hero.Wound?" Рана закрыта.":"")+" За переправой водятся волки.");World.Hero.Wound=false;break;
  }
 }
 // Журнал учит один раз за жизнь, как и мастер.
 void Study(){
  Readers.Add(Id);
  var p=World.Hero.Progress(Skills.Mining);
  p.Learn(Progress.Need(p.Theory));
  Add($"Журнал горняка: «Бей вдоль слоя, не поперёк». {Skills.Info(Skills.Mining).Name}: теория {p.Theory}.");
 }
 // Один урок на жизнь. Мастер помнит учеников по номеру жизни, поэтому тёзки не путаются.
 public bool Taught(Being a)=>a.Memories.Any(m=>m.Kind=="lesson"&&m.Life==Id);
 void Teach(Being a){
  if(Taught(a)){
   Add(World.Hero.Axe?"Ждан: «Настил кладут с берега: шагни к воде и нажми E. Одна доска на клетку».":"Ждан: «Сперва топор: руда с запада, горн у Брана. Потом дерево и настил».");return;
  }
  a.Remember("lesson",Id,Turn);
  var p=World.Hero.Progress(Skills.Carpentry);
  p.Learn(Progress.Need(p.Theory));
  Add($"Ждан: «Доску клади поперёк, на два бревна». {Skills.Info(Skills.Carpentry).Name}: теория {p.Theory}.");
 }
 void Reminisce(Being a){if(!Wanted&&a.Recall(Id) is Memory m)Add(Story(a,m));}
 string Story(Being a,Memory m){
  bool own=m.Life==Id;string name=World.Lives[m.Life].Name;
  if(m.Kind==Taken)return Account(a,m);
  if(m.Kind==Ordered)return Thanks(a,m);
  if(m.Kind=="return")
   return own?$"Лев: «Помню ход {m.Turn}: ты возвращаешь мне клинок».":$"Лев: «Ход {m.Turn}, мне вернули меч. Имя помню — {name}. К тебе вопросов нет».";
  string again=a.Memories.First(x=>x.Kind==m.Kind&&x.Life==m.Life)!=m?"снова ":"";
  if(own)
   return $"Бран: «Помню ход {m.Turn}: кража меча — {again}твоих рук дело. "+(m.Closed>=0?$"Но на ходу {m.Closed} ты возвращаешь клинок».":"Клинок ко мне не вернулся».");
  return $"Бран: «Ход {m.Turn}, {again}кража меча. Вор — {name}, не ты. "+(m.Closed>=0?"Клинок мне вернули».":"Клинок ко мне не вернулся».");
 }
 // Быстрая ковка у горна. Второй топор делают в окне ремесла, чтобы не потратить руду случайно.
 bool Forge(){
  if(World.Hero.Axe&&World.Hero.Working(Items.Axe)==null){Add("Топор сломан. Починка в окне вещей, I. Новый топор — C.");return false;}
  if(World.Hero.Axe){Add("Топор уже при тебе. Руда не потрачена. Ещё один — в окне ремесла, C.");return false;}
  return Make(Crafts.Get("axe"));
 }
 public bool Beside(char station)=>Dir.Append(new(0,0)).Any(d=>TileAt(Player+d)==station);
 // Почему рецепт сейчас недоступен. Пустая строка — можно работать.
 // from и stored — явный выбор: сколько материала взять из этого ящика, остальное из сумки.
 public string Block(Recipe r,Box? from=null,int stored=0){
  var hero=World.Hero;
  if(HP<=0)return "Герой погиб.";
  if(r.Station!='\0'&&!Beside(r.Station))return "Место работы: "+r.Place+". Встань вплотную.";
  if(r.Tool!=""&&!Bench&&hero.Working(r.Tool)==null)return (hero.Count(r.Tool)>0?"Инструмент сломан: ":"Нужен инструмент: ")+Items.Info(r.Tool).Name.ToLower()+".";
  if(stored<0||stored>r.Cost||stored>0&&from==null)return "Выбери материал.";
  if(stored>0&&(Barred(from!) is var shut&&shut!=""))return shut;
  if(stored>0&&Supply(from!,r.Input)<stored)return "В ящике не хватает материала.";
  if(stored>0&&hero.Count(r.Input)<r.Cost-stored)return "В сумке не хватает материала.";
  if(hero.Count(r.Input)<r.Cost-stored)return r.Input==Items.Ore?"Для топора нужна 1 руда. Жила лежит на западе.":r.Input==Items.Cloth?"Нужна ткань. Её продаёт Яра.":$"Нужна древесина: {r.Cost}, при себе {hero.Count(r.Input)}.";
  // Работа, которая не увеличивает груз, разрешена и с перегруженной старой сумкой.
  int after=r.After(hero,stored),most=Math.Max(Room*2,hero.Used);
  if(after>most)return $"Изделие не поместится. Освободи место: {Items.Places(after-most)}.";
  return "";
 }
 // Проверка, расход и результат — одна операция. Отказ ничего не меняет.
 bool Make(Recipe r,Box? from=null,int stored=0){
  if(Block(r,from,stored) is var why&&why!=""){Add(why);return false;}
  var hero=World.Hero;int count=r.Amount(hero),quality=r.Quality(hero);bool first=hero.Count(r.Item)==0;
  if(stored>0)Draw(from!,r.Input,stored);
  hero.Spend(r.Input,r.Cost-stored);hero.Give(r.Item,count,quality,tale:Signed(r.Item,Id));
  Add($"{Items.Title(r.Item,quality)}{(count>1?" ×"+count:"")} {r.Ready}."+(r.Item==Items.Axe&&first?" Встань вплотную к дереву и нажми E.":r.Item==Items.Club&&first?" Взять в руку можно в окне вещей, I.":" "+Burden));
  if(stored>0)Add($"{from!.Name}: взято {Items.Info(r.Input).Name.ToLower()} ×{stored}.");
  if(r.Tool!=""&&!Bench)Erode(r.Tool);
  if(r.Teaches)Practice(r.Skill);return true;
 }
 // Свободный материал в ящике. Чужие вещи в работу из ящика не идут.
 public int Supply(Box b,string id)=>Inside(b).Where(s=>s.Id==id&&s.Owner==null).Sum(s=>s.Count);
 void Draw(Box b,string id,int count){
  foreach(var s in Hold(b).Where(s=>s.Id==id&&s.Owner==null).OrderBy(s=>s.Quality).ThenByDescending(s=>s.Wear).ToList()){
   int part=Math.Min(count,s.Count);count-=part;s.Count-=part;if(s.Count==0)Hold(b).Remove(s);
  }
  Tidy(b);
 }
 // Откуда можно взять материал: сумка и каждый доступный ящик рядом, целиком или пополам с сумкой.
 public List<(Box? From,int Stored)> Sources(Recipe r){
  var list=new List<(Box?,int)>{(null,0)};
  foreach(var b in Dir.Select(d=>BoxAt(Player+d)).OfType<Box>().Where(b=>b.Owner==""&&Barred(b)==""))
   for(int n=1;n<=Math.Min(r.Cost,Supply(b,r.Input));n++)if(World.Hero.Count(r.Input)>=r.Cost-n)list.Add((b,n));
  return list;
 }
 public bool Craft(string id,Box? from=null,int stored=0){
  if(!Make(Crafts.Get(id),from,stored))return false;
  Advance();return true;
 }
 // Сменить оружие в руке. null — «Заря» или кулаки. Меч при этом остаётся при герое.
 public bool Wield(string? id){
  var hero=World.Hero;
  if(HP<=0||hero.Hand==id||id!=null&&(Items.Info(id).Slot!=Items.InHand||hero.Working(id)==null))return false;
  hero.Hand=id;Add($"В руке: {Weapon.ToLower()}. Урон {Damage}.");Advance();return true;
 }
 // Что изменится, если вещь займёт слот. null освобождает его. Пустая строка — ничего.
 public string Compare(string slot,string? id){
  var hero=World.Hero;var next=hero.Trial();next.Fill(slot,id);var list=new List<string>();
  if(Might(next)!=Damage)list.Add($"урон {Damage} → {Might(next)}");
  if(next.Armor!=hero.Armor)list.Add($"защита {hero.Armor} → {next.Armor}");
  if(next.Load!=hero.Load)list.Add($"мест {hero.Load} → {next.Load}");
  return string.Join(", ",list);
 }
 // Надеть на корпус или спину. Прежняя вещь того же слота остаётся в сумке.
 public bool Wear(string id){
  var hero=World.Hero;string slot=Items.Info(id).Slot;
  if(HP<=0||slot is not (Items.OnBody or Items.OnBack)||hero.Count(id)==0||hero.Slot(slot)==id)return false;
  if(hero.Slot(slot)!=null&&Excess(slot,id).Count>0){Add("Сначала разгрузись: замена не поместится.");return false;}
  string gain=Compare(slot,id);hero.Fill(slot,id);
  Add($"Надето: {Items.Info(id).Name.ToLower()}, {gain}. {Burden}");Advance();return true;
 }
 // Лишнее, которое не поместится после смены вещи в слоте: сперва древесина и руда, оружие и снаряжение последними.
 public List<Stack> Excess(string slot,string? id=null){
  var next=World.Hero.Trial();next.Fill(slot,id);var list=new List<Stack>();
  while(next.Used>next.Load*2){
   // Каждый кандидат проверяется на своей копии. То, что надето, остаётся надетым.
   var pick=next.Items.Where(s=>s.Info.Weight>0&&s.Id!=id)
    .OrderBy(s=>s.Info.Slot switch{""=>0,Items.InHand=>1,_=>2}).ThenBy(s=>s.Id switch{Items.Wood=>0,Items.Ore=>1,_=>2}).ThenBy(s=>s.Id==next.Hand).ThenBy(s=>s.Quality).ThenByDescending(s=>s.Wear)
    .Select(s=>{var trial=next.Trial();trial.Lose(s.Id,1,s.Quality,s.Wear,s.Owner,s.Past);return (item:s,trial);})
    .FirstOrDefault(c=>c.trial.Used<next.Used&&c.trial.Body==next.Body&&c.trial.Back==next.Back);
   if(pick.item==null)break;
   next=pick.trial;
   if(list.FirstOrDefault(s=>s.Same(pick.item)) is Stack own)own.Count++;else list.Add(pick.item.Part(1));
  }
  return list;
 }
 // Снять с корпуса или спины. unload — лишнее в тот же ход ложится под ноги.
 public bool Doff(string slot,bool unload=false){
  var hero=World.Hero;
  if(HP<=0||slot is not (Items.OnBody or Items.OnBack)||hero.Slot(slot) is not string id)return false;
  var extra=Excess(slot);
  if(extra.Count>0&&!unload){Add("Сначала разгрузись: без этой вещи груз не поместится.");return false;}
  // Герой меняется, только если после разгрузки всё действительно помещается.
  var after=hero.Trial();after.Fill(slot,null);foreach(var s in extra)after.Lose(s.Id,s.Count,s.Quality,s.Wear,s.Owner,s.Past);
  if(after.Used>after.Load*2){Add("Сначала разгрузись: без этой вещи груз не поместится.");return false;}
  hero.Fill(slot,null);
  foreach(var s in extra){hero.Lose(s.Id,s.Count,s.Quality,s.Wear,s.Owner,s.Past);Drop(Ground,Player,s.Id,s.Count,s.Quality,s.Wear,s.Owner,s.Tale);}
  Add($"Снято: {Items.Info(id).Name.ToLower()}."+(extra.Count>0?" На земле: "+Listed(extra)+".":"")+" "+Burden);Advance();return true;
 }
 public static string Listed(IEnumerable<Stack> items)=>string.Join(", ",items.Select(s=>s.Title.ToLower()+" ×"+s.Count));
 // Надетый мешок нельзя отдать, пока без него груз не помещается. Пустая строка — можно.
 public string Bound(string id,int quality,int count,int wear=0,string? owner=null){
  var hero=World.Hero;if(hero.Back!=id||count<1||hero.Count(id,quality,wear,owner)<count)return "";
  var next=hero.Trial();next.Lose(id,count,quality,wear,owner);
  return next.Back==null&&next.Used>next.Load*2?$"Разгрузись: без мешка лишнего на {Items.Places(next.Used-next.Load*2)}.":"";
 }
 // Почему перевязь сейчас не нужна или не поможет. Пустая строка — можно.
 [JsonIgnore] public string Unhealed=>HP<=0?"Герой погиб.":Healthy?"Ран нет, перевязь не нужна.":World.Hero.Count(Items.Bandage)==0?"Нет перевязи.":"";
 public bool Treat(){
  if(Unhealed is var why&&why!=""){Add(why);return false;}
  var hero=World.Hero;bool real=hero.Wound;int was=HP;
  hero.Spend(Items.Bandage,1);HP=Math.Min(10,HP+hero.Care);hero.Wound=false;
  Add((real?"Рана перевязана":"Ссадины перевязаны")+$", +{HP-was} здоровья.");
  // Учит только настоящая рана.
  if(real)Practice(Skills.Aid);
  Advance();return true;
 }
 bool Chop(P p){
  var hero=World.Hero;
  if(Rim(p)){Add("Это край леса. Здесь рубить нельзя.");return false;}
  if(hero.Working(Items.Axe)==null){Add(hero.Axe?"Топор сломан. Почини его у горна или у Брана, I.":"Нужен топор. Его куют у горна из 1 руды.");return false;}
  int take=Take;
  if(take==0){Add($"Больше не унести. {Burden}");return false;}
  string less=take<hero.Yield?$" Места хватило на {take} вместо {hero.Yield}.":"";
  Stumps.Add(p);hero.Wood+=take;Add($"Дерево срублено.{less} {Burden}");Erode(Items.Axe);
  Practice(Skills.Woodcutting);return true;
 }
 bool Lay(P p){
  var hero=World.Hero;
  // Доска идёт в дело первой: древесина ещё пригодится.
  int boards=hero.Count(Items.Board);
  if(hero.Wood+boards<1){Add("Для настила нужна 1 древесина или доска. Сруби дерево топором.");return false;}
  bool full=hero.Wood*2+boards>=Room*2;
  Planks.Add(p);hero.Spend(boards>0?Items.Board:Items.Wood,1);Add($"Настил уложен. {Burden}");
  Practice(Skills.Carpentry);
  // Атлетику учит донесённый полный груз, а не ходьба туда и обратно.
  if(full)Practice(Skills.Athletics);
  return true;
 }
 // Вызывается один раз за удавшееся дело.
 void Practice(string id){
  var info=Skills.Info(id);var p=World.Hero.Progress(id);
  if(p.Train(info.Exp,info.Cap,World.Hero.Boost)==0)return;
  string perk=info.Perks.LastOrDefault(x=>x.Level==p.Practice).Text;
  Add($"{info.Name}: уровень {p.Practice}"+(perk==null?". K — развитие.":", "+perk+"."));
 }
 public void Wait(){if(HP>0){Waits++;Advance();}}
 public void Drop(){
  if(HP<=0||!Armed||TakenBy>=0||Player==Relic)return;
  Sword=Player;SwordIn=Map;Add("Заря осталась на земле.");Advance();
 }
 void Walk(Being a,P target){
  if(a.At==target)return;
  var todo=new Queue<P>();var prev=new Dictionary<P,P>{{a.At,a.At}};todo.Enqueue(a.At);
  while(todo.TryDequeue(out var p)){
   if(p==target){
    while(prev[p]!=a.At)p=prev[p];
    if(p!=Player&&At(p)==null)a.At=p;
    return;
   }
   foreach(var d in Dir){
    var q=p+d;
    if(!Passable(q)||prev.ContainsKey(q)||q!=target&&(q==Player||At(q)!=null||q==Relic||q==Blade))continue;
    prev[q]=p;todo.Enqueue(q);
   }
  }
 }
 // Общий счётчик и календарь идут всегда, местная жизнь — только в Advance.
 void Clock(){Turn++;if(Turn%60==0)World.Tick();}
 // Оставляет текущую местность замороженной и открывает другую с того места, где она остановилась.
 void Enter(string id,Area next){
  Away[Map]=new(){Local=Local,Folks=Folks,Graves=Graves,Stumps=Stumps,Planks=Planks,Ground=Ground,Built=Built};
  Away.Remove(id);Map=id;Paused=Turn-next.Local;
  Folks=next.Folks;Graves=next.Graves;Stumps=next.Stumps;Planks=next.Planks;Ground=next.Ground;Built=next.Built;Facing=default;
 }
 // Переход стоит ровно один общий ход. Местный ход при этом не идёт ни там, ни здесь.
 bool Travel(string id){
  if(Wanted){Add("Стража ищет тебя и не выпустит. Сначала верни меч.");return false;}
  var next=Away.GetValueOrDefault(id)??Regions.Fresh(id);
  if(Landing(id,next) is not P at){Add("У выхода тесно. Подожди, пока освободится место.");return false;}
  Enter(id,next);Clock();Paused++;Player=at;
  Add((Town?"Ты снова в Соль-Доле.":"Железный перевал. Осмотри указатель на развилке."));return true;
 }
 // Клетка, на которой появляется пришедший в местность.
 static P Entry(string id)=>id==Regions.SolDol?Gate+new P(0,-1):Regions.PassSign+new P(0,1);
 // Прежний герой за городом стоит на месте, поэтому не должен закрывать дорогу.
 // Ближайшая к from клетка не у выхода и не у журнала, без которой остальные места по-прежнему связаны.
 static P Aside(string id,List<Being> folks,HashSet<P> stumps,HashSet<P> planks,P from,P? hero,List<Site>? built=null){
  var land=Regions.Get(id);
  bool Site(P p)=>built!=null&&built.Any(s=>s.At==p);
  bool Free(P p)=>!Site(p)&&(Walkable(land.Tile(p))||stumps.Contains(p)||planks.Contains(p));
  var still=folks.Where(n=>n.Role=="old"&&n.Hp>0).Select(n=>n.At).ToHashSet();
  List<P> Reach(P start,Func<P,bool> open){
   var seen=new HashSet<P>{start};var order=new List<P>{start};
   for(int i=0;i<order.Count;i++)foreach(var d in Dir)if(open(order[i]+d)&&seen.Add(order[i]+d))order.Add(order[i]+d);
   return order;
  }
  P entry=Entry(id);
  var all=id==Regions.SolDol?null:Reach(entry,p=>Free(p)&&!still.Contains(p)).ToHashSet();
  foreach(var p in Reach(from,Free)){
   if(p==hero||p==entry||folks.Any(n=>n.At==p&&n.Hp>0)||Dir.Any(d=>land.Tile(p+d) is 'G' or 'U' or 'j'||Site(p+d)))continue;
   // В городе прежний герой уходит сам, достаточно освободить ворота.
   if(all==null||all.Contains(p)&&Reach(entry,q=>q!=p&&all.Contains(q)).Count==all.Count-1)return p;
  }
  return from;
 }
 // Исправляет сохранения, где прежние герои уже закрыли проход. Порядок тот же, в котором они остались.
 static void Clear(string id,List<Being> folks,HashSet<P> stumps,HashSet<P> planks,P? hero){
  if(id==Regions.SolDol)return;
  var olds=folks.Where(n=>n.Role=="old"&&n.Hp>0).ToList();folks.RemoveAll(olds.Contains);
  foreach(var a in olds){a.At=a.Home=Aside(id,folks,stumps,planks,a.At,hero);folks.Add(a);}
 }
 // Ближайшая свободная клетка, до которой от выхода можно дойти за несколько шагов.
 static P? Landing(string id,Area a){
  var land=Regions.Get(id);P start=Entry(id);
  var steps=new Dictionary<P,int>{{start,0}};var todo=new Queue<P>([start]);
  while(todo.TryDequeue(out var p)){
   if(!a.Folks.Any(n=>n.At==p&&n.Hp>0))return p;
   foreach(var q in Dir.Select(d=>p+d))
    if(steps[p]<4&&a.Built?.Any(s=>s.At==q)!=true&&(Walkable(land.Tile(q))||a.Stumps.Contains(q)||a.Planks.Contains(q))&&steps.TryAdd(q,steps[p]+1))todo.Enqueue(q);
  }
  return null;
 }
 void Advance(){
  Clock();int now=Local;
  foreach(var a in Folks.Where(x=>x.Hp>0)){
   int dist=a.At.Dist(Player);
   if(a.Role=="old"&&World.Lives[a.Old].Died>=0){
    if(TakenBy==a.Old){TakenBy=-1;Sword=a.At;SwordIn=Map;}a.Hp=0;Graves.Add(a.At);Spill(World.Lives[a.Old],Ground,a.At);continue;
   }
   if(a.Role=="guard"&&Wanted||a.Role=="wolf"&&dist<=Scent){
    if(dist==1){
     bool wild=a.Role=="wolf";
     if(Lucky(a,World.Hero.Evasion)){Add(a.Name+" промахивается: ты уходишь от удара.");if(wild)Practice(Skills.Dodge);continue;}
     int hit=wild?1:2;bool soft=World.Hero.Armor>0&&World.Hero.Struck++%2==0;
     if(soft)hit=Math.Max(0,hit-World.Hero.Armor);
     HP=Math.Max(0,HP-hit);Add(a.Name+" наносит удар. "+(hit>0?"-"+hit+" здоровья.":"")+(soft?(hit>0?" ":"")+"Стёганка смягчила его.":""));
     if(HP==0){Die();break;}
     // Тяжёлый укус: пропущен без защиты и оставил не больше 6 здоровья.
     if(wild&&!soft&&HP<=6&&!World.Hero.Wound){World.Hero.Wound=true;Add("Тяжёлый укус! "+Hurt+" Поможет перевязь, I, или Яра.");}
     if(wild)Practice(Skills.Dodge);
    }else if(now%3!=0||a.Role=="guard"&&Thefts>=2)Walk(a,Player);
    continue;
   }
   Toil(a,now);
   if(now%2!=0)continue;
   P target=!Town?a.Home:Post(a,now)??a.Role switch{
    "smith"=>now%64<32?new(13,12):new(22,18),
    "guard"=>Thefts>=2?new(16,14):now%40<20?new(21,17):new(12,17),
    "villager"=>now%32<16?new(11,22):new(18,19),
    "sawyer"=>now%48<32?a.Home:new(8,42),
    "old"=>World.Lives[a.Old].Peaceful?new(14,12):now%48<24?new(23,19):new(18,16),
    _=>a.Home};
   Walk(a,target);
  }
 }
 void Die(){
  CloseOrders();
  if(Armed&&TakenBy<0){Sword=Player;SwordIn=Map;}
  if(Carry){Heart=Player;HeartIn=Map;World.Key.Owner=-1;World.Key.History.Add("Сердце потеряно при гибели "+World.Hero.Name);}
  Graves.Add(Player);Spill(World.Hero,Ground,Player);World.Hero.Died=World.Month;
  Add(World.Hero.Name+" погиб. Вещи остались там, где он пал.");
 }
 // Имя героя, который придёт следующим.
 [JsonIgnore] public string Heir{get{int i=Id+1;return Names[i%Names.Length]+(i>=8?" "+(i/8+1):"");}}
 // Недопустимый выбор ничего не меняет.
 public bool Next(Build? build=null){
  build??=new();if(!build.Valid)return false;
  CloseOrders();
  var old=World.Hero;
  if(HP>0){
   int idx=Id;
   if(Armed)TakenBy=idx;
   if(Carry){Heart=Player;HeartIn=Map;World.Key.Owner=-1;}
   var place=Aside(Map,Folks,Stumps,Planks,Player,null,Built);
   Folks.Add(new Being{Name=old.Name,Role="old",At=place,Home=place,Old=idx});
  }
  // Новый герой приходит в Соль-Дол. Прежняя местность замирает вместе с оставшимся там героем.
  if(!Town)Enter(Regions.SolDol,Away[Regions.SolDol]);
  World.Retire(Heir,0);World.Hero.Begin(build);
  HP=10;Wanted=false;Facing=default;Chosen=null;
  Player=Enumerable.Range(0,W*H).Select(n=>new P(n%W,n/W)).Where(p=>Passable(p)&&At(p)==null).MinBy(p=>p.Dist(Spawn));
  Add("Жизнь "+(Id+1)+". "+World.Hero.Name+" прибывает в "+World.Here.Name+".");return true;
 }
}
