using System;
using System.IO;
using System.Threading;
using System.Linq;
using System.Reflection;
class Test5{
 static Type type=Assembly.LoadFrom("USBNet5.exe").GetType("Engine");
 static object Get(string name){return type.GetField(name).GetValue(null);}
 static void ask(string cmd,string id){type.GetMethod("ask").Invoke(null,new object[]{cmd,id});}
 static void wait(Func<bool> fn,string msg,int count=60){
   for(int i=0;i<count;i++){if(fn()){Console.WriteLine("OK "+msg);return;}Thread.Sleep(250);}
   throw new Exception(msg+" / "+Get("status")+" / "+Get("notice"));
 }
 static bool on(string id){return (string)Get("active")==id&&(bool)Get("linked");}
 static void Main(){
   var worker=new Thread(()=>type.GetMethod("watch").Invoke(null,null)){IsBackground=true};worker.Start();
   wait(()=>((Array)Get("list")).Length==3,"detect two phones and unauthorized device");
   if(Get("active").ToString()!="")throw new Exception("unexpected pair");
   ask("pair","FIRST123");wait(()=>on("FIRST123"),"pair Android 12");
   ask("pair","SECOND123");wait(()=>on("SECOND123"),"switch to Android 14");
   ask("connect","FIRST123");wait(()=>on("FIRST123"),"switch back");
   File.WriteAllText("unplug","x");wait(()=>on("SECOND123"),"only remaining paired phone");
   File.Delete("unplug");wait(()=>on("FIRST123"),"preferred phone plugged in again");
   File.WriteAllText("crash","x");wait(()=>File.Exists("recovered")&&on("FIRST123"),"recover relay");
   ask("pause","");wait(()=>Get("active").ToString()==""&&!(bool)Get("linked"),"pause");
   ask("forget","FIRST123");wait(()=>((string[])Get("saved")).Length==1,"forget");
   ask("connect","SECOND123");wait(()=>on("SECOND123"),"resume");
   type.GetField("quit").SetValue(null,true);ask("scan","");worker.Join(6000);
   if(!(bool)Get("done"))throw new Exception("quit");
   if(File.ReadAllText("commands").Contains("-s UNAUTHORIZED"))throw new Exception("unauthorized");
   Console.WriteLine("OK no command sent to unauthorized phone");
 }
}
