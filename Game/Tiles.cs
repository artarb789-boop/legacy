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
  if(map.Town&&Village.Floor(p))return -1;
  bool trail=!map.Town&&t is 'd' or 'z' or 'U' or 'S';
  int group=trail?16:t switch{',' or 'S' or 'G' or 'w' or 'l'=>0,'~'=>32,' ' or 'T' or 'c' or 'o' or 'O' or 'f' or 's' or 'A' or 'L' or 'x' or 'k' or 'C'=>48,_=>-1};
  int variant=Village.Noise(p.X,p.Y,51)%4;
  if(group<0)return -1;
  if(group==48)return group+variant;
  int mask=0;
  foreach(var d in Village.Dir){
   char n=map.GroundAt(p+d);
   if(group==16?n is 'd' or 'z' or 'U' or 'S' or 'e' or 'm' or 'r':t=='~'?n is '~' or 'n' or '+':n is ',' or '+' or '.' or 'S' or 'G' or 'w' or 'l'||n=='#'&&p.Y>33)continue;
   mask|=d.Y<0?1:d.X>0?2:d.Y>0?4:8;
  }
  return mask==0?(t=='~'?60:group==16?56:52)+variant:group+mask;
 }
 // Скалы перевала и тёмный пол штольни. Готовых покрытий для них в наборе нет.
 void PaintRock(P p,char t,int[] b){
  int salt=70;int N(int n)=>Village.Noise(p.X,p.Y,salt++)%n;
  void D(int u,int v,int w,int h,int c){for(int j=Math.Max(v,0);j<Math.Min(40,v+h);j++)for(int i=Math.Max(u,0);i<Math.Min(40,u+w);i++)b[j*40+i]=c;}
  bool rock=t=='r';
  Array.Fill(b,rock?0x3b3f40:0x3a312b);
  for(int i=0;i<(rock?16:40);i++){
   int w=rock?8+N(12):2+N(5),h=rock?5+N(8):1+N(3),u=N(40)-3,v=N(40)-3,c=rock?Mix(0x373b3c,0x656a66,N(200)):Mix(0x2f2722,0x5a4a3d,N(200));
   D(u,v,w,h,c);if(rock){D(u,v,w,1,Mix(c,0xb9bcae,70));D(u,v+h-1,w,2,0x2a2d2e);}
  }
  if(!rock)return;
  if(map.GroundAt(p+new P(0,1))!='r'){D(0,27,40,13,0x2b2d2d);for(int i=0;i<40;i+=5)D(i,28+N(4),4,12,Mix(0x34383a,0x565a57,N(160)));D(0,26,40,2,0x858a80);}
  if(map.GroundAt(p+new P(0,-1))!='r')D(0,0,40,3,0x7d8278);
  if(map.GroundAt(p+new P(-1,0))!='r')D(0,0,3,40,0x5f6461);
  if(map.GroundAt(p+new P(1,0))!='r')D(37,0,3,40,0x2a2d2e);
 }
 static void PaintTile(int id,int[] b){
  for(int i=0,k=id*6400;i<1600;i++,k+=4)b[i]=terrain[k]<<16|terrain[k+1]<<8|terrain[k+2];
 }
}
