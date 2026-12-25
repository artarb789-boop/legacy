using Legacy;
partial class View {
 static byte[] ReadTiles(string name,int bytes){
  using var stream=typeof(View).Assembly.GetManifestResourceStream("Legacy."+name)!;
  if(stream.Length!=bytes)throw new InvalidDataException(name);
  var data=new byte[bytes];stream.ReadExactly(data);return data;
 }
 static readonly byte[] terrain=ReadTiles("terrain",64*40*40*4),objects=ReadTiles("objects",16*64*64*4);
 void ObjectTile(int x,int y,int id)=>Stamp(x,y,id,false,objects);
 int Texture(P p,char t){
  if(Village.Floor(p))return -1;
  int group=t switch{',' or 'S' or 'G' or 'w' or 'l'=>0,'~'=>32,' ' or 'T' or 'c' or 'o' or 'O' or 'f' or 's' or 'A' or 'L' or 'x' or 'k'=>48,_=>-1};
  int variant=Village.Noise(p.X,p.Y,51)%4;
  if(group<0)return -1;
  if(group==48)return group+variant;
  int mask=0;
  foreach(var d in Village.Dir){
   char n=map.TileAt(p+d);
   if(t=='~'?n is '~' or 'n' or '+':n is ',' or '+' or '.' or 'S' or 'G' or 'w' or 'l'||n=='#'&&p.Y>33)continue;
   mask|=d.Y<0?1:d.X>0?2:d.Y>0?4:8;
  }
  return mask==0?(t=='~'?60:52)+variant:group+mask;
 }
 static void PaintTile(int id,int[] b){
  for(int i=0,k=id*6400;i<1600;i++,k+=4)b[i]=terrain[k]<<16|terrain[k+1]<<8|terrain[k+2];
 }
}
