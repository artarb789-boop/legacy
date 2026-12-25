from PIL import Image,ImageDraw,ImageFont
import struct
with open('Game/fonts.bin','wb') as f:
 for size in (14,16,18,22,26):
  font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans'+('-Bold' if size in [14,22,26] else '')+'.ttf',size)
  for c in [*range(32,127),*range(1024,1120),183,8212,8594,8592,8211,215,171,187]:
   a=Image.new('L',(36,36));d=ImageDraw.Draw(a);d.text((0,0),chr(c),font=font,fill=255)
   f.write(struct.pack('<HHB',size,c,round(font.getlength(chr(c)))))
   f.write(a.tobytes())
