using System;
using System.IO;
using System.Threading;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("桌面猫")]
[assembly: AssemblyProduct("桌面猫")]
[assembly: AssemblyVersion("0.7.4.0")]
[assembly: AssemblyFileVersion("0.7.4.0")]

static class Startup {
 public const string Version="0.7.4";
 public const string LogLabel=@"%LOCALAPPDATA%\DesktopCat\startup.log";
 static string log=null;
 static int failed;
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]
 static extern int MessageBoxW(IntPtr hwnd,string text,string title,uint flags);
 public static void Alert(string text){
  MessageBoxW(IntPtr.Zero,text,"桌面猫 "+Version,0x40030);
 }
 public static void Mark(string stage){
  try{
   if(log==null)return;
   File.AppendAllText(log,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")+" "+stage+Environment.NewLine);
  }catch{}
 }
 static void Fail(Exception e){
  if(Interlocked.Exchange(ref failed,1)!=0)return;
  for(var error=e;error!=null;error=error.InnerException){
   Mark(error.GetType().FullName+" 0x"+error.HResult.ToString("X8"));
   var frames=new System.Diagnostics.StackTrace(error,false).GetFrames();
   if(frames!=null)foreach(var frame in frames){
    var method=frame.GetMethod();
    if(method!=null&&method.DeclaringType!=null&&method.DeclaringType.Assembly==typeof(Startup).Assembly)
     Mark(method.DeclaringType.Name+"."+method.Name);
   }
  }
  var root=e.GetBaseException();
  Alert("程序遇到错误，请截图保留此提示。\n"+root.GetType().Name+"  0x"+root.HResult.ToString("X8")+
   (log==null?"":"\n启动记录位置\n"+LogLabel));
  Environment.ExitCode=1;
 }
 [STAThread] static void Main(){
#if !TEST
  try{
   var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DesktopCat");
   Directory.CreateDirectory(dir);log=Path.Combine(dir,"startup.log");
   if(File.Exists(log)&&new FileInfo(log).Length>65536)File.WriteAllText(log,"");
  }catch{log=null;}
  Mark("DesktopCat "+Version+" | CLR "+Environment.Version+" | x64="+Environment.Is64BitProcess);
  AppDomain.CurrentDomain.UnhandledException+=(s,e)=>{if(e.ExceptionObject is Exception)Fail((Exception)e.ExceptionObject);};
#endif
  try{Run();}catch(Exception e){Fail(e);}
 }
 [MethodImpl(MethodImplOptions.NoInlining)]
 static void Run(){Arthur.Boot();}
}

