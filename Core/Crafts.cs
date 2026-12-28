namespace Legacy;
// Рецепт. Station — клетка рабочего места или '\0', Tool — вещь, которая нужна при себе и не тратится.
// Умелый мастер (навык от Skilled) получает Best вещей качества Fine.
public sealed record Recipe(string Id,string Item,string Skill,string Input,int Cost,int Count,int Best,int Fine,string Ready,string Difference,char Station='\0',string Place="",string Tool="",bool Teaches=true){
 public const int Skilled=1;
 public bool Master(Life who)=>who.Level(Skill)>=Skilled;
 public int Amount(Life who)=>Master(who)?Best:Count;
 public int Quality(Life who)=>Master(who)?Fine:0;
 // Груз после работы в половинах места: материал уходит раньше, чем появляется изделие. stored — сколько материала взято из ящика.
 public int After(Life who,int stored=0){
  var item=Items.Info(Item);
  return who.Used-(Cost-stored)*Items.Info(Input).Weight+(Amount(who)-(item.Tool&&who.Count(Item)==0?1:0))*item.Weight;
 }
}
public static class Crafts {
 // Баланс для плейтеста.
 public static readonly Recipe[] All=[
  new("axe",Items.Axe,Skills.Smithing,Items.Ore,1,1,1,1,"готов","С уровнем 1 выходит добротный топор.",'F',"горн в кузнице"),
  new("boards",Items.Board,Skills.Carpentry,Items.Wood,1,2,3,0,"готовы","С уровнем 1 из древесины выходят 3 доски, а не 2.",'W',"распилочный стол на лесопилке"),
  new("club",Items.Club,Skills.Carpentry,Items.Wood,2,1,1,0,"готова","На дубинку уровень не влияет.",Tool:Items.Axe),
  new("bandage",Items.Bandage,Skills.Aid,Items.Cloth,1,2,2,0,"готова","Навык растёт от лечения раны, а не от шитья.",Teaches:false)];
 public static Recipe Get(string id)=>All.First(r=>r.Id==id);
}
