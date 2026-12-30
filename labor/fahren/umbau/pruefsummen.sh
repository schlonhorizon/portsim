# Je Testfläche ein Lauf mit 10 Umbauten und die Prüfsumme am Ende. Verglichen wird mit messwerte/pruefsummen.txt
for x in normal eng hafen-a hafen-b hafen-c; do
  echo "$x $(dotnet programm/bin/Release/net10.0/Umbauversuch.dll umbau $x 10 7 | grep -o 'Prüfsumme [0-9a-f]*' | cut -d' ' -f2)"
done
