#if TEST
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using Windows.Media;
using Windows.Media.Playback;
partial class Arthur {
 static void Assert(bool pass,string name){Console.WriteLine(name+" "+pass);if(!pass)throw new Exception(name);}
 void Shot(string name){
  w.UpdateLayout();var img=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,PixelFormats.Pbgra32);
  img.Render(w);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(img));
  using(var f=System.IO.File.Create(name+".png"))enc.Save(f);
 }
 void Click(string n){B(n).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
 async Task Check(){
  p.Start(false,100);p.Click(1100);Assert(p.Remaining(9999999)==1499000,"pause");
  p.Click(4000);Assert(!p.Tick(1502999)&&p.Tick(1503000)&&!p.Tick(99999999),"resume jump once");
  p.Click(100000000);Assert(p.rest&&p.Tick(100300000)&&!p.Tick(100300001),"rest once");
  p.Click(100400000);Assert(!p.rest&&p.active,"new focus");p.Stop();
  Init();Assert(resident,"default resident");
  System.IO.File.WriteAllLines(file,new[]{"25","5","90","","200","400","0"});
  LoadOptions();Assert(resident,"legacy settings default");GestureCheck();
  profilePath=System.IO.Path.GetFullPath("test-name-"+Guid.NewGuid().ToString("N")+".txt");
  Assert(!LoadName(),"fresh user");
  foreach(bool first in new[]{true,false}){
   var dlg=Profile(first);var value=first?"雪团":"奶糖";
   dlg.ContentRendered+=delegate{
    Assert(((TextBlock)dlg.FindName("Welcome")).IsVisible==first,"first launch copy");
    var stay=(CheckBox)dlg.FindName("Resident");
    Assert(stay.IsVisible==!first&&stay.IsChecked==true,"resident control");
    {
     var root=(FrameworkElement)dlg.Content;
     var bmp=new RenderTargetBitmap((int)root.ActualWidth+52,(int)root.ActualHeight+36,96,96,PixelFormats.Pbgra32);
     var bg=new DrawingVisual();using(var ctx=bg.RenderOpen()){ctx.DrawRectangle(Brushes.White,null,new Rect(0,0,bmp.PixelWidth,bmp.PixelHeight));}
     bmp.Render(bg);bmp.Render(root);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));
     using(var output=System.IO.File.Create(first?"welcome.png":"settings.png"))encoder.Save(output);
    }
    var input=(TextBox)dlg.FindName("Nickname");
    var btn=(Button)dlg.FindName("Accept");
    Assert(input.Text==(first?"":"雪团"),"previous name");
    input.Text="  ";btn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    Assert(dlg.IsVisible&&((TextBlock)dlg.FindName("Warning")).IsVisible,"blank rejected");
    if(!first)stay.IsChecked=false;
    input.Text=value;btn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   };
   Assert(dlg.ShowDialog()==true,"submit");
   Assert(w.Title==value&&tray.Text==value,"live rename");
   petName="";Assert(LoadName()&&petName==value,"reload name");
  }
  Assert(!resident,"turn off");resident=true;LoadOptions();Assert(!resident,"reload off");
  resident=true;Save();resident=false;LoadOptions();Assert(resident,"reload on");
  Paint();Assert(w.IsVisible&&!T("LaunchHint").IsVisible,"idle visible");
  Act();Stop();Assert(w.IsVisible,"resident after timer");
  over=true;Page(false);Paint();Assert(!timerPage,"idle tabs");over=false;
  resident=false;Menu();Paint();Assert(!w.IsVisible,"hidden");
  Act();pinned=true;Paint();await Task.Delay(250);
  Assert(w.IsVisible&&!w.IsActive&&!B("Next").IsEnabled,"timer passive");
  touch=Now-94000;over=false;Paint();Shot("timer");
  Assert(Get<StackPanel>("Music").Visibility==Visibility.Collapsed,"timer alone");
  Click("MusicTab");Assert(Get<StackPanel>("Timer").Visibility==Visibility.Collapsed&&Get<Border>("Badge").IsVisible,"music alone");
  Click("TimerTab");
  for(int i=0;i<16;i++){
   var v=new Vector(85*Math.Sin(i*Math.PI/8),-85*Math.Cos(i*Math.PI/8));
   var g=new Attention();int r=0,c=0,width;
   Assert(g.Target(v)==i,"gaze "+i);
   Assert(g.Pose(i,0,ref r,ref c,out width),"immediate");
   Assert(r==0&&c==2&&width==91,"blink");
   g.Pose(i,30,ref r,ref c,out width);Assert(c==3&&width==84,"close");
   g.Pose(i,60,ref r,ref c,out width);
   Assert(g.Facing==i&&width==96&&r==9+i/8&&c==i%8,"settled");
   Assert(g.Target(v*2)==i&&g.Target(v*3)==-1,"distance hysteresis");
   g.Pose((i+1)%16,75,ref r,ref c,out width);Assert(g.Facing==(i+1)%16,"fine tracking");
   for(int t=90;t<=150;t+=15)g.Pose((i+9)%16,t,ref r,ref c,out width);
   Assert(g.Facing==(i+9)%16,"fast reversal");
   g.Pose(i,450,ref r,ref c,out width);
   g.Pose(-1,510,ref r,ref c,out width);Assert(r>=9,"grace");
   foreach(int t in new[]{620,700,780})g.Pose(-1,t,ref r,ref c,out width);
   Assert(!g.Active&&width==96,"return");
  }
  for(int i=1;i<=100;i++){
   var color=NoteColor(i);
   if(color!=NoteColor(i)||color==NoteColor(i+1))throw new Exception("note palette");
  }
  Console.WriteLine("100 stable note colors, no consecutive repeats");
  foreach(int dx in new[]{1,-1}){
   long t=Now;RunFrame(new Vector(dx*9,0),t);
   for(int j=0;j<8;j++){Animate(t+80*j);Assert(Get<Image>("Cat").Source==frames[dx>0?1:2,j],"run "+dx+" "+j);}
   drag=false;
  }
  Paint();
  Click("Action");Assert(p.paused,"pause button");Click("Action");Assert(!p.paused,"resume button");
  Click("Cancel");Assert(!w.IsVisible,"cancel");
  ShowLaunch();await Task.Delay(180);
  Assert(w.IsVisible&&T("LaunchHint").IsVisible&&B("Action").IsVisible,"launch without media");
  Shot("launch");pinned=manual=over=false;wave=-10000;Paint();
  Assert(!w.IsVisible,"idle return");
  a.Connect();await Task.Delay(1400);a.Refresh();await Task.Delay(250);
  Console.WriteLine(a.source+" "+a.playing+" "+a.prev+" "+a.toggle+" "+a.next+" title="+(a.title!=""));
  var initial=a.target;a.Refresh();Assert(initial==a.target,"stable session");
  if(a.target!=null){restoreVisible=true;pinned=true;Paint();Assert(w.IsVisible,"restore visible");Console.WriteLine("artist present "+(a.artist!=""));T("Track").Text="测试曲目";T("Source").Text="示例歌手  ·  酷狗音乐";Shot("music");}
  a.pin="Arthur.No.Session";a.Refresh();Paint();Assert(a.target==null&&!w.IsVisible&&a.artist=="","pin missing");
  Act();
  using(var player=new Windows.Media.Playback.MediaPlayer()){
   player.CommandManager.IsEnabled=false;
   var sm=player.SystemMediaTransportControls;
   sm.IsEnabled=sm.IsPlayEnabled=sm.IsPauseEnabled=sm.IsNextEnabled=sm.IsPreviousEnabled=true;
   var u=sm.DisplayUpdater;u.Type=MediaPlaybackType.Music;u.MusicProperties.Title="Demo track";u.MusicProperties.Artist="示例歌手";u.Update();
   string last="";bool found=false;
   sm.ButtonPressed+=(sender,e)=>{
    last=e.Button.ToString();
    if(last=="Pause")sender.PlaybackStatus=MediaPlaybackStatus.Paused;
    if(last=="Play")sender.PlaybackStatus=MediaPlaybackStatus.Playing;
   };
   sm.PlaybackStatus=MediaPlaybackStatus.Playing;
   await Task.Delay(1200);
   Console.WriteLine(string.Join(",",a.Apps()));
   foreach(var id in a.Apps()){
    if(!id.EndsWith("test.exe",StringComparison.OrdinalIgnoreCase))continue;
    a.pin=id;a.Refresh();await Task.Delay(450);
    if(a.title!="Demo track")continue;
    found=true;pinned=true;Click("MusicTab");Paint();Assert(T("Source").Text.StartsWith("示例歌手  ·  "),"artist displayed");Shot("mock");int j=0;
    foreach(string key in new[]{"Prev","Toggle","Toggle","Next"}){
     last="";Click(key);await Task.Delay(700);Paint();if(last=="Pause")Shot("paused");Assert(last==new[]{"Previous","Pause","Play","Next"}[j++] && a.playing==(j!=2),key+" "+last);
    }
    u.MusicProperties.Title="Instrumental";u.MusicProperties.Artist="";u.Update();await Task.Delay(650);Paint();
    Assert(a.title=="Instrumental"&&a.artist==""&&!T("Source").Text.Contains("·"),"missing artist");
    break;
   }
   sm.IsEnabled=false;Assert(found,"test source");
  }
  await Task.Delay(1100);a.Refresh();Paint();Assert(p.active&&w.IsVisible,"timer independent");Assert(a.target==null,"no fallback");Stop();Assert(!w.IsVisible,"return to tray");Menu();menu.Items[menu.Items.Count-1].PerformClick();Console.WriteLine("Exit clicked");
 }
}
#endif


