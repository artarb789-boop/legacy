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
}
// Замеченная Браном кража. Life — индекс в World.Lives, он не меняется при смене героя.
public sealed class Theft {
 public int Life {get;set;}
 public int Turn {get;set;}
 public int Returned {get;set;}=-1;
 // Жизни, которым Бран уже напомнил об этой краже в её нынешнем состоянии.
 public List<int> Heard {get;set;}=[];
}
public sealed class Village {
 public const int W=51,H=35;
 public static readonly P Spawn=new(16,18),Table=new(15,13),Mine=new(6,21),Ruins=new(42,16),Altar=new(20,20);
 public static readonly P[] Dir=[new(0,-1),new(-1,0),new(1,0),new(0,1)];
 public static readonly string[] Names=["Ивар","Мира","Велес","Рада","Горан","Лада","Эрик","Злата"];
 public World World {get;set;}=World.New(1701,4,0);
 public P Player {get;set;}=Spawn;
 public P? Sword {get;set;}=Table;
 public P? Heart {get;set;}=Ruins;
 public List<Being> Folks {get;set;}=[];
 public List<string> Journal {get;set;}=[];
 public List<P> Graves {get;set;}=[];
 public int Turn {get;set;}
 public int HP {get;set;}=10;
 public int Ore {get;set;}
 public bool Legal {get;set;}
 public bool Wanted {get;set;}
 public bool Restored {get;set;}
 public bool Locked {get;set;}
 public int Thefts {get;set;}
 public int Kills {get;set;}
 public int Waits {get;set;}
 public string Origin {get;set;}="Кузнец Бран · Соль-Дол";
 public int TakenBy {get;set;}=-1;
 public List<Theft> SmithMemory {get;set;}=[];
 [JsonIgnore] public bool Armed=>Sword==null&&TakenBy<0;
 [JsonIgnore] public bool Carry=>Heart==null&&!Restored;
 [JsonIgnore] public int Id=>World.Lives.Count-1;
 [JsonIgnore] public string Goal=>HP<=0?"Enter — начать новую жизнь":Restored?"Колокол снова звучит. Попробуй сменить героя.":Carry?"Верни сердце к колоколу в деревне.":Armed?"За мостом на востоке найди сердце в руинах.":TakenBy>=0?"Прежний герой носит меч. Поговори с ним.":Sword!=Table?"Меч остался на земле. М — карта.":Ore>0?"Отдай руду кузнецу или обменяй у стола.":"Найди меч в кузнице к северу. Руда лежит на западе.";
 public static Village New(){
  var v=new Village();
  v.World.Key.Place=0;v.World.Key.History=["Сердце покоится за рекой."];
  void Add(string name,string role,int x,int y)=>v.Folks.Add(new(){Name=name,Role=role,At=new(x,y),Home=new(x,y)});
  Add("Бран","smith",13,13);Add("Лев","guard",21,17);Add("Яра","villager",12,20);
  Add("Серый волк","wolf",35,18);Add("Белый волк","wolf",42,17);Add("Лесной волк","wolf",37,9);
  v.Add("У колокола нет сердца. Его видели в руинах за рекой.");
  v.Add("Подойди к столу в кузнице. Нажми E рядом с мечом.");
  return v;
 }
 public void Add(string s){Journal.Add(s);if(Journal.Count>160)Journal.RemoveAt(0);}
 public static int Noise(int x,int y,int k=0){unchecked{uint h=(uint)(x*73471+y*719333+k*9127);h=(h^(h>>16))*2246822519u;return (int)((h^(h>>13))%1000);}}
 public static bool House(P p)=>p.X>=10&&p.X<=19&&p.Y>=9&&p.Y<=15;
 public static int River(int y)=>28+(int)Math.Round(1.65*Math.Sin(y*.27));
 public static char Tile(P p){
  var (x,y)=p;
  if(x<1||y<1||x>=W-1||y>=H-1)return 'T';
  if(House(p)){
   if(y==15&&x is 15 or 16)return '.';
   if(x==10||x==19||y==9||y==15)return '#';
   if(p==Table)return '=';
   if(y==10&&x==12)return 'F';
   if(x==18&&y is 10 or 11 or 12)return 'B';
   return '.';
  }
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
 public static bool Open(P p)=>" .+:,c".Contains(Tile(p));
 public Being? At(P p)=>Folks.FirstOrDefault(a=>a.At==p&&a.Hp>0);
 public string Describe(P p){
  if(p==Player)return World.Hero.Name+" · ты";
  if(At(p) is Being a)return a.Name+" · "+(a.Role switch{"guard"=>Wanted?"преследует тебя":"стражник","wolf"=>"хищник","smith"=>"кузнец","old"=>"прежний герой","guide"=>"травница",_=>"жительница"});
  if(p==Sword)return "Клинок «Заря» · урон 4";
  if(p==Heart)return "Сердце шагохода";
  if(Graves.Contains(p))return "Могила · след прежней жизни";
  return Tile(p) switch{'T'=>Noise(p.X,p.Y)%3==0?"Старый дуб":"Старая ель",'='=>"Верстак",'O'=>"Железная жила",'A'=>"Колокол",'F'=>"Горн",'B'=>"Бочка",'#'=>"Каменная стена",'~'=>"Быстрая река",'+'=>"Мост",'.'=>"Доски",','=>"Тракт",'c'=>"Грядки",':'=>"Камни руин",'o'=>"Валун",'f'=>"Ограда",_=>"Трава"};
 }
 public P? Nearby(){
  P[] spots=[Player,..Dir.Select(d=>Player+d)];
  foreach(var p in spots)if(p==Sword||p==Heart||p==Altar||p==Mine)return p;
  foreach(var p in spots)if(At(p)!=null||Graves.Contains(p))return p;
  return null;
 }
 public string Verb(P p)=>p==Sword?(p==Table&&!Legal?(Ore>0?"Обменять руду на меч":"Украсть меч"):"Взять меч"):p==Heart?"Забрать сердце":p==Mine?"Добыть руду":p==Altar?(Carry?"Установить сердце":"Осмотреть колокол"):At(p)?.Role=="wolf"?"Ударить":At(p)!=null?"Говорить":"Осмотреть";
 public bool Step(P d){
  if(HP<=0||!Dir.Contains(d))return false;
  var next=Player+d;
  if(At(next) is Being a){
   if(a.Role=="wolf")return Use(next);
   Add(a.Name+" рядом. Нажми E или щёлкни по персонажу.");return false;
  }
  if(!Open(next))return false;
  Player=next;Advance();return true;
 }
 public bool Use(P p){
  if(p.Dist(Player)>1||HP<=0)return false;
  if(p==Sword){
   if(p==Table&&!Legal&&Ore>0){Ore--;Legal=true;World.Hero.Habits[3]++;Add("Бран принял руду. Меч теперь твой.");}
   if(p==Table&&!Legal){
    var smith=Folks.First(a=>a.Role=="smith");
    Wanted=House(smith.At)&&smith.At.Dist(Table)<=5;
    World.Hero.Habits[1]++;
    if(Wanted){SmithMemory.Add(new(){Life=Id,Turn=Turn});Thefts++;World.Here.Trust--;if(Thefts==2)Add("После второй кражи стража охраняет вход в кузницу.");Add("Бран заметил кражу и позвал стражника!");}
    else Add("Меч исчез со стола. Кузнец ничего не видел.");
   }else Add("В руках клинок «Заря». Урон 4.");
   Origin=World.Hero.Name+" · ход "+Turn;Sword=null;
  }else if(p==Mine){
   if(Ore>0){Add("У тебя уже есть руда для обмена.");return false;}
   Ore=1;Add("Ты добыл руду. Отнеси её на верстак кузнеца.");
  }else if(p==Heart){
   Heart=null;World.Key.Owner=Id;World.Key.History.Add(World.Hero.Name+" забирает сердце.");
   Add("В груди машины ещё есть тепло. Возвращайся к колоколу.");
  }else if(p==Altar){
   if(Carry){Restored=true;World.Key.Owner=-1;World.Key.History.Add("Колокол восстановлен. "+World.Hero.Name);
    World.Here.Trust+=3;Wanted=false;Add("Колокол ожил. Стража простила тебя. Деревня запомнит это.");}
   else{Add(Restored?"На бронзе высечено имя спасителя.":"Гнездо пусто. Следы волокуши ведут на восток.");return false;}
  }else if(At(p) is Being a){
   switch(a.Role){
    case "wolf":
     a.Hp-=Armed?4:1;Add("Удар · "+a.Name+" · осталось сил: "+Math.Max(0,a.Hp));
     if(a.Hp<=0){Kills++;World.Hero.Habits[0]++;Add("Зверь повержен.");}break;
    case "guard":
     if(Wanted&&Armed){
      if(SmithMemory.LastOrDefault(t=>t.Life==Id) is Theft theft){theft.Returned=Turn;theft.Heard.Clear();}
      Sword=Table;Wanted=false;Add("Ты вернул меч. Стражник отступил.");}
     else Add("Лев: «Есть руда — бери клинок. Без неё я тебя задержу».");break;
    case "smith":
     if(Ore>0&&Sword==Table){Legal=true;Ore--;Add("Бран: «Забирай клинок со стола. Мы в расчёте».");}
     else Add("Бран: «Принеси руду с запада. Иногда я ухожу к реке».");
     if(!Wanted&&Recall() is string memory)Add(memory);break;
    case "old":
     Add(a.Name+" вспоминает прежнюю жизнь. "+(TakenBy==a.Old?"Дарит тебе «Зарю».":"Указывает путь к старой кузнице."));
     if(TakenBy==a.Old){TakenBy=-1;Sword=null;Legal=true;Origin=a.Name+" → "+World.Hero.Name;}break;
    default: HP=Math.Min(10,HP+4);Add("Яра перевязала раны. За переправой водятся волки.");break;
   }
  }else if(Graves.Contains(p)){Add("В камне вырезана метка прежнего героя.");return false;}
  else return false;
  Advance();return true;
 }
 // Своя кража важнее чужой. Каждая жизнь слышит о последнем событии один раз, к старым записям Бран не возвращается.
 string? Recall(){
  var t=SmithMemory.LastOrDefault(x=>x.Life==Id)??SmithMemory.LastOrDefault();
  if(t==null||t.Heard.Contains(Id))return null;
  t.Heard.Add(Id);
  string again=SmithMemory.First(x=>x.Life==t.Life)!=t?"снова ":"";
  if(t.Life==Id)
   return $"Бран: «Помню ход {t.Turn}: кража меча — {again}твоих рук дело. "+(t.Returned>=0?$"Но на ходу {t.Returned} ты возвращаешь клинок».":"Клинок ко мне не вернулся».");
  return $"Бран: «Ход {t.Turn}, {again}кража меча. Вор — {World.Lives[t.Life].Name}, не ты. "+(t.Returned>=0?"Клинок мне вернули».":"Клинок ко мне не вернулся».");
 }
 public void Wait(){if(HP>0){Waits++;Advance();}}
 public void Drop(){
  if(HP<=0||!Armed||TakenBy>=0||Player==Heart)return;
  Sword=Player;Add("Заря осталась на земле.");Advance();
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
    if(!Open(q)||prev.ContainsKey(q)||q!=target&&(q==Player||At(q)!=null||q==Heart||q==Sword))continue;
    prev[q]=p;todo.Enqueue(q);
   }
  }
 }
 void Advance(){
  Turn++;
  if(Turn%60==0)World.Tick();
  foreach(var a in Folks.Where(x=>x.Hp>0)){
   int dist=a.At.Dist(Player);
   if(a.Role=="old"&&World.Lives[a.Old].Died>=0){
    if(TakenBy==a.Old){TakenBy=-1;Sword=a.At;}a.Hp=0;Graves.Add(a.At);continue;
   }
   if(a.Role=="guard"&&Wanted||a.Role=="wolf"&&dist<7){
    if(dist==1){
     int hit=a.Role=="guard"?2:1;HP=Math.Max(0,HP-hit);Add(a.Name+" наносит удар. -"+hit+" здоровья.");
     if(HP==0){Die();break;}
    }else if(Turn%3!=0||a.Role=="guard"&&Thefts>=2)Walk(a,Player);
    continue;
   }
   if(Turn%2!=0)continue;
   P target=a.Role switch{
    "smith"=>Turn%64<32?new(13,12):new(22,18),
    "guard"=>Thefts>=2?new(16,14):Turn%40<20?new(21,17):new(12,17),
    "villager"=>Turn%32<16?new(11,22):new(18,19),
    "old"=>World.Lives[a.Old].Peaceful?new(14,12):Turn%48<24?new(23,19):new(18,16),
    _=>a.Home};
   Walk(a,target);
  }
 }
 void Die(){
  if(Armed&&TakenBy<0)Sword=Player;
  if(Carry){Heart=Player;World.Key.Owner=-1;World.Key.History.Add("Сердце потеряно при гибели "+World.Hero.Name);}
  Graves.Add(Player);World.Hero.Died=World.Month;
  Add(World.Hero.Name+" погиб. Вещи остались там, где он пал.");
 }
 public void Next(){
  var old=World.Hero;
  if(HP>0){
   int idx=Id;
   if(Armed)TakenBy=idx;
   if(Carry){Heart=Player;World.Key.Owner=-1;}
   Folks.Add(new Being{Name=old.Name,Role="old",At=Player,Home=Player,Old=idx});
  }
  int i=Id+1;World.Retire(Names[i%Names.Length]+(i>=8?" "+(i/8+1):""),0);
  HP=10;Ore=0;Wanted=false;
  Player=Enumerable.Range(0,W*H).Select(n=>new P(n%W,n/W)).Where(p=>Open(p)&&At(p)==null).MinBy(p=>p.Dist(Spawn));
  Add("Жизнь "+(Id+1)+". "+World.Hero.Name+" прибывает в "+World.Here.Name+".");
 }
}
