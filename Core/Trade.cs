using System.Text.Json.Serialization;
namespace Legacy;
// Кошелёк и запас торговца. Конечны, хранятся вместе с жителем и сами не пополняются.
public sealed class Shop {
 public int Money {get;set;}
 public List<Stack> Goods {get;set;}=[];
 // Сколько ходов уже вложено в начатое изделие.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Work {get;set;}
 // Принятый у этого торговца заказ. Отложенные под него монеты в Money не входят.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Order? Order {get;set;}
 public int Count(string id,int quality,int wear=0,Tale? tale=null)=>Goods.Where(s=>s.Same(id,quality,wear,null,tale)).Sum(s=>s.Count);
 public void Change(string id,int quality,int count,int wear=0,Tale? tale=null){
  if(Goods.FirstOrDefault(s=>s.Same(id,quality,wear,null,tale??Tale.None)) is not Stack s)Goods.Add(s=new(){Id=id,Quality=quality,Wear=wear,Tale=tale});
  s.Count+=count;if(s.Count==0)Goods.Remove(s);
 }
}
// Buys — сколько торговец платит за штуку, Sells — за сколько отдаёт. 0 — не торгует.
public sealed record Tariff(string Role,string Id,int Quality,int Buys,int Sells);
public static class Market {
 // Баланс для плейтеста. Покупка у любого торговца дороже продажи любому другому, перепродажа без обработки невыгодна.
 public static readonly Tariff[] All=[
  new("smith",Items.Ore,0,3,0),new("smith",Items.Axe,0,0,10),new("smith",Items.Axe,1,0,14),new("smith",Items.Vest,0,5,9),
  new("sawyer",Items.Wood,0,2,0),new("sawyer",Items.Board,0,0,2),
  new("sawyer",Items.Axe,0,6,9),new("sawyer",Items.Axe,1,9,13),new("sawyer",Items.Club,0,5,8),new("sawyer",Items.Pack,0,5,9),
  new("villager",Items.Cloth,0,0,2),new("villager",Items.Bandage,0,0,3)];
 public static Shop? Fresh(string role)=>role switch{
  "smith"=>new(){Money=20,Goods=[new(){Id=Items.Axe,Count=1},new(){Id=Items.Vest,Count=1}]},
  "sawyer"=>new(){Money=16,Goods=[new(){Id=Items.Board,Count=6},new(){Id=Items.Pack,Count=1}]}
  ,"villager"=>new(){Money=8,Goods=[new(){Id=Items.Cloth,Count=3},new(){Id=Items.Bandage,Count=2}]},_=>null};
}
public sealed partial class Village {
 // Запас появляется один раз: в новом мире или при первой загрузке старого сохранения.
 void OpenShops(){foreach(var a in Folks.Concat(Away.Values.SelectMany(a=>a.Folks)))a.Shop??=Market.Fresh(a.Role);}
 // Лавки версии 0.6 один раз получают снаряжение. Остальной запас и деньги прежние.
 void Restock(){
  foreach(var a in Folks.Concat(Away.Values.SelectMany(a=>a.Folks)).Where(a=>a.Shop!=null))
   if(a.Role is "smith" or "sawyer")a.Shop!.Change(a.Role=="smith"?Items.Vest:Items.Pack,0,1);
 }
 bool Forgiven(Being a)=>a.Role=="smith"&&a.Memories.Any(m=>m.Kind=="theft"&&m.Life==Id);
 // Почему цена отличается от обычной. Только личная память самого торговца об этой жизни.
 public string Terms(Being a)=>Forgiven(a)?"Бран помнит твою кражу: за руду платит на 1 меньше, инструменты дороже на 3.":a.Role=="sawyer"&&Taught(a)?"Своему ученику Ждан отдаёт доски за 1.":Haggle>0?$"Торговля {Haggle}: вещи от {Dear} монет дешевле на {Haggle}.":"Обычная цена.";
 // Скидка умелого торговца действует только на дорогие вещи, поэтому перепродажа остаётся убыточной.
 const int Dear=8,Notable=5;
 int Haggle=>Math.Min(2,World.Hero.Level(Skills.Trading));
 // Цена за штуку, 0 — торговец этим не занимается. buy — покупает герой.
 public int Price(Being a,bool buy,string id,int quality,int wear=0){
  if(Market.All.FirstOrDefault(t=>t.Role==a.Role&&t.Id==id&&t.Quality==quality) is not Tariff t)return 0;
  int price=buy?t.Sells:t.Buys;if(price==0)return 0;
  // Изношенное дешевле в обе стороны. Округление всегда в пользу торговца.
  if(wear>0&&Items.Full(id,quality) is >0 and int full){int left=Math.Max(0,full-wear);price=buy?Math.Max(2,(price*left+full-1)/full):Math.Max(1,price*left/full);}
  if(buy&&price>=Dear)price-=Haggle;
  if(Forgiven(a))return buy?price+3:Math.Max(1,price-1);
  return buy&&id==Items.Board&&a.Role=="sawyer"&&Taught(a)?1:price;
 }
 // Почему с торговцем сейчас нельзя иметь дело.
 public string Closed(Being a)=>a.Shop==null?"Здесь не торгуют.":!Near(a)?"Собеседника рядом нет.":a.Role=="smith"&&Refusal!=""?Refusal:Owed(a);
 // Почему сделка невозможна. Пустая строка — можно.
 public string Bar(Being a,bool buy,string id,int quality,int count,int wear=0,string? owner=null,Tale? tale=null){
  if(Closed(a) is var closed&&closed!="")return closed;
  var hero=World.Hero;long price=Price(a,buy,id,quality,wear);
  if(price==0)return a.Name+" этим не торгует.";
  if(!buy&&owner==a.Role)return Property.Whose(owner)+" Продать её хозяину нельзя.";
  if(count<1)return "Выбери количество.";
  if(count>(buy?a.Shop!.Count(id,quality,wear,tale):hero.Count(id,quality,wear,owner,tale)))return buy?"У торговца столько нет.":"При себе столько нет.";
  if(price*count>(buy?hero.Money:a.Shop!.Money))return buy?"Не хватает монет.":$"У торговца всего {a.Shop!.Money} монет.";
  if(buy&&count>hero.Fits(id))return "В сумке нет места.";
  return buy?"":Bound(id,quality,count,wear,owner);
 }
 // Самая большая партия, на которую хватает товара, денег и места.
 public int Most(Being a,bool buy,string id,int quality,int wear=0,string? owner=null,Tale? tale=null){
  int price=Price(a,buy,id,quality,wear);if(price==0||a.Shop==null)return 0;
  var hero=World.Hero;
  return buy?Math.Min(Math.Min(a.Shop.Count(id,quality,wear,tale),hero.Money/price),hero.Fits(id)):Math.Min(hero.Count(id,quality,wear,owner,tale),a.Shop.Money/price);
 }
 // Вся партия за один ход. Отказ ничего не меняет.
 public bool Deal(Being a,bool buy,string id,int quality,int count,int wear=0,string? owner=null,Tale? tale=null){
  if(Bar(a,buy,id,quality,count,wear,owner,tale) is var why&&why!=""){Add(why);return false;}
  var hero=World.Hero;var shop=a.Shop!;int sum=Price(a,buy,id,quality,wear)*count;
  // Сделка меняет хозяина: в лавке вещь принадлежит торговцу, купленная — герою.
  if(buy){
   int left=count;
   foreach(var s in shop.Goods.Where(s=>s.Same(id,quality,wear,null,tale)).ToList()){
    int part=Math.Min(left,s.Count);if(part==0)break;
    left-=part;shop.Change(id,quality,-part,wear,s.Tale);hero.Give(id,part,quality,wear,tale:Chronicle(s.Tale,"bought",a.Role));
   }
   hero.Money-=sum;shop.Money+=sum;
  }else{
   foreach(var s in hero.Take(id,count,quality,wear,owner,tale))shop.Change(id,quality,s.Count,wear,Chronicle(s.Tale,"sold",a.Role));
   hero.Money+=sum;shop.Money-=sum;
  }
  Add($"{(buy?"Куплено":"Продано")}: {Items.Title(id,quality,wear).ToLower()} ×{count} за {sum}. Монет: {hero.Money}.");
  // Учит только значимая сделка и только первый раз с этим товаром за жизнь, в любую сторону.
  string kind=id+quality;
  if(sum>=Notable&&hero.Traded?.Contains(kind)!=true){(hero.Traded??=[]).Add(kind);Practice(Skills.Trading);}
  Advance();return true;
 }
}
