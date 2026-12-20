using System;
using System.IO;
using System.Reflection;
using System.Threading;
class Test {
 static Type t=Assembly.LoadFrom("USBNet4.exe").GetType("USBNet4");
 const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Static;
 static void Set(string key,object value){t.GetField(key,flags).SetValue(null,value);}
 static void Call(string method){t.GetMethod(method,flags).Invoke(null,null);}
 static void Main(){
  var stop=new EventWaitHandle(false,EventResetMode.ManualReset);
  Set("exit",stop);Set("retry",new EventWaitHandle(false,EventResetMode.AutoReset));
  Call("install");
  var test=new Thread(()=>Call("watch"));test.Start();
  Thread.Sleep(3500);
  File.WriteAllText("mapLost","yes");
  Thread.Sleep(4000);
  File.WriteAllText("phone","other");
  Thread.Sleep(4000);
  File.WriteAllText("phone","test1234");
  Thread.Sleep(5100);
  File.WriteAllText("crash","1");
  Thread.Sleep(16000);
  Console.WriteLine(t.GetField("status",flags).GetValue(null));
  stop.Set();test.Join();
 }
}
