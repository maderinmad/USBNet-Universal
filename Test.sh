set -eu
mcs Test.cs
export HOME=$(mktemp -d)
cp Test.exe USBNet4.exe "$HOME"
cd "$HOME"
dir=USBNet/platform-tools
mkdir -p "$dir"
echo test1234 >phone
cat >"$dir/adb.exe" <<'EOT'
#!/bin/sh
echo "$*" >>"$HOME/adb.log"
case "$*" in
"-d get-serialno") cat "$HOME/phone";;
"-s test1234 get-state") echo device;;
*"dumpsys activity"*) echo GnirehtetService;;
*"am start"*) echo go > "$HOME/go";;
*install*) echo Success;;
*"reverse --list") if test -f "$HOME/mapLost";then mv "$HOME/mapLost" "$HOME/mended";exit 0;fi; echo "UsbFfs localabstract:usbnetdort tcp:31420";;
esac
EOT
cat >"$dir/gnirehtet.exe" <<'EOT'
#!/bin/sh
echo "$*" >>"$HOME/relay.log"
while ! test -f "$HOME/crash";do
 if test -f "$HOME/go";then
  mv "$HOME/go" "$HOME/prev"
  if test -f "$HOME/crashed" && ! test -f "$HOME/first";then
    touch "$HOME/first"
  else
    echo "INFO TunnelServer: Client #0 connected"
  fi
 fi
 sleep 0.15
done
mv "$HOME/crash" "$HOME/crashed"
EOT
chmod +x "$dir"/*.exe
mono Test.exe
cat relay.log adb.log Durum42.txt
test "$(grep -c 'relay -p 31420' relay.log)" -eq 3
test "$(grep -c 'start -n tr.usbnet.dort/.Cable' adb.log)" -eq 5
! grep -q 'other' adb.log
grep -q 'reverse --remove localabstract:usbnetdort' adb.log

test "$(grep -c 'Telefon tünele bağlandı' Durum42.txt)" -eq 4
grep -q 'Yanıt vermeyen' Durum42.txt
