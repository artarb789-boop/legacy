const fs=require('fs'),{PNG}=require('pngjs')
const sheet=new PNG({width:320,height:320}),data=Buffer.alloc(64*6400)
let seed=345
const R=n=>(seed=seed*16807%2147483647)%n,C=s=>s.split(' ').map(x=>parseInt(x,16)),grass=C('404826 4b542a 545d2b 60692e 727831 90933f b6aa53'),stone=C('504339 685445 786450 87725a 927d64 a28b6b b29c78 c5b18b'),water=C('122e38 143943 18434a 205056 2a6464 3c7e76 69a898 9ac7ab'),earth=C('60402f 755035 865a3b 986a44 a4784d b58858 c89c63')
const a=new Array(1600),b=(x,y,w,h,c)=>{for(let j=Math.max(y,0);j<Math.min(40,y+h);j++)for(let i=Math.max(x,0);i<Math.min(40,x+w);i++)a[j*40+i]=c}
function meadow(){
a.fill(grass[2])
for(let i=0;i<72;i++)b(R(45)-5,R(45)-5,4+R(10),2+R(6),grass[1+R(3)])
for(let i=0;i<82;i++){let x=R(40),y=R(40),c=1+R(4);b(x,y,3,2,grass[c-1]);b(x+1,y-1,2,2,grass[c]);if(!R(3))b(x+3,y-2,1,2,grass[c+1])}
}
function road(){
a.fill(stone[1])
for(let j=0;j<5;j++)for(let i=j%2?-5:0;i<40;){
let w=9+R(8),k=2+R(3),y=j*8
b(i,y+2,w-1,6,stone[k-1]);b(i+1,y,w-3,7,stone[k]);b(i,y+2,w-1,4,stone[k]);b(i+1,y,w-4,1,stone[k+1]);b(i+1,y,2,1,stone[k+2]);b(i+2+R(4),y+R(4)+2,3,2,stone[k+1]);i+=w}
}
function gravel(){
a.fill(earth[3])
for(let i=0;i<76;i++)b(R(40),R(40),3+R(6),2+R(4),earth[2+R(3)])
for(let i=0;i<32;i++){let x=R(40),y=R(40);b(x,y,3,2,earth[1]);b(x,y-1,2,2,earth[4+R(2)])}
}
function stream(){a.fill(water[2]);for(let i=0;i<58;i++)b(R(50)-8,R(40),3+R(14),1+R(3),water[1+R(3)]);for(let i=0;i<7;i++)b(R(40),R(40),R(7)+1,1,water[4+R(2)])}
function edges(m,wet){
let inside=a.slice();meadow()
for(let y=0;y<40;y++)for(let x=0;x<40;x++){
let d=Math.min(m&1?y:50,m&2?39-x:50,m&4?39-y:50,m&8?x:50)
let i=x+y*40,v=d+Math.round(Math.sin(x*.53+y*.23)+Math.sin(y*.71-x*.35))+R(3)
if(wet){
if(v<2)continue
if(v<7)a[i]=stone[[3,5,3,2,0][v-2]]
else if(v<10)a[i]=water[6-(v-7)]
else a[i]=inside[i]
}else if(v>=6||(v>=4&&R(2)))a[i]=inside[i]
}}
for(let id=0;id<64;id++){
let m=id%16
if(id<48){[road,gravel,stream][id>>4]();edges(m,id>=32)}
else if(id<52)meadow()
else if(id<56)road()
else if(id<60)gravel()
else stream()
for(let i=0;i<1600;i++){
let v=a[i]*256+255;data.writeUInt32BE(v,id*6400+i*4);sheet.data.writeUInt32BE(v,((id>>3)*40*320+(id%8)*40+Math.floor(i/40)*320+i%40)*4)
}}
fs.writeFileSync('terrain.png',PNG.sync.write(sheet));fs.writeFileSync('terrain.rgba',data)
