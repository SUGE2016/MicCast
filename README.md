<p align="center">
  <a href="https://github.com/SUGE2016/MicCast/releases/tag/v0.2.0-preview"><img alt="下载预览版" src="https://img.shields.io/github/v/release/SUGE2016/MicCast?include_prereleases&amp;label=Preview&amp;color=5599da"></a>
  <a href="https://github.com/SUGE2016/MicCast/actions"><img alt="Windows CI" src="https://github.com/SUGE2016/MicCast/actions/workflows/windows.yml/badge.svg"></a>
  <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/license-MIT-9b8cde"></a>
  <img alt="Windows x64" src="https://img.shields.io/badge/Windows-x64-507bbd">
</p>

![MicCast：点亮麦克风，把声音交给大屏](docs/images/hero.svg)

投屏时，也把自己的声音送过去。**MicCast 将笔记本内置麦克风直接送往 Windows 当前选中的声音输出。连接 Win+K 无线显示器后，可将声音送往大屏，无需 VB-CABLE。**

**v0.2.0-preview 为公开预览版。** 本机 Win+K 测试已确认有声，重复拖尾问题仍在排查。

桌面只留一颗 **58 像素**的小球，与 [AgendaBar](https://github.com/SUGE2016/AgendaBar) 的横条高度一致。点击开始，再点停止；拖到顺手的位置，随时看清麦克风状态。

<p align="center">
  <a href="https://github.com/SUGE2016/MicCast/releases/download/v0.2.0-preview/MicCast.exe"><b>↓ 下载预览版 MicCast.exe</b></a>
  &nbsp; · &nbsp;
  <a href="docs/QUICKSTART.md">快速开始</a>
</p>

## 让讲解跟着画面走

| 使用场景 | 怎样用 |
| --- | --- |
| **教室授课** | 笔记本投屏课件，讲解声音通过投屏链路送往大屏音响 |
| **会议室讨论** | 分享文档或方案时，点击小球接通麦克风；讨论结束后再点关闭 |
| **软件演示与培训** | 操作演示与讲解同时进行，把按钮放在屏幕边缘，随时启停 |

输出目标必须是 Windows 可用的播放设备，例如无线显示器、HDMI 音频或耳机。选择笔记本扬声器时，声音会在本机播放。USB 投屏器的音频路径仍需按具体设备验证。

## 看颜色，也看文字

<table>
<tr><th>待机 · 麦克风关闭</th><th>扩声 · 链路已接通</th><th>需要处理</th></tr>
<tr>
<td align="center"><img src="docs/images/idle.png" width="132" alt="蓝色光圈、斜线麦克风、已关闭"></td>
<td align="center"><img src="docs/images/live.png" width="132" alt="红色光圈、声波、扩声中"></td>
<td align="center"><img src="docs/images/setup.png" width="132" alt="琥珀色光圈、需处理"></td>
</tr>
<tr><td>点击一次开始</td><td>再次点击停止</td><td>悬停查看原因，连接设备后重试</td></tr>
</table>

状态图来自程序界面渲染，图中放大展示。实际直径为 **58 px**，随 Windows 显示缩放调整。待机蓝光缓慢旋转，扩声时红光加快；状态文字和声波图标一起变化。

## 声音怎样到达大屏

![声音路径：内置麦克风经 MicCast，送往当前输出及大屏音响](docs/images/audio-path.svg)

MicCast 自动选择内置麦克风阵列，并在开始时读取 Windows 当前多媒体输出。**启动、停止均不切换系统默认输出。** 扩声期间更换输出后，请停止并重新开始。

## 第一次使用，三步接通

### 1 · 连接大屏

按 Win+K 连接无线显示器，或连接 HDMI/USB 音频设备。先播放普通声音，确认接收端能够播放。

无需安装虚拟声卡。请允许 Windows 桌面应用访问麦克风。

### 2 · 确认声音输出

在 Windows 声音输出中选择大屏；Win+K 连接后可能已经自动选中。右键 MicCast 可查看当前输出名称。

### 3 · 点击小球，开始讲解

双击 `MicCast.exe`，点击小球。看到红光和“扩声中”后，在大屏确认声音，再逐步提高音量。结束时再点一下；蓝光和“已关闭”表示扩声已停止。

| 操作 | 结果 |
| --- | --- |
| **左键点击** | 开始 / 停止扩声 |
| **拖动** | 移到屏幕上顺手的位置 |
| **悬停** | 查看状态、提示或故障原因 |
| **右键** | 查看输出、调节麦克风音量、查看说明或退出 |
| **退出** | 关闭小球并停止采集 |

启动程序默认待机；即使设置了开机自启，也需要点击才会接通麦克风。

## 声音设置与现场使用

- **大屏没有声音：** 先确认普通媒体声音能在大屏播放，再检查右键菜单中的输出名称。
- **说话结束仍重复拖尾：** 可能已形成扬声器到麦克风的声学反馈，应先停止扩声。降低音量或调整摆放可临时减轻反馈；预览版尚未解决该链路的重复拖尾。
- **声音晚一点响一次：** 无线投屏传输延迟也会产生这种听感，回声消除无法消除第一次播放的传输延迟。
- **电脑端出声：** 当前输出可能仍是笔记本扬声器，请选择大屏输出后重新开始。

通信采集模式会使用驱动提供的音频处理能力。驱动报告支持回声消除，不代表已经验证其在无线投屏链路中的效果。Win+K 测试已确认有声，同时发现重复拖尾；教室 USB 投屏器仍待验证。

## 轻量运行

单个 EXE，无主窗口、无任务栏按钮；小球可拖动并始终置顶。运行环境为 Windows x64、.NET Framework 4.7.2 或兼容的 4.x 运行时，EXE 尚未签名。

当前版本不改变默认输出。旧版遗留的 `%LOCALAPPDATA%\MicCast\restore.txt` 仍由兼容恢复逻辑处理；恢复失败会保留记录。

## 开发与发布

```powershell
.\test.ps1       # 构建、逻辑测试、界面检查，不接通麦克风
.\package.ps1    # 生成 EXE、使用说明、许可证与 SHA-256
```

工具链由 `global.json` 和项目文件固定。构建依赖、硬件自测、旧版输出恢复和源码结构详见 [开发说明](docs/DEVELOPMENT.md)。硬件自测会短暂接通麦克风，执行前请确认现场条件。

主分支与 PR 运行 CI；版本标签通过测试后自动创建 Release，用户可直接下载 EXE。

---

**MIT · 新BUG主理人**

[许可证](LICENSE) · [问题反馈](https://github.com/SUGE2016/MicCast/issues) · [AgendaBar 桌面日程条](https://github.com/SUGE2016/AgendaBar)
