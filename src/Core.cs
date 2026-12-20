using System;
using System.Linq;
using System.Threading.Tasks;
using Windows.Media.Control;
using Session=Windows.Media.Control.GlobalSystemMediaTransportControlsSession;
using Manager=Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager;

class Pomodoro {
 public bool active, rest, paused, due;
 public int focus=25, breakTime=5;
 long end, left;
 public long Remaining(long now){return !active||due?0:paused?left:Math.Max(0,end-now);}
 public void Start(bool pausePeriod,long now){
  rest=pausePeriod;active=true;due=paused=false;
  end=now+60000L*(rest?breakTime:focus);
 }
 public bool Tick(long now){
  if(!active||paused||due||now<end)return false;
  return due=true;
 }
 public void Click(long now){
  if(!active||due){Start(active&&!rest,now);return;}
  if(paused)end=now+left;else left=Remaining(now);
  paused=!paused;
 }
 public void Stop(){active=rest=due=paused=false;}
 public string Label(long now){
  long s=(Remaining(now)+999)/1000;
  return (rest?"休息":"专注")+(due?"结束":(paused?" 暂停 ":" ")+(s/60).ToString("00")+":"+(s%60).ToString("00"));
 }
 public string ButtonText{get{return !active?"开始专注":due?(rest?"下一轮专注":"开始休息"):paused?"继续":"暂停";}}
}

class AudioSession {
 Manager manager;
 public Session target;
 public string pin="",title="",artist="",source="正在检测播放器";
 public bool playing,prev,toggle,next,busy;
 public Action changed=delegate{};
 public Action<string> warn=delegate{};
 bool connecting,reported;
 int generation,read;
 DateTime retry;
 public async void Connect(){
  if(connecting||manager!=null||DateTime.UtcNow<retry)return;
  connecting=true;
  try{
   manager=await Manager.RequestAsync();Startup.Mark("系统媒体已连接");
   manager.CurrentSessionChanged+=(s,e)=>changed();
   manager.SessionsChanged+=(s,e)=>changed();
  }catch(Exception ex){if(!reported)Startup.Mark("系统媒体不可用 0x"+ex.HResult.ToString("X8"));reported=true;retry=DateTime.UtcNow.AddSeconds(8);}
  connecting=false;Refresh();
 }
 public string[] Apps(){
  try{return manager.GetSessions().Select(s=>s.SourceAppUserModelId).Distinct().ToArray();}
  catch{return new string[0];}
 }
 Session Pick(){
  if(pin=="")return manager.GetCurrentSession();
  var matches=manager.GetSessions().Where(s=>s.SourceAppUserModelId==pin).ToArray();
  return matches.FirstOrDefault(s=>s==target)??matches.FirstOrDefault();
 }
 void Info(Session s, PlaybackInfoChangedEventArgs e){changed();}
 void Meta(Session s, MediaPropertiesChangedEventArgs e){changed();}
 void Select(Session s){
  if(s==target)return;
  generation++;title=artist="";read=0;
  try{if(target!=null){target.PlaybackInfoChanged-=Info;target.MediaPropertiesChanged-=Meta;}}catch{}
  target=s;
  if(s!=null){s.PlaybackInfoChanged+=Info;s.MediaPropertiesChanged+=Meta;}
 }
 static string Clean(string value){return (value??"").Replace('\n',' ').Replace('\r',' ').Trim();}
 async void ReadTitle(Session s,int version){
  int id=++read;
  try{
   var task=s.TryGetMediaPropertiesAsync().AsTask();
   if(await Task.WhenAny(task,Task.Delay(2500))!=task){if(version==generation&&id==read)title=artist="";return;}
   var data=await task;
   if(version==generation&&id==read){title=Clean(data.Title);artist=Clean(data.Artist);}
  }catch{if(version==generation&&id==read)title=artist="";}
 }
 DateTime nextRead;
 public void Refresh(bool force=true){
  playing=prev=toggle=next=false;
  if(manager==null){source="系统媒体暂不可用";return;}
  try{
   var s=Pick();bool fresh=s!=target;Select(s);
   if(s==null){source=pin==""?"暂无媒体会话":"未检测到指定播放器";return;}
   source=(pin==""?"当前 · ":"指定 · ")+s.SourceAppUserModelId;
   var p=s.GetPlaybackInfo();var c=p.Controls;
   playing=p.PlaybackStatus==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
   prev=c.IsPreviousEnabled;next=c.IsNextEnabled;
   toggle=c.IsPlayPauseToggleEnabled||(playing?c.IsPauseEnabled:c.IsPlayEnabled);
   if(fresh||force||DateTime.UtcNow>=nextRead){
    nextRead=DateTime.UtcNow.AddSeconds(5);ReadTitle(s,generation);
   }
  }catch{Select(null);source="无法读取播放器";}
 }
 public async Task Send(int key, Session shown){
  if(busy)return;
  busy=true;
  try{
   Refresh(false);
   if(shown==null||shown!=target||shown!=Pick()){warn("播放器已切换，请重试");return;}
   if(!(key<0?prev:key>0?next:toggle)){warn("播放器不支持此操作");return;}
   var c=shown.GetPlaybackInfo().Controls;
   var t=(key<0?shown.TrySkipPreviousAsync():key>0?shown.TrySkipNextAsync():
    c.IsPlayPauseToggleEnabled?shown.TryTogglePlayPauseAsync():playing?shown.TryPauseAsync():shown.TryPlayAsync()).AsTask();
   if(await Task.WhenAny(t,Task.Delay(3000))!=t)warn("播放器未响应");
   else if(!await t)warn("播放器拒绝了操作");
  }catch{warn("操作失败，请检查播放器");}
  finally{busy=false;Refresh();}
 }
}

