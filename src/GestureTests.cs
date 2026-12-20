#if TEST
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows;
using System.IO;
using System.Linq;
partial class Arthur {
 void BreathCheck(){
  var cat=Get<System.Windows.Controls.Image>("Cat");
  var host=Get<System.Windows.Controls.Grid>("Pet");
  host.Measure(new Size(150,128));host.Arrange(new Rect(0,0,150,128));
  Directory.CreateDirectory("breath");
  foreach(int period in new[]{4000,5000}){
   cat.Source=period==4000?frames[0,6]:frames[5,4];
   double peak=0,previous=0,top=period==5000?34:23;
   for(int t=0;t<=period;t+=40){
    Breathe(cat,t,period);
    double lift=top-breath.Transform(new Point(48,top)).Y;
    if(lift<0||lift>5.001||breath.Transform(new Point(48,87)).Y!=87)throw new Exception("breath anchor");
    if(Math.Abs(lift-previous)>0.2|| (t<period*0.42&&lift<previous)||(t>period*0.42+40&&lift>previous))throw new Exception("breath progression");
    previous=lift;peak=Math.Max(peak,lift);
    if(t==period)break;
    host.UpdateLayout();
    var image=new RenderTargetBitmap(150,128,96,96,PixelFormats.Pbgra32);image.Render(host);
    var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));
    using(var s=File.Create("breath/"+period+"-"+(t/40).ToString("000")+".png"))encoder.Save(s);
   }
   Assert(peak>4.99&&breath.ScaleY==1,"breath cycle "+period);
  }
  Breathe(cat,0,0);
  Assert(breath.ScaleY==1,"breath reset");
  a.playing=true;Animate(100000);Animate(101680);Assert(breath.ScaleY>1.07,"music breathing");a.playing=false;Breathe(cat,0,0);
 }
 void GestureCheck(){
  BreathCheck();
  for(int i=0;i<6;i++){
   motions.Start(i,1000,true);
   for(int t=0;t<Gestures.Lengths[i];t++){
    if(motions.Update(t+1000,false,false,false,false,0)!=i||motions.Index(t+1000)>=motions.clips[i].Length)throw new Exception("bad clip");
   }
   Assert(motions.Update(1000+Gestures.Lengths[i],false,false,false,false,0)<0,"clip ends "+i);
   motions.Start(i,1000,true);Assert(motions.Update(1001,true,false,false,false,0)<0,"interrupt "+i);
  }
  motions.Start(5,8000,false);
  Assert(motions.Update(8050,false,false,false,false,4000)==-1,"music stop");
  motions.Clear();
  var test=new Gestures(new Random(83));
  int count=0,previous=-1;long[] history=new long[6];
  for(long t=300000;t<30000000;t+=10000){
   int i=test.Update(t,false,false,t%40000<20000,false,50000);
   if(i<0)continue;
   if(i==previous||t-history[i]<120000||(i==5&&t%40000>=20000)||(i==4&&t%40000<20000))throw new Exception("schedule");
   history[i]=t;previous=i;count++;
  }
  Assert(count>200&&Array.TrueForAll(history,h=>h>0),"random schedule "+count);
  test=new Gestures(new Random(1));
  test.Update(100000,false,true,false,false,100000);
  Assert(test.Update(101000,false,false,false,false,950)==1,"wake stretch");
  CheckDiscovery();
  for(int pass=0;pass<=1;pass++){
   int cols=pass==0?8:64;
   var v=new DrawingVisual();
   using(var dc=v.RenderOpen()){
    if(pass==0)dc.DrawRectangle(Brushes.LightSlateGray,null,new Rect(0,0,cols*96,624));
    for(int i=0;i<6;i++)for(int j=0;j<cols;j++){
     var clip=motions.clips[i];int n=pass==0?j*clip.Length/8:j;
     if(n<clip.Length)dc.DrawImage(clip[n],new Rect(96*j,104*i,96,104));
    }
   }
   var target=new RenderTargetBitmap(cols*96,624,96,96,PixelFormats.Pbgra32);target.Render(v);
   var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(target));
   using(var file=File.Create(pass==0?"poses.png":"clips.png"))enc.Save(file);
  }
 }
}
#endif



