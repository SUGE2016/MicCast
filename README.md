<p align="center">
  <a href="https://github.com/SUGE2016/MicCast/releases/latest"><img alt="下载最新版" src="https://img.shields.io/github/v/release/SUGE2016/MicCast?label=Download&amp;color=5599da"></a>
  <a href="https://github.com/SUGE2016/MicCast/actions"><img alt="Windows CI" src="https://github.com/SUGE2016/MicCast/actions/workflows/windows.yml/badge.svg"></a>
  <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/license-MIT-9b8cde"></a>
  <img alt="Windows x64" src="https://img.shields.io/badge/Windows-x64-507bbd">
</p>

![MicCast：点亮麦克风，把声音交给大屏](docs/images/hero.svg)

投屏时，也把自己的声音送过去。**MicCast 将笔记本内置麦克风接到虚拟声音输出，交给支持电脑声音分享的投屏软件传到大屏。**

桌面只留一颗 **58 像素**的小球，与 [AgendaBar](https://github.com/SUGE2016/AgendaBar) 的横条高度一致。点击开始，再点停止；拖到顺手的位置，随时看清麦克风状态。

<p align="center">
  <a href="https://github.com/SUGE2016/MicCast/releases/latest/download/MicCast.exe"><b>↓ 下载 MicCast.exe</b></a>
  &nbsp; · &nbsp;
  <a href="docs/QUICKSTART.md">快速开始</a>
  &nbsp; · &nbsp;
  <a href="https://vb-audio.com/Cable/">VB-CABLE 官方驱动</a>
</p>

## 让讲解跟着画面走

| 使用场景 | 怎样用 |
| --- | --- |
| **教室授课** | 笔记本投屏课件，讲解声音通过投屏链路送往大屏音响 |
| **会议室讨论** | 分享文档或方案时，点击小球接通麦克风；讨论结束后再点关闭 |
| **软件演示与培训** | 操作演示与讲解同时进行，把按钮放在屏幕边缘，随时启停 |

前提是投屏软件能捕获 **Windows 当前默认播放设备**的声音。ESHOW 是一个使用示例；其他投屏工具满足这一条件也可尝试。不同设备组合的兼容性、延迟和实际扩声效果仍需现场验证。

## 看颜色，也看文字

<table>
<tr><th>待机 · 麦克风关闭</th><th>扩声 · 链路已接通</th><th>需要安装或处理</th></tr>
<tr>
<td align="center"><img src="docs/images/idle.png" width="132" alt="蓝色光圈、斜线麦克风、已关闭"></td>
<td align="center"><img src="docs/images/live.png" width="132" alt="红色光圈、声波、扩声中"></td>
<td align="center"><img src="docs/images/setup.png" width="132" alt="琥珀色光圈、需安装"></td>
</tr>
<tr><td>点击一次开始</td><td>再次点击停止</td><td>悬停查看原因，点击打开安装引导</td></tr>
</table>

状态图来自程序界面渲染，图中放大展示。实际直径为 **58 px**，随 Windows 显示缩放调整。待机蓝光缓慢旋转，扩声时红光加快；状态文字和声波图标一起变化。

## 声音怎样到达大屏

![声音路径：内置麦克风经 MicCast 与 VB-CABLE，交给投屏软件传往大屏音响](docs/images/audio-path.svg)

MicCast 自动选择内置麦克风阵列与普通双声道 VB-CABLE 播放端，并切换所需的默认输出。**无需手动到 Windows 声音设置里切换设备。** 停止或退出时，恢复启动前的输出设置。

## 第一次使用，三步接通

### 1 · 安装声音通道

单独安装 [VB-CABLE 官方驱动](https://vb-audio.com/Cable/)，按安装提示重启 Windows，并允许桌面应用访问麦克风。MicCast 不捆绑驱动。

如果未安装，小球会显示“需安装”并打开引导；右键也能找到安装入口。

### 2 · 连上投屏，打开声音分享

使用你的投屏软件连接大屏，开启“电脑声音分享”或对应功能。大屏音量先调低。

### 3 · 点击小球，开始讲解

双击 `MicCast.exe`，点击小球。看到红光和“扩声中”后，在大屏确认声音，再逐步提高音量。结束时再点一下；蓝光和“已关闭”表示扩声已停止。

| 操作 | 结果 |
| --- | --- |
| **左键点击** | 开始 / 停止扩声 |
| **拖动** | 移到屏幕上顺手的位置 |
| **悬停** | 查看状态、提示或故障原因 |
| **右键** | 停止、查看说明、安装驱动或退出 |
| **退出** | 关闭小球，恢复原来的默认输出 |

启动程序默认待机；即使设置了开机自启，也需要点击才会接通麦克风。

## 声音设置与现场使用

- **大屏没有声音：** 确认投屏软件开启了电脑声音分享；在 MicCast 开始扩声后，重新关闭再开启声音分享，让软件捕获当前输出。
- **听到回声或啸叫：** 降低大屏音量，调整笔记本与音响的距离和朝向。笔记本内置麦克风的拾音范围取决于设备与摆放位置。
- **VB-CABLE 设备选择：** 使用普通双声道播放端，常见名称为 `扬声器 (VB-Audio Virtual Cable)` 或 `CABLE Input`；排除 `16 Ch` 和 `CABLE Output` 录音端。多个匹配设备会提示处理。
- **电脑端出声：** 麦克风只送往 VB-CABLE；跟随默认输出的媒体声音也会转入该设备。通信角色保留原设置，显式绑定电脑扬声器的应用仍可能出声。

本机音频路由曾通过自测；现场曾出现未成功的情况，原因仍待确认。课堂/会议现场的兼容性和听感验证尚未完成。

## 轻量运行，可靠恢复

单个 EXE，无主窗口、无任务栏按钮；小球可拖动并始终置顶。运行环境为 Windows x64、.NET Framework 4.7.2 或兼容的 4.x 运行时，EXE 尚未签名。

切换输出前，程序保存原来的三个声音角色；停止后逐一恢复并核对。意外终止时，下次打开会尝试恢复。恢复记录位于 `%LOCALAPPDATA%\MicCast\restore.txt`，原设备断开时需重新连接后重试。

## 开发与发布

```powershell
.\test.ps1       # 构建、逻辑测试、界面检查，不接通麦克风
.\package.ps1    # 生成 EXE、使用说明、许可证与 SHA-256
```

工具链由 `global.json` 和项目文件固定。构建依赖、硬件自测、输出恢复和源码结构详见 [开发说明](docs/DEVELOPMENT.md)。硬件自测会短暂接通麦克风并切换默认输出，执行前请确认现场条件。

主分支与 PR 运行 CI；版本标签通过测试后自动创建 Release，用户可直接下载 EXE。

---

**MIT · 新BUG主理人**

[许可证](LICENSE) · [问题反馈](https://github.com/SUGE2016/MicCast/issues) · [AgendaBar 桌面日程条](https://github.com/SUGE2016/AgendaBar)
