set -eu
sdk=${ANDROID_HOME:?Set ANDROID_HOME to your Android SDK}
export PATH="$sdk/build-tools/35.0.0:$PATH"
j="$sdk/platforms/android-35/android.jar"
b=$(mktemp -d)
mkdir "$b/classes" "$b/dex" "$b/gen"
aapt2 compile --dir app/src/main/res -o "$b/res.zip"
aapt2 link -I "$j" --manifest app/src/main/AndroidManifest.xml --min-sdk-version 29 --target-sdk-version 33 --version-code 5 --version-name 5.0 --java "$b/gen" -o "$b/base.apk" "$b/res.zip"
javac -source 8 -target 8 -bootclasspath "$j:$sdk/build-tools/35.0.0/core-lambda-stubs.jar" -d "$b/classes" $(find app/src/main/java "$b/gen" -name '*.java' ! -name GnirehtetActivity.java)
jar cf "$b/classes.jar" -C "$b/classes" .
d8 --lib "$j" --min-api 29 --output "$b/dex" "$b/classes.jar"
jar uf "$b/base.apk" -C "$b/dex" classes.dex
zipalign -f 4 "$b/base.apk" "$b/aligned.apk"
export PASS=$(openssl rand -hex 20)
keytool -genkeypair -keystore "$b/test.p12" -storepass:env PASS -keyalg RSA -keysize 3072 -validity 3650 -alias usbnet -dname CN=USBNet5Universal
apksigner sign --ks "$b/test.p12" --ks-pass env:PASS --out USBNet.apk "$b/aligned.apk"
rm "$b/test.p12"
apksigner verify --verbose USBNet.apk
aapt dump badging USBNet.apk|head -13
