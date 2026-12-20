using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
internal static class Program {
 [STAThread] static int Main(string[] args){
  try{
   string mode=args.Length>0?args[0]:"";
   if(mode=="check"){
     var rows=Engine.parse("List of devices attached\r\nABC123 device usb:1\r\nXYZ456 device product:abc\r\nemulator-5554 device\n10.0.0.3:5555 device\nadb-test._adb-tls-connect._tcp device\nBAD! device\nX12345 unauthorized\n");
     if(rows.Length!=3||rows[2].State!="unauthorized")return 1;
     rows[0].Api=31;rows[1].Api=34;
     string[] ids={"ABC123","XYZ456"};
     if(Engine.choose(rows,"","",ids)!=""||Engine.choose(rows,"XYZ456","ABC123",ids)!="XYZ456")return 2;
     if(Engine.choose(rows,"XYZ456","",new[]{"ABC123"})!="ABC123")return 3;
     rows[0].Api=28; if(Engine.choose(rows,"","",ids)!="XYZ456")return 4;
     return 0;
   }
   bool first;
   using(var gate=new Mutex(true,@"Local\USBNet5_Gate",out first))
   using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\USBNet5_Show"))
   using(var quit=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\USBNet5_Exit")){
     if(mode=="stop"){
       if(!first){quit.Set();try{if(!gate.WaitOne(25000))return 5;}catch(AbandonedMutexException){}}
       return 0;
     }
     if(!first){if(mode!="tray")signal.Set();return 0;}
     Application.EnableVisualStyles();
     Application.SetCompatibleTextRenderingDefault(false);
     using(var f=new Dashboard(signal,quit,false)){
       var worker=new Thread(Engine.watch){IsBackground=true};
       worker.Start();
       if(mode=="tray"){f.Shown+=(o,e)=>f.Hide();}
       Application.Run(f);
       Engine.quit=true;Engine.wake.Set();worker.Join(4000);
     }
   }
   return 0;
  }catch(Exception e){MessageBox.Show(e.Message,"USBNet 5");return 1;}
 }
}
