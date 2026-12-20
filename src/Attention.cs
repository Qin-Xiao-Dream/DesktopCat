using System;
using System.Windows;

// The 16 authored poses form a ring, clockwise from straight up.
class Attention {
 int facing=-1,stage;
 long next,leave;
 public int Facing{get{return facing;}}
 public bool Active{get{return stage>0;}}
 public void Reset(){stage=0;facing=-1;leave=0;}
 public int Target(Vector v){
  if(v.Length>(Active?176:155))return -1;
  if(v.Length<8)return facing;
  double angle=Math.Atan2(v.X,-v.Y)*8/Math.PI;
  if(facing>=0 && Math.Abs(Math.IEEERemainder(angle-facing,16))<0.58)return facing;
  return ((int)Math.Round(angle)+16)%16;
 }
 public bool Pose(int goal,long now,ref int row,ref int col,out int width){
  width=96;
  if(goal>=0){
   leave=now+145;
   if(stage==0||stage==6){stage=2;next=now+26;}
   else if(stage==5){stage=3;next=now+20;}
  }else if(stage==0)return false;
  if(now>=next){
   switch(stage){
    case 2:stage=3;next=now+26;break;
    case 3:
     if(goal<0){stage=6;next=now+55;break;}
     // Use the latest pointer position as the eyes reopen.
     facing=goal;stage=4;next=now;break;
    case 4:
     if(goal<0){
      if(now>=leave){stage=5;next=now+65;}
     }else if(goal!=facing){
      int d=(goal-facing+16)%16;
      int distance=Math.Min(d,16-d);
      int step=distance>=6?3:distance>=3?2:1;
      facing=(facing+16+(d<=8?step:-step))%16;next=now+12;
     }
     break;
    case 5:stage=6;next=now+55;break;
    case 6:Reset();row=0;col=5;return true;
   }
  }
  if(stage==4){row=9+facing/8;col=facing%8;return true;}
  bool closed=stage==3||stage==5;
  row=0;col=closed?3:stage==2?2:4;
  width=closed?84:91;
  return true;
 }
}
