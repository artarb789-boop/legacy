using Legacy;
using System.Reflection;
partial class View {
 public const int W=1280,H=800;
 public int[] Pixels=new int[W*H];
 const int Paper=0xede6cc,Muted=0x9baead,Gold=0xe9b661,Green=0x90d4b3,Red=0xf28b67,Ink=0x111b21,Edge=0x334549;
 readonly Dictionary<(int,char),(int,byte[])> letters=new();
 public View(){
  var asm=Assembly.GetExecutingAssembly();
  using var r=new BinaryReader(asm.GetManifestResourceStream(asm.GetManifestResourceNames().Single(x=>x.EndsWith("fonts.bin")))!);
  while(r.BaseStream.Position<r.BaseStream.Length){int s=r.ReadUInt16();char c=(char)r.ReadUInt16();letters[(s,c)]=(r.ReadByte(),r.ReadBytes(1296));}
 }
 static int Mix(int a,int b,int v)=>((((a&0xff00ff)*(256-v)+(b&0xff00ff)*v)>>8)&0xff00ff)|((((a&65280)*(256-v)+(b&65280)*v)>>8)&65280);
 void R(int x,int y,int w,int h,int c){
  int l=Math.Max(0,x),n=Math.Min(W,x+w)-l;if(n<=0)return;
  for(int j=Math.Max(0,y);j<Math.Min(H,y+h);j++)Array.Fill(Pixels,c,j*W+l,n);
 }
 void Frame(int x,int y,int w,int h,int c){R(x,y,w,2,c);R(x,y+h-2,w,2,c);R(x,y,2,h,c);R(x+w-2,y,2,h,c);}
 int Text(int x,int y,string str,int sz=16,int c=Paper,int width=1300,bool draw=true){
  int a=x;
  foreach(char ch in str){
   if(!letters.TryGetValue((sz,ch),out var f))continue;
   if(x+f.Item1>a+width)break;
   if(draw&&x>=0&&x+35<W&&y>=0&&y+35<H){
    for(int j=0;j<sz+8;j++)for(int i=0;i<f.Item1+1;i++){
     int t=f.Item2[36*j+i]; if(t==0)continue;int k=(y+j)*W+x+i;Pixels[k]=Mix(Pixels[k],c,t);
    }
   }
   x+=f.Item1;
  }
  return x-a;
 }
 int Wrap(int x,int y,string s,int width,int sz,int c){
  string line="";
  foreach(string word in s.Split(' ')){
   string next=line.Length==0?word:line+" "+word;
   if(Text(0,0,next,sz,draw:false)>width){Text(x,y,line,sz,c);y+=sz+5;line=word;}else line=next;
  }
  Text(x,y,line,sz,c);return y+sz+5;
 }
 int X,Y;
 // Оружие в руке с остатком прочности.
 static string Grip(Village v)=>v.World.Hero.Hand is string id&&v.World.Hero.Working(id) is {Wear:>0} s?$"{v.Weapon} {Items.Share(id,s.Quality,s.Wear)}%":v.Weapon;
 string shown="";
 public P? Pick(int x,int y)=>x>=0&&x<960&&y>=64&&y<704?new(X+x/40,Y+(y-64)/40):null;
 void Tag(int x,int y,string s,int color){
  int w=Text(0,0,s,14,draw:false);
  if(x-w/2<=5||x+w/2>950||y<64||y>675)return;
  R(x-w/2-6,y,w+12,21,Ink);Text(x-w/2,y+1,s,14,color);
 }
 public void Draw(Village v,int tick,P? hover,string popup){
  map=v;
  // Одинаковые координаты разных местностей рисуются независимо.
  if(shown!=v.Map){ground.Clear();shown=v.Map;}
  // Клетка воды, на которую E положит настил.
  P? target=v.Nearby() is P near&&v.TileAt(near)=='~'?near:null;
  var p=v.Player;X=Math.Clamp(p.X-11,0,v.Land.W-24);Y=Math.Clamp(p.Y-8,0,v.Land.H-16);
  int SX(P q)=>(q.X-X)*40;int SY(P q)=>(q.Y-Y)*40+64;
  Array.Fill(Pixels,Ink);
  for(int j=0;j<16;j++)for(int i=0;i<24;i++){
   P q=new(i+X,j+Y);int x=i*40,y=64+j*40;
   Tile(x,y,q,tick);
  }
  for(int j=0;j<16;j++)for(int i=0;i<24;i++){
   P q=new(i+X,j+Y);int x=i*40,y=64+j*40;Props(q,x,y);
   if(v.Graves.Contains(q))Stamp(x,y,15);
   if(v.Ground.Count>0)Pile(x,y,v.Piles(q));
   if(q==v.Blade){
    for(int k=0;k<19;k++){R(x+9+k,y+26-k,6,6,0x142025);R(x+10+k,y+27-k,4,4,k<5?Gold:0xe6f8f3);}
    for(int k=0;k<12;k++)R(x+8+k,y+18+k,3,3,Gold);
   }
   if(q==v.Relic||v.Spot(q,Village.Altar)&&v.Restored){R(x+14,y+8,12,22,0x58dbc5);R(x+10,y+13,20,12,Green);R(x+17,y+11,5,14,Paper);}
   if(q==hover)Frame(x,y,40,40,q.Dist(p)<=1?Gold:Muted);
   else if(hover==null&&q==target)Frame(x,y,40,40,Gold);
  }
  foreach(var n in v.Folks.Where(n=>n.Hp>0))Sprite(SX(n.At),SY(n.At),n.Role,tick);
  if(v.HP>0)Sprite(SX(p),SY(p),"me",tick);
  for(int j=0;j<16;j++)for(int i=0;i<24;i++){
   P q=new(i+X,j+Y);
   int a=Math.Clamp((q.Dist(p)-6)*11,0,140);
   if(a>0)for(int y=SY(q);y<SY(q)+40;y++)for(int x=SX(q);x<SX(q)+40;x++)Pixels[y*W+x]=Mix(Pixels[y*W+x],Ink,a);
  }
  void Mark(P q,string s,int col=Gold){if(q!=p)Tag(SX(q)+20,SY(q)-35,s,col);}
  if(v.Blade is P sw)Mark(sw,"Заря");
  if(v.Relic is P he)Mark(he,"Сердце",Green);
  if(v.Town){
  if(v.Marked)Mark(Village.Cache,"Тайник");
  Mark(Village.Mine,"Руда");Mark(Village.Altar,"Колокол",Green);
  Mark(Village.Saw,"Лесопилка");Mark(Village.Sign,"Указатель");Mark(Village.Gate,"Южные ворота");
  }else{
   Mark(Regions.PassSign,"В Соль-Дол",Green);Mark(Regions.Fork,"Развилка");Mark(Regions.AditSign,"Штольня");Mark(Regions.Journal,"Журнал");
  }
  foreach(var (land,camp) in v.Camps)if(land==v.Map)Mark(camp.At,camp.Mark!);
  foreach(var (land,camp) in v.Traces)if(land==v.Map)Mark(camp.At,camp.Mark!,Muted);
  foreach(var n in v.Folks.Where(n=>n.Hp>0&&n.Role!="wolf"&&n.At.Y!=p.Y+1))Mark(n.At,n.Name,n.Role=="guard"&&v.Wanted?Red:Paper);
  // Замеченная угроза: рамка на клетке и строка над картой.
  foreach(var n in v.Threats)Frame(SX(n.At),SY(n.At),40,40,Red);
  if(v.Warning is var alarm&&alarm!=""){int w=Text(0,0,alarm,16,draw:false);R(480-w/2-10,668,w+20,28,Ink);Frame(480-w/2-10,668,w+20,28,Red);Text(480-w/2,672,alarm,16,Red);}
  R(0,0,W,64,Ink);R(960,0,320,H,Ink);R(0,704,960,96,Ink);
  R(0,62,W,2,Edge);R(960,64,2,736,Edge);
  Text(24,13,"Н А С Л Е Д И Е",26,Gold);Text(315,21,v.Town?"СОЛЬ-ДОЛ    /    ЖЕЛЕЗНЫЙ ТРАКТ":"ЖЕЛЕЗНЫЙ ПЕРЕВАЛ",16,Muted);
  Text(753,20,$"Ход {v.Turn}   ·   Жизнь {v.Id+1}",16);
  Text(984,20,"M   Карта       F1   Помощь",16,Green);
  Text(984,82,v.World.Hero.Name,26);Text(1150,90,$"{v.HP} / 10",18,Red);
  for(int i=0;i<10;i++)R(985+i*26,126,23,10,i<v.HP?0xe57c58:Edge);
  Text(984,154,v.Wanted?"РОЗЫСК":v.Restored?"ХРАНИТЕЛЬ":v.World.Hero.Job.ToUpper(),14,v.Wanted?Red:Green);
  if(v.World.Hero.Wound){Text(1170,154,"РАНА",14,Red);}
  Text(984,191,"ПРИ СЕБЕ",14,Gold);
  if(v.World.Hero.Armor>0)Text(984,219,$"{Grip(v)} · урон {v.Damage} · защита {v.World.Hero.Armor}",16);
  else Text(984,218,Grip(v)+"     ·     урон "+v.Damage,18);
  // Надетое видно в окне вещей и здесь не повторяется. Верхняя строка — что несёт герой, нижняя — сколько места занято.
  var held=v.World.Hero.Items.Where(s=>s.Count>1||s.Info.Slot is "" or Items.InHand||v.World.Hero.Slot(s.Info.Slot)!=s.Id).GroupBy(s=>s.Id).OrderBy(g=>Items.Order(g.Key)).Select(g=>g.Key==Items.Axe&&g.Sum(s=>s.Count)==1?"топор"+(g.First().Wear>0?$" {Items.Share(g.Key,g.First().Quality,g.First().Wear)}%":""):g.First().Info.Name.Split(' ')[^1].ToLower()+" "+g.Sum(s=>s.Count)).ToList();
  if(v.Carry)held.Insert(0,"сердце");
  if(held.Count==0)Text(984,245,"Сумка пуста",16,Muted);
  else{string line=string.Join(" · ",held);Text(984,239,char.ToUpper(line[0])+line[1..],16,Muted,268);Text(984,259,$"Груз {Items.Places(v.World.Hero.Used)} / {v.Room}",16,Muted);}
  R(984,282,266,1,Edge);Text(984,300,"ЦЕЛЬ",14,Gold);Text(1150,299,"J  Журнал",16,Green);Wrap(984,327,v.Goal,258,18,Paper);
  R(984,418,266,1,Edge);Text(984,434,"СОБЫТИЯ",14,Gold);
  int ylog=464;
  foreach(string msg in v.Journal.AsEnumerable().Reverse().Take(4)){
   if(ylog>672)break;
   ylog=Wrap(984,ylog,msg,260,16,ylog==464?Paper:Muted)+9;
  }
  R(980,730,290,62,Ink);Text(984,736,"I  Вещи",16,Gold);Text(1110,736,"C  Ремесло",16,Gold);Text(984,761,"K  Навыки",16,Gold);Text(1110,761,"L  Смена",16,Gold);
  var sel=hover??v.Nearby();
  string hint=sel is P h?v.Describe(h)+(h.Dist(p)<=1&&(v.Nearby()==h||v.At(h)!=null||v.Workable(h))?"   ·   "+v.Verb(h):""):"ПКМ — меню действий. Подойди к предмету вплотную.";
  Text(23,717,hint,18,Paper,918);
  Text(23,757,"WASD   Идти      E   "+(v.Nearby() is P q2?v.Verb(q2):"Действие")+"      Пробел   Ждать      G   Бросить меч      Esc   Меню",16,Green,920);
  if(popup=="build"&&v.HP>0)DrawBuild(v);
  else if(popup!=""||v.HP==0)Overlay(v,popup=="create"?popup:v.HP==0?"dead":popup);
 }
 static string[] Bag(Village v){
  var hero=v.World.Hero;
  return [$"{hero.Name}: {hero.Job.ToLower()}. {Origins.Backgrounds.First(b=>b.Id==hero.Background).Name}. {Traits([..hero.Traits])}.",
   (v.SwordAt is string at&&at!=v.Map?"Меч "+Regions.Get(at).Where:v.TakenBy>=0?"Меч у "+v.World.Lives[v.TakenBy].Name:v.Armed?"Меч у тебя":"Меч отмечен на карте")+". Последний владелец: "+v.Origin,
   $"Волков убито: {v.Kills}     Замечено краж: {v.Thefts}     Доверие деревни: {v.World.Here.Trust}",..v.World.Key.History.TakeLast(3)];
 }
 // Характеристики и только те навыки, которых герой уже коснулся.
 void Growth(Life hero){
  var s=hero.Stats;
  var facts=new[]{("Сила "+s.Strength,"мест в сумке "+hero.Load),("Ловкость "+s.Dexterity,"уклонение "+hero.Evasion+"%"),("Интеллект "+s.Intelligence,"теория: опыт +"+hero.Boost+"%"),("Восприятие "+s.Perception,"замечает за "+hero.Sense)};
  for(int i=0;i<4;i++){Text(284+i*180,164,facts[i].Item1,18);Text(284+i*180,190,facts[i].Item2,16,Muted,176);}
  int y=226;
  foreach(var info in Skills.All){
   if(!hero.Skills.TryGetValue(info.Id,out var p))continue;
   string perk=info.Perks.LastOrDefault(x=>x.Level<=p.Practice).Text??"",next=info.Perks.FirstOrDefault(x=>x.Level==p.Practice+1).Text??"пока без бонуса";
   bool done=p.Practice>=info.Cap;int need=Progress.Need(p.Practice);
   Text(284,y,info.Name,16,Gold);Text(470,y,$"практика {p.Practice}   ·   теория {p.Theory}",16);Text(700,y,perk,16,Green,296);
   R(284,y+21,704,4,Edge);R(284,y+21,done?704:704*p.Exp/need,4,done?Green:Gold);
   Text(284,y+26,done?"Знакомое дело больше не учит. Нужна работа сложнее.":$"Опыт {p.Exp} / {need}: {info.Deed} +{info.Exp}{(p.Theory>p.Practice?" и теория":"")}   ·   Уровень {p.Practice+1}: {next}",14,Muted,720);
   y+=47;
  }
  if(y==226)Wrap(284,y,"Навыки растут от дела. Добудь руду, скуй топор, сруби дерево или положи настил.",705,18,Paper);
 }
 void Overlay(Village v,string kind){
  for(int i=0;i<Pixels.Length;i++)Pixels[i]=Mix(Pixels[i],0x090f13,155);
  R(244,93,792,610,Ink);Frame(244,93,792,610,Gold);
  string title=kind switch{"dead"=>"Герой погиб","journal"=>"Журнал   ·   "+v.World.Hero.Name,"map"=>v.Town?"Соль-Дол и окрестности":v.Land.Name,"life"=>"Оставить героя в деревне?","bag"=>bagLore?"Память мира":chest!=null?chest.Name:"Инвентарь   ·   "+v.World.Hero.Name,"skills"=>"Развитие героя","talk"=>partner!.Name,"trade"=>"Торговля   ·   "+partner!.Name,"craft"=>"Ремесло   ·   "+v.World.Hero.Name,"create"=>"Новая жизнь   ·   "+Creation.Name,"reset"=>"Начать заново?","menu"=>"Пауза",_=>"Как играть"};
  Text(283,119,title,26,Gold);
  if(kind=="map"){
   for(int y=0;y<v.Land.H;y++)for(int x=0;x<v.Land.W;x++){
    var q=new P(x,y);
    int c=v.TileAt(q) switch{'T'=>0x203f33,'~'=>0x33728a,'#'=>0xab9676,',' or '+'=>0xb19262,'n'=>0x7a4024,'f' or 'L'=>0x8c7048,'C' or 'K' or 'V'=>0xf0c98a,'r'=>0x2f3536,'d'=>0xb19262,'z'=>0x918b7a,'m' or 'e' or 'v'=>0x5d4c3e,_=>0x506349};
    if(v.Marked&&q==Village.Cache||q==v.Blade||v.Spot(q,Village.Mine)||v.TileAt(q)=='j')c=Gold;
    if(v.Spot(q,Village.Altar)||q==v.Relic)c=0x45ffee;
    if(v.TileAt(q) is 'W' or 'G' or 'U'||!v.Town&&v.TileAt(q)=='S')c=Green;
    if(v.At(q)?.Role=="old")c=0xff81fc;
    if(v.At(q) is Being foe&&v.Threats.Contains(foe))c=Red;
    R(284+x*9,166+y*9,9,9,c);
   }
   // Свои лагеря: подпись на этой карте, строка под картой — о другой.
   bool told=false;
   foreach(var (land,camp) in v.Camps.Concat(v.Traces)){
    int tint=camp.Holder==v.Id?Gold:Muted;
    if(land!=v.Map){if(!told)Text(284,630,$"{(camp.Holder==v.Id?"Метка":"Лагерь без хозяина")} «{camp.Mark}» {Regions.Get(land).Where}.",16,tint,460);told=true;continue;}
    int mx=284+camp.At.X*9,my=166+camp.At.Y*9,wide=Text(0,0,camp.Mark!,14,draw:false);R(mx,my,9,9,tint);
    int tx=mx+14+wide>740?mx-wide-6:mx+14;R(tx-3,my-6,wide+6,21,Ink);Text(tx,my-5,camp.Mark!,14,tint);
   }
   Frame(280+v.Player.X*9,162+v.Player.Y*9,17,17,0xffffff);
   int ym=166;
   void Note(string head,string text,int color){Text(766,ym,head,16,color);ym=Wrap(766,ym+21,text,250,16,Muted)+8;}
   Note("Белая рамка",v.Town||v.Built==null?"ты":"ты, светлые клетки — постройки",Paper);
   if(v.Town){
   Note("Золото",v.Marked?"руда, меч и тайник у тракта":"руда и меч",Gold);Note("Бирюза","сердце и колокол",0x45ffee);
   Note("Зелёный","лесопилка и южные ворота",Green);Note("Светлый",v.Built==null?"сундуки и общий ящик":"сундуки и постройки",0xf0c98a);Note("Розовый","прежний герой",0xff81fc);
   Note("Север","кузница",Paper);Note("Восток","руины за рекой",Paper);Note("Юг","слобода, жилой ряд и ворота на Железный перевал",Paper);
   }else{
    Note("Зелёный","указатели, северный ведёт в Соль-Дол",Green);Note("Золото","журнал в штольне",Gold);
    Note("Запад","долгая сухая тропа, волк",Paper);Note("Восток","короткий путь через ручей",Paper);Note("Розовый","прежний герой",0xff81fc);
   }
   if(v.Threats.Count>0)Note("Красный","замеченный хищник",Red);
   // Подсказка о вещах, оставленных в другой местности.
   string way=v.Town?"через южные ворота":"по указателю на севере";
   if(v.SwordAt is string sa&&sa!=v.Map)Note("Меч",Regions.Get(sa).Where+", "+way,Gold);
   if(v.HeartAt is string ha&&ha!=v.Map)Note("Сердце",Regions.Get(ha).Where+", "+way,0x45ffee);
  }else if(kind=="skills")Growth(v.World.Hero);
  else if(kind=="create"){Create();return;}
  else if(kind=="bag"){DrawBag(v);return;}
  else if(kind=="journal"){DrawJournal(v);return;}
  else if(kind=="craft"){DrawCraft(v);return;}
  else if(kind=="talk"){DrawTalk(v);return;}
  else if(kind=="trade"){DrawTrade(v);return;}
  else{
   string[] lines=kind switch{
    "dead"=>["Мир сохранит следы твоей жизни.","Вещи остались на земле. Могила отмечена крестом.","Enter   Начать следующую жизнь     Esc   Выйти"],
    "reset"=>["Мир будет сохранён в резервной копии.","Enter   Выбрать героя для новой деревни"],
    "menu"=>["Enter   Сохранить и выйти","F2   Начать заново","Esc   Продолжить","F1   Управление"],
    "life"=>["Прежний герой останется здесь со своим клинком.","Ты сможешь встретить его и попросить меч и право на лагерь.","Деревня сохранит изменения. Назад переключиться нельзя.","Enter   Выбрать нового героя"],
    _=>["Цель выбираешь ты: J — журнал с заказами, метками и вещами.","WASD — шаг. E или щелчок — действие рядом. ПКМ — меню и осмотр.","Чужое берут нарочно: сундук или ПКМ. Заказы — в разговоре.","Бран берёт руду за клинок или монеты. У Ждана доски и мешок.","Руда у горна — топор. C — рецепты. Износ чинят в окне I.","Дерево рубят топором. Доска или древесина — настил через воду.","Если стражник настиг тебя, верни меч: E рядом с ним или с Браном.","Яра лечит и продаёт перевязи. Пробел — ждать. M — карта. K — навыки. I — вещи: их можно оставить наследнику.","C, затем B — постройки. Лагерь можно передать наследнику.","L — оставить героя. Надписи справа нажимаются мышью."]};
   int y=185;foreach(var l in lines){
    if(y>625)break;
    y=Wrap(284,y,l,705,18,Paper)+19;
   }
  }
  if(kind!="dead")Text(284,656,"Esc   Назад",16,Green);
 }
}
