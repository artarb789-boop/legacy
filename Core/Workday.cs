namespace Legacy;
// Работа мастера: из одной штуки сырья Count изделий за Turns ходов у станка. Cap — сколько готового помещается на полке.
// Из Day ходов мастер готов работать первые Shift. Place — его место, Bench — сам станок.
public sealed record Trade(string Role,string Input,string Output,int Count,int Turns,int Cap,int Day,int Shift,P Place,char Bench,string At,string Doing);
public static class Trades {
 // Баланс для плейтеста.
 public static readonly Trade[] All=[
  new("smith",Items.Ore,Items.Axe,1,16,3,64,48,new(12,11),'F',"у горна","куёт топор"),
  new("sawyer",Items.Wood,Items.Board,2,8,12,48,32,new(9,40),'W',"у распилочного стола","пилит доски")];
 public static Trade? Of(string role)=>All.FirstOrDefault(t=>t.Role==role);
}
public sealed partial class Village {
 // Мастер берёт только товар своей лавки: сундук, сумка героя и «Заря» к нему не относятся.
 static bool Stock(Being a,Trade t)=>a.Shop!.Count(t.Input,0)>0;
 static bool Shelf(Being a,Trade t)=>a.Shop!.Count(t.Output,0)+t.Count<=t.Cap;
 // Где мастеру стоять в этот ход. null — работы нет или смена кончилась, тогда действует обычный маршрут.
 P? Post(Being a,int now)=>Town&&a.Shop!=null&&Trades.Of(a.Role) is Trade t&&now%t.Day<t.Shift&&Stock(a,t)&&Shelf(a,t)?t.Place:null;
 // Один местный ход у станка. Сырьё уходит вместе с появлением изделия, поэтому прерванная работа ничего не теряет.
 void Toil(Being a,int now){
  if(Post(a,now)!=a.At)return;
  var t=Trades.Of(a.Role)!;var shop=a.Shop!;
  if(++shop.Work<t.Turns)return;
  shop.Work=0;shop.Change(t.Input,0,-1);shop.Change(t.Output,0,t.Count,tale:Signed(t.Output,null,a.Role));
  if(Sees(a.At,Player))Add($"{a.Name}: готово — {Items.Title(t.Output,0).ToLower()}{(t.Count>1?" ×"+t.Count:"")}. Теперь в лавке.");
 }
 // Чем мастер занят прямо сейчас. Пустая строка — не у станка.
 string Doing(Being a)=>Trades.Of(a.Role) is Trade t&&Post(a,Local)==a.At?$"{t.Doing}, ходов: {t.Turns-a.Shop!.Work}":"";
 // Подпись станка: здесь ли его хозяин и когда вернётся.
 string Keeper(char bench){
  if(!Town||Trades.All.FirstOrDefault(t=>t.Bench==bench) is not Trade t||Folks.FirstOrDefault(a=>a.Role==t.Role&&a.Hp>0) is not Being a)return "";
  if(Doing(a) is var doing&&doing!="")return $" · {a.Name} {doing}";
  int phase=Local%t.Day;
  return phase>=t.Shift?$" · {a.Name}: смена через {t.Day-phase}":Post(a,Local)==null?" · "+a.Name+": "+(Stock(a,t)?"полка полна":"не хватает сырья"):"";
 }
 // Ответ мастера о работе: что делает, чего не хватает и где его искать.
 string Toiling(Being a){
  var t=Trades.Of(a.Role)!;var shop=a.Shop!;int raw=shop.Count(t.Input,0),phase=Local%t.Day;
  string input=Items.Info(t.Input).Name.ToLower(),output=Items.Info(t.Output).Name.ToLower();
  string hours=raw==0||!Shelf(a,t)?$" Работаю {t.At}, смена — первые {t.Shift} ходов из каждых {t.Day}.":$" В смену я {t.At}, "+(phase<t.Shift?$"до конца ходов: {t.Shift-phase}.":$"начну через ходов: {t.Day-phase}.");
  string say=!Shelf(a,t)?$"На полке уже {output}: {shop.Count(t.Output,0)}, больше не помещу. Купи, и продолжу.":
   raw==0?$"Нужна {input}, без неё станок стоит. Принеси, куплю по {Price(a,false,t.Input,0)}"+(Offer(a) is Order f?$", а по заказу {f.Price} за каждую из {f.Count}.":"."):
   phase>=t.Shift?$"Отдыхаю. Сырьё есть: {input} ×{raw}.":
   Player==t.Place?"Ты стоишь на моём рабочем месте. Отойди, и продолжу.":
   a.At==t.Place?$"Работа идёт: {output}, осталось ходов: {t.Turns-shop.Work}. Сырья в запасе: {raw}.":
   $"Иду к станку. Сырьё есть: {input} ×{raw}.";
  return "«"+(say+hours).TrimEnd('.')+"».";
 }
}
