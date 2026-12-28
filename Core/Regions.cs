namespace Legacy;
// Местность: размеры, название и исходная карта. Изменения игрока хранит Village.
public sealed record Region(string Id,string Name,string Where,int W,int H,Func<P,char> Tile);
// Состояние местности, в которой героя сейчас нет. Её время стоит.
public sealed class Area {
 public int Local {get;set;}
 public List<Being> Folks {get;set;}=[];
 public List<P> Graves {get;set;}=[];
 public HashSet<P> Stumps {get;set;}=[];
 public HashSet<P> Planks {get;set;}=[];
 public List<Loot> Ground {get;set;}=[];
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public List<Site>? Built {get;set;}
}
public static class Regions {
 // ID попадают в сохранения, менять их нельзя.
 public const string SolDol="sol_dol",IronPass="iron_pass";
 public static readonly P PassSign=new(16,1),Fork=new(16,6),AditSign=new(22,26),Journal=new(24,30);
 // r скала, d тропа, z осыпь, U и S указатели, e вход в штольню, m её пол, j журнал, v вагонетка.
 static readonly string[] pass="""
  rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrUrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrr  r ddd r   rrrrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrr    ddd     rrrrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrr   ddd    rrrrrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrr T  ddd      rr rrr   rrr   rrrrrrrrrrrr
  rrrrrdddddddddddSddddddddd  T            rrrrrrrrrr
  rrrrzdddddddddddddddddddddT          T  rrrrrrrrrrr
  rrrrzzzrrrr T T oTTTT rrddT   T  T T    rrrrrrrrrrr
  rrrrzzzrrrrrr rrrrr   rrddT          o T rrrrrrrrrr
  rrrrzzzzzzzzzrrrrrrrrrr dd     o         rrrrrrrrrr
  rrrrzzzzzzzzzrrrrrrrrrrrdd       T ToT  rrrrrrrrrrr
  rrrrrrrrrrzzzrrrrrrrrrrrdd  oo   o      rrrrrrrrrrr
  rrrrrrrrrrzzzrrrrrrrrrr dd o     T       rrrrrrrrrr
  rrrrzzzzzzzzzrrrrrrrrrr ddrr rrrrrr   r  rrrrrrrrrr
  rrrrzzzzzzzzzrrrrrr~~~~~~~~~~~~~         rrrrrrrrrr
  rrrrzzzrrzzzzrrrrrr~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~r
  rrrrzzzrrzzzzrrrrrrrrrr ddr   r ~~~~~~~~~~~~~~~~~~r
  rrrrzzzrrrrrrrrrrrrrrrr ddT T    T       rrrrrrrrrr
  rrrrzzzzzzzzzrrrrrrrrrrrdd  T    o  T  Trrrrrrrrrrr
  rrrrzzzzzzzzzrrrrrrrrrrrdd      T  TT    rrrrrrrrrr
  rrrrrrrrrrzzzrrrrrrrrrr dd     T         rrrrrrrrrr
  rrrrrrrrrrzzzrrrrrrrrrrrddT             rrrrrrrrrrr
  rrrrrrrrrrzzzrrrrrrrrrrrdd T             rrrrrrrrrr
  rrrrrrrrrrzzzrrrrrrrdddddd o  T       T rrrrrrrrrrr
  rrrrrrrrrrdddddddddddddddd   rrr   rrr  rrrrrrrrrrr
  rrrrrrrrrrddddddddddddSdddrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrrrrrrrrerrrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrrrrrrmmmmmmrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrrrrrrmmmmmvrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrrrrrrmmmjmmrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrrrrrrmmmmmmrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr
  rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr
  """.Split('\n').Select(s=>s.TrimEnd('\r')).ToArray();
 public static readonly Region[] All=[
  new(SolDol,"Соль-Дол","в Соль-Доле",Village.W,Village.H,Village.Tile),
  new(IronPass,"Железный перевал","на Железном перевале",51,35,p=>p.X<0||p.Y<0||p.X>=51||p.Y>=35?'r':pass[p.Y][p.X])];
 public static Region Get(string id)=>All.First(r=>r.Id==id);
 // Жители местности при первом посещении.
 public static Area Fresh(string id){
  var a=new Area();
  if(id==IronPass)a.Folks.Add(new(){Name="Горный волк",Role="wolf",At=new(11,16),Home=new(11,16)});
  return a;
 }
}
