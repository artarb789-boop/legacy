using System.Text.Json.Serialization;
namespace Legacy;
// Slot — куда вещь надевают. Damage, Armor и Room (места в сумке) действуют только из своего слота.
// Вес считается в половинах места. Первый инструмент каждого вида висит на поясе и места не занимает.
public sealed record ItemInfo(string Id,string Name,int Weight,string Text,bool Tool=false,string Fine="",string FineText="",string Slot="",int Damage=0,int Armor=0,int Room=0);
public class Stack {
 public string Id {get;set;}="";
 public int Count {get;set;}
 public int Quality {get;set;}
 [JsonIgnore] public ItemInfo Info=>Items.Info(Id);
 [JsonIgnore] public string Title=>Items.Title(Id,Quality);
 public bool Same(string id,int quality)=>Id==id&&Quality==quality;
}
// Стопка на земле. Местность задаёт список, в котором она лежит.
public sealed class Loot : Stack { public P At {get;set;} }
public static class Items {
 // ID попадают в сохранения, менять их нельзя.
 public const string Axe="axe",Ore="ore",Wood="wood",Board="board",Club="club",Coin="coin",Vest="vest",Pack="pack",Cloth="cloth",Bandage="bandage";
 // Слоты снаряжения.
 public const string InHand="hand",OnBody="body",OnBack="back";
 public static readonly ItemInfo[] All=[
  new(Axe,"Топор",2,"Рубит деревья. Один топор висит на поясе и не занимает места.",true,"Добротный топор","С каждого дерева на 1 древесину больше.",InHand,3),
  new(Club,"Дубинка",2,"Урон 2. Сильнее кулаков, слабее «Зари».",Slot:InHand,Damage:2),
  new(Ore,"Железная руда",2,"Из руды куют топор. Бран меняет её на клинок."),
  new(Wood,"Древесина",2,"Годится для настила через воду, досок и дубинки."),
  new(Board,"Доски",1,"Одна доска — одна клетка настила. Вдвое легче древесины."),
  new(Vest,"Стёганка",2,"Надетая смягчает каждый второй удар на 1 и не занимает места.",Slot:OnBody,Armor:1),
  new(Pack,"Заплечный мешок",2,"За спиной даёт 2 места в сумке и сам их не занимает.",Slot:OnBack,Room:2),
  new(Cloth,"Ткань",1,"Из ткани делают перевязи. Продаёт Яра."),
  new(Bandage,"Перевязь",1,"Закрывает рану и возвращает 2 здоровья, с опытом больше."),
  new(Coin,"Монеты",0,"Деньги прежней жизни.")];
 public static ItemInfo Info(string id)=>All.First(i=>i.Id==id);
 public static string Title(string id,int quality)=>Info(id) is var i&&quality>0&&i.Fine!=""?i.Fine:i.Name;
 public static string About(string id,int quality)=>Info(id) is var i&&quality>0&&i.FineText!=""?i.Text+" "+i.FineText:i.Text;
 public static int Order(string id)=>Array.FindIndex(All,i=>i.Id==id);
 // Места, занятые половинами: 3 → «1,5».
 public static string Places(int half)=>half/2+(half%2==0?"":",5");
}
