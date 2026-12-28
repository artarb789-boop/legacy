using System.Text.Json.Serialization;
namespace Legacy;
// Сундук или ящик. Owner — роль хозяина, пустая строка — общий. Site — ящик, построенный героем, null — сундук Соль-Дола.
public sealed record Box(string Id,string Name,string Owner,P At,Site? Site=null);
public static class Property {
 // ID попадают в сохранения. Все клетки и раньше были непроходимы: бочка, поленница и столб ограды.
 public static readonly Box[] Boxes=[
  new("smith","Сундук Брана","smith",new(18,10)),
  new("sawyer","Склад Ждана","sawyer",new(10,37)),
  new("common","Общий ящик","",new(24,40))];
 public static string Name(string owner)=>owner switch{"smith"=>"Бран","sawyer"=>"Ждан",_=>owner};
 public static string Of(string owner)=>owner switch{"smith"=>"Брана","sawyer"=>"Ждана",_=>owner};
 public static string Whose(string owner)=>owner switch{"smith"=>"Это вещь Брана.","sawyer"=>"Это вещь Ждана.",_=>"Это чужая вещь."};
 // Личное добро хозяев. Товар лавок лежит отдельно, в Being.Shop.
 public static List<Stack> Fresh(string id)=>id switch{
  "smith"=>[new(){Id=Items.Ore,Count=2,Owner="smith"},new(){Id=Items.Club,Count=1,Owner="smith"}],
  "sawyer"=>[new(){Id=Items.Wood,Count=3,Owner="sawyer"},new(){Id=Items.Axe,Count=1,Owner="sawyer"}],
  _=>[]};
}
public sealed partial class Village {
 // Содержимое сундуков. Общее для всех жизней, ключ — ID сундука.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,List<Stack>>? Boxes {get;set;}
 // Один раз: в новом мире или при первой загрузке старого. Уже найденные вещи остаются своими.
 void Furnish(){Boxes??=[];foreach(var b in Property.Boxes)if(!Boxes.ContainsKey(b.Id))Boxes[b.Id]=Property.Fresh(b.Id);}
 public Box? BoxAt(P p)=>BuiltAt(p) is {Id:"crate"} s?new("crate",Label(s),"",p,s):Town?Property.Boxes.FirstOrDefault(b=>b.At==p):null;
 // Содержимое лежит в самом ящике, поэтому одинаковые координаты на разных картах не путаются.
 // Создаёт список, поэтому годится только для изменения. Искать и смотреть нужно через Inside.
 List<Stack> Hold(Box b)=>b.Site is Site s?s.Items??=[]:Boxes![b.Id];
 // Пустой ящик не оставляет следа в сохранении.
 static void Tidy(Box b){if(b.Site?.Items is {Count:0})b.Site.Items=null;}
 public IEnumerable<Stack> Inside(Box b)=>(b.Site!=null?b.Site.Items??[]:Boxes?.GetValueOrDefault(b.Id)??[]).OrderBy(s=>Items.Order(s.Id)).ThenByDescending(s=>s.Quality).ThenBy(s=>s.Wear).ThenBy(s=>s.Owner);
 public bool Reach(Box b)=>HP>0&&(b.Site!=null?BuiltAt(b.At)==b.Site:Town)&&b.At.Dist(Player)<=1;
 // Почему сундуком нельзя пользоваться. Пустая строка — можно. Склад прежней жизни можно только осмотреть.
 public string Barred(Box b)=>!Reach(b)?"Встань вплотную к сундуку.":b.Site is Site s&&s.Holder!=Id?Ownerless(s)?"Сначала унаследуй лагерь у метки.":"Это склад прежнего героя.":"";
 // Почему вещь не положить. Пустая строка — можно.
 public string Unfit(Box b,Stack s,int count)=>Barred(b) is var why&&why!=""?why:b.Owner!=""&&s.Owner!=b.Owner?$"Здесь только вещи хозяина: {Property.Name(b.Owner)}.":Bound(s.Id,s.Quality,count,s.Wear,s.Owner);
 // Кладёт count штук. Хозяин вещи не меняется.
 public bool Stow(Box b,Stack s,int count){
  var (id,quality,wear,owner)=(s.Id,s.Quality,s.Wear,s.Owner);
  if(count<1||World.Hero.Count(id,quality,wear,owner,s.Past)<count)return false;
  if(Unfit(b,s,count) is var why&&why!=""){Add(why);return false;}
  var tale=s.Tale;World.Hero.Lose(id,count,quality,wear,owner,s.Past);
  Put(Hold(b),new(){Id=id,Quality=quality,Wear=wear,Tale=tale},count,owner);
  // Хозяин находит вещь на месте, даже если возврата никто не видел.
  if(b.Owner!="")Settle(b.Owner,id,quality,count);
  Add($"{(b.Owner!=""?"Возвращено":"Положено")}: {Items.Title(id,quality,wear).ToLower()} ×{count}. {b.Name}. {Burden}");Advance();return true;
 }
 // Берёт сколько помещается, но не больше count. Чужая вещь остаётся чужой и в сумке.
 public bool Fetch(Box b,Stack s,int count){
  if(Barred(b)!=""||count<1||Inside(b).FirstOrDefault(x=>x.Same(s)) is not Stack pile)return false;
  int take=Math.Min(Math.Min(count,pile.Count),World.Hero.Fits(s.Id));
  if(take==0){Add("Больше не унести. I — вещи: что-нибудь можно положить.");return false;}
  var (id,quality,wear,owner)=(s.Id,s.Quality,s.Wear,s.Owner);
  pile.Count-=take;if(pile.Count==0)Hold(b).Remove(pile);Tidy(b);
  World.Hero.Give(id,take,quality,wear,owner,Owned(pile.Tale));
  string seen=owner==null?"":Property.Whose(owner)+" "+Witnessed(owner,id,quality,take,b.Owner!=owner);
  Add($"{(owner==null?"Взято":"Взято без спроса")}: {Items.Title(id,quality,wear).ToLower()} ×{take}. {seen}{Burden}");Advance();return true;
 }
}
