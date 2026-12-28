using Legacy;
partial class View {
 Being? partner;
 string speech="";
 int answer;
 const int AnswerTop=390;
 // Когда ответов много, строки плотнее, чтобы не закрыть подсказку.
 static int AnswerLine(int count)=>Math.Min(36,258/count);
 public Being? Partner=>partner;
 // Приветствие может отметить воспоминание рассказанным, поэтому после открытия мир сохраняют.
 public void OpenTalk(Village v,Being a){partner=a;speech=v.Greet(a);answer=0;}
 (bool spent,bool close) Reply(Village v){
  var list=v.Replies(partner!);answer=Math.Clamp(answer,0,list.Count-1);var r=list[answer];
  if(r.Id==Village.Leave)return (false,true);
  if(r.Id=="shop"&&r.Ready){OpenTrade(partner!);Request="trade";return (false,true);}
  var (line,spent)=v.Say(partner!,r.Id);if(line!="")speech=line;
  answer=Math.Clamp(answer,0,v.Replies(partner!).Count-1);return (spent,false);
 }
 public (bool spent,bool close) TalkKey(Village v,int k){
  int n=v.Replies(partner!).Count,digit=k is >=49 and <=57?k-49:k is >=97 and <=105?k-97:-1;
  if(digit>=0){if(digit>=n)return (false,false);answer=digit;return Reply(v);}
  switch(k){
   case 27:return (false,true);
   case 13:return Reply(v);
   case 87 or 38:answer=(answer+n-1)%n;break;
   case 83 or 40:answer=(answer+1)%n;break;
  }
  return (false,false);
 }
 public (bool spent,bool close) TalkClick(Village v,int x,int y,bool right){
  if(x<244||x>1036||y<93||y>703)return (false,!right);
  int at=(y-AnswerTop)/AnswerLine(v.Replies(partner!).Count);
  if(right||y<AnswerTop||at>=v.Replies(partner!).Count)return (false,false);
  answer=at;return Reply(v);
 }
 static string Trade(Village v,Being a)=>a.Role switch{"smith"=>"кузнец","guard"=>"стражник","sawyer"=>"мастер лесопилки","old"=>"прежний герой",_=>"травница"};
 void DrawTalk(Village v){
  var a=partner!;Text(284,160,char.ToUpper(Trade(v,a)[0])+Trade(v,a)[1..]+(a.Role=="old"?", "+v.World.Lives[a.Old].Job.ToLower():""),16,Muted,700);
  Wrap(284,200,speech,700,18,Paper);
  R(284,374,704,1,Edge);
  var list=v.Replies(a);answer=Math.Clamp(answer,0,list.Count-1);
  int line=AnswerLine(list.Count),pad=(line-22)/2;
  for(int i=0;i<list.Count;i++){
   var r=list[i];int y=AnswerTop+i*line;
   if(i==answer){R(276,y,720,line-Math.Min(4,pad),Edge);R(276,y,3,line-Math.Min(4,pad),Gold);}
   Text(284,y+pad,(i+1).ToString(),16,Gold);Text(312,y+pad,r.Text,16,r.Ready?Paper:Muted,320);
   if(r.Deed||!r.Ready)Text(640,y+pad,r.Ready?"1 ход"+(r.Terms==""?"":" · "+r.Terms):r.Reason,16,r.Ready?Green:Red,350);
  }
  Text(284,656,"Цифры или стрелки   Выбор      Enter   Ответить      Esc   Уйти",16,Green);
 }
}
