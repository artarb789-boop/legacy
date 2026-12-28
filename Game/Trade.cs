using Legacy;
partial class View {
 // Позиция в общем списке: сначала вещи героя, затем товары торговца.
 int lot,amount=1;
 string bargain="";
 const int LotTop=218,LotLine=28,LotSize=6,CountTop=468,DealTop=590;
 public void OpenTrade(Being a){partner=a;lot=0;amount=1;bargain="";}
 // Что можно продать и купить: сторона, предмет, качество, количество.
 static List<(bool buy,Stack s)> Lots(Village v,Being a){
  IEnumerable<Stack> Order(IEnumerable<Stack> l)=>l.OrderBy(s=>Items.Order(s.Id)).ThenByDescending(s=>s.Quality).ThenBy(s=>s.Wear).ThenBy(s=>s.Owner);
  return [..Order(v.World.Hero.Items).Where(s=>v.Price(a,false,s.Id,s.Quality,s.Wear)>0).Select(s=>(false,s)),
   ..Order(a.Shop?.Goods??[]).Where(s=>v.Price(a,true,s.Id,s.Quality,s.Wear)>0).Select(s=>(true,s))];
 }
 (bool buy,Stack s)? Lot(Village v){
  var list=Lots(v,partner!);if(list.Count==0)return null;
  lot=Math.Clamp(lot,0,list.Count-1);amount=Math.Clamp(amount,1,Math.Max(1,list[lot].s.Count));return list[lot];
 }
 void All(Village v){if(Lot(v) is var (buy,s))amount=Math.Max(1,v.Most(partner!,buy,s.Id,s.Quality,s.Wear,s.Owner,s.Past));}
 bool Strike(Village v){
  bargain="";if(Lot(v) is not var (buy,s)||!v.Deal(partner!,buy,s.Id,s.Quality,amount,s.Wear,s.Owner,s.Past))return false;
  bargain=v.Journal.Last(l=>l.StartsWith("Куплено")||l.StartsWith("Продано"));amount=1;return true;
 }
 public (bool spent,bool close) TradeKey(Village v,int k){
  switch(k){
   case 27:return (false,true);
   case 13:return (Strike(v),false);
   case 32:All(v);break;
   case 87 or 38:lot=Math.Max(0,lot-1);amount=1;bargain="";break;
   case 83 or 40:lot++;amount=1;bargain="";break;
   case 65 or 37:amount--;break;
   case 68 or 39:amount++;break;
  }
  Lot(v);return (false,false);
 }
 public (bool spent,bool close) TradeClick(Village v,int x,int y,bool right){
  if(x<244||x>1036||y<93||y>703)return (false,!right);
  if(right)return (false,false);
  int at=(y-LotTop)/LotLine;
  if(y>=LotTop&&at<LotSize){
   var list=Lots(v,partner!);bool buy=x>=640;int first=list.FindIndex(l=>l.buy==buy);
   if(first>=0&&first+at<list.Count&&list[first+at].buy==buy){lot=first+at;amount=1;bargain="";}
  }else if(y>=CountTop&&y<CountTop+30){
   if(x>=400&&x<440)amount--;else if(x>=500&&x<540)amount++;else if(x>=560&&x<640)All(v);
  }else if(y>=DealTop&&y<DealTop+32)return (Strike(v),false);
  Lot(v);return (false,false);
 }
 void DrawTrade(Village v){
  var a=partner!;var hero=v.World.Hero;var pick=Lot(v);var list=Lots(v,a);
  Text(284,160,$"Твои монеты {hero.Money}",18,Gold);Text(652,160,$"Монеты торговца {a.Shop?.Money??0}",18,Gold);
  Text(284,192,"ПРОДАТЬ",14,Gold);Text(652,192,"КУПИТЬ",14,Gold);R(640,196,1,190,Edge);
  for(int side=0;side<2;side++){
   var part=list.Where(l=>l.buy==(side==1)).Take(LotSize).ToList();int left=side==0?284:652;
   for(int i=0;i<part.Count;i++){
    var (buy,s)=part[i];int y=LotTop+i*LotLine;bool on=pick is var (b,p)&&b==buy&&p==s;
    if(on){R(left-8,y,348,LotLine-2,Edge);R(left-8,y,3,LotLine-2,Gold);}
    Text(left,y+4,$"{s.Title} ×{s.Count}{(!buy&&s.Info.Slot is not ("" or Items.InHand)&&hero.Slot(s.Info.Slot)==s.Id?" · надето":"")}",16,s.Owner!=null?Red:on?Paper:Muted,230);Text(left+240,y+4,"по "+v.Price(a,buy,s.Id,s.Quality,s.Wear),16,on?Gold:Muted,96);
   }
   if(part.Count==0)Text(left,LotTop+4,side==0?"Нечего предложить":"Пусто",16,Muted);
  }
  R(284,398,704,1,Edge);
  string closed=v.Closed(a);
  if(pick is var (want,t)&&closed==""){
   int price=v.Price(a,want,t.Id,t.Quality,t.Wear),sum=price*amount;string why=v.Bar(a,want,t.Id,t.Quality,amount,t.Wear,t.Owner);
   Text(284,408,(want?"Купить: ":"Продать: ")+t.Title.ToLower()+(!want&&hero.Hand==t.Id&&hero.Working(t.Id)==t?" · сейчас в руке":"")+(t.Owner!=null?" · чужое, хозяин "+Property.Name(t.Owner):""),18,Gold);
   Text(284,436,v.Terms(a),16,Muted,700);
   Text(284,CountTop+6,"Количество",16,Muted);
   foreach(var (bx,w,label) in new[]{(400,40,"-"),(500,40,"+"),(560,80,"Всё")}){R(bx,CountTop,w,30,Edge);Text(bx+(w>40?24:15),CountTop+6,label,16,Paper);}
   Text(462,CountTop+6,amount.ToString(),16,Paper);Text(668,CountTop+6,$"по {price}, итого {sum}",16,Paper);
   int sign=want?-1:1;
   if(why=="")Text(284,510,"После сделки",16,Muted);
   if(why=="")Text(416,510,$"у тебя {hero.Money+sign*sum}, у торговца {a.Shop!.Money-sign*sum}",16,Paper);
   if(want)Text(284,536,$"Место в сумке: займёт до {Items.Places(t.Info.Weight*amount)}, свободно {Items.Places(Math.Max(0,v.Room*2-hero.Used))}",16,Muted);
   string gain=want&&t.Info.Slot!=""&&!t.Broken?v.Compare(t.Info.Slot,t.Id):"";
   if(bargain!="")Text(284,562,bargain,16,Green,700);else if(gain!="")Text(284,562,(t.Info.Slot==Items.InHand?"Если взять в руку: ":"Если надеть: ")+gain,16,Green,700);
   if(why==""){R(276,DealTop,720,32,Edge);Text(284,DealTop+7,want?"Купить":"Продать",16,Paper);Text(640,DealTop+7,"1 ход",16,Green);}
   else Text(284,DealTop+7,why,16,Red,700);
  }else{
   Text(284,412,closed!=""?closed:"Предложить и купить нечего.",18,closed!=""?Red:Muted,700);
   if(bargain!="")Text(284,562,bargain,16,Green,700);
  }
  Text(284,656,"Стрелки   Товар и количество      Пробел   Всё      Enter   Сделка      Esc   Закрыть",16,Green);
 }
}
