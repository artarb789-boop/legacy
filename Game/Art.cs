using Legacy;
partial class View {
 // Рисунок клетки зависит от её текущего вида, поэтому вид входит в ключ.
 readonly Dictionary<(P,char),int[]> ground=new();
 Village map=null!;
 readonly byte[] art=Load();
 static byte[] Load(){
 var asm=typeof(View).Assembly;
 using var r=asm.GetManifestResourceStream("Legacy.art.bin")!;
 byte[] data=new byte[16*64*64*4];r.ReadExactly(data);return data;
 }
 void Stamp(int x,int y,int id,bool grey=false){
 int k=id*64*64*4;
 for(int j=0;j<64;j++)for(int i=0;i<64;i++,k+=4){
 int u=x+i-12,v=y+j-22;
 if(art[k+3]>0&&(uint)u<960&&(uint)v<704){int c=art[k]<<16|art[k+1]<<8|art[k+2];Pixels[v*W+u]=grey?Mix(0x283442,0xc1d3c9,(art[k]+art[k+1]+art[k+2])/3):c;}
 }}
 // Мастер лесопилки временно собран из спрайта кузнеца: седая борода и зелёный фартук.
 void Sawyer(int x,int y){
 int k=64*64*4;
 for(int j=0;j<64;j++)for(int i=0;i<64;i++,k+=4){
 int u=x+i-12,v=y+j-22,r=art[k],g=art[k+1],b=art[k+2];
 if(art[k+3]==0||(uint)u>=960||(uint)v>=704)continue;
 if(r>g&&g>=b&&r is >45 and <165){if(j<38){int s=Math.Min(255,90+r);(r,g,b)=(s,s,s);}else if(j<57)(r,g)=(g*3/4,r*4/5);}
 Pixels[v*W+u]=r<<16|g<<8|b;
 }}
 void Tile(int x,int y,P p,int tick){
 char t=map.TileAt(p);
 if(!ground.TryGetValue((p,t),out var b)){
 b=new int[1600];ground[(p,t)]=b;
 int salt=0;
 int N(int n)=>Village.Noise(p.X,p.Y,salt++)%n;
 void D(int u,int v,int w,int h,int c){
 for(int j=Math.Max(v,0);j<Math.Min(40,v+h);j++)for(int i=Math.Max(u,0);i<Math.Min(40,u+w);i++)b[j*40+i]=c;}
 bool wood=Village.Floor(p);
 if((wood&&t!='#')||t=='+'){
 Array.Fill(b,0x422b24);
 for(int j=0;j<40;j+=10){
 int c=Mix(0x76452f,0xc78a46,N(148));
 D(0,j,40,9,c);D(0,j,40,1,Mix(c,0xffcd77,90));D(N(40),j,1,10,0x553329);
 for(int i=0;i<9;i++)D(N(40),j+2+N(6),N(12),1,Mix(c,0x311820,54));
 }
 if(t=='+'){int j=p.Y==18?0:34;D(0,j,40,6,0x40251e);D(0,j+1,40,3,0xba814e);D(1,j,5,6,0x684235);}
 }else if(t=='n'){
 // Свежие доски поперёк брёвен, в щелях видна вода. Постоянный мост темнее и с перилами.
 Array.Fill(b,0x19424a);
 foreach(int j in new[]{7,28}){D(0,j,40,5,0x4a2f20);D(0,j,40,1,0x8a6038);}
 for(int i=0;i<40;i+=8){
 int top=1+N(3),h=36-N(3),c=Mix(0xb98a4e,0xe6c487,N(150));
 D(i+1,top,6,h,c);D(i+1,top,1,h,Mix(c,0xffe9b8,110));D(i+6,top,1,h,0x6b4527);
 D(i+3,9,2,2,0x4a2f20);D(i+3,30,2,2,0x4a2f20);D(i+2,13+N(12),3,1,Mix(c,0x4a2f20,80));
 }
 }else if(t=='~'){
 Array.Fill(b,0x19424a);
 for(int i=0;i<38;i++)D(N(40),N(40),3+N(17),1+N(3),Mix(0x133645,0x38827c,N(164)));
 foreach(int s in new[]{-1,1})if(map.TileAt(p+new P(s,0)) is not ('~' or 'n')){
 for(int j=0;j<40;j+=4){int w=3+N(5),u=s<0?0:40-w;D(u,j,w,4,0x438982);D(u,j,w-2,3,0x286261);}
 }
 }else{
 Array.Fill(b,0x58602f);
 for(int i=0;i<100;i++)D(N(40),N(40),2+N(9),1+N(6),Mix(0x384b2c,0x929332,N(175)));
 for(int i=0;i<115;i++){int u=N(40),v=N(40),c=Mix(0x344625,0xb7af44,N(182));D(u,v,2,2,c);D(u+2,v-1,1,2,c);}
 if(t is ',' or ':' or '#' or 'S' or 'G'){
 bool wall=t=='#';int h=wall?20:10;
 Array.Fill(b,wall?0x3d302a:0x705a46);
 for(int j=0;j<40;j+=h)for(int i=j/h%2==0?0:-10;i<40;i+=20){
 int c=Mix(t==':'?0x464748:0x79664f,0xd7bd91,N(112)+22);
 D(i,j+1,19,h-2,c);D(i+1,j,17,h-1,c);D(i+1,j,16,2,Mix(c,0xffe6b2,90));
 D(i,j+h-3,19,3,Mix(c,0x30252a,wall?128:55));
 if(wall)D(i,j+h-7,19,4,Mix(c,0x412f29,90));
 for(int m=0;m<7;m++)D(i+N(17),j+2+N(h-5),1+N(4),2,Mix(c,0x574531,N(100)));
 }
 if(!wall)foreach(var d in Village.Dir)if(map.TileAt(p+d) is ' ' or 'T' or 's' or 'c' or 'f' or 'A' or 'o' or 'L'){
 for(int i=0;i<68;i++){
 int u=N(40),v=N(7),c=Mix(0x414622,0xabb33e,N(192));
 D(d.X==0?u:d.X<0?v:38-v,d.Y==0?u:d.Y<0?v:38-v,2+N(4),2+N(3),c);
 }}
 }}
 }
 for(int j=0;j<40;j++)Array.Copy(b,j*40,Pixels,(y+j)*W+x,40);
 if(t=='~')R(x+Village.Noise(p.X,p.Y)%27,y+((tick/4+Village.Noise(p.Y,p.X))%38),9,1,0x66aaa0);
 }
 void Props(P q,int x,int y){
 int n=Village.Noise(q.X,q.Y);
 char t=map.TileAt(q);
 if(t=='s'){
 R(x+11,y+24,19,9,0x2c2a1c);R(x+12,y+17,16,14,0x5b3a26);R(x+10,y+27,4,4,0x5b3a26);R(x+27,y+28,4,3,0x5b3a26);
 R(x+13,y+15,14,7,0xc99a5c);R(x+15,y+17,10,3,0x9a6b3c);R(x+18,y+18,4,1,0xe2bd80);
 }
 if(t=='L'){
 // Поленница: торцы брёвен в три ряда.
 R(x+3,y+32,35,5,0x2c2a1c);
 for(int j=0;j<3;j++)for(int i=0;i<4-j;i++){
 int u=x+2+j*4+i*9,v=y+25-j*8;R(u,v+1,9,7,0x4a2f20);R(u+1,v,7,9,0x4a2f20);R(u+1,v+1,7,7,0xc99a5c);R(u+3,v+3,3,3,0x9a6b3c);
 }}
 if(t=='S'){
 R(x+12,y+34,18,4,0x3a3226);R(x+18,y-6,5,42,0x4a2f20);R(x+19,y-6,2,42,0x8a6038);
 foreach(var (u,v) in new[]{(2,-3),(13,8)}){R(x+u,y+v,26,9,0x3b261b);R(x+u+1,y+v+1,24,7,0xba814e);R(x+u+1,y+v+1,24,1,0xe2bd80);R(x+u+5,y+v+4,15,1,0x4a2f20);}
 }
 if(t=='G'){
 bool left=q.X<Village.Gate.X;
 R(x,y-14,40,54,0x2e2019);
 for(int i=0;i<5;i++){int c=Mix(0x7a4c2c,0xa87442,Village.Noise(q.X,i)%200);R(x+i*8+1,y-12,7,50,c);R(x+i*8+1,y-12,1,50,0xc08a52);}
 foreach(int j in new[]{-6,24}){R(x,y+j,40,5,0x3b4247);R(x,y+j,40,1,0x7d8a90);}
 R(left?x:x+35,y-20,5,60,0x4a2f20);R(left?x+34:x+3,y+10,3,8,Gold);
 }
 if(t=='b'){
 R(x+6,y-2,28,40,0x3b261b);R(x+8,y,24,36,0x8a6038);R(x+9,y+3,22,30,0xd9cfae);R(x+11,y+4,18,8,0xf3ecd4);
 int c=q.X<22?0x7b3b35:0x3d6470;R(x+9,y+14,22,20,c);R(x+9,y+14,22,3,Mix(c,0xffffff,70));
 }
 if(t=='h')Stamp(x,y,8);
 if(t is 't' or 'W')Stamp(x,y,10);
 if(t=='W'){
 R(x+1,y+3,37,9,0x4a2f20);R(x+2,y+4,35,7,0x8a6038);R(x+2,y+4,35,2,0xb98a4e);R(x+34,y+4,4,7,0xe2bd80);
 R(x+16,y-6,3,20,0xc9d3d6);R(x+19,y-6,1,20,0x6f7b80);R(x+14,y-9,8,4,0x4a2f20);
 }
 int a=t switch{'T'=>n%3==0?5:6,'O' or 'o'=>7,'F'=>8,'B'=>9,'='=>10,'A'=>11,'f'=>12,'c'=>13,' ' when n%17==0=>14,_=>-1};
 if(a>=0)Stamp(x,y,a,t=='o');
 }
 void Sprite(int x,int y,string role,int tick){
 if(role=="me")Frame(x,y,40,40,Gold);
 if(role=="sawyer"){Sawyer(x,y);return;}
 Stamp(x,y,role switch{"smith"=>1,"guard"=>2,"wolf"=>4,"villager" or "guide"=>3,_=>0},role=="old");
 }
}
