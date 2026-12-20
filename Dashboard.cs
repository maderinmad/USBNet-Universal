using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;
using System.Globalization;
using System.Collections.Generic;

internal sealed class Dashboard : Form {
 static string T(string t,string e){return Engine.T(t,e);}
 static readonly string settings=Path.Combine(Engine.root,"options.txt");
 static readonly Color ink=Color.FromArgb(17,46,64),teal=Color.FromArgb(5,99,84),muted=Color.FromArgb(70,93,110),mint=Color.FromArgb(100,232,188);
 Label banner,detail,head,model,profile,diag,stat,note,foot;
 Button lang,pair,go,pause,forget,refresh,manager,close;
 CheckBox priority;
 ComboBox devices;
 NotifyIcon tray; ContextMenuStrip menu;
 System.Windows.Forms.Timer pulse=new System.Windows.Forms.Timer();
 string signature="";Device[] phones=new Device[0];
 bool ending;

 EventWaitHandle show,stop;
 static string id(Device d){return d==null?"":d.Id;}
 Device current(){return devices.SelectedIndex>=0&&devices.SelectedIndex<phones.Length?phones[devices.SelectedIndex]:null;}
 Label text(int x,int y,int w,int h,float pt,Color c,bool bold=false){
   Label l=new Label{Bounds=new Rectangle(x,y,w,h),Font=new Font("Segoe UI",pt,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=c,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false,BackColor=Color.Transparent};
   Controls.Add(l);return l;
 }
 Button button(int x,int y,int w,int h,Action action,bool strong=false){
   Button b=new Button{Bounds=new Rectangle(x,y,w,h),Font=new Font("Segoe UI",10,FontStyle.Bold),BackColor=strong?teal:Color.White,ForeColor=strong?Color.White:teal,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
   b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>action();Controls.Add(b);return b;
 }
 void save(){
   try{File.WriteAllLines(settings,new string[]{Engine.en?"EN":"TR",Engine.priority?"1":"0"});}
   catch{MessageBox.Show(T("Ayarlar kaydedilemedi.","Cannot save settings."));}
 }
 void view(){Show();WindowState=FormWindowState.Normal;Activate();}
 void send(string key){Engine.ask(key,id(current()));}
 void remove(){
    if(current()==null)return;
    if(MessageBox.Show(T("Bu telefonu listeden kaldırmak istiyor musun? Telefon uygulaması kalır.","Forget this phone? The app stays on the phone."),"USBNet 5",MessageBoxButtons.YesNo)==DialogResult.Yes)send("forget");
 }
 void requestPair(){
    Device d=current();if(d==null)return;
    if(MessageBox.Show(d.Label+Environment.NewLine+T("USBNet 5 bu telefona yüklensin mi? Cihaz kimliği bu bilgisayara kaydedilir. VPN, telefonun IPv4 trafiğini USB üzerinden bu bilgisayara iletir.","Install USBNet 5 on this phone? Its identifier will be saved locally. The VPN sends the phone’s IPv4 traffic through this computer over USB."),"USBNet 5",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
       Engine.ask("pair",d.Id);
 }
 void end(){
   ending=true;Engine.quit=true;Engine.wake.Set();
   if(tray!=null)tray.Visible=false;
   Hide();
 }
 public Dashboard(EventWaitHandle signal,EventWaitHandle quitEvent,bool demo){
   show=signal;stop=quitEvent;
   Engine.en=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="tr";
   if(File.Exists(settings)){
     string[] opts=File.ReadAllLines(settings);Engine.en=opts.Length>0&&opts[0]=="EN";Engine.priority=opts.Length>1&&opts[1]=="1";
   }
   if(demo)Engine.en=false;
   Text="USBNet 5.0 Universal";Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(238,244,246);
   AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(650,674);FormBorderStyle=FormBorderStyle.FixedSingle;
   StartPosition=FormStartPosition.CenterScreen;MaximizeBox=false;
   try{Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);}catch{}
   var header=text(0,0,650,128,11,Color.White);header.BackColor=ink;
   var brand=text(24,12,470,25,11,mint,true);brand.Text="USBNet   /   5.0   UNIVERSAL";brand.BackColor=ink;brand.BringToFront();
   banner=text(24,40,602,43,17,Color.White,true);banner.BackColor=ink;banner.BringToFront();
   detail=text(24,82,602,34,10,Color.White);detail.BackColor=ink;detail.BringToFront();
   lang=button(514,12,112,29,()=>{Engine.en=!Engine.en;save();localize();});lang.BringToFront();
   head=text(24,139,475,29,11,ink,true);
   refresh=button(512,137,114,32,()=>send("scan"));
   devices=new ComboBox{Bounds=new Rectangle(24,179,602,36),DropDownStyle=ComboBoxStyle.DropDownList,Font=new Font("Segoe UI",12)};
   Controls.Add(devices);devices.SelectedIndexChanged+=(o,e)=>selected();
   model=text(24,218,602,25,11,ink,true);
   profile=text(24,245,602,27,10,muted);
   pair=button(24,286,169,44,requestPair,true);
   go=button(203,286,154,44,()=>send("connect"),true);
   pause=button(367,286,139,44,()=>send("pause"));
   forget=button(516,286,110,44,remove);
   diag=text(24,347,380,34,11,ink,true);
   manager=button(408,347,218,34,()=>{try{Process.Start("mmc.exe","devmgmt.msc");}catch{MessageBox.Show("devmgmt.msc");}});
   stat=text(24,390,602,48,10,ink);stat.BackColor=Color.White;stat.Padding=new Padding(10,0,10,0);
   note=text(24,442,602,55,10,teal,true);
   priority=new CheckBox{Bounds=new Rectangle(24,501,604,34),Checked=Engine.priority,ForeColor=ink,AutoSize=false};
   priority.CheckedChanged+=(o,e)=>{Engine.priority=priority.Checked;save();Engine.wake.Set();};Controls.Add(priority);
   foot=text(24,541,602,56,10,muted);
   button(24,611,170,40,()=>{try{Process.Start("explorer.exe","\""+Engine.root+"\"");}catch{}}).Name="folder";
   close=button(407,611,219,40,end);
   menu=new ContextMenuStrip();
   if(!demo){
     tray=new NotifyIcon{Icon=Icon??SystemIcons.Application,Text=Text,ContextMenuStrip=menu,Visible=true};
     tray.DoubleClick+=(o,e)=>view();
   }
   localize();
   FormClosing+=(o,e)=>{
      if(!ending&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();if(tray!=null)tray.ShowBalloonTip(2000,"USBNet 5",T("USB izleme sürüyor. Çıkmak için simgeyi sağ tıkla.","Still monitoring USB. Right-click the tray icon to exit."),ToolTipIcon.Info);}
      else{Engine.quit=true;Engine.wake.Set();}
   };
   pulse.Interval=600;pulse.Tick+=(o,e)=>{
     if(stop.WaitOne(0))end();
     if(Engine.done){ending=true;Close();return;}
     if(show.WaitOne(0)&&!ending)view();
     update();
   };
   if(!demo)pulse.Start();
 }
 void localize(){
   lang.Text=T("English","Türkçe");head.Text=T("Telefonlar","Phones");
   refresh.Text=T("Yenile","Refresh");pause.Text=T("Duraklat","Pause");forget.Text=T("Unut","Forget");
   diag.Text=T("Bağlantı denetimi","Connection checks");manager.Text=T("Aygıt Yöneticisi","Device Manager");
   priority.Text=T("Kayıtlı telefon bağlandığında 4.2 yardımcısını kapat ve 5.0’ı kullan","Stop the 4.2 helper when a saved phone connects and use 5.0");
   foot.Text=T("Listeden bir telefon seç. Yeni cihaz için Eşleştir’e, kayıtlı cihaz için Bağlan’a bas. Aynı anda tek telefon USB üzerinden internet kullanabilir.","Select a phone. Pair a new device or connect a saved one. Only one phone can use the USB connection at a time.");
   Controls["folder"].Text=T("Klasörü aç","Open folder");
   close.Text=T("Bağlantıyı kes ve çık","Disconnect and exit");
   menu.Items.Clear();menu.Items.Add(T("Paneli aç","Open panel"),null,(o,e)=>view());
   menu.Items.Add(pause.Text,null,(o,e)=>send("pause"));menu.Items.Add(close.Text,null,(o,e)=>end());
   signature="-";update();
 }
 void selected(){
   var d=current();bool paired=d!=null&&Engine.saved.Contains(d.Id);
   pair.Enabled=d!=null&&d.Ready&&!Engine.busy;
   pair.Text=paired?T("Yeniden yükle","Reinstall"):T("Eşleştir","Pair");
   go.Enabled=paired&&d.Ready&&!Engine.busy;
   go.Text=d!=null&&d.Id==Engine.active?T("Tekrar bağlan","Reconnect"):T("Bağlan","Connect");
   pause.Enabled=Engine.active!=""&&!Engine.busy;
   forget.Enabled=paired&&!Engine.busy;
   model.Text=d==null?T("Telefon bulunamadı","No phone detected"):d.State=="absent"?T("Kayıtlı · USB bağlı değil","Saved · USB disconnected"):d.State=="unauthorized"?T("Telefonda USB izni gerekiyor","USB permission required"):d.State=="offline"?T("ADB çevrimdışı","ADB offline"):
     "Android "+d.Version+"    /    API "+d.Api+"    /    "+(paired?T("Kayıtlı","Saved"):T("Yeni telefon","New phone"));
   profile.Text=d==null?T("Bir veri kablosuyla telefonu bilgisayara bağla.","Connect your phone with a USB data cable."):
     d.State!="device"?T("Kabloyu ve ekran kilidini kontrol et.","Check the USB cable and unlock the phone."):
     d.Api<29?T("Android 10 veya üstü gerekli.","Android 10 or later required."):
     d.Api>=33?T("Android 13+  ·  Doğrulama sonrası uyumluluk denetimi","Android 13+  ·  Compatibility check after validation"):
     T("Android 10–12  ·  Klasik uyumluluk","Android 10–12  ·  Classic compatibility");
 }
 public void update(){
   var a=Engine.list;string s=String.Join("|",a.Select(x=>x.Id+x.State+x.Name+x.Api+Engine.saved.Contains(x.Id)));
   if(s!=signature&&!devices.DroppedDown){
     string keep=id(current());signature=s;phones=a;devices.Items.Clear();
     foreach(var d in a)devices.Items.Add(d.Label+(d.State=="absent"?T("   (kayıtlı)","   (saved)"):""));
     int i=Array.FindIndex(a,d=>d.Id==keep);
     if(i<0||a[i].State=="absent") {int other=Array.FindIndex(a,d=>d.Id==Engine.active);if(other<0)other=Array.FindIndex(a,d=>d.Ready);if(other>=0)i=other;}
     if(a.Length>0)devices.SelectedIndex=Math.Max(i,0);
   }
   var act=a.FirstOrDefault(x=>x.Id==Engine.active);
   banner.Text=Engine.busy?T("Telefon kuruluyor","Installing on phone"):Engine.linked?T("USB tüneli bağlı","USB tunnel connected"):Engine.conflict?T("USBNet 4.2 çalışıyor","USBNet 4.2 is running"):Engine.paused?T("Duraklatıldı","Paused"):act!=null?T("Bağlanıyor","Connecting"):T("Bağlantı bekleniyor","Waiting for connection");
   detail.Text=act==null?T("Kayıtlı telefon sayısı  ·  ","Saved phones  ·  ")+Engine.saved.Length:act.Label;
   stat.Text=Engine.driver;
   note.Text=Engine.notice!=""?Engine.notice:Engine.status;
   selected();
 }
 protected override void Dispose(bool disposing){
   if(disposing){pulse.Dispose();if(tray!=null)tray.Dispose();menu.Dispose();}
   base.Dispose(disposing);
 }
}
