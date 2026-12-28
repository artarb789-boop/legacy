using System.Text.Json;
using System.Text.Json.Serialization;

namespace Legacy;
public sealed record Fact(int Month, int Place, string Kind, string Text);
public sealed class Report {
    public int Seen {get;set;}
    public int Arrived {get;set;}
    public int Source {get;set;}
    public int Confidence {get;set;}
}
public sealed class Town {
    public string Name {get;set;}="";
    public string Site {get;set;}="";
    public string? Detail {get;set;}
    public int Iron {get;set;}
    public int Wealth {get;set;}
    public int Population {get;set;}
    public int LastMonth {get;set;}
    public int Guard {get;set;}=-1;
    public int Trust {get;set;}
    public Report?[] News {get;set;}=new Report?[3];
}
public sealed class Life : IJsonOnDeserialized {
    public string Name {get;set;}="";
    public int Place {get;set;}
    public int Money {get;set;}
    public int Born {get;set;}
    public int Retired {get;set;}=-1;
    public int Died {get;set;}=-1;
    public int[] Habits {get;set;}=new int[4];
    public int[] Learned {get;set;}=new int[3];
    // Вещи и навыки принадлежат жизни, поэтому следующий герой начинает без них.
    public List<Stack> Items {get;set;}=[];
    [JsonIgnore] public bool Axe {get=>Count(Legacy.Items.Axe)>0;set{if(value!=Axe)Set(Legacy.Items.Axe,value?1:0);}}
    [JsonIgnore] public int Wood {get=>Count(Legacy.Items.Wood);set=>Set(Legacy.Items.Wood,value);}
    // Прежние поля. После загрузки переходят в Items, в новый JSON не пишутся.
    [JsonInclude,JsonPropertyName("Axe"),JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] internal bool? OldAxe {get;set;}
    [JsonInclude,JsonPropertyName("Wood"),JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] internal int? OldWood {get;set;}
    public int Count(string id)=>Items.Where(s=>s.Id==id).Sum(s=>s.Count);
    public int Count(string id,int quality,int wear=0,string? owner=null,Tale? tale=null)=>Items.Where(s=>s.Same(id,quality,wear,owner,tale)).Sum(s=>s.Count);
    public void Give(string id,int count,int quality=0,int wear=0,string? owner=null,Tale? tale=null){
        if(count<=0)return;
        if(Items.FirstOrDefault(s=>s.Same(id,quality,wear,owner,tale??Tale.None)) is Stack own)own.Count+=count;
        else Items.Add(new(){Id=id,Count=count,Quality=quality,Wear=wear,Owner=owner,Tale=tale});
    }
    public bool Lose(string id,int count,int quality,int wear=0,string? owner=null,Tale? tale=null)=>Take(id,count,quality,wear,owner,tale).Count>0;
    // Забирает вещи и возвращает их вместе с историей. Пустой список — столько нет, ничего не изменилось.
    public List<Stack> Take(string id,int count,int quality,int wear=0,string? owner=null,Tale? tale=null){
        var list=new List<Stack>();
        if(count<=0||Count(id,quality,wear,owner,tale)<count)return list;
        foreach(var s in Items.Where(s=>s.Same(id,quality,wear,owner,tale))){int part=Math.Min(count,s.Count);if(part==0)break;count-=part;s.Count-=part;list.Add(s.Part(part));}
        Items.RemoveAll(s=>s.Count<=0);
        if(Hand is string held&&Working(held)==null)Hand=null;
        if(Body is string worn&&Count(worn)==0)Body=null;
        if(Back is string pack&&Count(pack)==0)Back=null;
        return list;
    }
    // Вещь, которой герой сейчас работает: целая, лучшего качества, а из равных самая изношенная.
    public Stack? Working(string id)=>Items.Where(s=>s.Id==id&&!s.Broken).OrderByDescending(s=>s.Quality).ThenByDescending(s=>s.Wear).ThenBy(s=>s.Owner!=null).FirstOrDefault();
    // Меняет износ одной вещи. Оружие остаётся в руке, пока есть чем бить.
    public void Reset(Stack s,int wear,Tale? next=null){
        var (id,quality,owner,hand)=(s.Id,s.Quality,s.Owner,Hand);
        next??=s.Tale;if(!Lose(id,1,quality,s.Wear,owner,s.Past))return;
        Give(id,1,quality,wear,owner,next);Hand=hand!=null&&Working(hand)==null?null:hand;
    }
    // Расход материала: сперва своё, затем худшее качество.
    public bool Spend(string id,int count){
        if(count<0||Count(id)<count)return false;
        while(count>0){var s=Items.Where(s=>s.Id==id).OrderBy(s=>s.Owner!=null).ThenBy(s=>s.Quality).ThenByDescending(s=>s.Wear).First();int part=Math.Min(count,s.Count);Lose(id,part,s.Quality,s.Wear,s.Owner,s.Past);count-=part;}
        return true;
    }
    public void Set(string id,int count){int has=Count(id);if(count>has)Give(id,count-has);else Spend(id,has-count);}
    // Что выбрано оружием вместо «Зари» и кулаков. Сама вещь остаётся в Items.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Hand {get;set;}
    // Надетое на корпус и спину. Это та же вещь из Items, вторая не появляется.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Body {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Back {get;set;}
    // Сколько ударов принято в защите: смягчается каждый второй, начиная с первого.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Struck {get;set;}
    // Незакрытая рана. Сама она не проходит и здоровья каждый ход не отнимает.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Wound {get;set;}
    // Сколько здоровья возвращает перевязь в этих руках.
    [JsonIgnore] public int Care=>2+Math.Min(2,Level(Legacy.Skills.Aid));
    public string? Slot(string slot)=>slot==Legacy.Items.InHand?Hand:slot==Legacy.Items.OnBody?Body:Back;
    public void Fill(string slot,string? id){if(slot==Legacy.Items.InHand)Hand=id;else if(slot==Legacy.Items.OnBody)Body=id;else Back=id;}
    // Копия для примерки: сами вещи и герой не меняются.
    public Life Trial()=>new(){Items=[..Items.Select(s=>s.Part(s.Count))],Stats=Stats,Skills=Skills,Traits=Traits,Hand=Hand,Body=Body,Back=Back,Wound=Wound};
    // Занятое место в половинах.
    [JsonIgnore] public int Used=>Items.Sum(s=>s.Count*s.Info.Weight)-Items.Where(s=>s.Info.Tool).Select(s=>s.Info).Distinct().Sum(i=>i.Weight)-Outfit(i=>i.Weight);
    // Сумма по надетому на корпус и спину. Вещь в руке место занимает, как и раньше.
    int Outfit(Func<ItemInfo,int> part)=>new[]{Body,Back}.OfType<string>().Sum(id=>part(Legacy.Items.Info(id)));
    [JsonIgnore] public int Armor=>Outfit(i=>i.Armor);
    // Сколько таких вещей ещё поместится.
    public int Fits(string id){
        var i=Legacy.Items.Info(id);
        if(i.Weight==0)return int.MaxValue;
        return Math.Max(0,Load*2-Used)/i.Weight+(i.Tool&&Count(id)==0?1:0);
    }
    public Stats Stats {get;set;}=new();
    public Dictionary<string,Progress> Skills {get;set;}=[];
    // Биография выбирается один раз. В старых сохранениях её нет, и герой остаётся странником.
    public string Profession {get;set;}=Origins.Wanderer;
    public string Background {get;set;}=Origins.Unknown;
    public List<string> Traits {get;set;}=[];
    [JsonIgnore] public string Job=>(Origins.Professions.FirstOrDefault(p=>p.Id==Profession)??Origins.Professions[0]).Name;
    int Sum(Func<Trait,int> part)=>Origins.Traits.Where(t=>Traits.Contains(t.Id)).Sum(part);
    [JsonIgnore] public int Boost=>Math.Max(0,50+(Stats.Intelligence-8)*10+Sum(t=>t.Boost));
    // Вероятность уйти от удара в процентах. У обычного героя без опыта её нет.
    [JsonIgnore] public int Evasion=>Math.Clamp((Stats.Dexterity-8)*5+Level(Legacy.Skills.Dodge)*10,0,60);
    // За сколько клеток герой замечает хищника. Зверь чует человека за 6.
    [JsonIgnore] public int Sense=>Math.Max(1,5+Stats.Perception-8);
    // Товары, сделка с которыми уже чему-то научила. Повторная и обратная продажа опыта не даёт.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<string>? Traded {get;set;}
    // Вызывается только при рождении героя: загрузка бонусы не повторяет.
    public void Begin(Build build){
        Profession=build.Profession;Background=build.Background;Traits=[..build.Traits];
        Stats=Origins.Natures.First(n=>n.Id==build.Nature).Stats();
        if(Origins.Professions.First(p=>p.Id==Profession).Skill is string craft){var p=Progress(craft);p.Practice=1;p.Theory=1;}
        if(Origins.Backgrounds.First(b=>b.Id==Background).Skill is string lore){var p=Progress(lore);p.Theory=Math.Min(Legacy.Progress.Max,p.Theory+1);}
    }
    public int Level(string skill)=>Skills.TryGetValue(skill,out var p)?p.Practice:0;
    public Progress Progress(string skill){
        if(!Skills.TryGetValue(skill,out var p))Skills[skill]=p=new();
        return p;
    }
    // Сколько мест в сумке и сколько умеет взять с одного дерева.
    [JsonIgnore] public int Load=>Math.Max(1,3+(Stats.Strength-8)/2+Math.Min(2,Level(Legacy.Skills.Athletics))+Sum(t=>t.Load))+Outfit(i=>i.Room);
    [JsonIgnore] public int Yield=>(Level(Legacy.Skills.Woodcutting)>0?2:1)+(Working(Legacy.Items.Axe)?.Quality>0?1:0);
    // Разовый выбор навыка из прежней версии. После загрузки переходит в Skills, в новый JSON не пишется.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public bool? Felled {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Skill {get;set;}
    void IJsonOnDeserialized.OnDeserialized(){
        void Keep(string id,int level){var p=Progress(id);p.Practice=Math.Max(p.Practice,level);p.Theory=Math.Max(p.Theory,p.Practice);}
        if(Skill=="strength")Keep(Legacy.Skills.Athletics,2);
        if(Skill=="carpentry")Keep(Legacy.Skills.Woodcutting,1);
        else if(Felled==true){var wood=Legacy.Skills.Info(Legacy.Skills.Woodcutting);Progress(wood.Id).Train(wood.Exp,wood.Cap);}
        Felled=null;Skill=null;
        if(OldAxe==true)Give(Legacy.Items.Axe,1);
        Give(Legacy.Items.Wood,OldWood??0);
        OldAxe=null;OldWood=null;
    }
    public int Style=>Array.IndexOf(Habits,Habits.Max());
    public bool Peaceful=>Habits.Sum()==0 || Style==3;
}
public sealed class Relic {
    public string Name {get;set;}="";
    public int Place {get;set;}
    public int Owner {get;set;}=-1;
    public List<string> History {get;set;}=new();
}
public sealed class World {
    public static readonly string[] Tactics={"огонь","засада","боевые машины"};
    public static readonly string[] Guards={"глиняная обмазка","конные дозоры","глушители"};
    public int Version {get;set;}=1;
    public int Seed {get;set;}
    public int Month {get;set;}
    public int Side {get;set;}
    public int Radius {get;set;}
    public int Horizon {get;set;}
    public List<Town> Towns {get;set;}=new();
    public List<Life> Lives {get;set;}=new();
    public List<Fact> Log {get;set;}=new();
    public Relic Key {get;set;}=new();
    [System.Text.Json.Serialization.JsonIgnore] public Life Hero=>Lives[^1];
    [System.Text.Json.Serialization.JsonIgnore] public Town Here=>Towns[Hero.Place];
    static readonly string[] Sites={"монастырь","медный рудник","остов шагохода","солевые топи","склеп королей","завод реликтов"};
    static readonly string[] Details={"запечатанная звонница","тоннель со свежей крепью","разбитая кабина","дорога из чёрного стекла","саркофаг без крышки","стенд испытаний"};
    int Roll(int place,int date,int salt,int n) {
        unchecked {
            uint h=(uint)Seed ^ (uint)place*2654435761u ^ (uint)date*2246822519u ^ (uint)salt*3266489917u;
            h=(h^(h>>16))*0x7feb352du; h=(h^(h>>15))*0x846ca68bu;
            return (int)((h^(h>>16))%(uint)n);
        }
    }
    public static World New(int seed,int side=4,int past=24,int radius=1,string name="Ивар"){
        if(side<2 || side>10 || past<0 || past>1200 || radius<0 || radius>side*2) throw new ArgumentOutOfRangeException();
        var w=new World{Seed=seed,Side=side,Radius=radius,Horizon=past};
        string[] roots={"Мгла","Соль","Торн","Кость","Лён","Грань","Вяз","Медь","Ворон","Иней"};
        string[] ends={"Яр","Брод","Дол","Ключ","Мыс","Холм","Ров","Лог","Край","Порт"};
        for(int i=0;i<side*side;i++){
            int k=(i*37+w.Roll(0,0,99,100))%100;
            w.Towns.Add(new Town{Name=roots[k%10]+"-"+ends[k/10],Site=Sites[w.Roll(i,0,1,6)],Iron=2+w.Roll(i,0,2,5),Population=45+w.Roll(i,0,4,156),Wealth=15+w.Roll(i,0,3,22)});
        }
        w.Key=new Relic{Name="Сердце последнего шагохода",Place=w.Roll(0,0,6,2)==0?1:side};
        w.Key.History.Add("До первой жизни · обломки у "+w.Towns[w.Key.Place].Name);
        w.Lives.Add(new Life{Name=name});
        for(int i=0;i<past;i++)w.Tick(true);
        w.Hero.Born=w.Month;
        w.Visit();
        w.Record(0,"life",name+" начинает путь.");
        return w;
    }
    public IEnumerable<int> Roads(int p){
        if(p%Side>0)yield return p-1;
        if(p%Side<Side-1)yield return p+1;
        if(p>=Side)yield return p-Side;
        if(p<Towns.Count-Side)yield return p+Side;
    }
    public int Range(int p)=>Math.Abs(p%Side-Hero.Place%Side)+Math.Abs(p/Side-Hero.Place/Side);
    void Record(int p,string kind,string text)=>Log.Add(new Fact(Month,p,kind,text));
    // The distant economy is evaluated lazily. All transactions first settle past production.
    public void Settle(int p){
        var t=Towns[p];
        var dt=Month-t.LastMonth;
        if(dt==0)return;
        int Income(int m)=>m/(t.Site==Sites[1]?1:3);
        t.Iron=Math.Min(12,t.Iron+Income(Month)-Income(t.LastMonth));
        t.Wealth=Math.Min(60,t.Wealth+dt);
        t.Population=Math.Min(400,t.Population+Month/12-t.LastMonth/12);
        t.LastMonth=Month;
    }
    void Visit(){
        Settle(Hero.Place);
        Here.Detail??=Details[Array.IndexOf(Sites,Here.Site)]+" · уцелело зданий: "+(1+Roll(Hero.Place,0,53,7));
    }
    void Hear(int p,int way,int confidence){
        var t=Towns[p];
        t.News[way]=new Report{Seen=Month,Arrived=Month,Source=p,Confidence=Math.Min(4,(t.News[way]?.Confidence??0)+confidence)};
    }
    void Raid(Life who,int way,bool seen){
        int p=who.Place;Settle(p);
        var t=Towns[p];
        bool blocked=t.Guard==way;
        int take=blocked?0:Math.Min(t.Wealth,(seen?8:3)+who.Learned[way]);
        t.Wealth-=take;who.Money+=take;who.Habits[way]++;
        if(seen){
            Hear(p,way,2);t.Trust--;
            if(!blocked)t.Population=Math.Max(5,t.Population-1);
        }
        Record(p,"raid",$"{who.Name} · {Tactics[way]} · "+(blocked?"охрану не пройти":$"добыча {take}")+(seen?". Выжил свидетель.":". Свидетелей нет."));
    }
    public void Attack(int way,bool visible=true){
        if(way<0 || way>2)throw new ArgumentOutOfRangeException();
        Raid(Hero,way,visible);Tick();
    }
    void Help(Life who){
        int p=who.Place;Settle(p);var t=Towns[p];
        int wage=Math.Min(t.Wealth,4);t.Wealth-=wage;who.Money+=wage;who.Habits[3]++;
        t.Iron=Math.Min(12,t.Iron+2);t.Trust++;
        if(t.Guard<0 && t.News.All(x=>x==null))Hear(p,Roll(p,0,221,3),1);
        Record(p,"craft",$"{who.Name} снабжает мастерскую железом. Оплата {wage}.");
    }
    public void Work(){Help(Hero);Tick();}
    public bool Travel(int dest){
        if(!Roads(Hero.Place).Contains(dest))return false;
        Hero.Place=dest;Tick();Visit();return true;
    }
    public bool Search(){
        if(Key.Owner>=0 || Key.Place!=Hero.Place)return false;
        Key.Owner=Lives.Count-1;
        Key.History.Add($"{Month} · {Hero.Name} находит реликвию у {Here.Name}");
        Hero.Learned[2]+=2;
        Record(Hero.Place,"relic",Key.History[^1]);Tick();return true;
    }
    public void Retire(string name,int skip=6){
        if(skip<0 || skip>600)throw new ArgumentOutOfRangeException();
        Hero.Retired=Month;
        int start=Hero.Place;
        Record(start,"retire",Hero.Name+" продолжает жить самостоятельно.");
        Lives.Add(new Life{Name=name,Place=start,Born=Month+skip});
        for(int i=0;i<skip;i++)Tick();
        Visit();Record(start,"life",name+" начинает путь.");
    }
    public bool Meet(int id){
        if(id<0 || id>=Lives.Count-1)return false;
        var old=Lives[id];
        if(old.Died>=0 || old.Place!=Hero.Place || Hero.Money<4)return false;
        int way=old.Peaceful?2:old.Style;
        if(Hero.Learned[way]>=2)return false;
        old.Money+=4;Hero.Money-=4;Hero.Learned[way]+=2;
        Record(Hero.Place,"lesson",$"{old.Name} даёт урок герою «{Hero.Name}» · {Tactics[way]} (+2 к добыче).");
        Tick();return true;
    }
    void Act(int id){
        var a=Lives[id];if(a.Died>=0)return;
        int p=a.Place;
        if(Month-a.Born>=420+Roll(id,0,93,300)){
            a.Died=Month;Record(p,"death",a.Name+" умирает.");
            if(Key.Owner==id){
                Key.Owner=-1;Key.Place=p;Key.History.Add($"{Month} · после смерти {a.Name} реликвия осталась у {Towns[p].Name}");
                Record(p,"relic",Key.History[^1]);
            }
            return;
        }
        if((Month-a.Retired)%4!=0)return;
        if(a.Peaceful){Help(a);return;}
        if(Towns[p].Guard==a.Style || Towns[p].Wealth<5){
            var next=Roads(p).OrderBy(q=>Towns[q].Guard==a.Style).ThenBy(q=>Roll(q,Month,id,100)).First();
            a.Place=next; Record(p,"move",$"{a.Name} меняет стоянку → {Towns[next].Name}.");
        }else Raid(a,a.Style,true);
    }
    public void Tick(bool history=false){
        Month++;
        if(history && Month%9==0){
            int p=Roll(0,Month,64,Towns.Count),way=Roll(p,Month,77,3);
            Hear(p,way,2);Record(p,"history","Старый набег · "+Tactics[way]);
        }
        for(int i=0;i<Lives.Count-1;i++)Act(i);
        var arrivals=new List<(int dest,int way,Report r)>();
        for(int p=0;p<Towns.Count;p++){
            var t=Towns[p];
            if(Range(p)<=Radius || Month%12==0)Settle(p);
            for(int w=0;w<3;w++){
                var r=t.News[w];if(r==null)continue;
                if(Month-r.Seen>=24){
                    t.News[w]=null;
                    if(t.Guard==w){t.Guard=-1;Record(p,"forget","Охрана забыла приём · "+Guards[w]);}
                    continue;
                }
                if(Month-r.Arrived<2 || r.Confidence<=1)continue;
                foreach(int q in Roads(p)){
                    var prior=Towns[q].News[w];
                    if(prior!=null && prior.Seen>=r.Seen)continue;
                    arrivals.Add((q,w,new Report{Source=r.Source,Arrived=Month,Seen=r.Seen,Confidence=r.Confidence-1}));
                }
            }
            int best=Enumerable.Range(0,3).Where(w=>t.News[w] is {Confidence:>=2} r && Month-r.Arrived>=2)
                .OrderByDescending(w=>t.News[w]!.Confidence).ThenByDescending(w=>t.News[w]!.Seen).FirstOrDefault(-1);
            if(best<0 || t.Guard==best)continue;
            Settle(p);
            if(t.Iron<3)continue;
            t.Iron-=3;t.Guard=best;Record(p,"defence","Мастерская вводит защиту · "+Guards[best]+" (−3 железа).");
        }
        foreach(var (q,w,r) in arrivals){
            var old=Towns[q].News[w];
            if(old!=null && (old.Seen>r.Seen || old.Seen==r.Seen && old.Confidence>=r.Confidence))continue;
            Towns[q].News[w]=r;Record(q,"rumour",$"Слух из {Towns[r.Source].Name} · {Tactics[w]}.");
        }
    }
    public string Save()=>JsonSerializer.Serialize(this);
    public static World Load(string data){
        var w=JsonSerializer.Deserialize<World>(data)??throw new InvalidDataException();
        if(w.Version!=1 || w.Towns.Count!=w.Side*w.Side || w.Lives.Count==0)throw new InvalidDataException();
        return w;
    }
}
