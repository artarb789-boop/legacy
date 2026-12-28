using Legacy;
// Экран создания героя. Хранит только выбор: мир меняется после подтверждения.
sealed class Creation {
 public static readonly int[] Rows=[Origins.Professions.Length,Origins.Backgrounds.Length,Origins.TraitSets.Length,Origins.Natures.Length];
 public readonly int[] Row=new int[4];
 public int Column;
 // Откуда открыт экран: first, life, dead или reset.
 public string From="first",Name="";
 public Build Build=>new(Origins.Professions[Row[0]].Id,Origins.Backgrounds[Row[1]].Id,Origins.TraitSets[Row[2]]){Nature=Origins.Natures[Row[3]].Id};
 public void Move(int dx,int dy){
  Column=(Column+dx+4)%4;
  Row[Column]=(Row[Column]+dy+Rows[Column])%Rows[Column];
 }
 public void Pick(int column,int row){Column=column;Row[column]=row;}
}
partial class View {
 public Creation Creation=new();
 static readonly int[] Left=[284,416,614,802,996];
 static int RowHeight(int column)=>column==2?50:34;
 // Что под курсором: клетка выбора, кнопка (−1, 0) или ничего.
 public (int column,int row)? PickCreation(int x,int y){
  if(x>=284&&x<564&&y>=596&&y<636)return (-1,0);
  int c=Array.FindLastIndex(Left,l=>x>=l-8),r=(y-196)/RowHeight(Math.Clamp(c,0,3));
  return c is >=0 and <4&&y>=196&&r<Creation.Rows[c]?(c,r):null;
 }
 static string Traits(string[] set)=>set.Length==0?"Без черт":string.Join(", ",set.Select(id=>Origins.Traits.First(t=>t.Id==id).Name));
 static string About(string? skill,string text)=>skill==null?"без бонуса":Skills.Info(skill).Name+", "+text;
 void Create(){
  var c=Creation;var build=c.Build;
  string[] heads=["ПРОФЕССИЯ","ПРЕДЫСТОРИЯ","ЧЕРТЫ","СКЛАД"];
  for(int k=0;k<4;k++){
   int x=Left[k],w=Left[k+1]-x-12,h=RowHeight(k);
   Text(x,170,heads[k],14,k==c.Column?Gold:Muted);
   for(int r=0;r<Creation.Rows[k];r++){
    int y=196+r*h;bool on=c.Row[k]==r;
    if(on)Frame(x-8,y,w+12,h-4,k==c.Column?Gold:Edge);
    int col=on?Paper:Muted;
    if(k==2&&r>0){var set=Origins.TraitSets[r];Text(x,y+3,Traits([set[0]]),16,col,w);Text(x,y+22,Traits([set[1]]),16,col,w);}
    else Text(x,y+3,k==0?Origins.Professions[r].Name:k==1?Origins.Backgrounds[r].Name:k==3?Origins.Natures[r].Name:"Без черт",16,col,w);
   }
  }
  // Итог считает тот же код, который начнёт жизнь.
  var life=new Life();life.Begin(build);
  var job=Origins.Professions[c.Row[0]];var past=Origins.Backgrounds[c.Row[1]];
  R(284,384,712,1,Edge);Text(284,390,"ИТОГ",14,Gold);
  var nature=Origins.Natures[c.Row[3]];
  Text(284,410,job.Name+": "+About(job.Skill,"практика 1 и теория 1")+".",16,Paper,720);
  Text(284,432,past.Story+(past.Skill==null?"":" "+About(past.Skill,"теория +1")+"."),16,Paper,720);
  Text(284,454,nature.Name+": "+nature.Effect+".",16,Paper,720);
  int line=476;
  if(build.Traits.Length==0){Text(284,line,"Черт нет.",16);line+=22;}
  foreach(var id in build.Traits){var t=Origins.Traits.First(t=>t.Id==id);Text(284,line,t.Name+": "+t.Effect+".",16,t.Good?Green:Red,720);line+=22;}
  string skills=string.Join("   ·   ",life.Skills.Select(s=>$"{Skills.Info(s.Key).Name} {s.Value.Practice} / {s.Value.Theory}"));
  Text(284,526,$"На старте: груз {life.Load}"+(skills==""?". Навыки появятся от дела.":"   ·   "+skills),16,Gold,720);
  Text(284,552,"Числа навыка: практика / теория. Любое ремесло доступно каждому герою.",16,Muted,720);
  Frame(284,596,280,40,Gold);Text(304,605,"Начать жизнь   ·   Enter",18,Gold);
  Text(284,656,(c.From=="first"?"Esc   Выйти":"Esc   Назад")+"        Стрелки, WASD или мышь   Выбор",16,Green);
 }
}
