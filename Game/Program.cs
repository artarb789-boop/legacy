using Legacy;
using System.Runtime.InteropServices;
using System.Text.Json;

class App {
 const string U="user32.dll";
 [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate nint Proc(nint h,uint m,nint w,nint l);
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Cls{
  public uint style; public Proc proc;public int clsExtra,winExtra;
  public nint instance,icon,cursor,brush,menu;public string name;
 }
 struct Rect{public int l,t,r,b;}
 struct Msg{public nint h;public uint msg;public nint w,l;public uint time;public int x,y;public uint priv;}
 [DllImport(U)]static extern bool SetProcessDPIAware();
 [DllImport(U)]static extern int GetSystemMetrics(int n);
 [DllImport(U)]static extern nint LoadCursorW(nint h,nint res);
 [DllImport(U)]static extern ushort RegisterClassW(ref Cls c);
 [DllImport("kernel32.dll")]static extern nint GetModuleHandleW(nint name);
 [DllImport(U,CharSet=CharSet.Unicode,ExactSpelling=true)]static extern nint CreateWindowExW(uint style,string cls,string title,uint s,int x,int y,int width,int height,nint p,nint menu,nint h,nint arg);
 [DllImport(U)]static extern nint DefWindowProcW(nint h,uint m,nint w,nint l);
 [DllImport(U)]static extern int GetMessageW(out Msg m,nint h,uint low,uint high);
 [DllImport(U)]static extern nint DispatchMessageW(ref Msg m);
 [DllImport(U)]static extern nint SetTimer(nint h,nint id,uint ms,nint callback);
 [DllImport(U)]static extern bool InvalidateRect(nint h,nint rect,bool erase);
 [DllImport(U)]static extern bool GetClientRect(nint h,out Rect r);
 [DllImport(U)]static extern nint BeginPaint(nint h,nint ps);
 [DllImport(U)]static extern bool EndPaint(nint h,nint ps);
 [DllImport(U)]static extern void PostQuitMessage(int code);
 [DllImport(U,CharSet=CharSet.Unicode,ExactSpelling=true)]static extern int MessageBoxW(nint h,string s,string caption,uint flags);
 [DllImport("gdi32.dll")]static extern int StretchDIBits(nint dc,int x,int y,int w,int h,int sx,int sy,int sw,int sh,int[] data,int[] info,uint usage,uint op);
 static readonly Proc Handler=Handle;
 static readonly View view=new();
 static Village world=Village.New();
 static string overlay="";
 static int tick;
 static P? hover;
 static bool failed;
 static long lastKey;
 // Плейтест хранит свой мир отдельно и не читает основные сохранения.
 static readonly bool playtest=Environment.GetCommandLineArgs().Contains("--playtest");
 static readonly string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LegacySim",playtest?"05-playtest":"04");
 static readonly string file=Path.Combine(folder,"village.json");
 static void Save(){
  // Сохранение старого формата копируется один раз, до первой перезаписи.
  if(world.Upgraded&&File.Exists(file)){File.Copy(file,Path.Combine(folder,"backup-"+DateTime.Now.Ticks+".json"));world.Upgraded=false;}
  File.WriteAllText(file+".tmp",JsonSerializer.Serialize(world));File.Move(file+".tmp",file,true);
 }
 static void Create(string from){
  view.Creation=new(){From=from,Name=from is "first" or "reset"?Village.Names[0]:world.Heir};overlay="create";
 }
 // Единственное место, где выбор превращается в новую жизнь.
 static void Begin(){
  var c=view.Creation;
  if(c.From is "first" or "reset"){
   if(File.Exists(file))File.Copy(file,Path.Combine(folder,"backup-"+DateTime.Now.Ticks+".json"));
   world=Village.New(c.Build);
  }else world.Next(c.Build);
  overlay="";hover=null;Save();
 }
 static void CreateKey(int k){
  switch(k){
   case 13:Begin();break;
   case 27:if(view.Creation.From=="first")PostQuitMessage(0);else overlay="";break;
   case 87:case 38:view.Creation.Move(0,-1);break;
   case 83:case 40:view.Creation.Move(0,1);break;
   case 65:case 37:view.Creation.Move(-1,0);break;
   case 68:case 39:view.Creation.Move(1,0);break;
  }
 }
 // Пункт меню тратит ход либо открывает окно.
 static void Pick(){if(view.Choose(world))Save();Follow();}
 // Окно, которое попросили открыть меню или разговор.
 static void Follow(){if(view.Request!=""){overlay=view.Request;view.Request="";if(overlay=="talk")Save();}}
 // E и щелчок: с жителем начинается разговор, остальное выполняется сразу.
 static bool Touch(P p){
  if(world.HP>0&&world.Partner(p) is Being a&&world.Near(a)){view.OpenTalk(world,a);overlay="talk";return true;}
  if(world.Unheired(p)=="")return world.Use(p);
  if(world.HP>0&&world.BoxAt(p) is Box box&&world.Reach(box)){view.OpenBox(world,box);overlay="bag";return false;}
  if(world.HP>0&&world.Bench&&p.Dist(world.Player)==1&&world.BuiltAt(p) is {Id:"bench"} work&&work.Holder==world.Id){view.OpenCraft(world,'V');overlay="craft";return false;}
  return world.Use(p);
 }
 static void Bag((bool spent,bool close) done){if(done.spent)Save();if(done.close)overlay="";Follow();}
 static void Key(int k){
  if(view.Focus!=null){
   if(k==27)view.Focus=null;else if(k==38||k==40)view.Cycle(k==38?-1:1);else if(k==13)Pick();return;
  }
  if(overlay=="create"){CreateKey(k);return;}
  if(overlay=="bag"&&world.HP>0){Bag(view.BagKey(world,k));return;}
  if(overlay=="trade"&&world.HP>0){Bag(view.TradeKey(world,k));return;}
  if(overlay=="talk"&&world.HP>0){Bag(view.TalkKey(world,k));return;}
  if(overlay=="build"&&world.HP>0){Bag(view.BuildKey(world,k));return;}
  if(overlay=="journal"&&world.HP>0){Bag(view.JournalKey(world,k));return;}
  if(overlay=="craft"&&world.HP>0){Bag(view.CraftKey(world,k));return;}
  if(world.HP==0){if(k==13)Create("dead");else if(k==27)PostQuitMessage(0);return;}
  if(k==27){overlay=overlay==""?"menu":"";return;}
  if(k==113&&overlay=="menu"){overlay="reset";return;}
  if(k==13&&overlay=="reset"){Create("reset");return;}
  if(k==112){overlay=overlay=="help"?"":"help";return;}
  if(overlay!=""){
   if(k==13&&overlay=="life"){Create("life");return;}
   if(k==13&&overlay=="menu"){Save();PostQuitMessage(0);}
   overlay="";return;
  }
  hover=null;int turn=world.Turn;
  switch(k){
   case 87:case 38:world.Step(Village.Dir[0]);break;
   case 65:case 37:world.Step(Village.Dir[1]);break;
   case 68:case 39:world.Step(Village.Dir[2]);break;
   case 83:case 40:world.Step(Village.Dir[3]);break;
   case 32:world.Wait();break;
   case 69:if(world.Nearby() is P p){if(Touch(p)&&overlay=="talk")Save();}else world.Add("Нужно встать вплотную, по прямой.");break;
   case 71:world.Drop();break;
   case 77:overlay="map";break;
   case 73:overlay="bag";view.OpenBag();break;
   case 67:overlay="craft";view.OpenCraft(world);break;
   case 74:overlay="journal";view.OpenJournal(world);break;
   case 75:overlay="skills";break;
   case 76:overlay="life";break;
  }
  if(turn!=world.Turn)Save();
 }
 static nint Handle(nint h,uint m,nint w,nint l){
  try{
   switch(m){
    case 2:PostQuitMessage(0);return 0;
    case 20:return 1;
    case 275:tick++;InvalidateRect(h,0,false);return 0;
    case 256:
     if((((long)l>>30)&1)==0 || ((int)w is 87 or 65 or 83 or 68 or 37 or 38 or 39 or 40 or 32)&&overlay==""&&Environment.TickCount64-lastKey>=116){
      lastKey=Environment.TickCount64;Key((int)w);
     }
     InvalidateRect(h,0,false);return 0;
    case 516:case 512:case 513:
     GetClientRect(h,out var r);
     int mx=(int)(l&65535)*1280/Math.Max(1,r.r),my=(int)((l>>16)&65535)*800/Math.Max(1,r.b);
     if(overlay=="create"){
      hover=null;
      if(m==513&&view.PickCreation(mx,my) is var (column,row)){if(column<0)Begin();else view.Creation.Pick(column,row);}
      return 0;
     }
     if(overlay=="build"&&world.HP>0){hover=null;if(m==512)view.BuildPoint(world,mx,my);else Bag(view.BuildClick(world,mx,my,m==516));return 0;}
     if(overlay=="journal"&&world.HP>0){hover=null;if(m!=512)Bag(view.JournalClick(world,mx,my,m==516));return 0;}
     if(overlay is "bag" or "craft" or "talk" or "trade"&&world.HP>0){
      hover=null;if(m!=512)Bag(overlay=="bag"?view.BagClick(world,mx,my,m==516):overlay=="talk"?view.TalkClick(world,mx,my,m==516):overlay=="trade"?view.TradeClick(world,mx,my,m==516):view.CraftClick(world,mx,my,m==516));return 0;
     }
     if(m==516){
      if(view.Focus!=null)view.Focus=null;
      else if(world.HP>0&&overlay==""&&view.Pick(mx,my) is P cell){view.OpenActions(cell,mx,my,world);hover=null;}
      return 0;
     }
     if(view.Focus!=null){
      view.Point(mx,my);
      if(m==513){if(view.ActionAt(mx,my)<0)view.Focus=null;else Pick();}
      return 0;
     }
     hover=view.Pick(mx,my);
     if(m==513&&overlay==""&&world.HP>0&&View.Button(mx,my) is >0 and int key){Key(key);return 0;}
     if(m==513&&hover is P p&&overlay==""&&Touch(p)){hover=null;Save();}
     return 0;
    case 15:
     var ps=Marshal.AllocHGlobal(128);var dc=BeginPaint(h,ps);
     try{
      GetClientRect(h,out var size);
      view.Draw(world,tick,hover,overlay);
      view.DrawActions(world);
      StretchDIBits(dc,0,0,size.r,size.b,0,0,1280,800,view.Pixels,[40,1280,-800,2097153,0,0,0,0,0,0],0,0x00CC0020);
     }finally{EndPaint(h,ps);Marshal.FreeHGlobal(ps);}
     return 0;
   }
   return DefWindowProcW(h,m,w,l);
  }catch(Exception ex){Fail(ex);PostQuitMessage(1);return 0;}
 }
 static void Fail(Exception e){if(failed)return;failed=true;MessageBoxW(0,e.ToString(),"Наследие",16);}
 static void Shot(string name){
  view.Draw(world,1,null,overlay);view.DrawActions(world);
  using var f=File.Create(name+".ppm");f.Write("P6\n1280 800\n255\n"u8);
  foreach(int c in view.Pixels){f.WriteByte((byte)(c>>16));f.WriteByte((byte)(c>>8));f.WriteByte((byte)c);}
 }
 static void Main(string[] args){
  if(args.Contains("--check-actions")){ActionChecks.Run();return;}
  if(args.Contains("--render")){
   Shot("Village");overlay="map";Shot("Map");overlay="help";Shot("Help");overlay="";world.Player=new(38,18);Shot("East");world.Player=new(16,40);Shot("South");world.Player=new(16,47);Shot("Gate");
   world.Player=Village.Gate+new P(0,-1);if(!world.Use(Village.Gate))throw new Exception("gate");world.Player=new(16,7);Shot("Pass");overlay="map";Shot("PassMap");overlay="";world.Player=new(24,14);Shot("Creek");world.Player=new(23,29);Shot("Adit");
   overlay="bag";world=Village.New();view.OpenBag();Shot("BagEmpty");
   world.Sword=null;world.World.Hero.Axe=true;world.Ore=2;world.World.Hero.Wood=1;world.Player=new(16,25);world.PutDown(Items.Ore,0,1);world.World.Hero.Wood=4;world.PutDown(Items.Wood,0,2);world.Player=new(16,24);world.World.Hero.Give(Items.Axe,1);world.PutDown(Items.Axe,0,1);view.BagKey(world,13);Shot("Bag");
   overlay="";world.Player=new(16,23);view.OpenActions(new(16,24),480,360,world);Shot("Loot");view.Focus=null;
   overlay="craft";world=Village.New();world.Player=new(12,11);world.Ore=1;view.OpenCraft(world);Shot("CraftAxe");
   world=Village.New(new("carpenter"));world.Player=new(9,38);view.OpenCraft(world,'W');world.World.Hero.Wood=1;Shot("CraftFar");
   overlay="talk";world=Village.New();world.Ore=1;var bran=world.Folks.First(n=>n.Role=="smith");world.Player=bran.At+new P(0,1);view.OpenTalk(world,bran);Shot("TalkBran");
   world.Ore=0;bran.At=new(13,13);world.Player=new(15,14);world.Use(Village.Table);world.Player=bran.At+new P(0,1);view.OpenTalk(world,bran);Shot("TalkThief");
   world=Village.New(new("carpenter"));world.Sword=null;world.Next();var elder=world.Folks.First(n=>n.Role=="old");elder.Name="Велислав Железнобородый";world.Player=elder.At+new P(0,1);view.OpenTalk(world,elder);view.TalkKey(world,50);Shot("TalkOld");
   overlay="trade";world=Village.New();world.Ore=3;bran=world.Folks.First(n=>n.Role=="smith");world.Player=bran.At+new P(0,1);view.OpenTrade(bran);view.TradeKey(world,32);Shot("TradeSell");
   world.Ore=0;world.World.Hero.Money=6;world.World.Hero.Give(Items.Axe,1,1);world.World.Hero.Wood=2;var zhdan=world.Folks.First(n=>n.Role=="sawyer");world.Player=zhdan.At+new P(0,1);view.OpenTrade(zhdan);view.TradeKey(world,40);view.TradeKey(world,40);view.TradeKey(world,39);Shot("TradeBuy");
   world.World.Hero.Money=1;Shot("TradeRefuse");
   overlay="bag";world=Village.New();world.Player=new(16,24);var kit=world.World.Hero;kit.Axe=true;kit.Give(Items.Vest,1);kit.Give(Items.Pack,1);kit.Wood=1;world.Wear(Items.Pack);view.OpenBag();view.BagKey(world,40);view.BagKey(world,40);view.BagKey(world,13);Shot("GearWear");
   world.Wear(Items.Vest);world.Wield(Items.Axe);kit.Wood=5;world.Player=new(16,25);world.PutDown(Items.Wood,0,1);kit.Wood=5;view.OpenBag();view.BagKey(world,40);view.BagKey(world,40);view.BagKey(world,40);view.BagKey(world,13);view.BagKey(world,40);Shot("GearFull");
   overlay="trade";world=Village.New();world.World.Hero.Money=9;zhdan=world.Folks.First(n=>n.Role=="sawyer");world.Player=zhdan.At+new P(0,1);view.OpenTrade(zhdan);view.TradeKey(world,40);Shot("GearBuy");
   overlay="";world.World.Hero.Give(Items.Vest,1);world.World.Hero.Give(Items.Pack,1);world.Player=new(16,24);world.PutDown(Items.Vest,0,1);world.Player=new(15,24);world.PutDown(Items.Pack,0,1);world.Player=new(16,25);world.World.Hero.Give(Items.Vest,1);world.Wear(Items.Vest);Shot("GearGround");
   world=Village.New(new Build("miner","sawmill",Origins.QuickLearner,Origins.WeakBack){Nature="keen"});kit=world.World.Hero;foreach(var id in new[]{Skills.Melee,Skills.Dodge,Skills.Trading,Skills.Smithing,Skills.Woodcutting,Skills.Athletics})kit.Progress(id).Train(12,2);overlay="skills";Shot("Growth");
   overlay="";world.Player=world.Folks.First(n=>n.Role=="wolf").At+new P(-8,0);Shot("Threat");
   overlay="create";view.Creation=new(){Name="Мира"};view.Creation.Pick(1,3);view.Creation.Pick(2,2);view.Creation.Pick(3,2);Shot("CreateNature");
   world=Village.New();kit=world.World.Hero;kit.Give(Items.Axe,1);kit.Give(Items.Cloth,1);kit.Give(Items.Bandage,2);world.Wield(Items.Axe);var beast=world.Folks.First(n=>n.Role=="wolf");beast.Hp=99;world.Player=beast.At+new P(-1,0);while(!kit.Wound)world.Wait();overlay="";Shot("Wound");
   overlay="bag";view.OpenBag();view.BagKey(world,40);view.BagKey(world,40);view.BagKey(world,13);Shot("WoundBag");
   var yara=world.Folks.First(n=>n.Role=="villager");world.Player=yara.At+new P(0,1);overlay="talk";view.OpenTalk(world,yara);Shot("WoundTalk");
   overlay="craft";view.OpenCraft(world);view.CraftKey(world,38);Shot("CraftBandage");
   kit.Progress(Skills.Mining).Train(5,2);foreach(var s in Skills.All)kit.Progress(s.Id).Train(3,2);overlay="skills";Shot("GrowthAll");overlay="help";Shot("Help");
   world=Village.New();kit=world.World.Hero;kit.Give(Items.Axe,1,1,41);kit.Give(Items.Axe,1,0,30);kit.Give(Items.Club,1,0,9);kit.Money=12;kit.Hand=Items.Axe;world.Ore=1;world.Player=new(12,11);var brann=world.Folks.First(n=>n.Role=="smith");brann.At=new(13,11);
   overlay="bag";view.OpenBag();view.BagKey(world,13);view.BagKey(world,40);Shot("Repair");overlay="bag";view.OpenBag();view.BagKey(world,40);view.BagKey(world,13);Shot("Broken");
   overlay="talk";view.OpenTalk(world,brann);Shot("RepairTalk");
   var saw=world.Folks.First(n=>n.Role=="sawyer");world.Player=saw.At+new P(0,1);overlay="trade";view.OpenTrade(saw);Shot("RepairTrade");
   world=Village.New();kit=world.World.Hero;world.Player=new(17,10);kit.Wood=1;overlay="";view.OpenActions(new(18,10),480,300,world);Shot("ChestMenu");view.Focus=null;
   overlay="bag";view.OpenBox(world,Property.Boxes[0]);view.BagKey(world,40);view.BagKey(world,13);Shot("ChestSteal");
   world.Fetch(Property.Boxes[0],world.Inside(Property.Boxes[0]).Last(),2);view.OpenBox(world,Property.Boxes[0]);view.BagKey(world,65);view.BagKey(world,13);Shot("ChestReturn");
   world.Player=new(23,40);world.Stow(Property.Boxes[2],kit.Items.First(s=>s.Id==Items.Wood),1);view.OpenBox(world,Property.Boxes[2]);view.BagKey(world,13);Shot("ChestCommon");
   world.PutDown(Items.Ore,0,1,0,"smith");overlay="";Shot("ChestGround");
   world=Village.New();kit=world.World.Hero;world.Player=new(17,10);world.Fetch(Property.Boxes[0],world.Inside(Property.Boxes[0]).Last(),2);world.Fetch(Property.Boxes[0],world.Inside(Property.Boxes[0]).First(),1);
   var victim=world.Folks.First(n=>n.Role=="smith");world.PutDown(Items.Ore,0,1,0,"smith");world.Player=victim.At+new P(1,0);kit.Money=2;overlay="talk";view.OpenTalk(world,victim);Shot("OwnerFirst");
   victim.Remember("theft",0,0,1);world.Sword=Village.Table;view.OpenTalk(world,victim);view.TalkKey(world,40);Shot("OwnerRefuses");
   overlay="trade";view.OpenTrade(victim);Shot("OwnerTrade");
   overlay="bag";world.Player=new(17,10);victim.At=new(22,18);view.OpenBox(world,Property.Boxes[1]);view.OpenBag();view.BagKey(world,68);Shot("Unseen");overlay="";
   world=Village.New();victim=world.Folks.First(n=>n.Role=="smith");world.Player=victim.At+new P(1,0);overlay="talk";view.OpenTalk(world,victim);view.TalkKey(world,49+world.Replies(victim).FindIndex(r=>r.Id=="work"));Shot("WorkNoOre");
   world.World.Hero.Give(Items.Ore,2);world.Deal(victim,false,Items.Ore,0,2);for(int i=0;i<8;i++)world.Wait();world.Player=victim.At+new P(0,1);view.OpenTalk(world,victim);view.TalkKey(world,49+world.Replies(victim).FindIndex(r=>r.Id=="work"));Shot("WorkForge");
   overlay="";view.Focus=victim.At;Shot("WorkSeen");view.Focus=null;while(victim.Shop!.Count(Items.Axe,0)<2)world.Wait();world.Player=victim.At+new P(0,1);overlay="trade";view.OpenTrade(victim);Shot("WorkDone");overlay="";
   world=Village.New();victim=world.Folks.First(n=>n.Role=="smith");world.World.Hero.Give(Items.Ore,1);world.Player=victim.At+new P(0,1);overlay="talk";view.OpenTalk(world,victim);Shot("OrderOffer");
   view.TalkKey(world,49+world.Replies(victim).FindIndex(r=>r.Id=="take"));world.Player=victim.At+new P(0,1);Shot("OrderTaken");
   view.TalkKey(world,49+world.Replies(victim).FindIndex(r=>r.Id=="deliver"));world.Player=victim.At+new P(0,1);Shot("OrderPart");
   world.World.Hero.Give(Items.Ore,1);view.TalkKey(world,49+world.Replies(victim).FindIndex(r=>r.Id=="deliver"));world.Player=victim.At+new P(0,1);view.OpenTalk(world,victim);Shot("OrderThanks");overlay="";
   world=Village.New();kit=world.World.Hero;kit.Give(Items.Board,6);world.Player=new(16,24);overlay="craft";view.OpenCraft(world);Shot("BuildCraft");overlay="build";view.OpenBuild(world);Shot("BuildPlace");
   view.BuildKey(world,38);Shot("BuildRoad");view.OpenBuild(world);world.Build("crate",new(17,24));overlay="";view.OpenActions(new(17,24),640,400,world);Shot("BuildMenu");view.Focus=null;overlay="build";view.OpenBuild(world,new(17,24));Shot("BuildRaze");
   overlay="";world.Player=Village.Gate+new P(0,-1);world.Use(Village.Gate);kit.Give(Items.Board,6);world.Player=new(26,12);foreach(var id in new[]{"crate","bench"})world.Build(id,Village.Dir.Select(d=>world.Player+d).First(q=>world.Unsuited(q)==""));Shot("BuildCamp");overlay="map";Shot("BuildMap");overlay="";
   var camp=world.Built!.First(b=>b.Id=="crate");var store=world.BoxAt(camp.At)!;kit.Items.Clear();kit.Wood=3;kit.Give(Items.Club,1,0,20);kit.Give(Items.Cloth,1);world.Stow(store,kit.Items.First(s=>s.Id==Items.Wood),2);world.Stow(store,kit.Items.First(s=>s.Id==Items.Cloth),1);
   world.Name(camp.At);world.Name(camp.At);view.OpenActions(camp.At,640,300,world);Shot("CampMenu");view.Focus=null;overlay="bag";view.OpenBox(world,store);Shot("CampStore");
   overlay="craft";view.OpenCraft(world,'V');view.CraftKey(world,39);Shot("CampCraft");overlay="bag";view.OpenBag();view.BagKey(world,13);view.BagKey(world,40);Shot("CampMend");
   overlay="map";Shot("CampMap");overlay="build";view.OpenBuild(world,camp.At);Shot("CampMark");world.Player=Regions.PassSign+new P(0,1);world.Use(Regions.PassSign);overlay="map";Shot("CampAway");overlay="";
   world.World.Hero.Give(Items.Ore,1,0,0,"smith");world.Player=new(12,11);world.Ore=2;kit.Items.RemoveAll(s=>s.Id!=Items.Ore);world.Craft("axe");world.Player=new(16,24);world.PutDown(Items.Axe,0,1);
   world.Next();var former=world.Folks.First(n=>n.Role=="old");world.Player=former.At+Village.Dir.First(d=>world.Passable(former.At+d)&&world.At(former.At+d)==null);overlay="talk";view.OpenTalk(world,former);view.TalkKey(world,40);view.TalkKey(world,40);Shot("HeirTalk");
   view.TalkKey(world,13);Shot("HeirGiven");kit=world.World.Hero;world.Player=new(16,24);world.PickUp(new(16,24),Items.Axe,0,1);kit.Reset(kit.Items.First(s=>s.Id==Items.Axe),20);kit.Give(Items.Ore,1);world.Player=new(12,11);world.Mend(Items.Axe,0,20,false);
   overlay="bag";view.OpenBag();Shot("HeirCard");view.BagKey(world,72);Shot("HeirStory");
   world.Player=Village.Gate+new P(0,-1);world.HP=0;kit.Died=world.World.Month;world.Next();overlay="map";Shot("HeirMap");world.Player=Village.Gate+new P(0,-1);world.Use(Village.Gate);world.Player=new(26,12);world.HP=10;
   overlay="";view.OpenActions(camp.At,640,300,world);Shot("HeirMenu");view.Focus=null;overlay="build";view.OpenBuild(world,camp.At);Shot("HeirBuild");overlay="bag";view.OpenBox(world,world.BoxAt(camp.At)!);Shot("HeirStore");
   overlay="";world.TakeOver(camp.At);view.OpenActions(camp.At,640,300,world);Shot("HeirOwn");view.Focus=null;overlay="";
   overlay="journal";view.OpenJournal(world);Shot("JournalCamp");world.Track("camp");kit=world.World.Hero;world.Fetch(world.BoxAt(camp.At)!,world.Inside(world.BoxAt(camp.At)!).First(s=>s.Id==Items.Wood),2);world.Player=Regions.PassSign+new P(0,1);world.Use(Regions.PassSign);
   var client=world.Folks.First(n=>n.Role=="sawyer");world.Player=client.At+Village.Dir.First(d=>world.Passable(client.At+d)&&world.At(client.At+d)==null);world.Say(client,"take");kit.Items.Add(new(){Id=Items.Axe,Count=1,Quality=1,Wear=9,Tale=new(){Maker=0,Holder=2,Past=[new(){Kind="passed",From=0,Life=2,Turn=14}]}});world.Track("order");view.OpenJournal(world);Shot("JournalOrder");overlay="";Shot("GoalOrder");
   world=Village.New();overlay="journal";view.OpenJournal(world);Shot("JournalNew");world.Track("free");overlay="";Shot("GoalFree");
   overlay="";return;
  }
  try{
   Directory.CreateDirectory(folder);
   if(File.Exists(file))world=JsonSerializer.Deserialize<Village>(File.ReadAllText(file))??throw new InvalidDataException();
   else Create("first");
   SetProcessDPIAware();
   var c=new Cls{style=3,proc=Handler,instance=GetModuleHandleW(0),name="LegacyVillage04",cursor=LoadCursorW(0,32512)};
   if(RegisterClassW(ref c)==0)throw new Exception("Window registration failed");
   int sx=GetSystemMetrics(0),sy=GetSystemMetrics(1),width=Math.Min(1440,Math.Min(sx-50,(sy-110)*8/5)),height=width*5/8+35;
   var hwnd=CreateWindowExW(0,c.name,"Наследие   •   Соль-Дол   /   0.9.0"+(playtest?"   /   плейтест":""),0x10CF0000,(sx-width)/2,(sy-height)/2,width,height,0,0,c.instance,0);
   if(hwnd==0)throw new Exception("Window creation failed");
   SetTimer(hwnd,1,80,0);
   while(GetMessageW(out var msg,0,0,0)>0)DispatchMessageW(ref msg);
  }catch(Exception ex){Fail(ex);}
 }
}
