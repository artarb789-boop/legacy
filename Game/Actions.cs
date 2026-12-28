using Legacy;
partial class View {
 public P? Focus;
 int left,top,selected,rows=2;
 const int BoxW=392;
 int BoxH=>106+rows*36;
 public void OpenActions(P cell,int x,int y,Village? v=null){
  Focus=cell;selected=0;rows=v==null?2:Menu(v,cell).Count;
  left=x+BoxW+20<960?x+16:Math.Max(4,x-BoxW-16);
  top=Math.Clamp(y-32,68,700-BoxH);
 }
 public int ActionAt(int x,int y)=>x>=left+8&&x<left+BoxW-8&&y>=top+42&&y<top+42+rows*36?(y-top-42)/36:-1;
 public void Point(int x,int y)=>selected=ActionAt(x,y);
 public void Cycle(int step=1)=>selected=(selected+step+rows)%rows;
 static (string label,string reason) Option(Village v,P q){
  var h=v.World.Hero;
  string label=v.Verb(q),why="";
  if(q==v.Blade){
   if(v.Spot(q,Village.Table)&&!v.Legal&&v.Fair>0)label="Обменять 1 руду на меч";
  }else if(q==v.Relic){}
  else if(v.Spot(q,Village.Mine)){if(v.World.Hero.Fits(Items.Ore)==0)why="Для руды нет места.";}
  else if(v.Spot(q,Village.Altar)){if(!v.Carry)label="";}
  else if(v.At(q) is Being a){
   if(a.Role=="smith"&&v.Unsold=="")label="Отдать 1 руду за меч";
   if(a.Role=="guard"&&v.Wanted&&v.Armed)label="Вернуть меч";
   if(a.Role=="old"&&v.TakenBy==a.Old)label="Поговорить и получить меч";
   if(a.Role=="sawyer"&&!v.Taught(a))label="Взять урок плотницкого дела";
   if(a.Role is "villager" or "guide"&&!v.Healthy)label="Перевязать раны";
   if(label=="Говорить")label="";
  }else if(v.Piles(q).Any()||v.Graves.Contains(q))label="";
  else switch(v.TileAt(q)){
   case 'T': if(v.Rim(q))why="Деревья на границе рубить нельзя.";
    else if(!h.Axe)why="Нужен топор. Его куют у горна.";
    else if(v.Take==0)why="Для древесины нет места.";
    else label="Срубить   +"+v.Take+" древесины";break;
   case 'F':label="Сковать топор за 1 руду";if(h.Axe)why="Топор уже есть. Ещё один — через «Изготовить».";else if(v.Ore<1)why="Нужна руда из западной жилы.";break;
   case '~':if(h.Wood+h.Count(Items.Board)<1)why="Нужна 1 доска или древесина.";break;
   case 'G':case 'U':if(v.Wanted)why="Стража не выпустит. Верни меч.";break;
   case 'j':if(v.Read)label="";break;
   default:label="";break;
  }
  if(label!=""&&q.Dist(v.Player)>1)why="Встань рядом по прямой.";
  return (label,why);
 }
 // Действие клетки, вещи на ней и осмотр. Осмотр всегда последний.
 List<Row> Menu(Village v,P q){
  var (label,why)=Option(v,q);var list=new List<Row>();
  var loot=v.Piles(q).Take(4).SelectMany(s=>Lift(v,s).Select(a=>a with{Title=a.Title+" · "+s.Title.ToLower()})).Take(6).ToList();
  char station=v.TileAt(q) is 'F' or 'W'&&v.At(q)==null?v.TileAt(q):'\0';
  var who=v.Partner(q);var box=v.BoxAt(q);
  bool own=v.BuiltAt(q)!=null,free=label==""&&q.Dist(v.Player)==1&&v.Passable(q)&&v.At(q)==null&&!v.Piles(q).Any();
  if(label!=""||loot.Count==0&&station=='\0'&&who==null&&box==null&&!own&&!free)list.Add(new(label==""?"Нет действия":label,label==""?"":"1 ход",why,label==""?null:x=>x.Use(q)));
  if(free)list.Add(new("Строить здесь","0 ходов","",x=>{OpenBuild(x,q);Request="build";return false;}));
  if(own&&v.BuiltAt(q) is Site old&&old.Holder!=v.Id&&v.Ownerless(old))list.Add(new("Унаследовать лагерь","1 ход",v.Unheired(q),x=>x.TakeOver(q)));
  if(own&&v.BuiltAt(q) is {Id:"bench"} work)list.Add(new("Изготовить","0 ходов",work.Holder!=v.Id?"Это верстак прежнего героя.":q.Dist(v.Player)>1?"Встань рядом по прямой.":"",x=>{OpenCraft(x,'V');Request="craft";return false;}));
  if(box?.Site!=null)list.Add(new("Открыть","0 ходов",v.Reach(box)?"":"Встань рядом по прямой.",x=>{OpenBox(x,box);Request="bag";return false;}));
  if(own&&v.BuiltAt(q) is Site mine&&mine.Holder==v.Id)list.Add(new("Метка: "+(mine.Mark??"нет")+" → "+(Village.NextMark(mine)??"нет"),"0 ходов",q.Dist(v.Player)>1?"Встань рядом по прямой.":"",x=>{bool named=x.Name(q);Focus=q;return named;}));
  if(own)list.Add(new("Разобрать","1 ход",v.Unrazable(q),x=>x.Raze(q)));
  if(box is {Site:null})list.Add(new("Открыть","0 ходов",v.Reach(box)?"":"Встань рядом по прямой.",x=>{OpenBox(x,box);Request="bag";return false;}));
  if(who!=null)list.Add(new("Говорить","0 ходов",v.Near(who)?"":"Встань рядом по прямой.",x=>{OpenTalk(x,who);Request="talk";return false;}));
  if(who?.Shop!=null)list.Add(new("Торговать","0 ходов",v.Closed(who),x=>{OpenTrade(who);Request="trade";return false;}));
  if(station!='\0')list.Add(new("Изготовить","0 ходов","",x=>{OpenCraft(x,station);Request="craft";return false;}));
  list.AddRange(loot);
  list.Add(new("Осмотреть","0 ходов","",x=>{Inspect(x,q);return false;}));return list;
 }
 static string Stock(Village v,Box b)=>"Внутри: "+(v.Inside(b).Any()?Village.Listed(v.Inside(b)):"пусто");
 static void Inspect(Village v,P q){
  var detail=v.Describe(q);if(v.BoxAt(q) is {Site:not null} box)detail+=". "+Stock(v,box)+".";
  if(v.BuiltAt(q) is Site camp&&v.History(camp) is {Count:>0} past)detail=detail.TrimEnd('.')+". "+past[^1];
  if(v.Spot(q,Village.Altar)&&!v.Carry)detail=v.Restored?"Колокол восстановлен.":"Колокол без сердца. Ищи его за рекой.";
  else if(v.At(q) is Being n)detail+=" · здоровье "+n.Hp;
  else if(v.Piles(q).Any())detail=(v.Graves.Contains(q)?"У могилы: ":"На земле: ")+string.Join(", ",v.Piles(q).Select(s=>s.Title.ToLower()+" ×"+s.Count))+".";
  else if(v.Graves.Contains(q))detail="В камне вырезана метка прежнего героя.";
  if(q.Dist(v.Player)<=1&&v.At(q)==null&&v.Sight(q) is string sight)detail=sight;
  v.Add(detail);
 }
 public bool Choose(Village v){
  if(Focus is not P q||v.HP<=0)return false;
  var list=Menu(v,q);rows=list.Count;
  if(selected<0||selected>=rows||!list[selected].Ready)return false;
  Focus=null;return list[selected].Run!(v);
 }
 public void DrawActions(Village v){
  if(Focus is not P q)return;
  var list=Menu(v,q);rows=list.Count;selected=Math.Min(selected,rows-1);
  int x=left,y=top,end=y+42+rows*36;
  Frame((q.X-X)*40,64+(q.Y-Y)*40,40,40,Gold);
  R(x+4,y+4,BoxW,BoxH,0x111519);R(x,y,BoxW,BoxH,Ink);Frame(x,y,BoxW,BoxH,Gold);
  Text(x+16,y+10,v.Describe(q).Split(" · ")[0],18,Gold,360);
  for(int i=0;i<rows;i++){
   int r=y+42+i*36;var a=list[i];
   if(i==selected)R(x+8,r,BoxW-16,34,Edge);
   Text(x+16,r+6,a.Title,16,a.Ready?Paper:Muted,290);
   Text(x+310,r+7,a.Cost,14,a.Ready?Green:Muted,74);
  }
  string why=selected>=0&&list[selected].Reason!=""?list[selected].Reason:list[0].Reason;
  // Содержимое своего склада видно сразу, полный список — в осмотре.
  if(why==""&&v.BoxAt(q) is {Site:not null} box)Text(x+16,end+5,Stock(v,box),16,Paper,365);
  else Text(x+16,end+5,why==""?"ПКМ или Esc   Закрыть":why,16,why==""?Muted:Red,365);
  Text(x+16,end+33,"Стрелки   Выбор       Enter   Выполнить",14,Muted,365);
 }
}
