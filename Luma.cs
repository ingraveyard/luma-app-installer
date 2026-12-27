using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
[assembly:AssemblyVersion("1.1.0.0")]
[assembly:AssemblyInformationalVersion("1.1.0 Beta")]
[assembly:AssemblyProduct("Luma App Installer")]
class Luma {
 static Stream Resource(string n){return typeof(Luma).Assembly.GetManifestResourceStream(n);}
 Grid ui=(Grid)XamlReader.Load(Resource("Main.xaml"));
 T Get<T>(string n) where T:FrameworkElement{return (T)ui.FindName(n);}
 Button B(string n){return Get<Button>(n);}
 CheckBox C(string n){return Get<CheckBox>(n);}
 TextBlock Status{get{return Get<TextBlock>("status");}}
 class Item {
  public string id,name,sets,mode,version,hash,type,locale,arch="x64";
  public CheckBox box=new CheckBox();
  public TextBlock state=new TextBlock{Foreground=Brushes.Lavender,FontSize=12,Margin=new Thickness(0,6,0,0),TextTrimming=TextTrimming.CharacterEllipsis};
  public void Set(string s){state.Text=s;state.ToolTip=s;}
 }
 List<Item> all=new List<Item>(),failed=new List<Item>();
 List<string> log=new List<string>();
 bool busy,cancel,lastUpdate,newPc;
 string last,folder,storage,historyFile,historyError;
 IEnumerable<Item> Selected{get{return all.Where(i=>i.box.IsChecked==true && i.box.IsEnabled);}}
 ComboBox SavedSets{get{return Get<ComboBox>("customSets");}}
 TextBlock Mode{get{return Get<TextBlock>("mode");}}
 void Count(){Get<TextBlock>("count").Text="Приложения   ·   "+Selected.Count()+" из "+all.Count;}
 void SelectSet(string s){foreach(var i in all)i.box.IsChecked=i.box.IsEnabled && i.sets.Contains(s);}
 void NewPc(){
  newPc=true;C("updates").IsChecked=false;SelectSet("1");
  Mode.Text="Новый ПК • 1/3  Выберите нужные программы и нажмите «Проверить». Установка только после подтверждения.";
 }
 void LeaveMode(){newPc=false;Mode.Text="Выбирайте готовые или собственные наборы. Обновления только по подтверждению.";}
 string SetsDir{get{return Path.Combine(storage,"Sets");}}
 string HistoryDir{get{return Path.Combine(storage,"History");}}
 static string SetName(string name){
  name=(name??"").Trim();
  if(name.Length<1 || name.Length>48 || name.Any(c=>!Char.IsLetterOrDigit(c) && c!=' ' && c!='-' && c!='_'))
   throw new Exception("Имя набора: 1–48 букв, цифр, пробелов, дефисов или подчёркиваний.");
  return name;
 }
 string SetPath(string name){return Path.Combine(SetsDir,"Set-"+SetName(name)+".txt");}
 void RefreshSets(string name=""){
  SavedSets.ItemsSource=Directory.Exists(SetsDir)?Directory.GetFiles(SetsDir,"Set-*.txt").Select(f=>Path.GetFileNameWithoutExtension(f).Substring(4)).OrderBy(n=>n).ToArray():new string[0];
  SavedSets.Text=name;
 }
 void StoreSet(string name,bool overwrite){
  name=SetName(name);
  var ids=Selected.Select(i=>i.id).ToArray();
  if(ids.Length==0)throw new Exception("Отметьте хотя бы одну программу.");
  string target=SetPath(name);
  if(File.Exists(target) && !overwrite)throw new IOException("Набор уже существует.");
  Directory.CreateDirectory(SetsDir);
  string temp=target+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   File.WriteAllLines(temp,ids);
   if(File.Exists(target))File.Replace(temp,target,null);else File.Move(temp,target);
  }finally{if(File.Exists(temp))File.Delete(temp);}
  RefreshSets(name);
 }
 void LoadSavedSet(string name){
  var f=SetPath(name);
  if(new FileInfo(f).Length>8192)throw new Exception("Лимит 8 КБ");
  ReadSet(File.ReadAllLines(f));LeaveMode();SavedSets.Text=name;
 }
 void SaveNamed(){
  string name=SetName(SavedSets.Text);
  bool exists=File.Exists(SetPath(name));
  if(exists && MessageBox.Show("Заменить набор «"+name+"»?","Luma",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  StoreSet(name,exists);Status.Text="Набор сохранён • "+name;
 }
 void BeginHistory(){
  historyFile=null;historyError=null;
  try{
   Directory.CreateDirectory(HistoryDir);
   historyFile=Path.Combine(HistoryDir,DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss_fff")+"_"+Guid.NewGuid().ToString("N").Substring(0,8)+".txt");
  }catch(Exception e){historyError=e.Message;}
 }
 void Record(string line){
  log.Add(line);
  if(historyFile!=null)try{File.AppendAllText(historyFile,line+Environment.NewLine,System.Text.Encoding.UTF8);}
  catch(Exception e){historyError=e.Message;historyFile=null;}
 }
 void OpenHistory(){
  var files=Directory.Exists(HistoryDir)?Directory.GetFiles(HistoryDir,"*.txt").OrderByDescending(f=>f).ToArray():new string[0];
  if(files.Length==0){Status.Text="Журнал пуст. Сначала выполните проверку или установку.";return;}
  var list=new ComboBox{Margin=new Thickness(10),ItemsSource=files.Select(f=>Path.GetFileNameWithoutExtension(f)).ToArray()};
  var content=new TextBox{Margin=new Thickness(10),IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,FontFamily=new FontFamily("Consolas")};
  var body=new DockPanel();DockPanel.SetDock(list,Dock.Top);body.Children.Add(list);body.Children.Add(content);
  list.SelectionChanged+=delegate{try{content.Text=File.ReadAllText(files[list.SelectedIndex]);}catch(Exception e){content.Text=e.Message;}};
  list.SelectedIndex=0;
  new Window{Title="Luma • локальный журнал",Width=780,Height=520,Content=body,WindowStartupLocation=WindowStartupLocation.CenterOwner,Owner=Window.GetWindow(ui)}.ShowDialog();
 }
 void Owner(){
  foreach(var i in all.Where(x=>x.mode=="owner")){
   i.box.IsEnabled=C("owner").IsChecked==true;
   if(!i.box.IsEnabled)i.box.IsChecked=false;
   i.Set(i.box.IsEnabled?i.version:"Только для владельца");
  }
  Count();
 }
 void ReadSet(string[] ids){
  if(ids.Length==0 || ids.Distinct().Count()!=ids.Length || ids.Any(id=>!all.Any(i=>i.id==id && i.box.IsEnabled)))
   throw new Exception("Пустой набор, повтор, неизвестный ID или требуется режим владельца.");
  foreach(var i in all)i.box.IsChecked=ids.Contains(i.id);
 }
 void Guard(Action f){try{f();}catch(Exception e){Status.Text=e.Message;Status.ToolTip=e.Message;}}
 void Save(bool report){
  var d=new SaveFileDialog{Filter="Text|*.txt",FileName=report?"Luma-report.txt":"Luma-set.txt"};
  var data=report?log.ToArray():Selected.Select(i=>i.id).ToArray();
  if(data.Length>0 && d.ShowDialog()==true)File.WriteAllLines(d.FileName,data);
 }
 const string NvidiaUrl="https://www.nvidia.com/en-us/software/nvidia-app/";
 Action<string> openSite=url=>Process.Start(url);
 static string Variant(Item i){
  return i.id=="Apache.OpenOffice"?" --architecture "+i.arch+" --locale "+i.locale+" --installer-type "+i.type:"";
 }
 Luma(string dataDir=null){
  storage=dataDir??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Luma","AppInstaller");
  B("nvidia").Click+=delegate{Guard(()=>openSite(NvidiaUrl));};
  foreach(string key in new[]{"cat","qr"}){
   using(var stream=Resource(key=="cat"?"mascot.png":"qr.png")){
    Get<Image>(key).Source=BitmapFrame.Create(stream,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
   }
  }
  using(var reader=new StreamReader(Resource("catalog.txt"))){
   string line;
   while((line=reader.ReadLine())!=null){
    var a=line.Split('|');
    var i=new Item{id=a[0],name=a[1],sets=a[2],mode=a[3],version=a[4],hash=a[5],type=a[10],locale=a[11],arch=a.Length==13?a[12]:"x64"};
    all.Add(i);
    i.box.Content=new TextBlock{Text=i.name,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap};
    i.box.Checked+=delegate{Count();};i.box.Unchecked+=delegate{Count();};
    var info=new Button{Content="ⓘ",Padding=new Thickness(5,1,5,1),ToolTip=a[0]+" • "+a[6]};
    info.Click+=delegate{var url=new[]{a[8],a[7]}.FirstOrDefault(u=>u.StartsWith("https://"))??"https://github.com/microsoft/winget-pkgs";
     if(MessageBox.Show(i.id+"\n"+a[6]+"\n"+a[7]+"\n\nИсточник версии "+a[4]+"\n"+a[9]+"\n\nSHA-256\n"+a[5]+"\n\nОткрыть "+url+"?",i.name,MessageBoxButton.YesNo)==MessageBoxResult.Yes)Guard(()=>Process.Start(url));};
    var row=new DockPanel();DockPanel.SetDock(info,Dock.Right);row.Children.Add(info);row.Children.Add(i.box);
    var stack=new StackPanel();stack.Children.Add(row);stack.Children.Add(i.state);
    i.Set(i.id=="Apache.OpenOffice"?"↓   4.1.17  ·  RU  ·  x86":(i.mode=="cache"?"↓   ":"")+i.version);
    Get<Panel>("cards").Children.Add(new Border{Child=stack,Padding=new Thickness(11),CornerRadius=new CornerRadius(15),Margin=new Thickness(4),BorderThickness=new Thickness(1),BorderBrush=new SolidColorBrush(Color.FromArgb(42,255,255,255)),Background=new LinearGradientBrush(Color.FromArgb(39,225,209,255),Color.FromArgb(13,169,134,255),65)});
   }
  }
  Owner();C("owner").Click+=delegate{Owner();};
  B("p1").Click+=delegate{NewPc();};
  for(int n=2;n<=4;n++){string s=n.ToString();B("p"+s).Click+=delegate{LeaveMode();SelectSet(s);};}
  B("clear").Click+=delegate{LeaveMode();SelectSet("-");};
  Guard(()=>RefreshSets());
  B("storeSet").Click+=delegate{Guard(()=>SaveNamed());};
  B("useSet").Click+=delegate{Guard(()=>{LoadSavedSet(SavedSets.Text);Status.Text="Набор выбран. Ничего не установлено.";});};
  B("history").Click+=delegate{Guard(()=>OpenHistory());};
  B("load").Click+=delegate{Guard(delegate{
   var d=new OpenFileDialog{Filter="Luma|*.txt"};
   if(d.ShowDialog()==true){if(new FileInfo(d.FileName).Length>8192)throw new Exception("Лимит 8 КБ");ReadSet(File.ReadAllLines(d.FileName));LeaveMode();}
  });};
  B("save").Click+=delegate{Guard(()=>Save(false));};
  B("report").Click+=delegate{Guard(()=>Save(true));};
  B("git").Click+=delegate{Guard(()=>Process.Start("https://github.com/ingraveyard"));};
  B("boost").Click+=delegate{Guard(()=>Process.Start("https://boosty.to/ingraveyard"));};
  foreach(string op in new[]{"check","install","upgrade","download","retry"})B(op).Click+=delegate{Start(op);};
  B("stop").Click+=delegate{cancel=true;Status.Text="Остановка после текущей команды WinGet…";};
 }
 class Reply {
  public int code; public string output;
  public Reply(int c,string s){code=c;output=s;}
  public string Ensure(){if(code!=0)throw new Exception("0x"+code.ToString("X8")+" "+output);return output;}
 }
 static Reply Run(string args){
  string exe=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Microsoft\WindowsApps\winget.exe");
  if(!File.Exists(exe))throw new Exception("Нет WinGet. Проверьте App Installer и псевдоним winget.exe.");
  var si=new ProcessStartInfo(exe,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=System.Text.Encoding.UTF8,StandardErrorEncoding=System.Text.Encoding.UTF8,WorkingDirectory=Environment.SystemDirectory};
  using(var p=Process.Start(si)){
   var err=p.StandardError.ReadToEndAsync();
   string s=p.StandardOutput.ReadToEnd();p.WaitForExit();return new Reply(p.ExitCode,(s+" "+err.Result).Trim());
  }
 }
 Func<string,Reply> exec=Run;
 static string Digest(string f){using(var s=File.OpenRead(f))using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","").ToLowerInvariant();}
 static string Extension(string type){
  switch(type){
   case "wix":case "msi":return ".msi";
   case "exe":case "inno":case "nullsoft":return ".exe";
   case "portable":return ".zip";
   default:throw new InvalidDataException("Неизвестный тип");
  }
 }
 static string DownloadArgs(Item i,string common,string dir){
  return "download"+common+" --version "+i.version+" --architecture "+i.arch+" --installer-type "+i.type+
   (i.locale==""?"":" --locale "+i.locale)+" --skip-dependencies --download-directory \""+dir+"\"";
 }
 static string Verify(string stage,string dest,Item i){
  string installer=null;
  var metadata=new List<string>();
  foreach(string path in Directory.GetFileSystemEntries(stage)){
   if((File.GetAttributes(path)&(FileAttributes.ReparsePoint|FileAttributes.Directory))!=0)
    throw new InvalidDataException("Вложенная папка или ссылка");
   string ext=Path.GetExtension(path).ToLowerInvariant();
   if(ext==".yaml" || ext==".yml"){metadata.Add(path);continue;}
   if(installer!=null || ext!=Extension(i.type))throw new InvalidDataException("Лишний файл или неверный тип");
   installer=path;
  }
  if(installer==null || Digest(installer)!=i.hash)throw new InvalidDataException("Нет установщика с ожидаемым SHA-256");
  // Never trust or package WinGet's metadata. Only remove sidecars in this fresh staging folder.
  foreach(string yaml in metadata)File.Delete(yaml);
  string name=i.id+"-"+i.version+"-"+i.arch+Extension(i.type);
  string target=Path.Combine(stage,name);
  if(!String.Equals(installer,target,StringComparison.OrdinalIgnoreCase))File.Move(installer,target);
  using(var stream=new FileStream(target,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete))
  using(var sha=SHA256.Create()){
   if(BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant()!=i.hash)
    throw new InvalidDataException("SHA-256 изменился");
   using(var sw=new StreamWriter(new FileStream(Path.Combine(stage,"SHA256SUMS.txt"),FileMode.CreateNew)))
    sw.WriteLine(i.hash+"  "+name);
   if(Directory.GetFileSystemEntries(stage).Length!=2)throw new InvalidDataException("Лишние файлы");
  }
  Directory.Move(stage,dest);
  return "SHA-256 OK • "+dest+" • "+i.hash;
 }
 static string Plan(bool installed,bool update){return installed?(update?"upgrade":"skip"):"install";}
 static bool Supported(string arch){return String.Equals(arch,"AMD64",StringComparison.OrdinalIgnoreCase);}
 static bool Recent(string s){Version v;return Version.TryParse(s.Trim().TrimStart('v').Split('-')[0],out v) && v>=new Version(1,8);}
 async Task<string> Work(Item i,string op,bool update){
  string common=" --id "+i.id+" --exact --source winget --disable-interactivity";
  if(op=="download"){
   if(i.mode!="cache")return "Пропуск • скачивание недоступно";
   string dest=Path.Combine(folder,"Luma-"+i.id+"-"+Guid.NewGuid().ToString("N"));
   string dir=dest+".partial";
   Directory.CreateDirectory(dir);
   await Task.Run(()=>exec(DownloadArgs(i,common,dir)).Ensure());
   return await Task.Run(()=>Verify(dir,dest,i));
  }
  var list=await Task.Run(()=>exec("list"+common));
  bool present=list.code==0;
  if(!present && list.code!=unchecked((int)0x8A150014))list.Ensure();
  string current=present?list.output.Split('\n').Last().Trim():"Не установлено";
  if(cancel)return "Отменено";
  if(op=="check"){
   var show=await Task.Run(()=>exec("show"+common+Variant(i)).Ensure());
   var version=show.Split('\n').SkipWhile(l=>!l.Contains("["+i.id+"]")).Skip(1).FirstOrDefault();
   return current+" • "+(version??"версия неизвестна").Trim();
  }
  if(op=="upgrade" && !present)return "Пропуск • не установлено";
  string action=Plan(present,update || op=="upgrade");
  if(action=="skip")return "Уже есть • "+current;
  var result=await Task.Run(()=>exec(action+common+Variant(i)+" --silent"+(present?"":" --no-upgrade")));
  if(present && result.code==unchecked((int)0x8A15002B))return "Нет обновлений";
  result.Ensure();return present?"Обновлено":"Установлено";
 }
 async void Start(string op){
  try{
   var items=Selected.Where(i=>op!="retry"||failed.Contains(i)).ToArray();
   if(items.Length==0){Status.Text="Отметьте приложения для операции.";return;}
   bool retry=op=="retry";
   if(retry)op=last;
   bool update=retry?lastUpdate:C("updates").IsChecked==true;
   if(op=="download"){
    using(var d=new System.Windows.Forms.FolderBrowserDialog()){
     if(d.ShowDialog()!=System.Windows.Forms.DialogResult.OK)return;
     folder=d.SelectedPath;
    }
   }
   string action=op=="upgrade"?"Обновить только установленные приложения (WinGet выберет доступные обновления)":op=="install"?"Установка"+(update?" и обновление":""):"Скачивание без запуска";
   if(op!="check" && MessageBox.Show(action+"\n"+String.Join(", ",items.Select(i=>i.name))+"\n\nПроверьте условия ⓘ и права на использование и передачу каждого пакета. Продолжить?","Luma",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
   await Queue(items,op,Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432")??Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE"),retry,update);
  }catch(Exception e){MessageBox.Show(e.Message);}
 }
 async Task Queue(Item[] items,string op,string arch,bool retry=false,bool? updateOverride=null){
  busy=true;last=op;cancel=false;
  var remaining=retry?failed.Except(items).ToArray():new Item[0];
  failed.Clear();log.Clear();
  bool update=updateOverride??(C("updates").IsChecked==true);lastUpdate=update;
  BeginHistory();
  Record(DateTime.Now.ToString("s")+" • "+op+" • "+arch+" • updates="+update+" • retry="+retry);
  var bar=Get<ProgressBar>("bar");bar.Maximum=items.Length;bar.Value=0;
  string[] controls={"cards","sets","top","check","install","upgrade","download","retry","report","history"};
  foreach(var k in controls)Get<FrameworkElement>(k).IsEnabled=false;
  B("stop").IsEnabled=true;
  foreach(var i in items)i.Set("В очереди");
  try{
   if(!Supported(arch))throw new Exception("Beta поддерживает Windows x64");
   string v=await Task.Run(()=>exec("--version").Ensure());
   if(!Recent(v))throw new Exception("Нужен WinGet 1.8 или новее");
   Record("WinGet "+v);
   foreach(var i in items){
    if(cancel){i.Set("Отменено");Record(i.id+" • Отменено");continue;}
    Status.Text=(bar.Value+1)+" / "+items.Length+"    "+i.name;
    i.Set("Выполняется…");
    try{i.Set(await Work(i,op,update));}
    catch(Exception e){failed.Add(i);i.Set("Ошибка • "+e.Message);}
    Record(i.id+" • "+i.state.Text);bar.Value++;
   }
   Status.Text=(cancel?"Остановлено":"Завершено")+"   •   "+bar.Value+" / "+items.Length+"   •   Ошибок "+failed.Count;
  }catch(Exception e){
   Status.Text=e.Message;foreach(var i in items){i.Set("Не выполнено • "+e.Message);failed.Add(i);Record(i.id+" • "+i.state.Text);}
  }finally{
   failed.AddRange(remaining);
   if(remaining.Length>0)Status.Text+=" • Не повторено ошибок "+remaining.Length;
   Record(Status.Text);
   if(historyError!=null)Status.Text+=" • Не удалось записать журнал; сохраните отчёт вручную.";
   Status.ToolTip=Status.Text+(historyError==null?"":"\n"+historyError);
   if(newPc && !cancel && failed.Count==0){
    if(op=="check")Mode.Text="Новый ПК • 2/3  Проверьте версии и нажмите «Установить». Установленные программы пропускаются, если обновления выключены.";
    else if(op=="install")Mode.Text="Новый ПК • 3/3  Установка завершена. Проверьте журнал, драйверы и Windows Update самостоятельно.";
   }
   foreach(var k in controls)Get<FrameworkElement>(k).IsEnabled=true;
   B("stop").IsEnabled=false;B("retry").IsEnabled=failed.Count>0;busy=false;
  }
 }
 void Capture(string name,int width=1130,int height=760){
  ui.Measure(new Size(width,height));ui.Arrange(new Rect(0,0,width,height));ui.UpdateLayout();
  var bmp=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);bmp.Render(ui);
  var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
  using(var f=File.Create(name+".png"))png.Save(f);
 }
 static void Assert(bool b,string s){if(!b)throw new Exception(s);File.AppendAllText("tests.log","PASS "+s+Environment.NewLine);}
 async Task Test(){
  File.WriteAllText("tests.log","");
  Assert(all.Count==27 && all.All(i=>i.hash.Length==64),"catalog");
  B("p1").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Assert(Selected.Count()==3 && newPc && !C("updates").IsChecked.Value && Mode.Text.Contains("1/3"),"new PC mode and owner filter");Capture("catalog");
  var initial=Selected.Select(i=>i.id).ToArray();
  StoreSet("Мой набор",false);
  SelectSet("-");
  LoadSavedSet("Мой набор");
  Assert(Selected.Select(i=>i.id).SequenceEqual(initial) && !newPc,"named set save and restore");
  bool duplicate=false;try{StoreSet("Мой набор",false);}catch(IOException){duplicate=true;}
  Assert(duplicate,"named set overwrite requires confirmation");
  bool traversal=false;try{SetPath("..\\evil");}catch{traversal=true;}Assert(traversal,"named set path blocked");
  var persisted=new Luma(storage);
  persisted.LoadSavedSet("Мой набор");Assert(persisted.Selected.Select(i=>i.id).SequenceEqual(initial),"named set survives restart");
  StoreSet("Мой набор",true);Capture("sets");
  var pair=all.Take(2).ToArray();
  ReadSet(pair.Select(i=>i.id).ToArray());
  foreach(var a in new[]{new string[0],new[]{"--override"},new[]{"Google.Chrome"},new[]{"7zip.7zip","7zip.7zip"}}){
   bool rejected=false;try{ReadSet(a);}catch{rejected=true;}Assert(rejected && Selected.Count()==2,"atomic import");
  }
  Assert(!Recent("v1.7.0") && Recent("v1.30.320") && !Recent("???") && !Supported("ARM64"),"version and architecture");
  exec=s=>{throw new Exception("missing");};
  await Queue(pair,"install","AMD64");Assert(failed.Count==2 && Status.Text=="missing","missing WinGet");
  var cmds=new List<string>();
  exec=s=>{cmds.Add(s);return new Reply(0,s=="--version"?"v1.30.320":"Installed 1.0");};
  await Queue(pair,"install","AMD64");Assert(cmds.Count==3 && failed.Count==0,"skip installed");
  C("updates").IsChecked=true;await Queue(pair,"install","AMD64");Assert(cmds.Count(s=>s.StartsWith("upgrade "))==2,"upgrade");
  C("updates").IsChecked=false;
  cmds.Clear();exec=c=>{cmds.Add(c);return c=="--version"?new Reply(0,"v1.30.320"):c.StartsWith("list ") && c.Contains(pair[1].id)?new Reply(-1978335212,""):new Reply(0,"Installed 1.0");};
  await Queue(pair,"upgrade","AMD64");
  Assert(cmds.Count(c=>c.StartsWith("upgrade "))==1 && !cmds.Any(c=>c.StartsWith("install ")) && pair[1].state.Text.Contains("Пропуск"),"upgrade selected installed only");
  bool fail=true;
  exec=s=>s=="--version"?new Reply(0,"v1.30.320"):s.StartsWith("list ")?new Reply(-1978335212,""):new Reply(fail && s.Contains("7zip")?5:0,"mock");
  await Queue(pair,"install","AMD64");Assert(failed.Count==1 && B("retry").IsEnabled,"failure continues");
  string failedHistory=historyFile;
  Assert(File.ReadAllText(failedHistory).Contains("Ошибка"),"persistent error history");
  fail=false;await Queue(failed.ToArray(),"install","AMD64",true,lastUpdate);Assert(failed.Count==0 && pair[0].state.Text=="Установлено","retry");
  Assert(File.Exists(failedHistory) && historyFile!=failedHistory && File.ReadAllText(historyFile).Contains("retry=True") && File.ReadAllText(historyFile).Contains("Установлено"),"retry history retained");
  exec=s=>{if(s.StartsWith("list "))ui.Dispatcher.Invoke(()=>B("stop").RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));return new Reply(0,"v1.30.320");};
  await Queue(pair,"install","AMD64");Assert(pair.All(i=>i.state.Text=="Отменено"),"cancel before write");
  string dir=Directory.CreateDirectory("fixture-"+Guid.NewGuid().ToString("N")).FullName;
  var sample=new Item{id="Test",version="1",type="wix",hash="ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad"};
  var dest=dir+"-verified";
  Action<string,string,string> reject=(testName,filename,content)=>{
   var file=Path.Combine(dir,filename);File.WriteAllText(file,content);
   bool rejected=false;
   try{Verify(dir,dest,sample);}catch(InvalidDataException){rejected=true;}
   Assert(rejected && !Directory.Exists(dest),testName);File.Delete(file);
  };
  reject("tampered installer","test.msi","abc!");
  reject("wrong type","test.exe","abc");
  reject("wrong architecture payload","arm64.msi","arm64");
  File.WriteAllText(Path.Combine(dir,"test.msi"),"abc");
  reject("extra executable","second.exe","abc");
  reject("multiple installers","duplicate.msi","abc");
  File.WriteAllText(Path.Combine(dir,"manifest.yaml"),"untrusted");
  Verify(dir,dest,sample);
  Assert(Directory.GetFiles(dest).Length==2 && Digest(Path.Combine(dest,"Test-1-x64.msi"))==sample.hash &&
   File.ReadAllText(Path.Combine(dest,"SHA256SUMS.txt")).Trim()==sample.hash+"  Test-1-x64.msi","installer + YAML isolated");
  foreach(string f in Directory.GetFiles(dest))File.Delete(f);Directory.Delete(dest);
  Assert(all.Where(i=>i.mode=="cache").All(i=>DownloadArgs(i,"","dir").Contains("--architecture "+i.arch+" --installer-type "+i.type) && Extension(i.type)!="") &&
   DownloadArgs(all.First(i=>i.id=="GIMP.GIMP"),"","dir").Contains("--locale en-US"),"download constraints");
  exec=s=>{throw new Exception("unexpected command");};
  await Queue(pair,"download","ARM64");Assert(Status.Text.Contains("x64") && failed.Count==2,"ARM64 host blocked");
  var office=all.Single(i=>i.id=="Apache.OpenOffice");
  Assert(DownloadArgs(office,"","dir").Contains("--architecture x86 --installer-type nullsoft --locale ru"),"OpenOffice RU x86 cache");
  SelectSet("2");Assert(!Selected.Contains(office) && Selected.Any(i=>i.name=="LibreOffice"),"Office preset keeps LibreOffice");
  ReadSet(new[]{office.id});Assert(Selected.Single()==office,"OpenOffice import");
  cmds.Clear();exec=s=>{cmds.Add(s);return s.StartsWith("list ")?new Reply(-1978335212,""):new Reply(0,"v1.30.320");};
  await Queue(new[]{office},"install","AMD64");
  Assert(cmds.Last().StartsWith("install --id Apache.OpenOffice ") && cmds.Last().Contains("--architecture x86 --locale ru --installer-type nullsoft") && !cmds[1].Contains("--architecture"),"OpenOffice install variant");
  string opened=null;openSite=u=>opened=u;cmds.Clear();
  B("nvidia").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Assert(opened==NvidiaUrl && cmds.Count==0 && !all.Any(i=>i.id.ToLowerInvariant().Contains("nvidia")),"NVIDIA official page only");
  var demo=new Luma(storage);demo.C("owner").IsChecked=true;demo.Owner();demo.SelectSet("3");demo.Capture("gaming");demo.Capture("minimum",940,680);
  NewPc();exec=c=>new Reply(0,"v1.30.320");
  await Queue(Selected.ToArray(),"check","AMD64");Assert(Mode.Text.Contains("2/3"),"new PC review step");
  await Queue(Selected.ToArray(),"install","AMD64");Assert(Mode.Text.Contains("3/3"),"new PC completion step");
 }
 [STAThread] static int Main(string[] args){
  bool test=args.Contains("--test");
  try{
   var app=new Application();var l=new Luma((test || args.Any(a=>a.StartsWith("--probe")))?Path.Combine(Path.GetTempPath(),"Luma-Installer-Test-"+Guid.NewGuid().ToString("N")):null);
   bool officeProbe=args.Contains("--probe-openoffice") || args.Contains("--probe-download-openoffice");
   bool downloadProbe=args.Contains("--probe-download-7zip") || args.Contains("--probe-download-openoffice");
   if(test || args.Contains("--probe") || officeProbe || downloadProbe){
    app.Dispatcher.InvokeAsync(new Action(async delegate{
     try{if(test)await l.Test();else{
      if(downloadProbe)l.folder=Directory.CreateDirectory("download-test-"+Guid.NewGuid().ToString("N")).FullName;
      await l.Queue(officeProbe?l.all.Where(i=>i.id=="Apache.OpenOffice").ToArray():l.all.Take(1).ToArray(),downloadProbe?"download":"check",Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE"));
      File.WriteAllLines(downloadProbe?"download-probe.log":"probe.log",l.log);
      if(l.failed.Count>0){app.Shutdown(2);return;}
     }app.Shutdown(0);}catch(Exception e){File.AppendAllText("tests.log",e.ToString());app.Shutdown(1);}
    }));
    return app.Run();
   }
   var w=new Window{Title="Luma App Installer  •  1.1.0 Beta",Content=l.ui,Width=1130,Height=760,MinWidth=940,MinHeight=680,WindowStartupLocation=WindowStartupLocation.CenterScreen};
   w.Closing+=(s,e)=>{if(l.busy){e.Cancel=true;l.B("stop").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}};
   return app.Run(w);
  }catch(Exception e){if(test)File.WriteAllText("tests.log",e.ToString());else MessageBox.Show(e.Message);return 1;}
 }
}
