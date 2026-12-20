using System;
using System.Windows;

// Only short-lived, pet-relative geometry is needed. No input hooks or stored paths.
sealed class Discovery {
 int side,passes,zone,bounces;
 long passAt,zoneAt,orbitAt,hoverAt,until;
 double angle,turn;
 bool orbiting,hovering,latched;
 Vector anchor;

 public void Reset(){
  side=passes=zone=bounces=0;
  orbiting=hovering=false;turn=0;
 }
 int Trigger(int id,long now){
  Reset();until=now+4200;latched=id==3;return id;
 }
 public int Sample(Vector p,long t){
  double x=p.X,y=p.Y,r=p.Length;
  if(r>145){Reset();latched=false;return -1;}
  if(Math.Abs(x+10)>14||Math.Abs(y)>12)latched=false;
  if(t<until)return -1;

  if(r>=34&&r<=133){
   double a=Math.Atan2(y,x);
   double delta=Math.IEEERemainder(a-angle,2*Math.PI);
   if(!orbiting||t-orbitAt>3000||Math.Abs(delta)>1.8){orbitAt=t;turn=0;}
   else turn+=delta;
   angle=a;orbiting=true;
   if(Math.Abs(turn)>5.65&&t-orbitAt>=260)return Trigger(1,t);
  }else orbiting=false;

  if(y>=-36&&y<=2&&Math.Abs(x+8)<49){
   if(t-passAt>950){side=passes=0;}
   int s=x<-19?-1:x>3?1:0;
   if(s!=0&&s!=side){
    if(side!=0)passes++;
    passAt=t;side=s;
    if(passes>=3)return Trigger(0,t);
   }
  }else side=passes=0;

  if(Math.Abs(x)<37&&y>=-87&&y<=25){
   if(t-zoneAt>850)zone=bounces=0;
   int z=y<-40?-1:y>-9?1:0;
   if(z!=0&&zone!=z){
    if(zone!=0)bounces++;
    zone=z;zoneAt=t;
    if(bounces>=4)return Trigger(2,t);
   }
  }else zone=bounces=0;

  if(!latched&&Math.Abs(x+10)<10&&Math.Abs(y)<8){
   if(!hovering||(p-anchor).Length>5){anchor=p;hovering=true;hoverAt=t;}
   if(t-hoverAt>=1450)return Trigger(3,t);
  }else hovering=false;
  return -1;
 }
}

partial class Arthur {
 readonly Discovery discovery=new Discovery();
 Vector relative;
 long reactionAt;
 int reaction=-1;
 bool Discover(long t,bool blocked){
  if(blocked||!w.IsVisible){discovery.Reset();reaction=-1;return false;}
  if(reaction<0){
   reaction=discovery.Sample(relative,t);
   if(reaction<0)return false;
   reactionAt=touch=t;attention.Reset();
  }
  int duration=reaction==0?1650:reaction==1?920:reaction==2?1250:1080;
  if(t<reactionAt||t-reactionAt>=duration){reaction=-1;return false;}
  return true;
 }
 void React(long t,ref int row,ref int col,ref string mark,ref double offset){
  long age=t-reactionAt;
  switch(reaction){
   case 0:
    row=0;col=new[]{2,3,4,3,2,6}[Frame(age,100,460,110,650,170,160)];
    if(age>160&&age<1450){mark="♥";offset=24*(1450-age)/1290.0;}
    break;
   case 1:
    row=4;col=Frame(age,155,115,210,145,295);
    if(age>180&&age<810){mark="✦";offset=20*(810-age)/630.0;}
    break;
   case 2:
    row=3;col=new[]{0,1,2,1,2,1,0}[Frame(age,110,140,240,170,260,160,170)];
    break;
   case 3:
    row=8;col=Frame(age,140,150,180,120,320,170);
    break;
  }
 }
}

