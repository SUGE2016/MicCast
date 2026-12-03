# 构建、测试与输出恢复

## 构建

固定工具链：.NET SDK **10.0.115**、.NET Framework **4.7.2 Developer Pack**、Windows SDK **10.0.19041.0**（包含 Desktop C# 元数据）。`global.json` 固定编译器版本。可从 [Microsoft .NET 下载页](https://dotnet.microsoft.com/download/dotnet)、[Framework 4.7.2 下载页](https://dotnet.microsoft.com/download/dotnet-framework/net472)及 [Windows SDK 归档](https://developer.microsoft.com/windows/downloads/sdk-archive/)取得构建工具。

在项目目录执行：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

输出为单个 `bin\Release\MicCast.exe`，无需附带配置文件。构建使用本地 Windows SDK 和 Framework 引用，不需要 NuGet 依赖恢复。确定性编译已启用；相同源码和固定工具链的 EXE 可进行 SHA-256 比对。

## 自测

不访问麦克风、不切换系统输出的逻辑测试和单 EXE 界面检查：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\test.ps1
```

界面检查覆盖 100%、125%、150%、200% 缩放下的圆边透明度，以及原生分层窗口的连续动画、位置更新和 GDI 资源释放。

关闭所有 MicCast 实例后，执行硬件自测：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\test.ps1 -Hardware
```

硬件自测短暂接通麦克风，两次切换默认输出并恢复，结果保存至 `TestResults`。它会检查音频图处理帧数、两个默认播放角色、通信角色和停止后的三个角色。帧数证明音频图运行；大屏听感和传输延迟需要现场测试。自测不保存音频。

也可通过 `MicCast.exe --self-test` 调用相同检查，退出码 0 表示通过、1 表示失败、2 表示实例冲突或参数错误。WinForms 程序的终端输出需要重定向，推荐直接使用上面的脚本。

## 输出恢复

切换前，三个输出角色保存在 `%LOCALAPPDATA%\MicCast\restore.txt`。恢复时逐一设置并核对，全部成功后才删除记录。停止会恢复启动前的快照，包括运行期间手动改变过的默认输出。

异常终止后，下次打开 MicCast 会先恢复；也可在关闭其他实例后运行 `MicCast.exe --restore`。如果原设备已断开，重新连接后重试。恢复失败时保留记录并提示原因，正常退出会等待恢复成功。

## 源码

`src/MicCast.cs` 包含 AudioGraph 路由、单实例入口和硬件自测；`src/MicForm.cs` 实现悬浮小球；`src/LayeredSurface.cs` 通过预乘 Alpha 位图和 UpdateLayeredWindow 显示平滑边缘；`src/DriverSetup.cs` 检查驱动和提供安装引导；`src/Defaults.cs` 管理三个音频角色与恢复记录；`src/DeviceSelection.cs` 定义设备筛选。`tests` 包含设备与存储故障模拟测试，以及单 EXE 启动和界面绘制检查。

圆形底板、麦克风与光圈以三倍分辨率采样后缩小，窗口外围保留透明像素；状态文字以原生分辨率单独绘制。窗口使用逐像素透明度，边缘与桌面背景连续混合。

音频使用 Windows AudioGraph，默认输出切换调用 Windows 内部 PolicyConfig COM 接口。Windows 版本升级后需验证该接口的行为。设备名称识别目前支持中文和英文麦克风阵列名称。

## CI 与 Release

GitHub Actions 在 Windows Server 2022 上构建，固定使用 `global.json` 中的 SDK，运行逻辑测试及单 EXE 检查，不调用真实音频设备。主分支推送和 PR 触发 CI，产物保留 14 天。

发布时同步 `VERSION`、`src/AssemblyInfo.cs`、`src/app.manifest` 的版本，并添加 `docs/releases/vX.Y.Z.md`。推送对应的 `vX.Y.Z` 标签后，CI 通过才会创建 GitHub Release，附带 `MicCast.exe`、SHA-256 校验文件、快速开始和许可证。普通分支推送不会发布 Release。

