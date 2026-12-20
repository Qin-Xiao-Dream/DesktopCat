using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using F=System.Windows.Forms;
using D=System.Drawing;
using System.Threading.Tasks;

partial class Arthur {
 static Application app;
 static System.Threading.EventWaitHandle reopen=null;
 const string instanceKey=@"Local\LittleArthur_Desktop_v1";
 Window w;
 F.NotifyIcon tray;
 F.ContextMenuStrip menu;
 Pomodoro p=new Pomodoro();
 AudioSession a=new AudioSession();
 DispatcherTimer tick=new DispatcherTimer();
 BitmapSource[,] frames=new BitmapSource[11,8];
 static long Now{get{return DateTime.UtcNow.Ticks/10000;}}
 long touch=Now,wave=-10000,until,poll,collapse;
 bool quitting, wasPlaying, pinned,drag,down,seen,manual,over,editing;
 Point start;
 double x,y;
 int runRow=1;
 bool timerPage;
 bool restoreVisible=Environment.GetCommandLineArgs().Contains("--resume-visible");
 long runStart;
 readonly Brush selected=new SolidColorBrush(Color.FromArgb(24,45,68,94));
 void Page(bool timer){
  timerPage=timer;touch=Now;Paint();
 }
 void FocusPage(){B(timerPage?"TimerTab":"MusicTab").Focus();}
 Gestures motions;

 readonly Attention attention=new Attention();
 long lastPanel, noteCycle=-1;
 int noteIndex=-1;
 readonly Random random=new Random();
 readonly Brush[] palette={
  new SolidColorBrush(Color.FromRgb(232,191,196)),
  new SolidColorBrush(Color.FromRgb(177,205,223)),
  new SolidColorBrush(Color.FromRgb(184,211,196)),
  new SolidColorBrush(Color.FromRgb(208,195,225)),
  new SolidColorBrush(Color.FromRgb(234,213,177)),
  new SolidColorBrush(Color.FromRgb(232,198,178)),
  new SolidColorBrush(Color.FromRgb(174,209,211))
 };
 Brush NoteColor(long cycle){
  if(noteCycle!=cycle){
   noteIndex=noteIndex<0?random.Next(palette.Length):
    (noteIndex+1+random.Next(palette.Length-1))%palette.Length;
   noteCycle=cycle;
  }
  return palette[noteIndex];
 }
 int Gaze(){
  if(!w.IsVisible||PresentationSource.FromVisual(w)==null)return -1;
  var pointer=F.Cursor.Position;
  var pt=Get<Grid>("Pet").PointFromScreen(new Point(pointer.X,pointer.Y));
  relative=pt-new Point(75,53);return attention.Target(relative);
 }
 void RunFrame(Vector delta,long now){
  if(!drag)runStart=now;
  if(Math.Abs(delta.X)>0.5)runRow=delta.X>0?1:2;
  drag=true;
 }
 bool resident=true;
 int sleep=90;
 string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LittleArthur","options.txt");
 T Get<T>(string name) where T:class{return (T)w.FindName(name);}
 Button B(string n){return Get<Button>(n);}
 TextBlock T(string n){return Get<TextBlock>(n);}
 static Visibility V(bool show){return show?Visibility.Visible:Visibility.Collapsed;}
 static Stream Resource(string n){return Assembly.GetExecutingAssembly().GetManifestResourceStream(n);}
 static System.Threading.EventWaitHandle ready=null;
 internal static void Boot(){
  Startup.Mark("正在初始化界面");
  System.Windows.Media.RenderOptions.ProcessRenderMode=System.Windows.Interop.RenderMode.SoftwareOnly;
  app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
#if TEST
  app.Startup+=async delegate{try{await new Arthur().Check();}catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}finally{if(!app.Dispatcher.HasShutdownStarted)app.Shutdown();}};
  app.Run();
#else
  bool first;
  using(var mutex=new System.Threading.Mutex(true,instanceKey,out first)){
   if(!first){
    Startup.Mark("检测到已有实例");
    System.Threading.EventWaitHandle signal;
    if(System.Threading.EventWaitHandle.TryOpenExisting(instanceKey+"_open",out signal)){
     using(signal){
      System.Threading.EventWaitHandle ack;
      if(System.Threading.EventWaitHandle.TryOpenExisting(instanceKey+"_shown",out ack)){
       using(ack){
        ack.Reset();signal.Set();
        if(ack.WaitOne(4500))Startup.Mark("原窗口已响应");
        else {Startup.Mark("原窗口未响应");Startup.Alert("已有桌面猫正在运行，但窗口没有响应。请检查是否有取名或设置窗口，或从托盘退出旧版后再打开。");}
       }
      }else{
       signal.Set();Startup.Mark("已向旧版发送唤回请求");
       Startup.Alert("检测到旧版桌面猫。请先从任务栏右下角的猫头像菜单退出旧版，再打开新版。");
      }
     }
    }else MessageBox.Show("桌面猫已在运行。请点任务栏右下角的猫头像打开。若刚更新，请先从托盘退出旧版。","桌面猫");
    return;
   }
   var pet=new Arthur();
   using(ready=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,instanceKey+"_shown"))
   using(reopen=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,instanceKey+"_open")){
    app.Startup+=delegate{if(pet.Init())pet.Run();else app.Shutdown();};
    app.Run();
   }
  }
#endif
 }
 bool Init(){
  Startup.Mark("正在加载窗口和图集");
  w=(Window)System.Windows.Markup.XamlReader.Load(Resource("panel"));
  Get<Image>("Cat").RenderTransform=breath;
  var atlas=BitmapFrame.Create(Resource("atlas"),BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
  for(int r=0;r<11;r++)for(int c=0;c<8;c++){
   frames[r,c]=new CroppedBitmap(atlas,new Int32Rect(c*192,r*208,192,208));frames[r,c].Freeze();
  }
  motions=new Gestures(new Random());motions.Build(frames,Resource("posesA"),Resource("posesB"));
  var area=SystemParameters.WorkArea;x=area.Right-300;y=area.Bottom-22;
#if TEST
  file=Path.GetFullPath("test-options-"+Guid.NewGuid().ToString("N")+".txt");
#endif
  LoadOptions();
#if !TEST
  if(!LoadName()){
   Startup.Mark("等待首次取名");
   if(Profile(true).ShowDialog()!=true){Startup.Mark("已取消取名");return false;}
  }
  Startup.Mark("本地设置就绪");
#endif
  w.Title=petName;
  w.Closing+=(s,e)=>{if(!quitting && w.IsVisible){e.Cancel=true;manual=pinned=over=false;collapse=0;Keyboard.ClearFocus();}};
  w.SizeChanged+=delegate{Position();};
  Position();
  a.changed=()=>w.Dispatcher.BeginInvoke(new Action(()=>{a.Refresh();Paint();}));
  a.warn=msg=>{T("Notice").Text=msg;until=Now+3200;};
  w.MouseEnter+=delegate{over=true;touch=Now;Paint();};
  w.MouseLeave+=delegate{over=false;collapse=Now+450;};
  w.Deactivated+=delegate{if(!editing){pinned=manual=false;collapse=Now+400;}};
  w.PreviewKeyDown+=(s,e)=>{touch=Now;if(e.Key==Key.Escape){manual=pinned=false;over=false;collapse=0;Keyboard.ClearFocus();Paint();}};
  var pet=Get<Grid>("Pet");
  pet.MouseLeftButtonDown+=(s,e)=>{start=pet.PointToScreen(e.GetPosition(pet));down=true;pet.CaptureMouse();touch=Now;};
  pet.MouseMove+=(s,e)=>{
   touch=Now;if(!down)return;
   var pt=pet.PointToScreen(e.GetPosition(pet));var delta=pt-start;
   if(delta.Length<4&&!drag)return;
   RunFrame(delta,Now);
   var d=PresentationSource.FromVisual(w).CompositionTarget.TransformFromDevice.Transform(delta);
   x+=d.X;y+=d.Y;start=pt;Position();
  };
  pet.MouseLeftButtonUp+=delegate{
   bool moved=drag;down=drag=false;pet.ReleaseMouseCapture();
   if(moved)Save();else{pinned=!pinned;if(!pinned)manual=false;wave=Now;if(pinned){Paint();w.Activate();FocusPage();}}
  };
  pet.LostMouseCapture+=delegate{drag=down=false;};
  w.MouseRightButtonUp+=delegate{menu.Show(F.Cursor.Position);};
  Get<Border>("Badge").PreviewMouseLeftButtonDown+=(s,e)=>{e.Handled=true;timerPage=true;Open();};
  B("MusicTab").Click+=delegate{Page(false);};
  B("TimerTab").Click+=delegate{Page(true);};
  B("Action").Click+=delegate{Act();};
  B("Cancel").Click+=delegate{Stop();};
  B("Settings").Click+=delegate{Options();};
  for(int i=-1;i<=1;i++){
   int k=i;var btn=B(i<0?"Prev":i>0?"Next":"Toggle");
   btn.Click+=async delegate{touch=Now;await a.Send(k,(Windows.Media.Control.GlobalSystemMediaTransportControlsSession)btn.Tag);Paint();};
  }
  menu=new F.ContextMenuStrip();
  menu.Opening+=delegate{Menu();};
  menu.Items.Add(petName);
  Startup.Mark("正在初始化托盘");
  D.Icon icon;
  try{icon=new D.Icon(Resource("icon"),F.SystemInformation.SmallIconSize);}
  catch{icon=D.SystemIcons.Application;Startup.Mark("已使用备用图标");}
  tray=new F.NotifyIcon{Icon=icon,Text=petName,ContextMenuStrip=menu,Visible=true};
  tray.MouseClick+=(s,e)=>{if(e.Button==F.MouseButtons.Left)Open();};
  app.Exit+=delegate{tick.Stop();tray.Visible=false;tray.Dispose();menu.Dispose();};return true;
 }
 void Position(){
  var area=SystemParameters.WorkArea;
  x=Math.Max(area.Left,Math.Min(area.Right-264,x));y=Math.Max(area.Top+340,Math.Min(area.Bottom,y));
  w.Left=x;w.Top=y-Math.Max(128,w.ActualHeight);
 }
 bool rendered,mediaStarted;
 void Run(){
  tick.Interval=TimeSpan.FromMilliseconds(60);
  tick.Tick+=delegate{Step();};
  Startup.Mark("正在显示桌面猫");
  w.ContentRendered+=delegate{if(!rendered){rendered=true;Startup.Mark("桌面猫窗口已绘制");}};
  poll=Now+900;
  ShowLaunch();tick.Start();
 }
 void ShowLaunch(){
  wave=Now;
  Open();
 }
 void Step(){
  if(reopen!=null&&!editing&&reopen.WaitOne(0)){ShowLaunch();if(ready!=null)ready.Set();}
  if(Now>=poll){
   if(!mediaStarted){mediaStarted=true;Startup.Mark("正在连接系统媒体");}
   a.Connect();a.Refresh(false);poll=Now+1500;
  }
  if(p.Tick(Now)){
   timerPage=true;wave=touch=Now;
   tray.ShowBalloonTip(3500,petName,p.rest?"休息结束，准备好再开始下一轮。":"专注结束，手动开始休息。",F.ToolTipIcon.Info);
  }
  long now=Now;
  if(w.IsVisible&&now>=lastPanel&&now-lastPanel<60)Animate(now);
  else {lastPanel=now;Paint();}
  tick.Interval=TimeSpan.FromMilliseconds(w.IsVisible?(attention.Active?15:30):500);
 }
 void Act(){timerPage=true;touch=Now;if(p.Tick(Now)){wave=Now;tray.ShowBalloonTip(3500,petName,p.Label(Now),F.ToolTipIcon.Info);}else p.Click(Now);Paint();}
 void Stop(){timerPage=false;p.Stop();manual=pinned=false;Paint();}
 void Open(){if(!p.active&&a.target==null)timerPage=a.pin=="";manual=pinned=true;touch=Now;Paint();w.Activate();FocusPage();}
 void Menu(){
  while(menu.Items.Count>0)menu.Items[0].Dispose();
  menu.Items.Add("打开 "+petName.Replace("&","&&"),null,delegate{Open();});
  menu.Items.Add(p.ButtonText,null,delegate{Act();});
  if(p.active)menu.Items.Add("结束计时",null,delegate{Stop();});
  var list=new F.ToolStripMenuItem("播放器");
  foreach(string id in new[]{"",a.pin}.Concat(a.Apps()).Distinct()){
   string key=id;
   var item=new F.ToolStripMenuItem(id==""?"跟随 Windows":id.Replace("&","&&"));
   item.Checked=id==a.pin;
   item.Click+=delegate{a.pin=key;a.Refresh();Save();timerPage=false;if(key!=""&&a.target==null)Open();else Paint();};
   list.DropDownItems.Add(item);
  }
  menu.Items.Add(list);

  if(a.pin!=""&&a.target==null)menu.Items.Add("未检测到指定播放器").Enabled=false;
  menu.Items.Add("设置",null,delegate{Options();});
  menu.Items.Add(new F.ToolStripSeparator());
  menu.Items.Add("退出",null,delegate{Startup.Mark("用户退出");quitting=true;app.Shutdown();});
 }
 void LoadOptions(){
  try{
   var lines=File.ReadAllLines(file);
   resident=!Array.Exists(lines,line=>line=="resident=false");
   int f=int.Parse(lines[0]),b=int.Parse(lines[1]),s=int.Parse(lines[2]);
   if(f>=1&&f<=180&&b>=1&&b<=180&&s>=0&&s<=3600){p.focus=f;p.breakTime=b;sleep=s;}
   a.pin=lines[3];x=int.Parse(lines[4]);y=int.Parse(lines[5]);
  }catch{}
 }
 void Save(){
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(file));
   File.WriteAllLines(file,new[]{p.focus.ToString(),p.breakTime.ToString(),sleep.ToString(),a.pin,((int)x).ToString(),((int)y).ToString(),resident?"resident=true":"resident=false"});
  }catch{a.warn("无法保存设置");}
 }
 void Paint(){
  if(!p.active&&!seen&&!manual&&!over&&!pinned&&Now>=collapse)timerPage=a.target==null&&a.pin=="";
  if(wasPlaying!=a.playing){touch=Now;wasPlaying=a.playing;}
  if(a.playing||(a.target!=null&&restoreVisible))seen=true;
  if(a.target!=null)restoreVisible=false;
  if(a.target==null)seen=false;
  if(!resident&&!seen&&!p.active&&!manual){if(w.IsVisible){attention.Reset();discovery.Reset();reaction=-1;motions.Clear();w.Hide();over=pinned=false;collapse=0;}return;}
  bool expanded=!drag&&(pinned||over||Now<collapse||Now<until);
  Get<Border>("Card").Visibility=V(expanded);
  Get<Border>("Badge").Visibility=V(p.active&&!(expanded&&timerPage));
  T("Clock").Text=p.Label(Now);
  if(expanded){
   Get<StackPanel>("Music").Visibility=V(!timerPage);
   Get<StackPanel>("Timer").Visibility=V(timerPage);
   B("MusicTab").Background=timerPage?Brushes.Transparent:selected;
   B("TimerTab").Background=timerPage?selected:Brushes.Transparent;
   T("Stage").Text=(p.rest?"休息":"专注")+(p.paused?"已暂停":p.due?"结束":"");
   long seconds=p.active?(p.Remaining(Now)+999)/1000:p.focus*60;
   T("Time").Text=(seconds/60).ToString("00")+":"+(seconds%60).ToString("00");
   string source=a.target==null?a.source:(a.target.SourceAppUserModelId=="kugou"?"酷狗音乐":a.target.SourceAppUserModelId);
   T("Source").Text=a.artist==""?source:a.artist+"  ·  "+source;
   T("Source").ToolTip=a.artist==""?a.source:a.artist+"\n"+a.source;
   T("Track").ToolTip=a.title;T("Track").Text=a.title;T("Track").Visibility=V(!string.IsNullOrWhiteSpace(a.title));
   T("Notice").Visibility=V(Now<until);
   T("LaunchHint").Visibility=V(!resident&&manual&&!p.active&&!seen&&Now>=until);
   foreach(var name in new[]{"Prev","Next","Toggle"}){
    var b=B(name);if(!b.IsPressed)b.Tag=a.target;b.IsEnabled=!a.busy&&(name=="Prev"?a.prev:name=="Next"?a.next:a.toggle);
   }
   B("Toggle").ToolTip=a.playing?"暂停":"播放";
   System.Windows.Automation.AutomationProperties.SetName(B("Toggle"),a.playing?"暂停":"播放");
   Get<UIElement>("PlayIcon").Visibility=V(!a.playing);
   Get<UIElement>("PauseIcon").Visibility=V(a.playing);
   bool running=p.active&&!p.due;
   B("Action").Width=running?36:104;
   B("Action").ToolTip=p.ButtonText;
   System.Windows.Automation.AutomationProperties.SetName(B("Action"),p.ButtonText);
   T("StartLabel").Text=p.ButtonText;
   T("StartLabel").Visibility=V(!running);
   Get<Canvas>("TimerSymbol").Visibility=V(running);
   Get<UIElement>("Resume").Visibility=V(p.paused);
   Get<UIElement>("Hold").Visibility=V(!p.paused);
   B("Cancel").Visibility=V(p.active);
  }
  Animate(Now);
  if(!w.IsVisible)w.Show();
 }
 static int Frame(long elapsed,params int[] times){
  for(int i=0;i<times.Length;i++){elapsed-=times[i];if(elapsed<0)return i;}return times.Length-1;
 }
 // Use the bottom of the loaf as the fixed point, in WPF units.
 readonly ScaleTransform breath=new ScaleTransform(1,1,48,87);
 long breathStart;
 int breathPeriod;
 void Breathe(Image cat,long t,int period){
  if(period!=breathPeriod||t<breathStart){
   breathStart=t;breathPeriod=period;
   RenderOptions.SetBitmapScalingMode(cat,period==0?BitmapScalingMode.NearestNeighbor:BitmapScalingMode.Linear);
  }
  if(period==0){breath.ScaleY=1;return;}
  double phase=((t-breathStart)%period)/(double)period;
  double progress=phase<0.42?phase/0.42:(1-phase)/0.58;
  double rise=(1-Math.Cos(Math.PI*progress))*0.5;
  double height=period==5000?53.0:64.0;
  breath.ScaleY=1+5.0*rise/height;
 }
 void Animate(long t){
  int row=0,col=6;string mark="";double offset=0;
  long idle=t-touch,phase=t%1600;
  int gaze=Gaze(),width=96;
  bool sleeping=!a.playing&&sleep>0&&!over&&idle>=sleep*1000L;
  bool special=Discover(t,drag||down||t-wave<700||editing||menu.Visible);
  bool priority=special||drag||down||t-wave<700||gaze>=0||attention.Active||editing||menu.Visible;
  int motion=motions.Update(t,priority,sleeping,a.playing,p.active&&!p.rest&&!p.paused&&!p.due,idle);
  if(drag||t-wave<700)attention.Reset();
  if(drag){row=runRow;col=(int)(Math.Max(0,t-runStart)/80%8);}
  else if(t-wave<700){row=3;col=Frame(t-wave,140,140,140,280);}
  else if(special)React(t,ref row,ref col,ref mark,ref offset);
  else if(attention.Pose(gaze,t,ref row,ref col,out width)){touch=t;}
  else if(motion>=0){ /* Composited clip selected below. */ }
  else if(a.playing){
   col=new[]{0,1,6,0,0,1,6,0}[(int)(phase/200)];
   if(t%6400<170)col=3;
  }else if(sleeping){
   row=5;long n=idle-sleep*1000L;
   col=n<600?1+(int)(n/200):4;
   if(n>=600){mark="zᶻ";offset=18*(1-t%2600/2600.0);}
  }else if(t%4800<1100)col=Frame(t%4800,280,110,110,140,140,320);
  if(!special&&(a.playing||motion==5)&&!drag){mark=t%3200<1600?"♪":"♫";offset=22*(1-phase/1600.0);}
  var cat=Get<Image>("Cat");
  bool still=!special&&motion<0&&!drag&&t-wave>=700;
  Breathe(cat,t,still&&(row==0||row>=9)?4000:still&&row==5&&col==4?5000:0);
  cat.Width=width;cat.Source=motion>=0?motions.clips[motion][motions.Index(t)]:frames[row,col];
  var note=T("Note");note.Foreground=special?palette[reaction==0?0:4]:(a.playing||motion==5)&&!drag?NoteColor(t/1600):Brushes.White;
  note.Text=mark;note.Margin=new Thickness(0,offset,12,0);
  note.Opacity=mark==""?0:Math.Min(1,offset/5);
 }
}




