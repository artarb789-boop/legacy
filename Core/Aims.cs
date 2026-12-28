using System.Text.Json.Serialization;
namespace Legacy;
// Дело, которое можно отслеживать. Reason — почему его сейчас не выбрать, пустая строка — можно.
public sealed record Aim(string Id,string Name,string Text,string Reason="");
public sealed partial class Village {
 // Выбор нынешнего героя. null — ещё не выбирал, тогда панель напоминает о колоколе.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Chosen {get;set;}
 IEnumerable<Being> Clients=>Folks.Concat(Away.Values.SelectMany(l=>l.Folks)).Where(a=>a.Hp>0&&Job(a)!=null);
 string Way(string map)=>map==Map?"":" "+(Town?"Выход — южные ворота.":"Выход на севере.");
 // Сторона и расстояние по прямой, как у замеченного зверя.
 string Toward(P p){
  int dx=p.X-Player.X,dy=p.Y-Player.Y;
  return (Math.Abs(dx)>=Math.Abs(dy)?dx>0?"восток":"запад":dy>0?"юг":"север")+", шагов "+p.Dist(Player);
 }
 string Await(Being a){var o=Job(a)!;int n=Math.Min(o.Count,Ready(a,o));return $"{a.Name} ждёт: {Lot(o.Id,o.Count)}, по {o.Price}. При себе: {n}.";}
 string Spot(string map,Site s)=>$"«{s.Mark}»"+(s.Holder==Id?"":Ownerless(s)?", без хозяина":", чужой")+(map==Map?s.At.Dist(Player)<=1?": рядом.":$": {Toward(s.At)}.":$" {Regions.Get(map).Where}.");
 string Errand(){
  var list=Clients.OrderByDescending(a=>Ready(a,Job(a)!)>0).ToList();if(list.Count==0)return "";
  return Await(list[0])+Way(SolDol)+(list.Count>1?$" Ещё заказов: {list.Count-1}.":"");
 }
 string Shelter(){
  var list=Camps.Concat(Traces.Where(c=>Ownerless(c.Site))).OrderBy(c=>c.Map!=Map).ThenBy(c=>c.Site.Holder!=Id).ThenBy(c=>c.Site.At.Dist(Player)).ToList();
  return list.Count==0?"":"Лагерь "+Spot(list[0].Map,list[0].Site)+Way(list[0].Map);
 }
 const string SolDol=Regions.SolDol;
 // Только то, что герою уже известно: принятые заказы, свои метки и метки, которые видны на карте.
 [JsonIgnore] public List<Aim> Aims{get{
  string order=Errand(),camp=Shelter();
  return [new("order","Заказ мастера",order,order==""?"Заказа нет. Спроси мастеров о работе.":""),
   new("camp","Лагерь",camp,camp==""?"Меченого лагеря нет. Строительство: C, затем B.":""),
   new("bell","Колокол",Quest),
   new("free","Свободная игра","Занимайся чем хочешь.")];
 }}
 // Выбор цели бесплатный и ничего, кроме подсказки, не меняет.
 public bool Track(string id){
  if(HP<=0||Aims.FirstOrDefault(a=>a.Id==id) is not Aim a||a.Reason!="")return false;
  Chosen=id;return true;
 }
 [JsonIgnore] public string Goal=>HP<=0?"Enter — начать новую жизнь":Aims.FirstOrDefault(a=>a.Id==Chosen) is Aim a?a.Reason==""?a.Text:a.Reason:Quest;
 // Страницы журнала. Просмотр ничего не меняет.
 [JsonIgnore] public List<string> Duties=>[..Clients.Select(Await)];
 [JsonIgnore] public List<string> Landmarks=>[..Camps.Concat(Traces).OrderBy(c=>c.Site.Holder!=Id).ThenBy(c=>c.Map!=Map).Select(c=>Spot(c.Map,c.Site))];
 // Вещи с историей при себе и в своих ящиках.
 [JsonIgnore] public List<string> Keepsakes=>[..World.Hero.Items.Select(s=>(s,where:"при себе")).Concat(Named.Where(c=>c.Site.Holder==Id).SelectMany(c=>(c.Site.Items??[]).Select(s=>(s,where:$"в лагере «{c.Site.Mark}»"))))
  .Where(x=>x.s.Tale!=null).OrderByDescending(x=>x.s.Tale!.Past?.Count??0).Select(x=>$"{x.s.Title}, {x.where}. "+(History(x.s) is {Count:>1} h?h[0]+" "+h[^1]:Maker(x.s)+"."))];
}
