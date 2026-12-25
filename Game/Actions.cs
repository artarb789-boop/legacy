using Legacy;
partial class View {
 public P? Focus;
 int left,top,selected;
 const int BoxW=392,BoxH=178;
 public void OpenActions(P cell,int x,int y){
  Focus=cell;selected=0;
  left=x+BoxW+20<960?x+16:Math.Max(4,x-BoxW-16);
  top=Math.Clamp(y-32,68,700-BoxH);
 }
 public int ActionAt(int x,int y)=>x>=left+8&&x<left+BoxW-8&&y>=top+42&&y<top+114?(y-top-42)/36:-1;
 public void Point(int x,int y)=>selected=ActionAt(x,y);
 public void Cycle()=>selected=selected==0?1:0;
 static (string label,string reason) Option(Village v,P q){
  var h=v.World.Hero;
  string label=v.Verb(q),why="";
  if(q==v.Blade){
   if(v.Spot(q,Village.Table)&&!v.Legal&&v.Ore>0)label="Обменять 1 руду на меч";
  }else if(q==v.Relic){}
  else if(v.Spot(q,Village.Mine)){if(v.Ore>0)why="Сначала используй имеющуюся руду.";}
  else if(v.Spot(q,Village.Altar)){if(!v.Carry)label="";}
  else if(v.At(q) is Being a){
   if(a.Role=="smith"&&v.Ore>0&&v.Sword==Village.Table)label="Отдать 1 руду за меч";
   if(a.Role=="guard"&&v.Wanted&&v.Armed)label="Вернуть меч";
   if(a.Role=="old"&&v.TakenBy==a.Old)label="Поговорить и получить меч";
   if(a.Role=="sawyer"&&!v.Taught(a))label="Взять урок плотницкого дела";
  }else if(v.Graves.Contains(q))label="";
  else switch(v.TileAt(q)){
   case 'T': if(v.Rim(q))why="Деревья на границе рубить нельзя.";
    else if(!h.Axe)why="Нужен топор. Его куют у горна.";
    else if(v.Take==0)why="Для древесины нет места.";
    else label="Срубить   +"+v.Take+" древесины";break;
   case 'F':label="Сковать топор за 1 руду";if(h.Axe)why="У тебя уже есть топор.";else if(v.Ore<1)why="Нужна руда из западной жилы.";break;
   case '~':if(h.Wood<1)why="Нужна 1 древесина.";break;
   case 'G':case 'U':if(v.Wanted)why="Стража не выпустит. Верни меч.";break;
   case 'j':if(v.Read)label="";break;
   default:label="";break;
  }
  if(label!=""&&q.Dist(v.Player)>1)why="Встань рядом по прямой.";
  return (label,why);
 }
 public bool Choose(Village v){
  if(Focus is not P q||v.HP<=0)return false;
  if(selected==1){
   Focus=null;
   var detail=v.Describe(q);
   if(v.Spot(q,Village.Altar)&&!v.Carry)detail=v.Restored?"Колокол восстановлен.":"Колокол без сердца. Ищи его за рекой.";
   else if(v.At(q) is Being n)detail+=" · здоровье "+n.Hp;
   else if(v.Graves.Contains(q))detail="В камне вырезана метка прежнего героя.";
   if(q.Dist(v.Player)<=1&&v.At(q)==null&&v.Sight(q) is string sight)detail=sight;
   v.Add(detail);return false;
  }
  var (label,why)=Option(v,q);
  if(selected!=0||label==""||why!="")return false;
  Focus=null;return v.Use(q);
 }
 public void DrawActions(Village v){
  if(Focus is not P q)return;
  var (label,why)=Option(v,q);
  int x=left,y=top;
  Frame((q.X-X)*40,64+(q.Y-Y)*40,40,40,Gold);
  R(x+4,y+4,BoxW,BoxH,0x111519);R(x,y,BoxW,BoxH,Ink);Frame(x,y,BoxW,BoxH,Gold);
  string name=v.Describe(q).Split(" · ")[0];
  Text(x+16,y+10,name,18,Gold,360);
  void Row(int n,string title,string cost,bool enabled){
   int r=y+42+n*36;
   if(n==selected)R(x+8,r,BoxW-16,34,Edge);
   Text(x+16,r+6,title,16,enabled?Paper:Muted,290);
   Text(x+310,r+7,cost,14,enabled?Green:Muted,74);
  }
  Row(0,label==""?"Нет действия":label,label==""?"":"1 ход",label!=""&&why=="");
  Row(1,"Осмотреть","0 ходов",true);
  Text(x+16,y+119,why==""?"ПКМ или Esc   Закрыть":why,16,why==""?Muted:Red,365);
  Text(x+16,y+147,"Стрелки   Выбор       Enter   Выполнить",14,Muted,365);
 }
}
