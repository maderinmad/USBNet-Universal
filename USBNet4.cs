using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using System.Text.RegularExpressions;

internal class USBNet4 {
  static readonly string root=AppDomain.CurrentDomain.BaseDirectory;
  static readonly string tools=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"USBNet","platform-tools");
  static readonly string adb=Path.Combine(tools,"adb.exe"), exe=Path.Combine(tools,"gnirehtet.exe");
  static readonly string pair=Path.Combine(root,"telefon.txt");
  const string socket="localabstract:usbnetdort", port="31420", pkg="tr.usbnet.dort";
  static string serial;
  static volatile string status="Telefon bekleniyor";
  static volatile bool done=false;
  static EventWaitHandle exit,retry;
  static volatile Process relay;
  static volatile bool linked;
  static volatile int loss;
  static void log(string value){
    status=value;
    try{
      string file=Path.Combine(root,"Durum42.txt");
      if(File.Exists(file)&&new FileInfo(file).Length>65536)File.WriteAllText(file,"");
      File.AppendAllText(file,DateTime.Now.ToString("HH:mm:ss")+" "+value+Environment.NewLine);
    }catch{}
  }
  static void message(object sender,DataReceivedEventArgs e){
    if(sender!=relay||e.Data==null)return;
    if(e.Data.Contains("Client #") && e.Data.EndsWith(" connected"))linked=true;
    if(e.Data.Contains("Client #") && e.Data.EndsWith(" disconnected")){linked=false;loss++;}
  }
  static NotifyIcon icon;
  static Thread thread;
  static bool paired(string s){return !String.IsNullOrEmpty(s)&&s!="unknown"&&Regex.IsMatch(s,@"\A[a-zA-Z0-9._-]{3,100}\z");}
  static Process spawn(string file,string args){
    Process p=new Process();
    p.StartInfo=new ProcessStartInfo(file,args){UseShellExecute=false,CreateNoWindow=true,
     WorkingDirectory=tools,RedirectStandardOutput=true,RedirectStandardError=true};
    p.Start();return p;
  }
  static string run(string args,int ms=7000){
    using(Process p=spawn(adb,args)){
      var output=p.StandardOutput.ReadToEndAsync();
      var error=p.StandardError.ReadToEndAsync();
      if(!p.WaitForExit(ms)){try{p.Kill();}catch{} throw new Exception("ADB zaman aşımı");}
      if(!output.Wait(1500)||!error.Wait(1500))throw new Exception("ADB yanıt vermedi");
      string text=output.Result.Trim();
      if(p.ExitCode!=0||error.Result.Contains("SecurityException")||error.Result.Contains("Error:")||text.Contains("SecurityException")||text.Contains("Error:")||text.Contains("Failure ["))
        throw new Exception((text+" "+error.Result).Trim());
      return text;
    }
  }
  static string phone(string cmd,int ms=7000){return run("-s "+serial+" "+cmd,ms);}
  static bool present(){try{return serial==run("-d get-serialno") && phone("get-state")=="device";}catch{return false;}}
  static void install(){
    if(!File.Exists(adb)||!File.Exists(exe))throw new Exception(@"USBNet\platform-tools klasöründe adb.exe ve gnirehtet.exe gerekli.");
    serial=run("-d get-serialno");
    if(!paired(serial)||!present())throw new Exception("Tek bir USB telefonu bağlayıp hata ayıklama iznini onayla.");
    if(File.Exists(pair)&&File.ReadAllText(pair).Trim()!=serial)throw new Exception("Bu klasör başka bir telefonla eşleşmiş.");
    if(!phone("install -r \""+Path.Combine(root,"USBNet.apk")+"\"",120000).Contains("Success"))throw new Exception("APK kurulamadı.");
    File.WriteAllText(pair,serial);
  }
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
    if(relay.WaitForExit(600))throw new Exception("31420 bağlantı noktası kullanılamıyor.");
  }
  static bool mapped(string rows){
    foreach(string row in rows.Split(new char[]{'\n'}, StringSplitOptions.RemoveEmptyEntries)){
      string[] a=Regex.Split(row.Trim(),@"\s+");
      if(a.Length>=2 && a[a.Length-2]==socket && a[a.Length-1]=="tcp:"+port)return true;
    }return false;
  }
  static bool connect(){
    try{
      phone("shell am start -n "+pkg+"/.Cable");
      log("USB hazır · Tünel yanıtı bekleniyor");
      return true;
    } catch{
      log("Otomatik başlatma reddedildi · Telefonda Başlat düğmesine bas");
      phone("shell am start -n "+pkg+"/.Panel");
      return false;
    }
  }
  static void watch(){
    bool attached=false,joined=false,dropped=false,monitor=false;
    int attempts=0,seen=0;
    var watch=Stopwatch.StartNew();
    long next=0;
    log("USBNet 4.2 · Eşleşen USB telefonu bekleniyor");
    try{
      while(!exit.WaitOne(0)){
        try{
          if(!present()){
            if(attached)log("USB bağlantısı kesildi · ADB izni ve kablo bekleniyor");
            attached=false;joined=false;monitor=false;endRelay();
          }else{
            bool manual=retry.WaitOne(0);
            bool failed=relay==null||relay.HasExited;
            if(failed)startRelay();
            bool lostMap=!mapped(phone("reverse --list"));
            if(!attached||manual||failed||lostMap){
              log(!attached?"Eşleşen USB telefonu bulundu":manual?"Elle yeniden bağlanılıyor":failed?"Aktarım yeniden başlatıldı":"USB yönlendirmesi kayboldu");
              phone("reverse "+socket+" tcp:"+port);
              if(lostMap)linked=false;
              attempts=0;monitor=true;joined=false;seen=loss;
              if(!linked || manual){
                monitor=connect();next=watch.ElapsedMilliseconds+9000;
              }
              attached=true;dropped=false;
            }
            if(linked){
              if(!joined)log("USBNet 4.2 · Telefon tünele bağlandı");
              joined=true;monitor=false;seen=loss;
            }else if(joined||seen!=loss){
              joined=false;dropped=true;seen=loss;monitor=true;attempts=0;
              next=watch.ElapsedMilliseconds+8000;
              log("Tünel koptu · Telefonun yeniden bağlanması bekleniyor");
            }else if(monitor && watch.ElapsedMilliseconds>=next){
              string sv=phone("shell dumpsys activity services "+pkg);
              if(attempts>=2){
                monitor=false;
                log("Tünel kurulamadı · Telefon kilidini ve VPN iznini kontrol et");
              }else if(dropped && !sv.Contains("GnirehtetService")){
                monitor=false;log("VPN durdu · Yeniden başlatmak için çift tıkla");
              }else if(!linked){
                attempts++;dropped=false;
                if(sv.Contains("GnirehtetService") && !linked){
                  log("Yanıt vermeyen USBNet 4 servisi yeniden başlatılıyor");
                  phone("shell am force-stop "+pkg);Thread.Sleep(750);
                }
                phone("reverse "+socket+" tcp:"+port);
                monitor=connect();next=watch.ElapsedMilliseconds+12000;
              }
            }
          }
        }catch(Exception e){
          if(!status.StartsWith("ADB hatası"))log("ADB hatası · "+e.GetType().Name+" · "+(e is MissingMethodException?e.Message:(e.TargetSite==null?"":e.TargetSite.Name))+" · Yeniden deneniyor");
        }
        if(exit.WaitOne(1800))break;
      }
    }finally{
      endRelay();
      if(present()){
        try{phone("shell am force-stop "+pkg);}catch{}
        try{phone("reverse --remove "+socket);}catch{}
      }
      log("USBNet 4.2 durduruldu");done=true;
    }
  }
  static int check(){
    if(!paired("AB12")||paired("unknown")||paired("bad -s arg")||!mapped("UsbFfs "+socket+" tcp:31420\r\n")||
       mapped("UsbFfs localabstract:usbnetuc tcp:31419")||mapped("x "+socket+" tcp:314201"))return 1;
    return 0;
  }
  [STAThread] static int Main(string[] args){
    try{
      string mode=args.Length==0?"":args[0];
      if(mode=="check")return check();
      if(mode=="install"){install();return 0;}
      bool first;
      using(Mutex mutex=new Mutex(true,@"Local\USBNet4_Control",out first)){
        exit=new EventWaitHandle(false,EventResetMode.ManualReset,@"Local\USBNet4_End");
        retry=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\USBNet4_Retry");
        if(mode=="stop"){
          if(!first){exit.Set();try{if(!mutex.WaitOne(26000))return 2;}catch(AbandonedMutexException){}}
          return 0;
        }
        if(!first){retry.Set();return 0;}
        serial=File.ReadAllText(pair).Trim();
        if(!paired(serial))throw new Exception("Kur.cmd ile eşleştirmeyi tekrarla.");
        Application.EnableVisualStyles();
        var menu=new ContextMenuStrip();
        var line=menu.Items.Add("USBNet 4");line.Enabled=false;
        menu.Items.Add("Yeniden bağlan",null,delegate{retry.Set();});
        menu.Items.Add("Bağlantıyı kes ve çık",null,delegate{exit.Set();});
        icon=new NotifyIcon{Icon=SystemIcons.Application,Text="USBNet 4",ContextMenuStrip=menu,Visible=true};
        icon.DoubleClick+=delegate{retry.Set();};
        var tick=new System.Windows.Forms.Timer{Interval=600};
        tick.Tick+=delegate{
          if(done){Application.ExitThread();return;}
          string s=exit.WaitOne(0)?"USBNet 4 kapatılıyor":status;
          line.Text=s.Length>130?s.Substring(0,130):s;
          icon.Text=s.Length>62?s.Substring(0,62):s;
        };
        thread=new Thread(watch){IsBackground=true};thread.Start();tick.Start();
        try{Application.Run();}finally{exit.Set();icon.Visible=false;icon.Dispose();thread.Join(4000);}
        GC.KeepAlive(mutex);
      }
      return 0;
    }catch(Exception e){MessageBox.Show(e.Message,"USBNet 4");return 1;}
  }
}
