#!/usr/bin/env bash
set -eu
core=$(command -v mono)
dir=$(mktemp -d)
mcs -r:System.Drawing -r:System.Windows.Forms -r:System.Management -out:"$dir/USBNet5.exe" Program.cs Dashboard.cs Engine.cs
mcs -out:"$dir/Test5.exe" Test5.cs
cd "$dir"; mkdir platform-tools
cat > platform-tools/adb.exe <<'EOT'
#!/bin/sh
echo "$*" >>../commands
case "$*" in
"devices -l") echo 'List of devices attached'
 if ! test -f ../unplug;then echo 'FIRST123 device product:aa';fi
 echo 'SECOND123 device product:bb'
 echo 'UNAUTHORIZED unauthorized';;
*ro.build.version.sdk) if test "$2" = FIRST123;then echo 31;else echo 34;fi;;
*ro.build.version.release) if test "$2" = FIRST123;then echo 12;else echo 14;fi;;
*ro.product.manufacturer) echo OPPO;;
*ro.product.model) echo "$2";;
*install*) echo Success;;
*"reverse --list") echo 'UsbFfs localabstract:usbnet5 tcp:31505';;
*"am start"*) touch ../connect;;
esac
EOT
cat >platform-tools/gnirehtet.exe <<'EOT'
#!/bin/sh
if test -f ../crashed;then touch ../recovered;fi
while ! test -f ../crash;do
 if test -f ../connect;then mv ../connect ../sent;echo 'INFO TunnelServer: Client #0 connected'; fi
 sleep 0.1
done
mv ../crash ../crashed
EOT
chmod +x platform-tools/*.exe
"$core" Test5.exe
