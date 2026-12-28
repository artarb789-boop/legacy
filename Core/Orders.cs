namespace Legacy;
// Принятый заказ. Лежит у заказчика, Reserve — отложенные им монеты за ещё не сданное.
public sealed class Order {
 public int Life {get;set;}
 public string Id {get;set;}="";
 public int Count {get;set;}
 public int Price {get;set;}
 public int Done {get;set;}
 public int Reserve {get;set;}
}
public sealed partial class Village {
 public const string Ordered="ordered";
 // Баланс для плейтеста. Заказ дороже обычной продажи на Extra и не больше Batch штук за раз.
 const int Extra=1,Batch=3;
 // Сколько сырья мастеру не хватает, чтобы заполнить полку. 0 — дефицита нет.
 static int Shortage(Being a)=>a.Shop!=null&&Trades.Of(a.Role) is Trade t?Math.Clamp((t.Cap-a.Shop.Count(t.Output,0))/t.Count-a.Shop.Count(t.Input,0),0,Batch):0;
 // Что мастер сейчас предлагает. Не хранится: дефицит считается по его настоящим запасам и кошельку.
 public Order? Offer(Being a){
  if(a.Shop==null||a.Shop.Order!=null||Shortage(a) is var need&&need==0)return null;
  var t=Trades.Of(a.Role)!;int price=Market.All.First(m=>m.Role==a.Role&&m.Id==t.Input).Buys+Extra,count=Math.Min(need,a.Shop.Money/price);
  return count<1?null:new(){Life=Id,Id=t.Input,Count=count,Price=price};
 }
 // Свой открытый заказ у этого мастера.
 public Order? Job(Being a)=>a.Shop?.Order is Order o&&o.Life==Id?o:null;
 const string Plain="обычное качество";
 // Что подходит под заказ: нужная вещь обычного качества. Чужое сдать можно, но не самому хозяину. Сначала идёт своё.
 static bool Fits(Being a,Order o,Stack s)=>s.Id==o.Id&&s.Quality==0&&s.Owner!=a.Role;
 int Ready(Being a,Order o)=>World.Hero.Items.Where(s=>Fits(a,o,s)).Sum(s=>s.Count);
 static string Lot(string id,int count)=>Items.Info(id).Name.ToLower()+" ×"+count;
 void Bargain(Being a,List<Reply> list){
  if(Job(a) is Order o){
   int n=Math.Min(o.Count,Ready(a,o));
   list.Add(new("deliver",n>0?$"По заказу: {Lot(o.Id,n)} за {n*o.Price}":"Сдать по заказу",true,n>0?"":World.Hero.Items.Any(s=>s.Id==o.Id&&s.Quality!=0&&s.Owner!=a.Role)?$"Нужно {Plain}.":$"Осталось: {Lot(o.Id,o.Count)}.",Plain));
   list.Add(new("quit","Отказаться от заказа",true));
  }else if(Offer(a) is Order f)list.Add(new("take",$"Взять заказ: {Lot(f.Id,f.Count)} по {f.Price}",true,"",Plain));
 }
 string TakeOrder(Being a){
  var o=Offer(a)!;var shop=a.Shop!;
  o.Reserve=o.Count*o.Price;shop.Money-=o.Reserve;shop.Order=o;
  Add($"Заказ принят. {a.Name} ждёт: {Lot(o.Id,o.Count)}, {Plain}, по {o.Price}. Отложено монет: {o.Reserve}.");
  return $"«По рукам: {Lot(o.Id,o.Count)}, по {o.Price} за штуку. Отложу монет: {o.Reserve}. Сдавать можно частями».";
 }
 // Оплата только за сданное. Вещь уходит из сумки сразу в запас мастерской, поэтому второй раз её не продать.
 string Deliver(Being a){
  var o=Job(a)!;var shop=a.Shop!;var hero=World.Hero;int n=Math.Min(o.Count,Ready(a,o)),left=n;
  foreach(var s in hero.Items.Where(s=>Fits(a,o,s)).OrderBy(s=>s.Owner!=null).ToList()){
   int part=Math.Min(left,s.Count);if(part==0)break;
   left-=part;hero.Lose(s.Id,part,s.Quality,s.Wear,s.Owner,s.Past);
  }
  shop.Change(o.Id,0,n);hero.Money+=n*o.Price;o.Reserve-=n*o.Price;o.Count-=n;o.Done+=n;
  Add($"{a.Name}: сдано по заказу — {Lot(o.Id,n)}, монет {n*o.Price}. "+(o.Count>0?$"Осталось: {o.Count}. ":"Заказ выполнен. ")+Burden);
  if(o.Count>0)return $"«Принято, плачу {n*o.Price}. Жду ещё: {Lot(o.Id,o.Count)}».";
  shop.Order=null;
  // Одно воспоминание на жизнь: новые выполненные заказы дополняют его.
  var m=a.Memories.LastOrDefault(m=>m.Kind==Ordered&&m.Life==Id);
  if(m==null)m=new(){Kind=Ordered,Life=Id,Goods=[]};else a.Memories.Remove(m);
  a.Memories.Add(m);m.Turn=m.Closed=Turn;m.Heard.Clear();Put(m.Goods!,new(){Id=o.Id},o.Done,null);
  return $"«Всё сошлось, вот {n*o.Price}. Теперь есть с чем работать».";
 }
 // Остаток резерва возвращается в кошелёк заказчика.
 static void Release(Being a){if(a.Shop?.Order is Order o){a.Shop.Money+=o.Reserve;a.Shop.Order=null;}}
 // Гибель или смена героя закрывает его заказы во всех местностях.
 void CloseOrders(){foreach(var a in Folks.Concat(Away.Values.SelectMany(l=>l.Folks)))Release(a);}
 string Quit(Being a){Release(a);Add($"{a.Name}: заказ снят. Отложенные монеты вернулись заказчику.");return "«Жаль. Найду другого или подожду».";}
 string Thanks(Being a,Memory m)=>m.Life==Id?$"{a.Name}: «Помню ход {m.Turn}: заказ выполнен. Всего от тебя: {Listed(m.Goods!)}. На тебя можно положиться».":$"{a.Name}: «Ход {m.Turn}, заказ выполнен вовремя. Имя помню — {World.Lives[m.Life].Name}. Было сдано: {Listed(m.Goods!)}».";
}
