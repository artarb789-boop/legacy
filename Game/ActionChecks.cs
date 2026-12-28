using Legacy;
static class ActionChecks {
 public static void Run(){
  var v=Village.New();var u=new View();
  void Check(bool ok){if(!ok)throw new Exception("Action test failed");}
  var mine=Village.Mine;
  u.OpenActions(mine,958,702);Check(!u.Choose(v)&&v.Turn==0&&u.Focus==mine);
  u.Cycle();Check(!u.Choose(v)&&v.Turn==0&&u.Focus==null);
  v.Player=new(6,20);u.OpenActions(mine,4,68);u.Point(46,123);
  Check(u.Choose(v)&&v.Turn==1&&v.Ore==1&&u.Focus==null);
  v.Ore=v.Room;u.OpenActions(mine,4,68);Check(!u.Choose(v)&&v.Turn==1);v.Ore=1;
  v.Player=new(12,11);u.OpenActions(new(12,10),420,300);
  Check(u.Choose(v)&&v.World.Hero.Axe&&v.Ore==0&&v.Turn==2);
  var wet=new P(Village.River(22)-1,22);v.Player=wet+new P(-1,0);
  u.OpenActions(wet,550,600);Check(!u.Choose(v)&&v.Turn==2);
  v.World.Hero.Wood=1;Check(u.Choose(v)&&v.Planks.Contains(wet)&&v.Turn==3);
  u.OpenActions(wet,550,600);Check(!u.Choose(v)&&v.Turn==3);
  v=Village.New();v.Player=new(15,14);u.OpenActions(Village.Table,400,300);u.Cycle();
  Check(!u.Choose(v)&&v.Sword==Village.Table&&!v.Wanted&&v.Turn==0);
  u.OpenActions(Village.Table,400,300);Check(u.Choose(v)&&v.Armed&&v.Wanted&&v.Turn==1);
  // Слобода: указатель читается без хода, мастер учит один раз.
  v=Village.New();v.Player=Village.Sign+new P(0,1);u.OpenActions(Village.Sign,400,300);Check(!u.Choose(v)&&v.Turn==0);
  u.Cycle();Check(!u.Choose(v)&&v.Turn==0&&v.Journal[^1].StartsWith("Указатель:")&&u.Focus==null);
  var master=v.Folks.First(n=>n.Role=="sawyer");v.Player=master.At+new P(1,0);u.OpenActions(master.At,400,300);
  Check(u.Choose(v)&&v.Turn==1&&v.Taught(master)&&v.World.Hero.Progress(Skills.Carpentry).Theory==1);
  // Выход: погоня не выпускает, переход и возврат стоят по одному ходу.
  v=Village.New();v.Player=Village.Gate+new P(0,-1);v.Wanted=true;u.OpenActions(Village.Gate,400,300);Check(!u.Choose(v)&&v.Turn==0&&v.Town);
  v.Wanted=false;Check(u.Choose(v)&&v.Turn==1&&!v.Town);
  u.OpenActions(Regions.PassSign,400,300);Check(u.Choose(v)&&v.Turn==2&&v.Town);
  // Инвентарь: клавиши и мышь, осмотр и отмена бесплатны.
  v=Village.New();v.Ore=3;v.Player=new(16,24);u.OpenBag();
  Check(u.BagKey(v,13)==(false,false)&&u.BagKey(v,27)==(false,false)&&u.BagKey(v,27)==(false,true)&&v.Turn==0);
  u.OpenBag();u.BagKey(v,13);u.BagKey(v,40);Check(u.BagKey(v,13)==(true,false)&&v.Turn==1&&v.Ore==2&&v.Piles(v.Player).Single().Count==1);
  Check(u.BagKey(v,68)==(false,false)&&u.BagKey(v,13)==(false,false)&&u.BagKey(v,13)==(true,false)&&v.Ore==3&&v.Ground.Count==0&&v.Turn==2);
  u.OpenBag();Check(u.BagClick(v,300,230,true)==(false,false)&&u.BagClick(v,300,540,false)==(true,false)&&v.Ore==0&&v.Turn==3);
  Check(u.BagClick(v,700,230,false)==(false,false)&&u.BagClick(v,300,570,false)==(true,false)&&v.Ore==1&&u.BagClick(v,10,10,false)==(false,true));
  // Память мира открывается из списка вещей и ход не тратит.
  u.OpenBag();u.BagKey(v,40);u.BagKey(v,13);Check(u.BagKey(v,13)==(false,false)&&u.BagKey(v,27)==(false,false)&&u.BagKey(v,27)==(false,true)&&v.Turn==4);
  // Меню стопки: взять всё, взять одну, осмотреть.
  v.Ore=0;v.Step(new(0,-1));var heap=v.Player+new P(0,1);int now=v.Turn,left=v.Piles(heap).Single().Count;
  u.OpenActions(heap,400,300,v);u.Cycle(-1);Check(!u.Choose(v)&&v.Turn==now&&v.Journal[^1].Contains("руда ×"+left));
  u.OpenActions(heap,400,300,v);u.Cycle();Check(u.Choose(v)&&v.Turn==now+1&&v.Ore==1);
  // Ремесло: обзор бесплатен, «Изготовить» открывает окно, работа стоит ход.
  v=Village.New();v.Player=new(16,24);v.Ore=2;u.OpenCraft(v);
  Check(u.CraftKey(v,13)==(false,false)&&u.CraftKey(v,40)==(false,false)&&u.CraftKey(v,38)==(false,false)&&u.CraftKey(v,27)==(false,true)&&v.Turn==0&&v.Ore==2);
  v.Player=new(12,11);u.OpenActions(new(12,10),420,300,v);u.Cycle();Check(!u.Choose(v)&&u.Request=="craft"&&v.Turn==0);u.Request="";
  Check(u.CraftKey(v,13)==(true,false)&&v.World.Hero.Axe&&v.Ore==1&&u.CraftClick(v,600,570,false)==(true,false)&&v.World.Hero.Count(Items.Axe)==2&&v.Turn==2);
  v.Player=Village.Saw+new P(0,-1);v.World.Hero.Wood=1;u.OpenActions(Village.Saw,420,300,v);Check(!u.Choose(v)&&u.Request=="craft");u.Request="";
  Check(u.CraftClick(v,300,190,false)==(false,false)&&u.CraftClick(v,600,570,false)==(false,false)&&u.CraftClick(v,300,225,false)==(false,false)&&u.CraftClick(v,600,570,false)==(true,false)&&v.World.Hero.Count(Items.Board)==2);
  Check(u.CraftClick(v,10,10,false)==(false,true));
  // Дубинка в окне вещей: первое действие — взять в руку.
  v=Village.New();v.World.Hero.Give(Items.Club,1);u.OpenBag();u.BagKey(v,13);Check(u.BagKey(v,13)==(true,false)&&v.Damage==2);
  u.BagKey(v,13);Check(u.BagKey(v,13)==(true,false)&&v.Damage==1&&v.World.Hero.Count(Items.Club)==1);
  // Разговор: меню сохраняет быстрое действие, расспросы бесплатны, дело стоит ход.
  v=Village.New();v.Ore=1;var smith=v.Folks.First(n=>n.Role=="smith");v.Player=smith.At+new P(0,1);
  u.OpenActions(smith.At,400,300,v);u.Cycle();Check(!u.Choose(v)&&u.Request=="talk"&&v.Turn==0&&v.Ore==1&&u.Partner==smith);u.Request="";
  Check(u.TalkKey(v,51)==(false,false)&&u.TalkKey(v,40)==(false,false)&&u.TalkKey(v,13)==(false,false)&&u.TalkKey(v,57)==(false,false)&&v.Turn==0&&v.Ore==1);
  Check(u.TalkKey(v,27)==(false,true)&&u.TalkClick(v,10,10,false)==(false,true)&&u.TalkClick(v,300,400,true)==(false,false)&&v.Ore==1);
  Check(u.TalkClick(v,300,400,false)==(true,false)&&v.Ore==0&&v.Legal&&v.Turn==1);
  u.OpenTalk(v,smith);u.TalkKey(v,38);Check(u.TalkKey(v,13)==(false,true));
  v=Village.New();v.Ore=1;smith=v.Folks.First(n=>n.Role=="smith");v.Player=smith.At+new P(0,1);u.OpenActions(smith.At,400,300,v);Check(u.Choose(v)&&v.Legal&&v.Turn==1);
  // Оплаченный меч: ПКМ больше не предлагает сделку, первым пунктом остаётся бесплатный разговор.
  v.Ore=1;v.Player=smith.At+new P(0,1);u.OpenActions(smith.At,400,300,v);Check(!u.Choose(v)&&u.Request=="talk"&&v.Ore==1&&v.Turn==1);u.Request="";
  // Торговля: выбор и отказ бесплатны, партия стоит ход, окно открывают разговор и меню.
  v=Village.New();v.Ore=3;smith=v.Folks.First(n=>n.Role=="smith");v.Player=smith.At+new P(0,1);
  u.OpenTalk(v,smith);Check(u.TalkKey(v,50)==(false,true)&&u.Request=="trade");u.Request="";
  u.OpenActions(smith.At,400,300,v);u.Cycle();u.Cycle();Check(!u.Choose(v)&&u.Request=="trade"&&v.Turn==0);u.Request="";
  Check(u.TradeKey(v,39)==(false,false)&&u.TradeKey(v,13)==(true,false)&&v.Ore==1&&v.World.Hero.Money==6&&v.Turn==1);
  v.Player=smith.At+new P(0,1);Check(u.TradeClick(v,700,225,false)==(false,false)&&u.TradeClick(v,300,600,false)==(false,false)&&v.World.Hero.Money==6);
  Check(u.TradeClick(v,300,225,false)==(false,false)&&u.TradeClick(v,570,475,false)==(false,false)&&u.TradeClick(v,300,600,false)==(true,false)&&v.Ore==0&&v.World.Hero.Money==9);
  Check(u.TradeKey(v,27)==(false,true)&&u.TradeClick(v,10,10,false)==(false,true));
  // Снаряжение: надеть и снять из окна вещей, полная сумка предлагает разгрузиться.
  v=Village.New();v.World.Hero.Give(Items.Pack,1);v.Player=new(16,24);u.OpenBag();u.BagKey(v,13);Check(u.BagKey(v,13)==(true,false)&&v.World.Hero.Back==Items.Pack&&v.Turn==1);
  v.World.Hero.Wood=5;u.OpenBag();u.BagKey(v,40);u.BagKey(v,13);Check(u.BagKey(v,13)==(false,false)&&v.Turn==1&&v.World.Hero.Back==Items.Pack);
  u.BagKey(v,13);u.BagKey(v,40);Check(u.BagKey(v,13)==(true,false)&&v.World.Hero.Back==null&&v.World.Hero.Wood==2&&v.Piles(v.Player).Single().Count==3&&v.Turn==2);
  // Склад выбирают клавишами и мышью, экран мира не меняет.
  u.Creation=new();u.Creation.Move(-1,0);u.Creation.Move(0,1);Check(u.Creation.Column==3&&u.Creation.Build.Nature==Origins.Natures[1].Id);
  Check(u.PickCreation(850,200)==(3,0)&&u.PickCreation(850,340)==(3,4)&&u.PickCreation(290,200)==(0,0)&&u.PickCreation(420,200)==(1,0)&&u.PickCreation(620,260)==(2,1)&&u.PickCreation(850,380)==null&&u.PickCreation(300,610)==(-1,0));
  // Перевязь в окне вещей: здоровому отказ без хода, раненому ход и расход.
  v=Village.New();v.World.Hero.Give(Items.Bandage,1);u.OpenBag();u.BagKey(v,13);Check(u.BagKey(v,13)==(false,false)&&v.Turn==0&&v.World.Hero.Count(Items.Bandage)==1);
  v.HP=6;v.World.Hero.Wound=true;Check(u.BagKey(v,13)==(true,false)&&v.HP==8&&!v.World.Hero.Wound&&v.Turn==1&&v.World.Hero.Items.Count==0);
  // Починка в окне вещей: у горна за руду, вдали от него отказ без хода.
  v=Village.New();v.World.Hero.Give(Items.Axe,1,0,20);v.Ore=1;v.Player=new(16,24);u.OpenBag();u.BagKey(v,13);u.BagKey(v,40);Check(u.BagKey(v,13)==(false,false)&&v.Turn==0&&v.Ore==1);
  v.Player=new(12,11);Check(u.BagKey(v,13)==(true,false)&&v.Ore==0&&v.World.Hero.Count(Items.Axe,0)==1&&v.Turn==1);
  // Сундук: меню и просмотр бесплатны, кража только явным действием, возврат той же вещи.
  v=Village.New();v.Player=new(17,10);var trunk=Property.Boxes[0];u.OpenActions(trunk.At,400,300,v);Check(!u.Choose(v)&&u.Request=="bag"&&v.Turn==0&&v.World.Hero.Items.Count==0);u.Request="";
  Check(u.BagKey(v,40)==(false,false)&&u.BagKey(v,38)==(false,false)&&u.BagKey(v,13)==(false,false)&&u.BagKey(v,27)==(false,false)&&v.Turn==0);
  Check(u.BagKey(v,13)==(false,false)&&u.BagKey(v,13)==(true,false)&&v.Turn==1&&v.World.Hero.Items.Single().Owner=="smith");
  Check(u.BagClick(v,300,230,false)==(false,false)&&u.BagClick(v,300,540,false)==(true,false)&&v.World.Hero.Items.Count==0&&v.Turn==2&&u.BagKey(v,27)==(false,true));
  v.Player=new(23,40);u.OpenBox(v,Property.Boxes[2]);Check(u.BagKey(v,13)==(false,false)&&u.BagClick(v,700,230,false)==(false,false)&&u.BagKey(v,27)==(false,true)&&v.Turn==2);
  // Кража на глазах хозяина: отказ бесплатный, возврат клавишей и щелчком по плотным строкам.
  v=Village.New();v.Player=new(17,10);v.Fetch(trunk,v.Inside(trunk).Last(),1);var wronged=v.Folks.First(n=>n.Role=="smith");v.Player=wronged.At+new P(1,0);u.OpenTalk(v,wronged);int was=v.Turn;
  var said=v.Replies(wronged);int shopAt=said.FindIndex(r=>r.Id=="shop"),backAt=said.FindIndex(r=>r.Id=="back"),rowH=Math.Min(36,258/said.Count);
  Check(!said[shopAt].Ready&&u.TalkClick(v,400,390+shopAt*rowH+5,false)==(false,false)&&v.Turn==was);
  Check(u.TalkClick(v,400,390+backAt*rowH+5,false)==(true,false)&&v.Turn==was+1&&v.World.Hero.Items.Count==0&&v.Claim(wronged)==null);
  // Заказ: взять цифрой, сдать часть щелчком, просмотр ничего не тратит.
  v=Village.New();var buyer=v.Folks.First(n=>n.Role=="smith");v.World.Hero.Give(Items.Ore,1);v.Player=buyer.At+new P(0,1);u.OpenTalk(v,buyer);
  int Row(string id)=>v.Replies(buyer).FindIndex(r=>r.Id==id);
  Check(u.TalkKey(v,40)==(false,false)&&v.Turn==0&&buyer.Shop!.Order==null&&u.TalkKey(v,49+Row("take"))==(true,false)&&buyer.Shop.Order!=null);
  v.Player=buyer.At+new P(0,1);Check(u.TalkClick(v,400,390+Row("deliver")*Math.Min(36,258/v.Replies(buyer).Count)+5,false)==(true,false)&&v.World.Hero.Money==4&&v.Turn==2);
  // Строительство: окно ремесла и меню открывают режим, просмотр бесплатный, Enter и щелчок строят и разбирают.
  v=Village.New();v.Player=new(16,24);v.World.Hero.Give(Items.Board,4);u.OpenCraft(v);
  Check(u.CraftKey(v,66)==(false,false)&&u.Request=="build");u.Request="";
  Check(u.CraftClick(v,300,612,false)==(false,false)&&u.Request=="build");u.Request="";
  Check(u.BuildKey(v,38)==(false,false)&&u.BuildKey(v,13)==(false,false)&&u.BuildKey(v,9)==(false,false)&&u.BuildKey(v,49)==(false,false)&&v.Turn==0&&v.Built==null);
  Check(u.BuildKey(v,39)==(false,false)&&u.BuildKey(v,13)==(true,true)&&v.Turn==1&&v.BuiltAt(new(17,24))?.Id=="crate"&&v.World.Hero.Count(Items.Board)==2);
  // В меню ящика по порядку: открыть, метка, разобрать, осмотреть.
  u.OpenActions(new(17,24),600,400,v);u.Cycle();u.Cycle();Check(u.Choose(v)&&v.Built==null&&v.World.Hero.Count(Items.Board)==3&&v.Turn==2);
  u.OpenActions(new(17,24),600,400,v);Check(!u.Choose(v)&&u.Request=="build"&&v.Turn==2);u.Request="";
  u.Draw(v,1,null,"build");int bx=0,by=0;for(int i=0;i<24*16;i++)if(u.Pick(i%24*40+20,84+i/24*40)==new P(17,24))(bx,by)=(i%24*40+20,84+i/24*40);
  Check(u.BuildClick(v,bx+200,by,false)==(false,false)&&u.BuildClick(v,bx,by,true)==(false,true)&&v.Turn==2);
  Check(u.BuildClick(v,bx,by,false)==(true,true)&&v.BuiltAt(new(17,24))!=null&&v.Turn==3);
  // Склад и верстак: ящик открывается из меню, источник материала выбирают стрелками или щелчком.
  v=Village.New();v.Player=new(16,24);v.World.Hero.Give(Items.Board,6);v.Build("crate",new(17,24));v.World.Hero.Wood=2;
  u.OpenActions(new(17,24),600,400,v);Check(!u.Choose(v)&&u.Request=="bag"&&v.Turn==1);u.Request="";
  Check(u.BagKey(v,40)==(false,false)&&u.BagKey(v,38)==(false,false)&&u.BagKey(v,13)==(false,false)&&u.BagKey(v,40)==(false,false)&&u.BagKey(v,13)==(true,false)&&v.Inside(v.BoxAt(new(17,24))!).Single() is {Id:Items.Wood,Count:1});
  u.OpenActions(new(17,24),600,400,v);u.Cycle();int still=v.Turn;Check(u.Choose(v)&&v.Turn==still&&v.Camps.Single().Site.Mark=="Лагерь"&&u.Focus!=null);u.Focus=null;
  v.World.Hero.Give(Items.Axe,1);u.OpenCraft(v,'V');Check(u.CraftKey(v,13)==(false,false)&&u.CraftKey(v,39)==(false,false)&&v.Turn==still);
  Check(u.CraftKey(v,13)==(true,false)&&v.World.Hero.Count(Items.Club)==1&&v.World.Hero.Wood==0&&v.BuiltAt(new(17,24))!.Items==null);
  // Наследство: история вещи по H и щелчку, право на лагерь через меню, E или N.
  v=Village.New();v.Player=new(12,11);v.Ore=1;v.Craft("axe");u.OpenBag();Check(u.BagKey(v,72)==(false,false)&&u.BagKey(v,27)==(false,false)&&u.BagClick(v,920,474,false)==(false,false)&&u.BagKey(v,27)==(false,false)&&u.BagKey(v,27)==(false,true)&&v.Turn==1);
  foreach(bool menu in new[]{true,false}){
   v=Village.New();v.Player=new(16,24);v.World.Hero.Give(Items.Board,2);v.Build("crate",new(17,24));v.Name(new(17,24));v.HP=0;v.World.Hero.Died=0;v.Next();v.Player=new(16,24);still=v.Turn;
   if(menu){u.OpenActions(new(17,24),600,400,v);Check(u.Choose(v));}else{u.OpenBuild(v,new(17,24));Check(u.BuildKey(v,78)==(true,false));}
   Check(v.Turn==still+1&&v.Camps.Count==1&&v.Unrazable(new(17,24))=="");
  }
  // Журнал: недоступная цель не выбирается, выбор бесплатный, мышь и клавиши равноправны.
  v=Village.New();u.OpenJournal(v);Check(u.JournalKey(v,49)==(false,false)&&v.Chosen==null&&u.JournalKey(v,52)==(true,false)&&v.Chosen=="free"&&v.Turn==0);
  Check(u.JournalKey(v,38)==(false,false)&&u.JournalKey(v,13)==(true,false)&&v.Chosen=="bell"&&u.JournalClick(v,400,184+3*30+10,false)==(true,false)&&v.Chosen=="free"&&u.JournalKey(v,74)==(false,true)&&v.Turn==0);
  Check(View.Button(1000,745)==73&&View.Button(1150,745)==67&&View.Button(1000,770)==75&&View.Button(1150,770)==76&&View.Button(1200,305)==74&&View.Button(1000,30)==77&&View.Button(1150,30)==112&&View.Button(500,300)==0);
  Console.WriteLine("PASS actions");
 }
}
