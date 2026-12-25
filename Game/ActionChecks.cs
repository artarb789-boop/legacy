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
  u.OpenActions(mine,4,68);Check(!u.Choose(v)&&v.Turn==1);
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
  Console.WriteLine("PASS actions");
 }
}
