namespace Legacy;
// Износ и починка. Изнашивает только удар по зверю, срубленное дерево и работа инструментом.
public sealed partial class Village {
 const int Alarm=5;
 // Один удар или одна работа. Сломанная вещь остаётся в сумке.
 void Erode(string id){
  var hero=World.Hero;if(hero.Working(id) is not Stack s||s.Full==0)return;
  bool held=hero.Hand==id;string name=Items.Title(id,s.Quality);int left=s.Left-1;
  hero.Reset(s,s.Wear+1);
  if(left==0)Add($"{name}: прочность кончилась, вещь сломана."+(held&&hero.Hand==null?$" В руке: {Weapon.ToLower()}.":"")+" Починка: I, у горна или у Брана.");
  else if(left==Alarm)Add($"{name}: осталось {Alarm} ударов или работ. Починка: I, у горна или у Брана.");
 }
 // Износ после своей починки. Добротную вещь новичок поднимает только до половины.
 public int Remedy(Stack s)=>s.Quality==0||World.Hero.Level(Skills.Smithing)>=Recipe.Skilled?0:s.Full-s.Full/2;
 // Бран чинит полностью. Цена не ниже того, на сколько вещь подорожает у любого торговца.
 public static int Fee(Stack s)=>s.Full==0||s.Wear==0?0:Math.Max(1,(Market.All.Where(t=>t.Id==s.Id&&t.Quality==s.Quality).Max(t=>t.Buys)*Math.Min(s.Wear,s.Full)+s.Full-1)/s.Full);
 // Почему починить нельзя. smith — чинит Бран, иначе сам герой у горна. Пустая строка — можно.
 public string Unfixed(Stack s,bool smith){
  var hero=World.Hero;
  if(HP<=0)return "Герой погиб.";
  if(s.Full==0||s.Wear==0)return "Чинить нечего.";
  if(hero.Count(s.Id,s.Quality,s.Wear,s.Owner,s.Past)==0)return "Вещи нет при себе.";
  if(smith){
   if(!Folks.Any(a=>a.Role=="smith"&&Near(a)))return "Подойди к Брану.";
   if(s.Owner=="smith")return "Это вещь Брана.";
   if(Owed(Folks.First(a=>a.Role=="smith"&&Near(a))) is var owed&&owed!=""&&Refusal=="")return owed;
   return Refusal!=""?Refusal:hero.Money<Fee(s)?$"Не хватает монет: нужно {Fee(s)}.":"";
  }
  // Дерево чинят и на своём верстаке, железо — только у горна.
  if(!Beside('F')&&!(s.Info.Mend==Items.Wood&&Bench))return s.Info.Mend==Items.Wood?"Встань вплотную к горну или верстаку.":"Встань вплотную к горну.";
  if(s.Wear<=Remedy(s))return "Выше половины нужен навык 1.";
  return hero.Count(s.Info.Mend)==0?"Нужен материал: "+Items.Info(s.Info.Mend).Name.ToLower()+".":"";
 }
 // Цена и итог одной строкой, до подтверждения.
 public string Quote(Stack s,bool smith)=>$"1 ход, {(smith?"монет "+Fee(s):Items.Info(s.Info.Mend).Name.ToLower()+" 1")}, {Items.Share(s.Id,s.Quality,s.Wear)}% → {Items.Share(s.Id,s.Quality,smith?0:Remedy(s))}%";
 public bool Mend(string id,int quality,int wear,bool smith,string? owner=null,Tale? tale=null){
  var hero=World.Hero;
  // Выбор мог устареть: без точного совпадения отказ до любых расходов.
  if(hero.Items.FirstOrDefault(x=>x.Same(id,quality,wear,owner,tale))?.Part(1) is not Stack s){Add(HP<=0?"Герой погиб.":"Вещи нет при себе.");return false;}
  if(Unfixed(s,smith) is var why&&why!=""){Add(why);return false;}
  int fee=Fee(s);
  if(smith){hero.Money-=fee;Folks.First(a=>a.Role=="smith"&&Near(a)).Shop!.Money+=fee;}
  else hero.Spend(s.Info.Mend,1);
  hero.Reset(s,smith?0:Remedy(s),Chronicle(s.Tale,"mended",smith?"smith":null));
  Add($"Починено: {Items.Title(id,quality,smith?0:Remedy(s)).ToLower()}. "+(smith?$"Отдано {fee}. Монет: {hero.Money}.":Burden));
  // Своя серьёзная починка учит, как и ковка. Мелкая правка — нет.
  if(!smith&&s.Left*2<=s.Full)Practice(Beside('F')?Skills.Smithing:Skills.Carpentry);
  Advance();return true;
 }
 // Самая изношенная вещь, которую можно показать кузнецу.
 [System.Text.Json.Serialization.JsonIgnore] public Stack? Shabby=>World.Hero.Items.Where(s=>s.Full>0&&s.Wear>0&&s.Owner!="smith").OrderBy(s=>Items.Share(s.Id,s.Quality,s.Wear)).ThenByDescending(s=>s.Quality).FirstOrDefault();
}
