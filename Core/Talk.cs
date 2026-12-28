namespace Legacy;
// Вариант ответа. Deed — дело, которое стоит ход. Reason — почему оно сейчас недоступно. Terms — условие, которое видно до выбора.
public sealed record Reply(string Id,string Text,bool Deed=false,string Reason="",string Terms=""){
 public bool Ready=>Reason=="";
}
// Разговор: реплики и расспросы бесплатны, вещи и ход тратит только явно выбранное дело.
public sealed partial class Village {
 public const string Leave="leave";
 public bool Near(Being a)=>HP>0&&a.Hp>0&&Folks.Contains(a)&&a.At.Dist(Player)<=1;
 // Собеседник на клетке. Меч, сердце, жила и колокол под ним важнее разговора, как и для E.
 public Being? Partner(P p)=>p!=Blade&&p!=Relic&&!Spot(p,Mine)&&!Spot(p,Altar)&&At(p) is Being a&&a.Role!="wolf"?a:null;
 // Своя незакрытая кража, которую Бран видел. О тайной краже он не знает.
 [System.Text.Json.Serialization.JsonIgnore] public bool Grudge=>Folks.Concat(Away.Values.SelectMany(a=>a.Folks)).Any(a=>a.Role=="smith"&&a.Memories.Any(m=>m.Kind=="theft"&&m.Life==Id&&m.Closed<0));
 // Единственное право на покупку «Зари»: почему Бран сейчас не возьмёт руду. Пустая строка — возьмёт.
 [System.Text.Json.Serialization.JsonIgnore] public string Unsold=>Refusal!=""?Refusal:!Stocked?"Клинка на столе нет.":Legal?"Клинок уже твой. Забери его со стола.":Fair<1?"Нужна 1 руда из западной жилы.":"";
 // Клинок оплачен, но ещё лежит на столе.
 [System.Text.Json.Serialization.JsonIgnore] public bool Paid=>Stocked&&Legal&&Refusal=="";
 string Refusal=>Wanted?"Сначала верни клинок.":Grudge?"Бран ждёт клинок обратно.":"";
 // Первая реплика. Личное воспоминание звучит один раз за жизнь и сразу отмечается как рассказанное.
 public string Greet(Being a){
  if(Wanted&&a.Role=="guard")return Armed?"«Стой. Отдай клинок, и разойдёмся».":"«Где клинок? Без него я розыск не сниму».";
  if(Wanted&&a.Role=="smith")return "«Клинок верни. Потом поговорим».";
  if(!Wanted&&a.Recall(Id) is Memory m)return Quote(Story(a,m));
  if(!(a.Role=="smith"&&Grudge)){
   if(Claim(a)!=null)return "«"+Demand(a)+"».";
   if(Spotted(a))return Recognize(a);
  }
  return a.Role switch{
   "smith"=>Grudge?"«Пока клинок не вернётся, дел у нас нет».":"«Горн горячий, руки заняты. Говори, что нужно».",
   "guard"=>"«В деревне спокойно. Пусть так и будет».",
   "sawyer"=>Taught(a)?"«Рука уже увереннее. О чём спросишь?»":"«Дерево счёт любит. Спрашивай, пока пила остывает».",
   "old"=>$"«{World.Lives[a.Old].Name}, жизнь {a.Old+1}. Теперь дорога твоя».",
   _=>!Healthy?"«Да на тебе живого места нет. Садись».":"«Доброй дороги. Раны заживают, если их не прятать»."};
 }
 static string Quote(string line)=>line[(line.IndexOf(": «")+2)..];
 public List<Reply> Replies(Being a){
  var list=new List<Reply>();if(!Near(a)){list.Add(new(Leave,"Уйти"));return list;}
  switch(a.Role){
   case "smith":
    if(Stocked||Wanted||Grudge)list.Add(new("trade","Отдать 1 руду за клинок",true,Unsold));
    if(Armed&&(Wanted||Grudge))list.Add(new("return","Вернуть клинок",true));
    list.Add(new("shop","Торговать",false,Refusal!=""?Refusal:Owed(a)));Amend(a,list);
    if(Refusal==""&&Claim(a)==null&&Shabby is Stack old)list.Add(new("mend",$"Починить: {old.Title.ToLower()}, монет {Fee(old)}",true,Unfixed(old,true)));
    list.Add(new("work","Как идёт работа?"));
    list.Add(new("blade","Что скажешь о клинке?"));
    if(a.Memories.Any(m=>m.Kind=="theft"))list.Add(new("theft","Расскажи о краже"));
    if(a.Memories.Any(m=>m.Kind==Taken))list.Add(new(Taken,"Что пропало из вещей?"));
    list.Add(new("axe","Как сделать топор?"));
    // Дела с заказом внизу: номера привычных вопросов не сдвигаются.
    if(Refusal==""&&Claim(a)==null)Bargain(a,list);break;
   case "guard":
    if(Armed&&(Wanted||Grudge))list.Add(new("return","Вернуть клинок",true));
    list.Add(new("wanted","За что здесь ищут?"));list.Add(new("gate","Что за южными воротами?"));break;
   case "sawyer":
    list.Add(new("lesson","Взять урок плотницкого дела",true,Taught(a)?"Урок уже был.":""));
    list.Add(new("shop","Торговать",false,Owed(a)));Amend(a,list);
    if(a.Memories.Any(m=>m.Kind==Taken))list.Add(new(Taken,"Что пропало из вещей?"));
    list.Add(new("work","Как идёт работа?"));
    list.Add(new("road","Как дойти до штольни?"));list.Add(new("boards","Как сделать доски и настил?"));
    if(Claim(a)==null)Bargain(a,list);break;
   case "old":
    if(TakenBy==a.Old)list.Add(new("gift","Попросить «Зарю»",true));
    list.Add(new("life","Как сложилась твоя жизнь?"));list.Add(new("blade","Где теперь клинок?"));
    if(Bequest(a) is Reply camp)list.Add(camp);break;
   default:
    list.Add(new("heal",(World.Hero.Wound?"Закрыть рану, +":"Перевязать раны, +")+Math.Min(4,10-HP)+" здоровья",true,Healthy?"Ран нет.":""));
    if(a.Shop!=null)list.Add(new("shop","Торговать"));
    list.Add(new("wolves","Кого бояться за рекой?"));list.Add(new("village","Чем живёт деревня?"));break;
  }
  list.Add(new(Leave,"Уйти"));return list;
 }
 // Ответ собеседника. spent — потрачен ход. Недоступное дело ничего не меняет.
 public (string line,bool spent) Say(Being a,string id){
  if(!Near(a))return ("Собеседника рядом нет.",false);
  if(Replies(a).FirstOrDefault(r=>r.Id==id) is not Reply reply||id==Leave)return ("",false);
  if(!reply.Ready)return (reply.Reason,false);
  if(id=="shop")return (Terms(a),false);
  if(!reply.Deed)return (Answer(a,id),false);
  if(id=="mend"&&Shabby is Stack worn){bool done=Mend(worn.Id,worn.Quality,worn.Wear,true,worn.Owner);return (done?"«Готово, как новая. Береги инструмент».":Journal[^1],done);}
  string line;
  if(id=="back")line=Restore(a);
  else if(id=="camp")line=HandOver(a);
  else if(id=="take")line=TakeOrder(a);
  else if(id=="deliver")line=Deliver(a);
  else if(id=="quit")line=Quit(a);
  else if(id=="pay")line=Repay(a);
  else if(id=="return"){GiveBack(a);line=a.Role=="guard"?"«Клинок у меня. Иди с миром».":"«Вернулся, значит. Больше так не делай».";}
  else{
   Meet(a);
   line=id switch{
    "trade"=>"«Мы в расчёте. Забирай клинок со стола».",
    "lesson"=>$"«Доску клади поперёк, на два бревна». Теория плотницкого дела: {World.Hero.Progress(Skills.Carpentry).Theory}.",
    "gift"=>"«Держи «Зарю». Мне она уже не нужна».",
    _=>$"«Готово. Береги себя». Здоровье: {HP} из 10."};
  }
  Advance();
  return (HP<=0?line:Near(a)?line:line+" "+a.Name+" уходит по своим делам.",true);
 }
 string Answer(Being a,string id)=>(a.Role,id) switch{
  ("smith" or "sawyer","work")=>Toiling(a),
  (_,Taken)=>Quote(Account(a,a.Memories.Last(m=>m.Kind==Taken))),
  ("smith","blade")=>Paid?"«С «Зарёй» всё честно, она твоя. Забирай со стола».":Stocked?"«Это «Заря», лучшая моя работа. Отдам за одну руду, жила к западу от кузницы».":Legal?"«С «Зарёй» всё честно. Она больше не моя».":a.Memories.LastOrDefault(m=>m.Kind=="theft"&&m.Closed<0) is Memory m?(m.Life==Id?"«Ты знаешь, где он. Верни мне или Льву».":$"«Его украли у меня на глазах. Вор — {World.Lives[m.Life].Name}, с тебя спроса нет»."):"«Стол пуст. Кто взял клинок, я не видел».",
  ("smith","theft")=>Quote(Story(a,a.Memories.Last(m=>m.Kind=="theft"))),
  ("smith",_)=>"«Одна руда и мой горн. Первый топор выйдет простым, а с опытом получится добротный: он берёт больше дерева».",
  ("guard","wanted")=>Wanted?"«Бран видел, как пропал клинок. Отдай его мне, и погоне конец».":"«За кражу на глазах у хозяина. Верни взятое, и розыска не будет».",
  ("guard",_)=>"«Железный перевал. На развилке читай указатель. Пока тебя ищут, ворота закрыты».",
  ("sawyer","road")=>"«Западная тропа сухая, но длинная, и там волк. Восточная короче, только ручей без моста: нужны две доски или две древесины».",
  ("sawyer",_)=>"«Бревно — на мой распилочный стол, выйдут две доски, у плотника три. Доска вдвое легче бревна. Встань у воды и клади, одна на клетку».",
  ("old","life")=>Past(World.Lives[a.Old]),
  ("old",_)=>TakenBy==a.Old?"«При мне. Попросишь — отдам».":Armed?"«У тебя в руках. Береги его».":Stocked?"«На столе у Брана, в кузнице».":"«Я его не держу. Поищи по карте».",
  (_,"wolves")=>"«Волков. Кулаками не отобьёшься, возьми хоть дубинку. А ранят, возвращайся ко мне».",
  _=>Restored?"«Колокол снова звучит, и люди спят спокойнее».":"«Рудой, лесом и надеждой. Колокол молчит, пока сердце шагохода лежит в руинах за рекой»."};
 static string Past(Life l){
  string deed=l.Habits.Max()==0?"Прожито тихо, без драк и краж.":l.Style switch{0=>$"Волков побеждено: {l.Habits[0]}.",1=>"Клинок однажды ушёл со стола Брана без спроса, было дело.",3=>"С Браном мы рассчитались честно, рудой.",_=>"Дорог пройдено много."};
  string craft=l.Skills.Where(s=>s.Value.Practice>0).OrderByDescending(s=>s.Value.Practice).Select(s=>Skills.Info(s.Key).Name.ToLower()).FirstOrDefault() is string c?" Лучше всего давалось "+c+".":"";
  return ($"«Ремесло — {l.Job.ToLower()}. {deed}{craft}").TrimEnd('.')+"».";
 }
 // Возврат похищенного Льву или самому Брану.
 void GiveBack(Being a){
  Folks.First(n=>n.Role=="smith").Close("theft",Id,Turn);
  if(a.Role=="guard")a.Remember("return",Id,Turn,Turn);
  Sword=Table;SwordIn=Regions.SolDol;Wanted=false;Add(a.Role=="guard"?"Ты вернул меч. Стражник отступил.":"Бран принял клинок обратно. Розыск снят.");
 }
}
