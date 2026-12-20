using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using System.Text;
using System.Text.RegularExpressions;
using System.Management;
using System.Collections.Generic;
using System.Collections.Concurrent;

internal class Device {
 public string Id,State,Name,Version,Brand; public int Api;
 public bool Ready { get{return State=="device"&&Api>=29;} }
 public string Label {get{return ((Brand+" "+Name).Trim()+"   ·   "+Id.Substring(Math.Max(0,Id.Length-5))).Trim();}}
 public Device(string id,string state){Id=id;State=state;Name="Android";Brand=Version="";}
 public Device Copy(){return (Device)MemberwiseClone();}
}
internal class Engine {
 public static volatile bool en;
 public static string T(string tr,string e){return en?e:tr;}
 internal static readonly string root=AppDomain.CurrentDomain.BaseDirectory;
 static readonly string tools=Path.Combine(root,"platform-tools"), adb=Path.Combine(tools,"adb.exe"), exe=Path.Combine(tools,"gnirehtet.exe");
 static readonly string pair=Path.Combine(root,"phones.tsv");
 const string socket="localabstract:usbnet5",port="31505",pkg="tr.usbnet.universal";
 public static volatile string active="",driver="",status="",notice="",selected="";
 public static volatile bool linked,done,paused,busy,quit,conflict,priority;
 public static volatile Device[] list=new Device[0];
 public static volatile string[] saved=new string[0];
 public static readonly AutoResetEvent wake=new AutoResetEvent(false);
 static readonly ConcurrentQueue<string[]> queue=new ConcurrentQueue<string[]>();
 static readonly Dictionary<string,Device> known=new Dictionary<string,Device>();
 static readonly Dictionary<string,Device> cache=new Dictionary<string,Device>();
 static volatile Process relay; static volatile int loss;
 static int seen,attempts; static bool joined,monitor,dropped,manual,attached;
 static readonly Stopwatch clock=Stopwatch.StartNew();static long next;
 static string serial {get{return active;}}
 public static bool valid(string id){return !String.IsNullOrEmpty(id)&&id!="unknown"&&!id.StartsWith("-")&&!id.StartsWith("emulator-")&&!id.Contains("_adb-tls")&&Regex.IsMatch(id,@"\A[a-zA-Z0-9._-]{3,100}\z");}
 public static void ask(string cmd,string id){queue.Enqueue(new string[]{cmd,id});wake.Set();}
 static void log(string value){
    status=value;
    try{
      string file=Path.Combine(root,"USBNet5.log");
      if(File.Exists(file)&&new FileInfo(file).Length>65536)File.WriteAllText(file,"");
      File.AppendAllText(file,DateTime.Now.ToString("HH:mm:ss")+" "+value+Environment.NewLine);
    }catch{}
 }
  static void message(object sender,DataReceivedEventArgs e){
    if(sender!=relay||e.Data==null)return;
    if(e.Data.Contains("Client #") && e.Data.EndsWith(" connected"))linked=true;
    if(e.Data.Contains("Client #") && e.Data.EndsWith(" disconnected")){linked=false;loss++;}
  }
  static Process spawn(string file,string args){
    Process p=new Process();
    p.StartInfo=new ProcessStartInfo(file,args){UseShellExecute=false,CreateNoWindow=true,
     StandardOutputEncoding=Encoding.UTF8,WorkingDirectory=tools,RedirectStandardOutput=true,RedirectStandardError=true};
    p.Start();return p;
  }
  static string run(string args,int ms=7000){
    using(Process p=spawn(adb,args)){
      var output=p.StandardOutput.ReadToEndAsync();
      var error=p.StandardError.ReadToEndAsync();
      if(!p.WaitForExit(ms)){try{p.Kill();}catch{} throw new Exception(T("ADB zaman aşımı","ADB timed out"));}
      if(!output.Wait(1500)||!error.Wait(1500))throw new Exception(T("ADB yanıt vermedi","No ADB response"));
      string text=output.Result.Trim();
      if(p.ExitCode!=0||error.Result.Contains("SecurityException")||error.Result.Contains("Error:")||text.Contains("SecurityException")||text.Contains("Error:")||text.Contains("Failure ["))
        throw new Exception((text+" "+error.Result).Trim());
      return text;
    }
  }
  static string phone(string cmd,int ms=7000){return run("-s "+serial+" "+cmd,ms);}
  static void endRelay(){
    if(relay==null)return;
    try{if(!relay.HasExited){relay.Kill();relay.WaitForExit(2000);}}catch{}
    relay.Dispose();relay=null;
  }
  static void startRelay(){
    endRelay();
    relay=spawn(exe,"relay -p "+port);
    linked=false;relay.OutputDataReceived+=message;relay.ErrorDataReceived+=message;
    relay.BeginOutputReadLine();relay.BeginErrorReadLine();
    if(relay.WaitForExit(600))throw new Exception("Port 31505");
  }
  static bool mapped(string rows){
    foreach(string row in rows.Split(new char[]{'\n'}, StringSplitOptions.RemoveEmptyEntries)){
      string[] a=Regex.Split(row.Trim(),@"\s+");
      if(a.Length>=2 && a[a.Length-2]==socket && a[a.Length-1]=="tcp:"+port)return true;
    }return false;
  }
 static void load(){
    if(!File.Exists(pair))return;
    foreach(string row in File.ReadAllLines(pair)){
       string[] f=row.Split(new char[]{'\t'});
       if(f.Length!=5||!valid(f[0]))continue;
       var d=new Device(f[0],"absent"){Brand=f[1],Name=f[2],Version=f[3]};
       int.TryParse(f[4],out d.Api);known[d.Id]=d;
    }
    saved=known.Keys.ToArray();
 }
 static void save(){
    File.WriteAllLines(pair,known.Values.Select(d=>String.Join("\t",d.Id,d.Brand,d.Name,d.Version,d.Api.ToString())));
    saved=known.Keys.ToArray();
 }
 static string prop(string id,string name){
    var p=Regex.Replace(run("-s "+id+" shell getprop ro."+name),@"[\x00-\x1f]"," ");
    return p.Substring(0,Math.Min(64,p.Length));
 }
 public static Device[] parse(string raw){
    var rows=new List<Device>();
    foreach(string line in raw.Split(new char[]{'\n'},StringSplitOptions.RemoveEmptyEntries)){
      var s=Regex.Split(line.Trim(),@"\s+");
      if(s.Length<2||!valid(s[0])||!(s[1]=="device"||s[1]=="unauthorized"||s[1]=="offline"))continue;
      if(rows.Any(d=>d.Id==s[0]))continue;
      rows.Add(new Device(s[0],s[1]));
    }
    return rows.ToArray();
 }
 static Device[] scan(){
    var now=parse(run("devices -l"));
    foreach(var key in cache.Keys.ToArray())if(!now.Any(d=>d.Id==key&&d.State=="device"))cache.Remove(key);
    for(int i=0;i<now.Length;i++){
      var d=now[i];if(d.State!="device")continue;
      if(cache.ContainsKey(d.Id)){now[i]=cache[d.Id];continue;}
      try{
        int.TryParse(prop(d.Id,"build.version.sdk"),out d.Api);
        d.Version=prop(d.Id,"build.version.release");d.Brand=prop(d.Id,"product.manufacturer");d.Name=prop(d.Id,"product.model");
        if(d.Api>0)cache[d.Id]=d;else d.State="offline";
      }catch{d.State="offline";}
    }
    list=now.Concat(known.Values.Where(k=>!now.Any(d=>d.Id==k.Id)).Select(k=>{Device x=k.Copy();x.State="absent";return x;})).ToArray();
    return now;
 }
 static long lastDriver=-60000;
 static string driverTr="",driverEn="";
 static void drivers(bool force){
    if(force||clock.ElapsedMilliseconds-lastDriver>30000){
      lastDriver=clock.ElapsedMilliseconds;
      try{
       bool missing=false,other=false,android=false;
       using(var q=new ManagementObjectSearcher("SELECT Name,DeviceID,ConfigManagerErrorCode FROM Win32_PnPEntity WHERE Present=True AND DeviceID LIKE 'USB%'")){
        using(var all=q.Get())foreach(ManagementObject row in all){
           int code=Convert.ToInt32(row["ConfigManagerErrorCode"]);
           string name=Convert.ToString(row["Name"]);
           if(code==28)missing=true;
           if(code!=0&&Regex.IsMatch(name,"Android|ADB",RegexOptions.IgnoreCase))android=true;
           if(code!=0)other=true;
        }
       }
       driverTr=android?"Android/ADB sürücü hatası. Aygıt Yöneticisi’ni aç.":missing?"Bir USB aygıtının sürücüsü eksik (28). Telefona ait olduğunu kontrol et.":other?"USB aygıt hatası. Aygıt Yöneticisi’ni kontrol et.":"ADB telefonu yok. Veri kablosunu ve USB hata ayıklamayı kontrol et.";
       driverEn=android?"Android/ADB driver error. Check Device Manager.":missing?"A USB driver is missing (28). Verify which device in Device Manager.":other?"USB device error. Check Device Manager.":"No ADB phone. Check the data cable and USB debugging.";
      }catch{driverTr="Sürücü okunamadı. Aygıt Yöneticisi’ni kontrol et.";driverEn="Driver check unavailable. Check Device Manager.";}
    }
    driver=T(driverTr,driverEn);
 }
 static bool old(bool stop){
    try{using(var h=EventWaitHandle.OpenExisting(@"Local\USBNet4_End")){
      if(stop)h.Set();return true;
    }}catch(WaitHandleCannotBeOpenedException){return false;}catch{return true;}
 }
 static void release(bool connected){
    endRelay();linked=false;
    if(active!=""&&connected){
       try{phone("shell am force-stop "+pkg);}catch{}
       try{phone("reverse --remove "+socket);}catch{}
    }
    active="";joined=monitor=attached=manual=false;
 }
 static bool connect(){
    try{phone("shell am start -n "+pkg+"/.Cable");
      log(T("VPN iznini telefonda onayla. Tünel bekleniyor.","Allow the VPN on your phone. Waiting for tunnel."));return true;
    }catch{
      log(T("Telefonda USBNet 5’i açıp Başlat’a bas.","Open USBNet 5 on your phone and tap Start."));
      phone("shell am start -n "+pkg+"/.Panel"); return false;
    }
 }
 static void tick(){
    bool failed=relay==null||relay.HasExited;
    if(failed)startRelay();
    bool lostMap=!mapped(phone("reverse --list"));
    if(!attached||manual||failed||lostMap){
       phone("reverse "+socket+" tcp:"+port);
       if(lostMap)linked=false;
       attempts=0;monitor=true;joined=false;seen=loss;
       if(!linked||manual){monitor=connect();next=clock.ElapsedMilliseconds+12000;}
       attached=true;manual=dropped=false;
    }
    if(linked){
       if(!joined)log(T("USB tüneli kuruldu.","USB tunnel established."));
       status=T("USB tüneli kuruldu. Uygulama erişimini telefondan test edebilirsin.","USB tunnel established. Test app access on the phone.");
       joined=true;monitor=false;seen=loss;
    }else if(joined||seen!=loss){
       joined=false;dropped=true;seen=loss;monitor=true;attempts=0;
       next=clock.ElapsedMilliseconds+8000;
       log(T("USB tüneli kesildi. Tekrar deneniyor.","USB tunnel lost. Retrying."));
    }else if(monitor&&clock.ElapsedMilliseconds>=next){
       string sv=phone("shell dumpsys activity services "+pkg);
       if(attempts>=2|| (dropped&&!sv.Contains("GnirehtetService"))){
         monitor=false;log(T("VPN iznini kontrol et ve Bağlan’a bas.","Check VPN permission, then press Connect."));
       }else if(!linked){
         attempts++;dropped=false;
         if(sv.Contains("GnirehtetService")){phone("shell am force-stop "+pkg);Thread.Sleep(750);}
         phone("reverse "+socket+" tcp:"+port);monitor=connect();next=clock.ElapsedMilliseconds+12000;
       }
    }
 }
 static void handle(string[] cmd,Device[] now){
    string id=cmd[1];Device target=now.FirstOrDefault(x=>x.Id==id&&x.Ready);
    notice="";
    if(cmd[0]=="scan"){lastDriver=-60000;cache.Clear();drivers(true);return;}
    if(cmd[0]=="pause"){paused=true;release(now.Any(x=>x.Id==active&&x.Ready));log(T("Bağlantı duraklatıldı.","Connection paused."));return;}
    if(cmd[0]=="forget"){
      if(active==id)release(target!=null);
      known.Remove(id);save();if(selected==id)selected="";return;
    }
    if(target==null){notice=T("Telefon hazır değil.","Phone not ready.");return;}
    if(cmd[0]=="pair"){
       log(T("APK yükleniyor. Telefon ekranını kontrol et.","Installing APK. Check the phone screen."));
       busy=true;
       try{
         string r=run("-s "+id+" install -r \""+Path.Combine(root,"USBNet5.apk")+"\"",120000);
         if(!r.Contains("Success"))throw new Exception("Install");
         known[id]=target.Copy();save();
       }catch(Exception e){
         var reason=Regex.Match(e.Message,@"INSTALL_[A-Z_]+");
         notice=T("Yükleme başarısız. USB yükleme iznini kontrol et. ","Install failed. Check USB installation permission. ")+reason.Value;return;
       }finally{busy=false;}
    }
    if(!known.ContainsKey(id))return;
    selected=id;paused=false;manual=true;
 }
 public static string choose(Device[] rows,string preferred,string current,string[] keys){
    var ids=rows.Where(d=>d.Ready&&keys.Contains(d.Id)).Select(d=>d.Id).ToArray();
    if(ids.Contains(preferred))return preferred;if(ids.Contains(current))return current;
    return ids.Length==1?ids[0]:"";
 }
 public static void watch(){
    try{
      load();
      while(!quit){
       try{
        Device[] now=scan();
        string[] cmd;
        while(queue.TryDequeue(out cmd))handle(cmd,now);
        if(quit)break;
        driver=now.Any(x=>x.Ready)?T("ADB ve USB iletişimi hazır.","ADB and USB communication ready."):
         now.Any(x=>x.State=="unauthorized")?T("Telefonun kilidini aç ve USB iznini onayla.","Unlock the phone and allow USB debugging."):
         now.Any(x=>x.State=="offline")?T("ADB çevrimdışı. Kabloyu yeniden tak.","ADB offline. Reconnect USB."):
         now.Length>0?T("Android 10 veya üstü gerekiyor.","Android 10 or later required."):"";
        if(now.Length==0)drivers(false);
        string wanted=paused?"":choose(now,selected,active,saved);
        conflict=old(false);
        if(conflict&&wanted!=""&&priority){
          old(true);Thread.Sleep(800);conflict=old(false);
        }
        if(conflict)wanted="";
        if(wanted!=active){
          release(now.Any(d=>d.Id==active&&d.Ready));active=wanted;
          if(active!="")log(T("USB bağlantısı hazırlanıyor.","Preparing USB connection."));
        }
        if(active!="")tick();
        else status=paused?T("Duraklatıldı","Paused"):conflict?T("4.2 açık. Geçiş seçeneğini kullan.","4.2 is running. Use the switch option."):
          now.Any(x=>x.Ready)?T("Telefonu seçip eşleştir veya bağlan.","Select a phone to pair or connect."):T("USB bekleniyor","Waiting for USB");
       }catch(Exception e){
         string msg=T("Bağlantı tekrar denenecek · ","Retrying connection · ")+(e.Message.Contains("31505")?"TCP 31505":e.GetType().Name);
         if(status!=msg)log(msg);
       }
       wake.WaitOne(1800);
      }
    }catch(Exception e){notice=e.GetType().Name;}
    finally{release(true);done=true;}
 }
}
