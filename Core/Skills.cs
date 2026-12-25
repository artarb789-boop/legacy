namespace Legacy;
// Характеристики даны герою от рождения и не растут от работы. 8 — обычный человек, от этого числа считаются все поправки.
public sealed class Stats {
 public int Strength {get;set;}=8;
 public int Dexterity {get;set;}=8;
 public int Intelligence {get;set;}=8;
 public int Perception {get;set;}=8;
}
// Навык одной жизни. Практика даёт умение, теория только ускоряет обучение.
public sealed class Progress {
 public const int Max=10;
 public int Theory {get;set;}
 public int Study {get;set;}
 public int Practice {get;set;}
 public int Exp {get;set;}
 // Опыт для перехода с этого уровня на следующий.
 public static int Need(int level)=>10*(level+1);
 // Дело выше своего потолка ничему не учит. Возвращает число новых уровней.
 // boost — на сколько процентов опережающая теория ускоряет опыт. Округление вверх, чтобы малая прибавка не пропадала.
 public int Train(int exp,int cap,int boost=50){
  cap=Math.Min(cap,Max);
  if(exp<=0||Practice>=cap)return 0;
  if(Theory>Practice)exp+=(exp*boost+99)/100;
  int was=Practice;Exp+=exp;
  while(Practice<cap&&Exp>=Need(Practice)){Exp-=Need(Practice);Practice++;}
  if(Practice>=cap)Exp=0;
  if(Theory<Practice){Theory=Practice;Study=0;}
  return Practice-was;
 }
 // Книги и наставники появятся отдельной задачей. Практику теория не повышает.
 public int Learn(int exp){
  if(exp<=0||Theory>=Max)return 0;
  int was=Theory;Study+=exp;
  while(Theory<Max&&Study>=Need(Theory)){Study-=Need(Theory);Theory++;}
  if(Theory>=Max)Study=0;
  return Theory-was;
 }
}
// Deed — дело, которое учит. Exp — опыт за него, Cap — до какого уровня оно учит, Perks — что даёт уровень практики.
public sealed record SkillInfo(string Id,string Name,string Deed,int Exp,int Cap,params (int Level,string Text)[] Perks);
public static class Skills {
 public const string Mining="mining",Smithing="smithing",Woodcutting="woodcutting",Carpentry="carpentry",Athletics="athletics",Melee="melee",Dodge="dodge",Trading="trading",Aid="aid";
 // Баланс для плейтеста. ID попадают в сохранения, менять их нельзя.
 public static readonly SkillInfo[] All=[
  new(Mining,"Горное дело","за руду",10,2),
  new(Smithing,"Кузнечное дело","за ковку",10,2,(1,"добротные топоры")),
  new(Woodcutting,"Лесозаготовка","за дерево",5,3,(1,"дерево даёт 2 древесины")),
  new(Carpentry,"Плотницкое дело","за изделие или настил",4,3,(1,"3 доски из древесины")),
  new(Athletics,"Атлетика","за полную ношу у реки",10,2,(1,"груз +1"),(2,"груз +2")),
  new(Melee,"Ближний бой","за побеждённого зверя",10,2,(1,"урон +1"),(2,"урон +2")),
  new(Dodge,"Уклонение","за пережитое нападение зверя",5,2,(1,"уклонение +10%"),(2,"уклонение +20%")),
  new(Trading,"Торговля","новый товар от 5 монет",5,2,(1,"вещи от 8 монет: -1"),(2,"вещи от 8 монет: -2")),
  new(Aid,"Первая помощь","за перевязанную рану",10,2,(1,"перевязь лечит 3"),(2,"перевязь лечит 4"))];
 public static SkillInfo Info(string id)=>All.First(s=>s.Id==id);
}
