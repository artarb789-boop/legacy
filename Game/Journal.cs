using Legacy;
// Журнал: выбор цели, заказы, метки лагерей и вещи с историей.
partial class View {
 int aimed;
 const int AimTop=184,AimLine=30;
 public void OpenJournal(Village v){aimed=Math.Max(0,v.Aims.FindIndex(a=>a.Id==(v.Chosen??"bell")));}
 // Возвращает (изменился выбор — сохранить мир, закрыть окно).
 public (bool spent,bool close) JournalKey(Village v,int k){
  int n=v.Aims.Count;
  switch(k){
   case 27 or 74:return (false,true);
   case 13:return (v.Track(v.Aims[aimed].Id),false);
   case 87 or 38:aimed=(aimed+n-1)%n;break;
   case 83 or 40:aimed=(aimed+1)%n;break;
   default:if(k>=49&&k<49+n){aimed=k-49;return (v.Track(v.Aims[aimed].Id),false);}break;
  }
  return (false,false);
 }
 public (bool spent,bool close) JournalClick(Village v,int x,int y,bool right){
  if(right||x<244||x>1036||y<93||y>703)return (false,!right);
  int at=(y-AimTop)/AimLine;if(y<AimTop||at>=v.Aims.Count)return (false,false);
  aimed=at;return (v.Track(v.Aims[at].Id),false);
 }
 // Клавиша, которой соответствует надпись на панели. 0 — надписи там нет.
 public static int Button(int x,int y)=>y is >=14 and <48?x is >=980 and <1090?77:x is >=1094 and <1230?112:0:
  y is >=294 and <414&&x>=980?74:y is >=732 and <757?x is >=980 and <1100?73:x is >=1106 and <1230?67:0:y is >=757 and <788?x is >=980 and <1100?75:x is >=1106 and <1230?76:0:0;
 void DrawJournal(Village v){
  Text(284,162,"ЦЕЛЬ",14,Gold);var list=v.Aims;string now=v.Chosen??"bell";
  for(int i=0;i<list.Count;i++){
   int y=AimTop+i*AimLine;var a=list[i];bool on=a.Id==now;
   if(i==aimed){R(276,y,720,AimLine-2,Edge);R(276,y,3,AimLine-2,Gold);}
   Text(284,y+4,(i+1).ToString(),16,Gold);Text(312,y+4,a.Name,16,a.Reason==""?Paper:Muted);if(on)Text(500,y+4,"выбрано",16,Green);
   else if(a.Reason!="")Text(500,y+4,a.Reason,16,Muted,490);
  }
  int line=Wrap(284,AimTop+list.Count*AimLine+6,v.Goal,704,16,Paper)+8;
  void Part(string title,List<string> rows,string none,int most){
   R(284,line,704,1,Edge);Text(284,line+8,title,14,Gold);line+=30;
   if(rows.Count==0){Text(284,line,none,16,Muted,704);line+=22;}
   foreach(var s in rows.Take(most))line=Wrap(284,line,s,704,16,Paper)+2;
   if(rows.Count>most){Text(284,line,"Ещё: "+(rows.Count-most),14,Muted);line+=18;}
   line+=6;
  }
  Part("ЗАКАЗЫ",v.Duties,"Принятых заказов нет.",2);
  Part("МЕТКИ",v.Landmarks,"Меток нет. Их ставят на свои постройки.",3);
  Part("ВЕЩИ С ИСТОРИЕЙ",v.Keepsakes,"Их пока нет. Историю получают созданные топоры и дубинки.",line>500?1:2);
  Text(284,656,"Стрелки, цифры или щелчок   Выбор      Enter   Отслеживать      Esc   Закрыть",16,Green);
 }
}
