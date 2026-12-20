using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;
using System.IO;

class Gestures {
 readonly Random dice;
 readonly long[] cooldown=new long[6];
 long due,start,wakeUntil;
 int current=-1,last=-1;
 bool asleep,manual;
 public long Due{get{return due;}}
 public Gestures(Random rng){dice=rng;}
 public void Clear(){current=-1;due=wakeUntil=0;asleep=manual=false;}
 void Plan(long t){due=t+dice.Next(30000,90001);}
 public void Start(int id,long t,bool byHand){
  current=id;start=t;manual=byHand;last=id;cooldown[id]=t+120000;wakeUntil=0;Plan(t);
 }
 public int Update(long t,bool blocked,bool sleeping,bool music,bool focus,long idle){
  if(due==0||due-t>91000)Plan(t);
  if(asleep&&!sleeping)wakeUntil=t+12000;
  asleep=sleeping;
  if(blocked||sleeping){current=-1;manual=false;if(due<=t)Plan(t);return -1;}
  if(current>=0){
   if(t<start||t-start>=Lengths[current]||(!manual&&((current==5&&!music)||(current==4&&music))))current=-1;
   else return current;
  }
  if(wakeUntil>=t&&wakeUntil!=0&&idle>=600){
   wakeUntil=0;
   if(last!=1&&t>=cooldown[1]&&(!focus||dice.Next(3)==0))Start(1,t,false);
  }
  if(t>=due&&idle>2500){
   Plan(t);
   if(dice.Next(100)<(focus?35:85)){
    var choices=new List<int>();
    foreach(int id in new[]{0,1,2,3,4,5,5}){
     if(id==last||t<cooldown[id]||(id==5&&!music)||(id==4&&(music||idle<30000)))continue;
     choices.Add(id);
    }
    if(choices.Count>0)Start(choices[dice.Next(choices.Count)],t,false);
   }
  }
  return current;
 }
 // Each pair specifies a whole sprite and its exposure in 60 ms ticks.
 // 5 is the original idle pose; 6 is the original half blink.
 static readonly int[][] scores={
  new[]{5,2,0,4,1,3,2,4,3,10,2,3,1,2,4,5,6,2,5,2},
  new[]{5,2,0,4,1,4,2,5,3,14,2,4,4,4,1,3,0,4,5,2},
  new[]{5,2,0,4,1,4,0,2,1,4,2,3,3,4,4,4,3,3,2,3,1,4,2,3,3,3,4,3,3,3,2,2,0,3,5,2},
  new[]{0,2,1,1,2,2,1,1,3,2,4,3,1,1,2,1,1,1,4,2},
  new[]{0,3,1,7,2,6,3,10,2,2,4,5,1,4,2,3,1,3,0,3},
  new[]{5,2,6,2,2,3,1,3,0,5,1,3,2,2,3,3,4,5,3,3,2,2,1,3,0,5,1,3,2,2,3,3,4,4,3,3,2,3,6,2,5,2}
 };
 public static readonly int[] Lengths=new int[6];
 static Gestures(){
  for(int i=0;i<6;i++)for(int k=1;k<scores[i].Length;k+=2)Lengths[i]+=60*scores[i][k];
 }
 public int Index(long t){return (int)((t-start)/60);}
 public BitmapSource[][] clips=new BitmapSource[6][];
 public void Build(BitmapSource[,] original,Stream first,Stream second){
  var sheets=new[]{BitmapFrame.Create(first,BitmapCreateOptions.None,BitmapCacheOption.OnLoad),BitmapFrame.Create(second,BitmapCreateOptions.None,BitmapCacheOption.OnLoad)};
  int[,] center={{161,467,773,1079,1383},{161,467,773,1079,1383},{161,467,773,1079,1383},
                {179,479,779,1079,1379},{179,479,779,1079,1379},{174,475,775,1075,1375}};
  int[] top={19,358,707,25,340,665};
  for(int i=0;i<6;i++){
   var f=new BitmapSource[7];f[5]=original[0,6];f[6]=original[0,2];
   for(int j=0;j<5;j++){
    var rect=new System.Windows.Int32Rect(center[i,j]-144,top[i],288,312);
    f[j]=new CroppedBitmap(sheets[i/3],rect);f[j].Freeze();
   }
   var clip=new List<BitmapSource>();
   for(int k=0;k<scores[i].Length;k+=2)
    for(int repeat=0;repeat<scores[i][k+1];repeat++)clip.Add(f[scores[i][k]]);
   clips[i]=clip.ToArray();
  }
 }
}
