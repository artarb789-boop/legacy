set -e
sizes=(36x48 38x48 38x50 34x47 40x32 60x60 52x62 40x32 41x49 33x35 40x30 46x46 40x34 34x34 22x22 32x35)
: >Game/art.bin
for i in {0..15}; do
convert Atlas.png -crop "313x313+$((i%4*314))+$((i/4*314))" +repage -fuzz 27% -transparent magenta -trim +repage -filter Box -resize "${sizes[i]}" -channel A -threshold 52% +channel -gravity South -background none -extent 64x64 -depth 8 rgba:- >>Game/art.bin
done
