using System.Text.Json.Serialization;
namespace Legacy;
// Slot — куда вещь надевают. Damage, Armor и Room (места в сумке) действуют только из своего слота.
// Life — на сколько ударов и работ хватает вещи, FineLife — добротной, Mend — материал починки. 0 — не изнашивается.
// Вес считается в половинах места. Первый инструмент каждого вида висит на поясе и места не занимает.
public sealed record ItemInfo(string Id,string Name,int Weight,string Text,bool Tool=false,string Fine="",string FineText="",string Slot="",int Damage=0,int Armor=0,int Room=0,int Life=0,int FineLife=0,string Mend="");
public class Stack {
 public string Id {get;set;}="";
 public int Count {get;set;}
 public int Quality {get;set;}
 // Сколько работы вещь уже сделала. У новых и вечных вещей 0 и в JSON не пишется.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Wear {get;set;}
 // Хозяин чужой вещи — роль жителя. null — вещь ничья или своя. Кто её несёт и где она лежит, на это не влияет.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Owner {get;set;}
 // Кто сделал вещь и что с ней было. null — происхождение неизвестно, в JSON не пишется.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Tale? Tale {get;set;}
 [JsonIgnore] public int Full=>Items.Full(Id,Quality);
 [JsonIgnore] public int Left=>Math.Max(0,Full-Wear);
 [JsonIgnore] public bool Broken=>Full>0&&Left==0;
 [JsonIgnore] public ItemInfo Info=>Items.Info(Id);
 [JsonIgnore] public string Title=>Items.Title(Id,Quality,Wear);
 // tale=null — подходит вещь с любой историей. Складываются только вещи с одинаковой.
 public bool Same(string id,int quality,int wear=0,string? owner=null,Tale? tale=null)=>Id==id&&Quality==quality&&Wear==wear&&Owner==owner&&(tale==null||(tale==global::Legacy.Tale.None?Tale==null:tale.Is(Tale)));
 public bool Same(Stack s)=>Same(s.Id,s.Quality,s.Wear,s.Owner,s.Past);
 // История для точного поиска этой же вещи.
 [JsonIgnore] public Tale Past=>Tale??global::Legacy.Tale.None;
 public Stack Part(int count)=>new(){Id=Id,Count=count,Quality=Quality,Wear=Wear,Owner=Owner,Tale=Tale};
}
// Стопка на земле. Местность задаёт список, в котором она лежит.
public sealed class Loot : Stack { public P At {get;set;} }
public static class Items {
 // ID попадают в сохранения, менять их нельзя.
 public const string Axe="axe",Ore="ore",Wood="wood",Board="board",Club="club",Coin="coin",Vest="vest",Pack="pack",Cloth="cloth",Bandage="bandage";
 // Слоты снаряжения.
 public const string InHand="hand",OnBody="body",OnBack="back";
 public static readonly ItemInfo[] All=[
  new(Axe,"Топор",2,"Рубит деревья. Один топор висит на поясе и не занимает места.",true,"Добротный топор","С каждого дерева на 1 древесину больше.",InHand,3,Life:30,FineLife:60,Mend:Ore),
  new(Club,"Дубинка",2,"Урон 2. Сильнее кулаков, слабее «Зари».",Slot:InHand,Damage:2,Life:24,Mend:Wood),
  new(Ore,"Железная руда",2,"Из руды куют топор. Бран меняет её на клинок."),
  new(Wood,"Древесина",2,"Годится для настила через воду, досок и дубинки."),
  new(Board,"Доски",1,"Одна доска — одна клетка настила. Вдвое легче древесины."),
  new(Vest,"Стёганка",2,"Надетая смягчает каждый второй удар на 1 и не занимает места.",Slot:OnBody,Armor:1),
  new(Pack,"Заплечный мешок",2,"За спиной даёт 2 места в сумке и сам их не занимает.",Slot:OnBack,Room:2),
  new(Cloth,"Ткань",1,"Из ткани делают перевязи. Продаёт Яра."),
  new(Bandage,"Перевязь",1,"Закрывает рану и возвращает 2 здоровья, с опытом больше."),
  new(Coin,"Монеты",0,"Деньги прежней жизни.")];
 public static ItemInfo Info(string id)=>All.First(i=>i.Id==id);
 public static string Title(string id,int quality,int wear=0)=>(Info(id) is var i&&quality>0&&i.Fine!=""?i.Fine:i.Name)+(wear>0?" "+Share(id,quality,wear)+"%":"");
 public static int Full(string id,int quality)=>Info(id) is var i&&quality>0&&i.FineLife>0?i.FineLife:i.Life;
 // Остаток прочности в процентах. 0 — только у сломанной вещи.
 public static int Share(string id,int quality,int wear)=>Full(id,quality) is >0 and int full?(Math.Max(0,full-wear)*100+full-1)/full:100;
 public static string About(string id,int quality,int wear=0)=>(Info(id) is var i&&quality>0&&i.FineText!=""?i.Text+" "+i.FineText:i.Text)+(Full(id,quality) is >0 and int full?wear>=full?" Вещь сломана.":$" Прочность {full-wear} из {full}.":"");
 public static int Order(string id)=>Array.FindIndex(All,i=>i.Id==id);
 // Места, занятые половинами: 3 → «1,5».
 public static string Places(int half)=>half/2+(half%2==0?"":",5");
}
