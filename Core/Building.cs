using System.Text.Json.Serialization;
namespace Legacy;
// Чертёж. Tile — знак постройки на карте, Boards — цена в досках.
public sealed record Plan(string Id,string Name,char Tile,int Boards,string Text){
 // Разборка возвращает половину, округление вниз.
 public int Back=>Boards/2;
}
public static class Plans {
 // ID попадают в сохранения. Цены — баланс для плейтеста.
 public static readonly Plan[] All=[
  new("crate","Ящик",'K',2,"Хранит вещи лагеря. Открыть его можно, только стоя рядом."),
  new("bench","Походный верстак",'V',4,"Дубинка без топора и починка дерева. Материал можно брать из ящика рядом.")];
 public static Plan Get(string id)=>All.First(p=>p.Id==id);
}
// Постройка героя. Life — номер жизни строителя. Покрытие под ней хранится отдельно и не меняется.
public sealed class Site {
 public P At {get;set;}
 public string Id {get;set;}="";
 public int Life {get;set;}
 // Содержимое ящика. null — пусто.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Stack>? Items {get;set;}
 // Название лагеря на карте. null — метки нет.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Mark {get;set;}
 // Кому и когда переходило право на постройку. null — ею владеет строитель.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Event>? Past {get;set;}
 [JsonIgnore] public int Holder=>Past?.LastOrDefault()?.Life??Life;
 [JsonIgnore] public Plan Plan=>Plans.Get(Id);
}
public sealed partial class Village {
 // Постройки этой местности, остальные лежат в Away. null — ещё ничего не построено.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Site>? Built {get;set;}
 // Постройки всех местностей.
 IEnumerable<Site> Sites=>(Built??[]).Concat(Away.Values.SelectMany(a=>a.Built??[]));
 public Site? BuiltAt(P p)=>Built?.FirstOrDefault(s=>s.At==p);
 // Где жители останавливаются по распорядку из Advance. Их места, вход и появление героя не застраивают.
 public static readonly P[] Stands=[Spawn,new(13,12),new(22,18),new(16,14),new(21,17),new(12,17),new(11,22),new(18,19),new(8,42),new(14,12),new(23,19),new(18,16),..Trades.All.Select(t=>t.Place)];
 HashSet<P> Busy()=>[..Town?Stands:[],..Folks.Where(a=>a.Hp>0).Select(a=>a.Home),Entry(Map)];
 // Куда можно дойти от героя. open — проходимость местности, shut — клетки, занятые дополнительно.
 (bool[] seen,int count) Flood(bool[] open,HashSet<P> shut){
  int w=Land.W,h=Land.H,count=1;var seen=new bool[w*h];seen[Player.Y*w+Player.X]=true;var todo=new Queue<P>([Player]);
  while(todo.TryDequeue(out var p))foreach(var d in Dir){
   var q=p+d;int i=q.Y*w+q.X;
   if(q.X<0||q.Y<0||q.X>=w||q.Y>=h||seen[i]||!open[i]||shut.Contains(q))continue;
   seen[i]=true;count++;todo.Enqueue(q);
  }
  return (seen,count);
 }
 // К чему должен остаться подход: выходы, журнал, рабочие места, сундуки, постройки.
 static string Way(char t)=>t switch{'G' or 'U'=>"к выходу",'j'=>"к журналу",'F' or 'W' or '=' or 'O'=>"к рабочему месту",'A'=>"к колоколу",'C'=>"к сундуку",'S'=>"к указателю",'K' or 'V'=>"к другой постройке",_=>""};
 // Что испортит постройка на клетке p. Пустая строка — ничего.
 string Harm(P p){
  // Прежний герой за городом стоит на месте, а горожане могут стоять на любом из своих мест.
  HashSet<P> still=[..Folks.Where(a=>a.Role=="old"&&a.Hp>0).Select(a=>a.At)];
  int w=Land.W;var open=Enumerable.Range(0,w*Land.H).Select(i=>GroundAt(new(i%w,i/w)) is var t&&(t is 's' or 'n'||Walkable(t))).ToArray();
  foreach(var s in Built??[])open[s.At.Y*w+s.At.X]=false;
  foreach(var shut in Town?new[]{new HashSet<P>(),Busy()}:[still]){
   var before=Flood(open,shut);var after=Flood(open,[..shut,p]);
   if(after.count<before.count-1)return "Так перекроется проход.";
   bool Near(bool[] seen,P q)=>Dir.Select(d=>q+d).Any(c=>c.X>=0&&c.Y>=0&&c.X<w&&c.Y<Land.H&&seen[c.Y*w+c.X]);
   bool Lost(P q)=>Near(before.seen,q)&&!Near(after.seen,q);
   foreach(var near in Dir.Select(d=>p+d)){
    if(Way(TileAt(near)) is var to&&to!=""&&Lost(near))return $"Так не останется подхода {to}.";
    if(!Town&&still.Contains(near)&&Lost(near))return "Так не останется подхода к прежнему герою.";
   }
  }
  return "";
 }
 public static string Label(Site s)=>s.Plan.Name+(s.Mark==null?"":$" «{s.Mark}»");
 // Свой верстак рядом: заменяет топор в работе с деревом.
 [JsonIgnore] public bool Bench=>Dir.Any(d=>BuiltAt(Player+d) is {Id:"bench"} s&&s.Holder==Id);
 // Метка лагеря: одна на карту за жизнь. Повторный выбор меняет название, после последнего метка снимается. Хода не стоит.
 public static readonly string[] Marks=["Лагерь","Привал","Мастерская","Склад","Причал"];
 public static string? NextMark(Site s)=>s.Mark==null?Marks[0]:Marks.ElementAtOrDefault(Array.IndexOf(Marks,s.Mark)+1);
 public bool Name(P p){
  if(HP<=0||BuiltAt(p) is not Site s||s.Holder!=Id||p.Dist(Player)!=1)return false;
  var next=NextMark(s);foreach(var x in Built!.Where(x=>x.Holder==Id))x.Mark=null;
  s.Mark=next;return true;
 }
 IEnumerable<(string Map,Site Site)> Named=>(Built??[]).Select(s=>(Map,s)).Concat(Away.SelectMany(a=>(a.Value.Built??[]).Select(s=>(a.Key,s)))).Where(c=>c.s.Mark!=null);
 // Метки лагерей героя на всех картах.
 [JsonIgnore] public List<(string Map,Site Site)> Camps=>[..Named.Where(c=>c.Site.Holder==Id)];
 // Чужие метки на этой карте и лагеря без хозяина в других местностях.
 [JsonIgnore] public List<(string Map,Site Site)> Traces=>[..Named.Where(c=>c.Site.Holder!=Id&&(c.Map==Map||Ownerless(c.Site)))];
 // Почему здесь не построить. Пустая строка — место годится.
 public string Unsuited(P p){
  if(p.Dist(Player)!=1)return "Выбери соседнюю клетку по прямой.";
  if(At(p) is Being a)return $"Здесь стоит {a.Name}.";
  if(BuiltAt(p)!=null)return "Здесь уже есть постройка.";
  char t=GroundAt(p);
  if(Town&&(Floor(p)||In(p,5,36,13,44)||t=='c'))return "Это чужой двор.";
  if(!Passable(p))return "Место занято.";
  if(t is ',' or 'd')return "Дорогу не застраивают.";
  if(t is '+' or 'n')return "На мосту и настиле не строят.";
  if(Graves.Contains(p))return "Здесь могила.";
  if(p==Blade||p==Relic||Piles(p).Any())return "Сначала убери вещи с земли.";
  if(Busy().Contains(p))return "Здесь ходят жители и путники.";
  return Harm(p);
 }
 // Полная проверка вместе с ценой.
 public string Unbuildable(Plan plan,P p)=>HP<=0?"Герой погиб.":Unsuited(p) is var why&&why!=""?why:World.Hero.Count(Items.Board) is var has&&has<plan.Boards?$"Не хватает досок: нужно {plan.Boards}, при себе {has}.":"";
 // Проверка, расход и постройка — одна операция. Отказ не тратит ни хода, ни досок.
 public bool Build(string id,P p){
  var plan=Plans.Get(id);
  if(Unbuildable(plan,p) is var why&&why!=""){Add(why);return false;}
  World.Hero.Spend(Items.Board,plan.Boards);(Built??=[]).Add(new(){At=p,Id=id,Life=Id});
  Add($"Построено: {plan.Name.ToLower()}. Доски: -{plan.Boards}. {Burden}");Practice(Skills.Carpentry);Advance();return true;
 }
 // Почему не разобрать. Пустая строка — можно.
 public string Unrazable(P p)=>HP<=0?"Герой погиб.":BuiltAt(p) is not Site s?"Здесь нет постройки.":p.Dist(Player)!=1?"Встань рядом по прямой.":s.Holder!=Id?"Это построено в прежней жизни.":s.Items is {Count:>0}?"Сначала освободи ящик.":"";
 // Доски, которым нет места в сумке, остаются на земле.
 public bool Raze(P p){
  if(Unrazable(p) is var why&&why!=""){Add(why);return false;}
  var s=BuiltAt(p)!;int back=s.Plan.Back,take=Math.Min(back,World.Hero.Fits(Items.Board));
  Built!.Remove(s);if(Built.Count==0)Built=null;
  if(take>0)World.Hero.Give(Items.Board,take);Drop(Ground,p,Items.Board,back-take,0);
  Add($"Разобрано: {s.Plan.Name.ToLower()}. Доски: +{take}"+(take<back?$", на земле {back-take}":"")+$". {Burden}");Advance();return true;
 }
}
