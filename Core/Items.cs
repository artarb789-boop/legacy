using System.Text.Json.Serialization;
namespace Legacy;
// Вес считается в половинах места. Первый инструмент каждого вида висит на поясе и места не занимает.
public sealed record ItemInfo(string Id,string Name,int Weight,string Text,bool Tool=false);
public class Stack {
 public string Id {get;set;}="";
 public int Count {get;set;}
 public int Quality {get;set;}
 [JsonIgnore] public ItemInfo Info=>Items.Info(Id);
 public bool Same(string id,int quality)=>Id==id&&Quality==quality;
}
// Стопка на земле. Местность задаёт список, в котором она лежит.
public sealed class Loot : Stack { public P At {get;set;} }
public static class Items {
 // ID попадают в сохранения, менять их нельзя.
 public const string Axe="axe",Ore="ore",Wood="wood",Coin="coin";
 public static readonly ItemInfo[] All=[
  new(Axe,"Топор",2,"Рубит деревья. Один топор висит на поясе и не занимает места.",true),
  new(Ore,"Железная руда",2,"Из руды куют топор. Бран меняет её на клинок."),
  new(Wood,"Древесина",2,"Годится для настила через воду."),
  new(Coin,"Монеты",0,"Деньги прежней жизни.")];
 public static ItemInfo Info(string id)=>All.First(i=>i.Id==id);
 public static int Order(string id)=>Array.FindIndex(All,i=>i.Id==id);
 // Места, занятые половинами: 3 → «1,5».
 public static string Places(int half)=>half/2+(half%2==0?"":",5");
}
