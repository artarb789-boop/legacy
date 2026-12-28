using System.Text.Json.Serialization;
namespace Legacy;
// Важное событие в судьбе вещи или лагеря. Life — чья это жизнь, From — прежний хозяин, Role — житель, если он участвовал.
public sealed class Event {
 public string Kind {get;set;}="";
 public int Life {get;set;}
 public int Turn {get;set;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? From {get;set;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Role {get;set;}
 // Одинаковые события подряд считаются одной записью. 0 — случилось один раз.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int More {get;set;}
}
// Происхождение созданной вещи: мастер (жизнь героя или роль жителя) и события. Хранится в самой вещи и не меняется:
// событие создаёт новую историю. Поэтому вещи с одинаковым прошлым складываются, а с разным лежат отдельно.
public sealed class Tale {
 // Условие поиска «вещь без истории». В сохранения не попадает.
 public static readonly Tale None=new();
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Maker {get;set;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Role {get;set;}
 // Герой, у которого вещь была последней. null — ещё ни у кого или продана.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Holder {get;set;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Event>? Past {get;set;}
 public bool Is(Tale? t)=>t!=null&&Maker==t.Maker&&Role==t.Role&&Holder==t.Holder&&(Past??[]).Select(e=>(e.Kind,e.Life,e.Turn,e.From,e.Role,e.More)).SequenceEqual((t.Past??[]).Select(e=>(e.Kind,e.Life,e.Turn,e.From,e.Role,e.More)));
}
public sealed partial class Village {
 const int Kept=10;
 // Имена повторяются, поэтому рядом всегда номер жизни.
 public string Who(int life)=>$"{World.Lives[life].Name}, жизнь {life+1}";
 // Историю получают только вещи с прочностью: материалы остаются обычными стопками.
 static Tale? Signed(string id,int? maker,string? role=null)=>Items.Info(id).Life==0?null:new(){Maker=maker,Role=role,Holder=maker};
 // История с новым событием. Вещь без записи о происхождении её и не получает.
 Tale? Chronicle(Tale? t,string kind,string? role=null,int? from=null){
  if(t==null)return null;
  var past=(t.Past??[]).ToList();int more=0;
  if(from==null&&past.LastOrDefault() is Event e&&e.Kind==kind&&e.Life==Id&&e.Role==role){more=e.More+1;past.RemoveAt(past.Count-1);}
  past.Add(new(){Kind=kind,Life=Id,Turn=Turn,Role=role,From=from,More=more});
  // Длинная история теряет сначала старые починки и сделки, а не смену хозяев.
  if(past.Count>Kept)past.Remove(past.FirstOrDefault(x=>x.Kind!="passed")??past[0]);
  return new(){Maker=t.Maker,Role=t.Role,Holder=kind=="sold"?null:Id,Past=past};
 }
 // Вещь попала к нынешнему герою. Переход между жизнями — событие, а поднять своё же — нет.
 Tale? Owned(Tale? t)=>t?.Holder is int from&&from!=Id?Chronicle(t,"passed",null,from):t;
 // Короткая подпись. Пустая строка — для вещи без прочности.
 public string Maker(Stack s)=>s.Full==0?"":s.Tale is Tale t?"Мастер: "+(t.Maker is int life?Who(life):Property.Name(t.Role!)):"Мастер неизвестен";
 // Полная история, от создания к последним событиям.
 public List<string> History(Stack s){
  if(s.Tale is not Tale t)return [];
  return [Maker(s)+".",..(t.Past??[]).Select(Tell)];
 }
 string Tell(Event e){
  string times=e.More>0?$" Раз подряд: {e.More+1}.":"";
  return $"Ход {e.Turn}: "+e.Kind switch{
   "passed"=>$"новый хозяин. {Who(e.From!.Value)} → {Who(e.Life)}.",
   "given"=>$"право передано. {Who(e.From!.Value)} → {Who(e.Life)}.",
   "found"=>$"право унаследовано. {Who(e.From!.Value)} → {Who(e.Life)}.",
   "sold"=>$"продано. {Who(e.Life)} → {Property.Name(e.Role!)}.",
   "bought"=>$"куплено. {Property.Name(e.Role!)} → {Who(e.Life)}.",
   _=>e.Role!=null?$"починка у мастера: {Property.Name(e.Role)}.":$"починка. {Who(e.Life)}."}+times;
 }
 // Право на лагерь. Хозяин умер — лагерь ничей, пока его не унаследуют.
 public bool Ownerless(Site s)=>World.Lives[s.Holder].Died>=0;
 public List<string> History(Site s)=>[..(s.Past??[]).Select(Tell)];
 // Почему лагерь нельзя унаследовать здесь. Пустая строка — можно.
 public string Unheired(P p){
  if(HP<=0)return "Герой погиб.";
  if(BuiltAt(p) is not Site s)return "Здесь нет постройки.";
  if(s.Holder==Id)return "Лагерь уже твой.";
  if(!Ownerless(s))return "Хозяин жив. Попроси лагерь в разговоре.";
  if(p.Dist(Player)!=1)return "Встань рядом по прямой.";
  return Built!.FirstOrDefault(x=>x.Holder==s.Holder&&x.Mark!=null) is Site m&&m!=s?$"Право берут у метки «{m.Mark}».":"";
 }
 // Меняется только хозяин построек. Сами постройки и вещи в них остаются теми же, чужое остаётся чужим.
 int Assign(List<Site>? land,int from,string kind){
  var camp=(land??[]).Where(s=>s.Holder==from).ToList();bool marked=land?.Any(s=>s.Holder==Id&&s.Mark!=null)==true;
  foreach(var s in camp){
   (s.Past??=[]).Add(new(){Kind=kind,Life=Id,From=from,Turn=Turn});
   // На карте одна метка героя: своя важнее полученной.
   if(marked)s.Mark=null;
  }
  return camp.Count;
 }
 public bool TakeOver(P p){
  if(Unheired(p) is var why&&why!=""){Add(why);return false;}
  int from=BuiltAt(p)!.Holder,n=Assign(Built,from,"found");
  Add($"Лагерь унаследован, построек: {n}. Прежний хозяин: {Who(from)}.");Advance();return true;
 }
 // Просьба к прежнему герою. null — у него никогда не было лагеря.
 Reply? Bequest(Being a){
  int n=Sites.Count(s=>s.Holder==a.Old);
  if(n==0&&!Sites.Any(s=>s.Past?.Any(e=>e.From==a.Old)==true))return null;
  return new("camp","Попросить право на лагерь",true,n==0?"Лагерь уже передан.":World.Lives[a.Old].Died>=0?"Лагерь остался без хозяина.":"","построек: "+n);
 }
 string HandOver(Being a){
  var lands=Away.Select(l=>(l.Key,l.Value.Built)).Prepend((Map,Built)).Select(l=>(where:Regions.Get(l.Item1).Where,n:Assign(l.Item2,a.Old,"given"))).Where(l=>l.n>0).ToList();
  bool alien=Sites.Any(s=>s.Holder==Id&&s.Items?.Any(i=>i.Owner!=null)==true);
  string list=string.Join(", ",lands.Select(l=>$"{l.where}: {l.n}"));
  Add($"{a.Name} передаёт тебе лагерь. Построек {list}.");
  return $"«Лагерь теперь твой. Построек {list}."+(alien?" Чужие вещи в ящиках верни хозяевам».":" Береги его».");
 }
}
