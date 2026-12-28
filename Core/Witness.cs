namespace Legacy;
// Свидетели и возмещение. Помнит только тот, кто сам видел. Слухов нет, поэтому хозяин без свидетельства вора не знает.
public sealed partial class Village {
 public const string Taken="taken";
 const int Gaze=7;
 static bool Solid(char t)=>t is '#' or 'T' or 'r';
 // Видна ли клетка: дальность и стены на прямой. На ничьей диагонали хватает одной свободной клетки из двух.
 public bool Sees(P from,P to){
  if(from.Dist(to)>Gaze)return false;
  int dx=to.X-from.X,dy=to.Y-from.Y,n=Math.Max(Math.Abs(dx),Math.Abs(dy));
  for(int i=1;i<n;i++){
   int x2=2*from.X*n+2*dx*i+n,y2=2*from.Y*n+2*dy*i+n;P high=new(x2/(2*n),y2/(2*n)),low=new((x2-1)/(2*n),(y2-1)/(2*n));
   if(Solid(TileAt(high))&&Solid(TileAt(low)))return false;
  }
  return true;
 }
 // Кто сейчас видит героя.
 [System.Text.Json.Serialization.JsonIgnore] public List<Being> Watchers=>[..Folks.Where(a=>a.Hp>0&&a.Role!="wolf"&&Sees(a.At,Player))];
 // Подсказка перед кражей: просмотр бесплатный, исход тот же, что при самом действии.
 [System.Text.Json.Serialization.JsonIgnore] public string Watch=>Watchers is {Count:>0} w?(w.Count==1?"видит ":"видят ")+string.Join(", ",w.Select(a=>a.Name)):"никто не видит";
 static int Held(Life who,string owner,string id,int quality)=>who.Items.Where(s=>s.Owner==owner&&s.Id==id&&s.Quality==quality).Sum(s=>s.Count);
 static Memory? Debt(Being a,int life,string owner)=>a.Memories.LastOrDefault(m=>m.Kind==Taken&&m.Life==life&&m.Owner==owner&&m.Closed<0);
 // Незакрытое дело этого героя перед самим хозяином.
 public Memory? Claim(Being a)=>Debt(a,Id,a.Role);
 // Вызывается после того, как вещь оказалась в сумке, но до хода жителей. Возвращает текст для журнала.
 // found — вещь поднята с земли. То, что свидетель уже знает за героем, второй раз не считается.
 string Witnessed(string owner,string id,int quality,int count,bool found){
  var seen=Watchers;if(seen.Count==0)return "Никто не видел. ";
  var told=new List<string>();
  foreach(var a in seen){
   var m=Debt(a,Id,owner);var known=m?.Goods?.FirstOrDefault(s=>s.Same(id,quality));
   int more=found?Math.Min(count,Held(World.Hero,owner,id,quality)-(known?.Count??0)):count;
   if(more<=0)continue;
   if(m==null)a.Memories.Add(m=new(){Kind=Taken,Life=Id,Owner=owner,Goods=[]});
   // Дело одно, пока не закрыто. Свежее событие становится последним и снова может прозвучать.
   else{a.Memories.Remove(m);a.Memories.Add(m);}
   m.Turn=Turn;m.Heard.Clear();
   if(known!=null)known.Count+=more;else m.Goods!.Add(new(){Id=id,Count=more,Quality=quality});
   told.Add(a.Name);
  }
  return told.Count==0?"":(told.Count==1?"Это видит ":"Это видят ")+string.Join(", ",told)+". ";
 }
 // Вещь снова у хозяина или оплачена. Сначала закрываются дела нынешнего героя, потом прежних.
 void Settle(string owner,string id,int quality,int count){
  foreach(var a in Folks.Concat(Away.Values.SelectMany(l=>l.Folks)).Where(a=>a.Role==owner))
   foreach(var m in a.Memories.Where(m=>m.Kind==Taken&&m.Owner==owner&&m.Closed<0).OrderByDescending(m=>m.Life).ToList()){
    if(count<=0||m.Goods!.FirstOrDefault(s=>s.Same(id,quality)) is not Stack g)continue;
    int part=Math.Min(count,g.Count);count-=part;g.Count-=part;
    if(g.Count==0)m.Goods!.Remove(g);
    if(m.Goods!.Count==0){m.Goods=null;m.Closed=Turn;m.Heard.Clear();}
   }
 }
 // Вещи хозяина, которые сейчас при герое. Копии: изъятие из сумки не меняет этот список.
 public List<Stack> Borrowed(Being a)=>[..World.Hero.Items.Where(s=>s.Owner==a.Role).Select(s=>new Stack{Id=s.Id,Count=s.Count,Quality=s.Quality,Wear=s.Wear,Owner=s.Owner})];
 // Чего хозяин ждёт, а при герое уже нет: потрачено, продано или брошено.
 public List<Stack> Lost(Being a)=>[..(Claim(a)?.Goods??[]).Select(g=>new Stack{Id=g.Id,Quality=g.Quality,Count=g.Count-Held(World.Hero,a.Role,g.Id,g.Quality)}).Where(g=>g.Count>0)];
 // Возмещение за штуку: наибольшая цена этой вещи в лавках, поэтому кража с оплатой не выгоднее покупки.
 public static int Worth(string id,int quality)=>Market.All.Where(t=>t.Id==id&&t.Quality==quality).Select(t=>Math.Max(t.Buys,t.Sells)).DefaultIfEmpty(1).Max();
 public int Due(Being a)=>Lost(a).Sum(s=>s.Count*Worth(s.Id,s.Quality));
 const string Owing="Сначала верни или возмести взятое.";
 // Причина отказа в торговле и починке. Пустая строка — претензий нет.
 string Owed(Being a)=>Claim(a)!=null?Owing:"";
 string Demand(Being a)=>$"За тобой {Listed(Claim(a)!.Goods!)}. "+(Due(a) is >0 and int due?Borrowed(a).Count>0?$"Верни, а за утраченное монет: {due}":$"Возмести, монет: {due}":"Верни, и продолжим");
 // Хозяин узнаёт свою вещь в руке героя, но вора без свидетельства не называет.
 bool Spotted(Being a)=>World.Hero.Hand is string id&&World.Hero.Working(id)?.Owner==a.Role;
 string Recognize(Being a)=>$"«{Items.Info(World.Hero.Hand!).Name} — вещь моя. Кто её унёс, не знаю. Верни, и вопросов нет».";
 void Amend(Being a,List<Reply> list){
  if(a.Role is not ("smith" or "sawyer"))return;
  var own=Borrowed(a);
  if(own.Count>0)list.Add(new("back",own.Count==1?"Вернуть: "+Listed(own):$"Вернуть чужие вещи: {own.Sum(s=>s.Count)}",true));
  if(Due(a) is >0 and int due)list.Add(new("pay",$"Возместить утраченное, монет {due}",true,World.Hero.Money<due?$"Не хватает монет: нужно {due}.":""));
 }
 string Restore(Being a){
  var own=Borrowed(a);bool known=Claim(a)!=null;var chest=Boxes![Property.Boxes.First(b=>b.Owner==a.Role).Id];
  foreach(var s in own){World.Hero.Lose(s.Id,s.Count,s.Quality,s.Wear,s.Owner);Put(chest,s,s.Count,s.Owner);Settle(a.Role,s.Id,s.Quality,s.Count);}
  Add($"{a.Name}: возвращено — {Listed(own)}. {Burden}");
  return !known?"«Моя вещь. Кто её унёс, не знаю, но хорошо, что вернулась».":Claim(a)==null?"«Всё на месте. Больше так не делай».":"«Это беру. "+Demand(a)+"».";
 }
 string Repay(Being a){
  var lost=Lost(a);int due=Due(a);
  World.Hero.Money-=due;a.Shop!.Money+=due;
  // Оплаченная вещь, если она где-то лежит, больше не чужая: второй раз за неё не спросят.
  foreach(var s in lost){Release(a.Role,s);Settle(a.Role,s.Id,s.Quality,s.Count);}
  Add($"{a.Name}: возмещено за {Listed(lost)}, монет {due}. Осталось: {World.Hero.Money}.");
  return Claim(a)==null?"«Плата принята. Мы в расчёте».":"«Плата принята. "+Demand(a)+"».";
 }
 static void Put(List<Stack> list,Stack s,int count,string? owner){
  if(list.FirstOrDefault(x=>x.Same(s.Id,s.Quality,s.Wear,owner)) is Stack pile)pile.Count+=count;
  else list.Add(new(){Id=s.Id,Count=count,Quality=s.Quality,Wear=s.Wear,Owner=owner});
 }
 void Release(string owner,Stack paid){
  int left=paid.Count;bool Fits(Stack s)=>s.Owner==owner&&s.Id==paid.Id&&s.Quality==paid.Quality;
  foreach(var ground in Away.Values.Select(l=>l.Ground).Prepend(Ground))foreach(var s in ground.Where(Fits).ToList()){
   int part=Math.Min(left,s.Count);if(part==0)return;
   left-=part;s.Count-=part;if(s.Count==0)ground.Remove(s);Drop(ground,s.At,s.Id,part,s.Quality,s.Wear);
  }
  foreach(var b in Property.Boxes.Where(b=>b.Owner==""))foreach(var s in Boxes![b.Id].Where(Fits).ToList()){
   int part=Math.Min(left,s.Count);if(part==0)return;
   left-=part;s.Count-=part;if(s.Count==0)Boxes[b.Id].Remove(s);Put(Boxes[b.Id],s,part,null);
  }
  foreach(var b in Sites.Where(b=>b.Items!=null))foreach(var s in b.Items!.Where(Fits).ToList()){
   int part=Math.Min(left,s.Count);if(part==0)return;
   left-=part;s.Count-=part;if(s.Count==0)b.Items!.Remove(s);Put(b.Items!,s,part,null);
  }
 }
 string Account(Being a,Memory m){
  bool own=m.Life==Id,mine=m.Owner==a.Role;string name=World.Lives[m.Life].Name,whose=mine?"мои вещи":"вещи "+Property.Of(m.Owner!);
  string again=a.Memories.First(x=>x.Kind==Taken&&x.Life==m.Life&&x.Owner==m.Owner)!=m?"снова ":"";
  if(!mine)return own?$"{a.Name}: «Помню ход {m.Turn}: ты {again}берёшь без спроса {whose}».":$"{a.Name}: «Ход {m.Turn}, кража у меня на глазах: {whose}. Вор — {name}, не ты».";
  if(own)return $"{a.Name}: «Помню ход {m.Turn}: ты {again}берёшь без спроса {whose}. "+(m.Closed>=0?$"На ходу {m.Closed} всё улажено».":Demand(a)+"».");
  return $"{a.Name}: «Ход {m.Turn}, у меня украли: вор — {name}, не ты. "+(m.Closed>=0?"Дело улажено».":"Не вернулось: "+Listed(m.Goods!)+"».");
 }
}
