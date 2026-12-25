namespace Legacy;
// Профессия — прежний опыт, предыстория — знания, черта — постоянная особенность. ID попадают в сохранения, менять их нельзя.
public sealed record Profession(string Id,string Name,string? Skill=null);
public sealed record Background(string Id,string Name,string Story,string? Skill=null);
// Opposite — черта, с которой эту взять нельзя. Boost — поправка к ускорению от теории в процентах.
public sealed record Trait(string Id,string Name,string Effect,bool Good,string Opposite,int Load=0,int Boost=0);
// Склад — от рождения разные характеристики. Каждое достоинство чем-то оплачено.
public sealed record Nature(string Id,string Name,string Effect,int Strength=8,int Dexterity=8,int Intelligence=8,int Perception=8){
 public Stats Stats()=>new(){Strength=Strength,Dexterity=Dexterity,Intelligence=Intelligence,Perception=Perception};
}
public static class Origins {
 public const string Wanderer="wanderer",Unknown="unknown";
 public const string StrongBack="strong_back",WeakBack="weak_back",QuickLearner="quick_learner",SlowLearner="slow_learner";
 public static readonly Profession[] Professions=[
  new(Wanderer,"Странник"),new("miner","Шахтёр",Skills.Mining),new("smith","Кузнец",Skills.Smithing),
  new("woodcutter","Лесоруб",Skills.Woodcutting),new("carpenter","Плотник",Skills.Carpentry)];
 public static readonly Background[] Backgrounds=[
  new(Unknown,"Без прошлого","О прежних годах герой не рассказывает."),
  new("sawmill","Детство у лесопилки","Доски и пилы знакомы с малых лет.",Skills.Carpentry),
  new("smithy","Помощь в кузнице","Годы у чужого горна не прошли даром.",Skills.Smithing),
  new("mining_town","Шахтёрский посёлок","О руде там говорили за каждым столом.",Skills.Mining)];
 public static readonly Trait[] Traits=[
  new(StrongBack,"Крепкая спина","груз +1",true,WeakBack,Load:1),
  new(QuickLearner,"Способный ученик","теория ускоряет опыт в 2 раза, а не в 1,5",true,SlowLearner,Boost:50),
  new(WeakBack,"Слабая спина","груз -1",false,StrongBack,Load:-1),
  new(SlowLearner,"Медленно учится","теория ускоряет опыт в 1,25 раза, а не в 1,5",false,QuickLearner,Boost:-25)];
 public const string Even="even";
 // Баланс для плейтеста.
 public static readonly Nature[] Natures=[
  new(Even,"Обычный","все характеристики по 8"),
  new("strong","Силач","груз +1, но зверя замечает на 2 клетки позже",Strength:10,Perception:6),
  new("nimble","Ловкач","уклонение 20%, но груз -1",Dexterity:12,Strength:6),
  new("keen","Следопыт","замечает зверя на 4 клетки раньше, теория ускоряет опыт слабее",Perception:12,Intelligence:6),
  new("bookish","Книжник","теория ускоряет опыт вдвое сильнее, но груз -1",Intelligence:13,Strength:6)];
 // Без черт либо одна хорошая и одна плохая, но не противоположные.
 public static bool Allowed(IReadOnlyCollection<string> ids){
  if(ids.Count==0)return true;
  var set=Traits.Where(t=>ids.Contains(t.Id)).ToArray();
  return ids.Count==2&&set.Length==2&&set[0].Good!=set[1].Good&&set[0].Opposite!=set[1].Id;
 }
 // Все допустимые наборы для экрана создания.
 public static readonly string[][] TraitSets=[[],..from a in Traits from b in Traits where a.Good&&!b.Good&&Allowed([a.Id,b.Id]) select new[]{a.Id,b.Id}];
}
// Выбор на экране создания. Пока жизнь не начата, мир о нём не знает.
public sealed record Build(string Profession=Origins.Wanderer,string Background=Origins.Unknown,params string[] Traits){
 public string Nature {get;init;}=Origins.Even;
 public bool Valid=>Origins.Professions.Any(p=>p.Id==Profession)&&Origins.Backgrounds.Any(b=>b.Id==Background)&&Origins.Allowed(Traits)&&Origins.Natures.Any(n=>n.Id==Nature);
}
