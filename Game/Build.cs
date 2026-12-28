using Legacy;
// Режим строительства: карта остаётся видна, выбранная соседняя клетка показывает будущую постройку.
partial class View {
 int plan;
 P aim;
 const int PlanLine=34;
 static int Sketch(string id)=>id=="bench"?2:9;
 public void OpenBuild(Village v,P? cell=null)=>aim=cell is P q?q+new P(-v.Player.X,-v.Player.Y):Village.Dir.Where(d=>v.Unsuited(v.Player+d)=="").Append(new(0,1)).First();
 int PanelX(Village v)=>(v.Player.X-X)*40<480?552:16;
 // Постройка на выбранной клетке — разобрать, иначе построить. Удача закрывает режим, чтобы повторный Enter ничего не сломал.
 (bool spent,bool close) Work(Village v){
  P q=v.Player+aim;bool done=v.BuiltAt(q)!=null?v.Raze(q):v.Build(Plans.All[plan].Id,q);
  return (done,done);
 }
 public (bool spent,bool close) BuildKey(Village v,int k){
  switch(k){
   case 27 or 66:return (false,true);
   case 13:return Work(v);
   case 78:return (v.Unheired(v.Player+aim)==""?v.TakeOver(v.Player+aim):v.Name(v.Player+aim),false);
   case 9:plan=(plan+1)%Plans.All.Length;break;
   case 87 or 38:aim=Village.Dir[0];break;
   case 65 or 37:aim=Village.Dir[1];break;
   case 68 or 39:aim=Village.Dir[2];break;
   case 83 or 40:aim=Village.Dir[3];break;
   default:if(k>=49&&k<49+Plans.All.Length)plan=k-49;break;
  }
  return (false,false);
 }
 int PlanAt(Village v,int x,int y)=>x>=PanelX(v)&&x<PanelX(v)+392&&y>=122&&y<122+Plans.All.Length*PlanLine&&v.BuiltAt(v.Player+aim)==null?(y-122)/PlanLine:-1;
 bool OnPanel(Village v,int x,int y)=>x>=PanelX(v)&&x<PanelX(v)+392&&y>=80&&y<356;
 public void BuildPoint(Village v,int x,int y){if(!OnPanel(v,x,y)&&Pick(x,y) is P q&&q.Dist(v.Player)==1)aim=q+new P(-v.Player.X,-v.Player.Y);}
 public (bool spent,bool close) BuildClick(Village v,int x,int y,bool right){
  if(right)return (false,true);
  if(PlanAt(v,x,y) is >=0 and int row)plan=row;
  else if(!OnPanel(v,x,y)&&Pick(x,y) is P q&&q.Dist(v.Player)==1){BuildPoint(v,x,y);return Work(v);}
  return (false,false);
 }
 void DrawBuild(Village v){
  P cell=v.Player+aim;var site=v.BuiltAt(cell);var chosen=site?.Plan??Plans.All[plan];
  string why=site!=null?v.Unrazable(cell):v.Unbuildable(chosen,cell);int x=(cell.X-X)*40,y=64+(cell.Y-Y)*40,left=PanelX(v);
  foreach(var d in Village.Dir)Frame((v.Player.X+d.X-X)*40,64+(v.Player.Y+d.Y-Y)*40,40,40,Edge);
  if(site==null&&why=="")ObjectTile(x,y,Sketch(chosen.Id));
  Frame(x,y,40,40,why==""?Green:Red);
  R(left+4,84,392,276,0x111519);R(left,80,392,276,Ink);Frame(left,80,392,276,Gold);
  Text(left+16,90,site!=null?"Разборка":"Строительство",18,Gold);
  if(site!=null){Text(left+16,129,Village.Label(site),16,Paper);if(site.Holder!=v.Id&&v.Ownerless(site)){Text(left+16,160,"N",16,Gold);Text(left+40,160,v.Unheired(cell) is var bar&&bar!=""?bar:"Унаследовать лагерь   ·   1 ход",16,bar==""?Green:Muted);}
   if(site.Holder==v.Id){Text(left+16,160,"N",16,Gold);Text(left+40,160,"Метка на карте: "+(Village.NextMark(site) is string next?"«"+next+"»":"убрать"),16,Muted);}}
  else for(int i=0;i<Plans.All.Length;i++){
   int row=122+i*PlanLine;
   if(i==plan){R(left+8,row,376,PlanLine-4,Edge);R(left+8,row,3,PlanLine-4,Gold);}
   Text(left+18,row+6,(i+1).ToString(),16,Gold);Text(left+44,row+6,Plans.All[i].Name,16,i==plan?Paper:Muted);
   Text(left+280,row+6,"доски "+Plans.All[i].Boards,16,v.World.Hero.Count(Items.Board)>=Plans.All[i].Boards?Green:Red);
  }
  int line=200;void Fact(string name,string text){Text(left+16,line,name,16,Muted);line=Wrap(left+140,line,text,240,16,Paper)+3;}
  Fact("Место",v.Describe(cell).Split(" · ")[0]);
  Fact("При себе","доски "+v.World.Hero.Count(Items.Board));
  Fact("Вернётся","доски "+chosen.Back+(site==null?" при разборке":""));
  if(site!=null&&site.Life!=v.Id)Fact("Строил",v.Who(site.Life));
  R(left+16,line+6,360,1,Edge);
  if(why=="")Text(left+16,line+16,(site!=null?"Разобрать":"Построить")+"   ·   1 ход",18,Green);else Wrap(left+16,line+16,why,360,16,Red);
  R(0,704,960,96,Ink);
  Text(23,717,chosen.Name+"   ·   "+chosen.Text,18,Paper,918);
  Text(23,757,"Стрелки   Место      "+(site==null?"Tab   Что строить      ":site.Holder==v.Id?"N   Метка      ":v.Unheired(cell)==""?"N   Унаследовать      ":"")+"Enter или щелчок   "+(site!=null?"Разобрать":"Построить")+"      Esc   Отмена",16,Green,920);
 }
}
