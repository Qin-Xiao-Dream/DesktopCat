using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

partial class Arthur {
 string petName="桌面猫";
 string profilePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DesktopCat","name.txt");
 static string NormalizeName(string value){
  string n=(value??"").Trim();
  if(n.Length==0||n.Length>20)return null;
  for(int i=0;i<n.Length;i++){
   if(char.IsControl(n[i]))return null;
   if(char.IsSurrogate(n[i])){if(!char.IsSurrogatePair(n,i))return null;i++;}
  }
  return n;
 }
 bool LoadName(){
  try{
   var n=NormalizeName(File.ReadAllText(profilePath));
   if(n==null)return false;
   petName=n;return true;
  }catch{return false;}
 }
 void StoreName(string n){
  Directory.CreateDirectory(Path.GetDirectoryName(profilePath));
  string temp=profilePath+".tmp";
  File.WriteAllText(temp,n);
  if(File.Exists(profilePath))File.Replace(temp,profilePath,null);
  else File.Move(temp,profilePath);
  petName=n;
  if(w!=null)w.Title=n;
  if(tray!=null)tray.Text=n;
 }
 Window Profile(bool first){
  var d=(Window)System.Windows.Markup.XamlReader.Load(Resource("profile"));
  d.Icon=BitmapFrame.Create(Resource("icon"));
  d.Title="桌面猫 "+Startup.Version;
  d.Topmost=true;
  var pic=(Image)d.FindName("Portrait");
  pic.Source=frames[first?3:0,first?2:6];
  var name=(TextBox)d.FindName("Nickname");
  var f=(TextBox)d.FindName("FocusMinutes");
  var b=(TextBox)d.FindName("BreakMinutes");
  var s=(TextBox)d.FindName("SleepSeconds");
  var stay=(CheckBox)d.FindName("Resident");stay.IsChecked=resident;
  var error=(TextBlock)d.FindName("Warning");
  var ok=(Button)d.FindName("Accept");
  f.Text=p.focus.ToString();b.Text=p.breakTime.ToString();s.Text=sleep.ToString();
  if(!first){
   ((TextBlock)d.FindName("Welcome")).Visibility=Visibility.Collapsed;
   name.Text=petName;d.Title=petName+" · 设置 · "+Startup.Version;
   ((TextBlock)d.FindName("Heading")).Text="设置";
   ((TextBlock)d.FindName("Hint")).Text="时长从下一段计时生效";
   ((StackPanel)d.FindName("More")).Visibility=Visibility.Visible;
   ok.Content="保存";
  }
  var activation=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(300)};
  activation.Tick+=delegate{if(reopen!=null&&reopen.WaitOne(0)){d.Activate();if(ready!=null)ready.Set();}};
  d.Closed+=delegate{activation.Stop();};
  d.ContentRendered+=delegate{activation.Start();name.Focus();name.SelectAll();};
  d.PreviewKeyDown+=(sender,e)=>{if(e.Key==Key.Escape)d.Close();};
  ok.Click+=delegate{
   string n=NormalizeName(name.Text);int fm,bm,sec;
   error.Visibility=Visibility.Visible;
   if(n==null){error.Text="请输入名字，最多 20 个字符。";name.Focus();return;}
   if(!int.TryParse(f.Text,out fm)||fm<1||fm>180||!int.TryParse(b.Text,out bm)||bm<1||bm>180){
    error.Text="专注和休息时长请输入 1 到 180 的整数。";return;
   }
   if(!int.TryParse(s.Text,out sec)||sec<0||sec>3600){error.Text="入睡秒数请输入 0 到 3600 的整数。";return;}
   try{StoreName(n);}catch{error.Text="无法保存名字，请检查本地用户目录的写入权限。";return;}
   if(!first){p.focus=fm;p.breakTime=bm;sleep=sec;resident=stay.IsChecked==true;Save();}
   d.DialogResult=true;
  };
  return d;
 }
 void Options(){
  if(editing)return;
  editing=true;
  try{if(Profile(false).ShowDialog()==true){manual=pinned=false;collapse=0;Paint();}}finally{editing=false;touch=Now;}
 }
}




