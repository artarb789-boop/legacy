using Legacy;
partial class View {
 int recipe;
 string made="";
 const int CraftTop=184,CraftLine=34,MakeTop=560,SiteTop=602;
 // Окно, которое просит открыть выбранный пункт меню.
 public string Request="";
 public void OpenCraft(Village v,char station='\0'){
  made="";
  int at=Array.FindIndex(Crafts.All,r=>r.Station!='\0'&&(station!='\0'?r.Station==station:v.Beside(r.Station)));
  recipe=Math.Max(0,at);
 }
 bool MakeIt(Village v){
  var r=Crafts.All[recipe];made="";
  if(v.Block(r)!=""||!v.Craft(r.Id))return false;
  int from=v.Journal.FindLastIndex(l=>l.Contains(" "+r.Ready+"."));
  made=from<0?"":string.Join(" ",v.Journal.Skip(from).Take(2));return true;
 }
 public (bool spent,bool close) CraftKey(Village v,int k){
  switch(k){
   case 27 or 67:return (false,true);
   case 13:return (MakeIt(v),false);
   case 66:OpenBuild(v);Request="build";break;
   case 87 or 38:recipe=(recipe+Crafts.All.Length-1)%Crafts.All.Length;made="";break;
   case 83 or 40:recipe=(recipe+1)%Crafts.All.Length;made="";break;
  }
  return (false,false);
 }
 public (bool spent,bool close) CraftClick(Village v,int x,int y,bool right){
  if(x<244||x>1036||y<93||y>703)return (false,!right);
  int at=(y-CraftTop)/CraftLine;
  if(y>=CraftTop&&at<Crafts.All.Length&&x<500){recipe=at;made="";}
  else if(!right&&x<500&&y>=SiteTop&&y<SiteTop+CraftLine-4){OpenBuild(v);Request="build";}
  else if(!right&&x>=520&&y>=MakeTop&&y<MakeTop+34)return (MakeIt(v),false);
  return (false,false);
 }
 void DrawCraft(Village v){
  var hero=v.World.Hero;
  Text(284,160,"РЕЦЕПТЫ",14,Gold);R(506,162,1,470,Edge);
  for(int i=0;i<Crafts.All.Length;i++){
   var c=Crafts.All[i];int y=CraftTop+i*CraftLine;bool can=v.Block(c)=="";
   if(i==recipe){R(276,y,220,CraftLine-4,Edge);R(276,y,3,CraftLine-4,Gold);}
   Text(284,y+6,Items.Info(c.Item).Name,16,i==recipe?Paper:Muted);
   Text(400,y+7,can?"можно":"",14,Green);
  }
  R(276,SiteTop,220,CraftLine-4,Edge);Text(284,SiteTop+6,"B",16,Gold);Text(308,SiteTop+6,"Строительство",16,Paper);
  var r=Crafts.All[recipe];int n=r.Amount(hero),q=r.Quality(hero),line=160;string why=v.Block(r);
  Text(528,line,Items.Title(r.Item,q)+" ×"+n,18,Gold);
  line=Wrap(528,line+28,Items.About(r.Item,q),470,16,Muted)+12;
  void Fact(string name,string text,int color){Text(528,line,name,16,Muted);line=Wrap(650,line,text,350,16,color)+8;}
  int have=hero.Count(r.Input);
  Fact("Расход",$"{Items.Info(r.Input).Name.ToLower()} {r.Cost}, при себе {have}",have>=r.Cost?Paper:Red);
  Fact("Место",r.Station=='\0'?"любое":r.Place,r.Station=='\0'||v.Beside(r.Station)?Paper:Red);
  Fact("Инструмент",r.Tool==""?(r.Station=='\0'?"не нужен":"есть на месте"):Items.Info(r.Tool).Name.ToLower()+(hero.Working(r.Tool)!=null?", при себе":hero.Count(r.Tool)>0?", сломан":", нет при себе"),r.Tool==""||hero.Working(r.Tool)!=null?Paper:Red);
  Fact("Навык",Skills.Info(r.Skill).Name+", уровень "+hero.Level(r.Skill),Paper);
  Fact("Разница",r.Difference,r.Master(hero)&&(r.Best>r.Count||r.Fine>0)?Green:Paper);
  Fact("Груз",$"{Items.Places(hero.Used)} из {v.Room}"+(have>=r.Cost?$", после работы {Items.Places(r.After(hero))}":""),Paper);
  if(made!="")Wrap(528,line+6,made,470,16,Green);
  if(why=="")R(520,MakeTop,476,34,Edge);
  if(why=="")Text(528,MakeTop+7,"Изготовить",18,Paper);else Wrap(528,MakeTop+7,why,470,16,Red);
  if(why=="")Text(930,MakeTop+9,"1 ход",16,Green);
  Text(284,656,"Стрелки   Выбор      Enter   Изготовить      Esc   Закрыть",16,Green);
 }
}
