using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

static class AppSmoke {
    [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")] static extern IntPtr GetWindowLongPtr(IntPtr window,int index);
    [DllImport("user32.dll")] static extern int GetGuiResources(IntPtr process,int flags);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window,out NativeRect rect);
    [StructLayout(LayoutKind.Sequential)] struct NativeRect { public int Left,Top,Right,Bottom; }
    static Bitmap Render(Form form,Type formType) {
        return (Bitmap)formType.GetMethod("RenderFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(form,null);
    }
    static void CheckOutline(Bitmap bitmap) {
        int size=bitmap.Width,partial=0;
        var levels=new System.Collections.Generic.HashSet<byte>();
        for(int y=0;y<size;y++) for(int x=0;x<size;x++) {
            byte alpha=bitmap.GetPixel(x,y).A;
            double dx=x+.5-size/2.0,dy=y+.5-size/2.0;
            double distance=Math.Sqrt(dx*dx+dy*dy),radius=(size-2)/2.0;
            if(distance>radius+2 && alpha!=0) throw new Exception("Pixels outside the circle must be transparent.");
            if(distance<radius-2 && alpha!=255) throw new Exception("The interior must remain opaque.");
            if(alpha>0 && alpha<255) { partial++; levels.Add(alpha); }
        }
        if(partial<size || levels.Count<16) throw new Exception("Circle needs a continuous antialiased alpha edge at size "+size);
    }
    [STAThread] static int Main(string[] args) {
        try {
            string exe=Path.GetFullPath(args[0]);
            if(File.Exists(exe+".config")) throw new Exception("Single-EXE smoke test must not have an adjacent config file.");
            using(var process=Process.Start(new ProcessStartInfo(exe,"--invalid-option") { UseShellExecute=false,CreateNoWindow=true })) {
                if(!process.WaitForExit(10000)) { process.Kill(); throw new Exception("Standalone EXE startup timed out."); }
                if(process.ExitCode!=2) throw new Exception("Standalone EXE returned unexpected exit code.");
            }
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            var assembly=Assembly.LoadFrom(exe);
            using(var license=assembly.GetManifestResourceStream("MicCast.LICENSE")) {
                if(license==null) throw new Exception("Embedded license missing.");
            }
            var formType=assembly.GetType("MicForm",true);
            int idlePixel=0,livePixel=0;
            for(int state=0;state<3;state++) {
                using(var form=(Form)Activator.CreateInstance(formType,true)) {
                    if(form.ClientSize!=new Size(58,58))throw new Exception("Widget must match AgendaBar's 58-pixel height at 100% scaling.");
                    if(state==1) formType.GetField("route",BindingFlags.Instance|BindingFlags.NonPublic)
                        .SetValue(form,Activator.CreateInstance(assembly.GetType("Route",true),true));
                    if(state==2) {
                        formType.GetField("missingDriver",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(form,true);
                        formType.GetField("failed",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(form,true);
                    }
                    if(args.Length>1){
                        Directory.CreateDirectory(args[1]);
                        form.ClientSize=new Size(232,232);
                        using(var preview=Render(form,formType)){
                            preview.Save(Path.Combine(args[1],state==0?"idle.png":state==1?"live.png":"setup.png"),System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }
                    foreach(int size in new[]{58,73,87,116}) {
                        form.ClientSize=new Size(size,size);
                        using(var bitmap=Render(form,formType)) {
                            CheckOutline(bitmap);
                            if(size==58) {
                                if(state==0) idlePixel=bitmap.GetPixel(29,10).ToArgb();
                                if(state==1) livePixel=bitmap.GetPixel(29,10).ToArgb();
                                if(args.Length>1) bitmap.Save(Path.Combine(args[1],state==0?"idle-58.png":state==1?"live-58.png":"setup-58.png"),System.Drawing.Imaging.ImageFormat.Png);
                            }
                        }
                    }
                    if(form.Region!=null) throw new Exception("A window Region would discard fractional edge coverage.");
                    var window=form.Handle;
                    // Match the app's Shown handler: apply the desired size after handle creation.
                    form.ClientSize=new Size(116,116);
                    if((GetWindowLongPtr(window,-20).ToInt64()&0x80000)==0) throw new Exception("Native window must use per-pixel alpha.");
                    var present=assembly.GetType("LayeredSurface",true).GetMethod("Present",BindingFlags.Static|BindingFlags.NonPublic);
                    int handlesBefore=GetGuiResources(Process.GetCurrentProcess().Handle,0);
                    for(int frameIndex=0;frameIndex<120;frameIndex++) {
                        formType.GetField("ringAngle",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(form,(float)frameIndex*3);
                        using(var bitmap=Render(form,formType)) {
                            present.Invoke(null,new object[]{window,new Point(20+frameIndex,40),bitmap});
                        }
                    }
                    NativeRect bounds;
                    if(!GetWindowRect(window,out bounds) || bounds.Left!=139 || bounds.Top!=40 || bounds.Right-bounds.Left!=116)
                        throw new Exception("Layered frame position/size failed during movement: "+bounds.Left+","+bounds.Top+","+bounds.Right+","+bounds.Bottom);
                    if(GetGuiResources(Process.GetCurrentProcess().Handle,0)>handlesBefore+2) {
                        throw new Exception("Animated layered frames leaked GDI handles.");
                    }
                }
            }
            if(idlePixel==livePixel) throw new Exception("Idle and live rendering are indistinguishable.");
            Console.WriteLine("AppSmoke=PASS (standalone EXE, license, alpha edges at 100/125/150/200% DPI, native animation/movement, GDI handles; no audio activated)");
            return 0;
        } catch(Exception e) { Console.Error.WriteLine(e); return 1; }
    }
}
