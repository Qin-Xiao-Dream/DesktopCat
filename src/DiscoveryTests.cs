#if TEST
using System;
using System.Windows;
using System.Linq;
partial class Arthur {
 void CheckDiscovery(){
  Menu();
  Assert(menu.Items.Cast<System.Windows.Forms.ToolStripItem>().All(item=>item.Text!="互动"),"menu clean");
  Assert(Profile(false).FindName("BreathPixels")==null,"settings clean");
  var d=new Discovery();int result=-1;
  for(int i=0;i<200;i++)if(d.Sample(new Vector(i-100,-12),1000+15*i)>=0)throw new Exception("pass");
  for(int i=0;i<4;i++)result=d.Sample(new Vector(i%2==0?-24:14,-20),5000+i*220);
  Assert(result==0,"hidden A");
  for(int i=0;i<4;i++)result=d.Sample(new Vector(i%2==0?-24:14,-20),6000+i*220);
  Assert(result==-1,"cooldown");
  for(int dir=-1;dir<=1;dir+=2){
   d=new Discovery();
   for(int i=0;i<=32;i++){
    double a=i*Math.PI/16;
    result=d.Sample(new Vector(Math.Cos(a)*70,dir*Math.Sin(a)*70),1000+i*32);
    if(result!=-1)break;
   }
   Assert(result==1,"hidden B");
  }
  for(int i=0;i<5;i++)result=d.Sample(new Vector(0,i%2==0?-55:0),10000+i*190);
  Assert(result==2,"hidden C");
  d.Sample(new Vector(-10,0),16000);
  Assert(d.Sample(new Vector(-10,0),17500)==3,"hidden D");
  Assert(d.Sample(new Vector(-10,0),26000)==-1,"hold once");
  for(int i=0;i<4;i++){
   reaction=i;reactionAt=100000;
   for(long t=100000;t<=101650;t+=15){
    int row=0,col=0;string mark="";double offset=0;
    React(t,ref row,ref col,ref mark,ref offset);
    if(frames[row,col]==null)throw new Exception("frame");
   }
   wave=100000;Animate(100030);
   Assert(reaction<0&&Get<System.Windows.Controls.Image>("Cat").Source==frames[3,0],"timer priority");
  }
  wave=-10000;motions.Clear();
 }
}
#endif
