using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Windows.Devices.Enumeration;
using Windows.Media.Audio;
using Windows.Media.Capture;
using Windows.Media.Render;
using Windows.Media.Effects;

sealed class Route : IDisposable {
    AudioGraph graph;
    AudioDeviceInputNode input;
    AudioDeviceOutputNode output;
    public DeviceInformation Mic,Speaker;
    public string CaptureEffects="unknown";
    public event Action Fault;
    volatile bool failed;
    double gain=.25;
    public double Gain {
        get { return gain; }
        set {
            if(double.IsNaN(value) || value<0 || value>1) throw new ArgumentOutOfRangeException("value");
            gain=value; if(input!=null) input.OutgoingGain=value;
        }
    }
    public long Samples { get { return graph == null ? 0 : (long)graph.CompletedQuantumCount * graph.SamplesPerQuantum; } }
    public static async Task<DeviceInformation> CurrentOutput() {
        string endpoint=Defaults.Get(1);
        var outputs=await DeviceInformation.FindAllAsync(DeviceClass.AudioRender);
        var selected=outputs.FirstOrDefault(d=>d.IsEnabled && DeviceSelection.MatchesEndpoint(d.Id,endpoint));
        if(selected==null) throw new Exception("当前声音输出不可用，请先连接投屏或选择 Windows 输出设备。");
        return selected;
    }
    public async Task Open() {
        Speaker=await CurrentOutput();
        var inputs=await DeviceInformation.FindAllAsync(DeviceClass.AudioCapture);
        var microphones=inputs.Where(d=>d.IsEnabled && DeviceSelection.IsMicrophone(d.Name)).ToArray();
        if(microphones.Length>1) throw new Exception("找到多个麦克风阵列，请保留要使用的内置麦克风后重试。");
        Mic=microphones.FirstOrDefault();
        if(Mic==null) throw new Exception("找不到笔记本内置麦克风阵列，请检查录音设备。");
        var settings=new AudioGraphSettings(AudioRenderCategory.Media) { PrimaryRenderDevice=Speaker, QuantumSizeSelectionMode=QuantumSizeSelectionMode.LowestLatency };
        var g=await AudioGraph.CreateAsync(settings);
        if(g.Status!=AudioGraphCreationStatus.Success) throw new Exception("打开输出设备失败："+Speaker.Name+"（"+g.Status+"）。");
        graph=g.Graph;
        graph.UnrecoverableErrorOccurred += (sender,args)=> { failed=true; var f=Fault; if(f!=null) f(); };
        var o=await graph.CreateDeviceOutputNodeAsync();
        if(o.Status!=AudioDeviceNodeCreationStatus.Success) throw new Exception("创建声音输出失败（"+o.Status+"）。");
        output=o.DeviceOutputNode;
        var i=await graph.CreateDeviceInputNodeAsync(MediaCategory.Communications,graph.EncodingProperties,Mic);
        if(i.Status!=AudioDeviceNodeCreationStatus.Success) throw new Exception("打开内置麦克风失败（"+i.Status+"）。请检查 Windows 麦克风权限。");
        input=i.DeviceInputNode; input.OutgoingGain=gain; input.AddOutgoingConnection(output);
        try {
            var effects=AudioEffectsManager.CreateAudioCaptureEffectsManager(Mic.Id,MediaCategory.Communications,Windows.Media.AudioProcessing.Default);
            CaptureEffects=string.Join(",",effects.GetAudioCaptureEffects().Select(e=>e.AudioEffectType.ToString()));
        } catch(Exception) { }
    }
    public void Start() {
        if(failed) throw new Exception("声音设备已断开，请重新连接后再开始。");
        graph.Start();
        if(failed) throw new Exception("声音设备已断开，请重新连接后再开始。");
    }
    public void Dispose() {
        var old=graph; graph=null;
        try { if(old!=null) { try { old.Stop(); } finally { old.Dispose(); } } }
        finally { input=null; output=null; }
    }
}
static class Program {
    [STAThread] static int Main(string[] args) {
        if(args.Length>0) {
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(),new System.Text.UTF8Encoding(false)) { AutoFlush=true });
            Console.SetError(new StreamWriter(Console.OpenStandardError(),new System.Text.UTF8Encoding(false)) { AutoFlush=true });
        }
        using(var mutex=new Mutex(false,@"Local\MicCast-ESHOW")) {
            bool owned;
            try { owned=mutex.WaitOne(0); } catch(AbandonedMutexException) { owned=true; }
            if(!owned) { if(args.Length==0) MessageBox.Show("投屏麦克风已打开。","投屏麦克风"); return 2; }
            try {
                if(args.Length==1 && args[0]=="--self-test") return Test(900,2).GetAwaiter().GetResult();
                if(args.Length==1 && args[0]=="--audio-test") return Test(20000,1).GetAwaiter().GetResult();
                if(args.Length==1 && args[0]=="--output") { Console.WriteLine("Output="+Route.CurrentOutput().GetAwaiter().GetResult().Name); return 0; }
                if(args.Length==1 && args[0]=="--effects") return Effects().GetAwaiter().GetResult();
                if(args.Length==1 && args[0]=="--restore") { Defaults.Restore(); Console.WriteLine("Recovery=PASS"); return 0; }
                if(args.Length!=0) { Console.Error.WriteLine("Usage: MicCast [--self-test|--audio-test|--output|--effects|--restore]"); return 2; }
                Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MicForm()); return 0;
            } catch(Exception e) { if(args.Length>0) Console.Error.WriteLine(e); else MessageBox.Show(e.Message,"投屏麦克风"); return 1; }
            finally { mutex.ReleaseMutex(); }
        }
    }
    static async Task<int> Effects() {
        var devices=await DeviceInformation.FindAllAsync(DeviceClass.AudioCapture);
        foreach(var device in devices.Where(d=>d.IsEnabled && DeviceSelection.IsMicrophone(d.Name))) {
            foreach(var category in new[]{MediaCategory.Speech,MediaCategory.Communications}) {
                var manager=AudioEffectsManager.CreateAudioCaptureEffectsManager(device.Id,category,Windows.Media.AudioProcessing.Default);
                var effects=manager.GetAudioCaptureEffects();
                Console.WriteLine("Category="+category+" Effects="+string.Join(",",effects.Select(e=>e.AudioEffectType.ToString())));
                foreach(var effect in effects.Where(e=>e.AudioEffectType==AudioEffectType.AcousticEchoCancellation)) {
                    var property=effect.GetType().GetProperty("AcousticEchoCancellationConfiguration");
                    try { Console.WriteLine("AecReferenceConfiguration="+(property==null ? "ApiUnavailable" : property.GetValue(effect)==null ? "NotSupportedByEffect" : "Available")); }
                    catch(Exception e) { Console.WriteLine("AecReferenceConfigurationError="+e.GetBaseException().Message); }
                }
            }
        }
        return 0;
    }
    static async Task<int> Test(int duration,int cycles) {
        Defaults.Restore();
        var roles=new[]{Defaults.Get(0),Defaults.Get(1),Defaults.Get(2)};
        try {
            for(int cycle=1;cycle<=cycles;cycle++) {
                using(var r=new Route()) {
                    int faults=0;
                    r.Fault+=()=>Interlocked.Increment(ref faults);
                    await r.Open(); Console.WriteLine("Input="+r.Mic.Name+" Output="+r.Speaker.Name);
                    Console.WriteLine("CaptureCategory=Communications Gain="+r.Gain+" ReportedEffects="+r.CaptureEffects);
                    r.Start(); Console.WriteLine("ListeningSeconds="+duration/1000.0); await Task.Delay(duration);
                    bool unchanged=Enumerable.Range(0,3).All(i=>Defaults.Equal(Defaults.Get(i),roles[i]));
                    Console.WriteLine("Cycle="+cycle+" Frames="+r.Samples+" DefaultRolesUnchanged="+unchanged+" Faults="+faults);
                    if(r.Samples<=0 || !unchanged || faults!=0) throw new Exception("Audio route failed verification.");
                }
                bool restored=Enumerable.Range(0,3).All(i=>Defaults.Equal(Defaults.Get(i),roles[i]));
                Console.WriteLine("Cycle="+cycle+" DefaultRolesUnchangedAfterStop="+restored);
                if(!restored) throw new Exception("Default output restoration failed verification.");
            }
        } finally {
            Console.WriteLine("FinalDefaultRolesUnchanged="+Enumerable.Range(0,3).All(i=>Defaults.Equal(Defaults.Get(i),roles[i])));
        }
        Console.WriteLine("SelfTest=PASS"); return 0;
    }
}
